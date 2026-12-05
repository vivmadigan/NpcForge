using System.Collections.Concurrent;
using System.Diagnostics;               // UnreachableException
using System.Net.ServerSentEvents;      // SseItem
using System.Runtime.CompilerServices;  // EnumeratorCancellation
using System.Threading.Channels;
using Microsoft.AspNetCore.Http.HttpResults;        // ProblemHttpResult
using Microsoft.Extensions.AI;

namespace NpcForge.Api;

// The forge: every interview and every kept draft, in memory until the process stops (ADR-019,
// decision 3). Nothing expires. The routes are thin and every rule of the interview, the roll and the
// save is the core's, called as the console calls it. The monthly caps wrap each interview's client when the
// model has prices, and cap is null when it has none (ADR-021, decision 4). Internal, because a public
// constructor cannot take the cap, whose own takes the internal SiteDb.
internal sealed class Forge(ModelChoice model, MonthlyCap? cap, int? seed, ILogger<Forge> log)
{
    // Made once and kept. PublicationOnly does not cache a factory that throws, so a key set after a
    // refusal is found on the next try without a restart.
    private readonly Lazy<IChatClient> _client = new(model.Create, LazyThreadSafetyMode.PublicationOnly);

    // An interview and a draft belong to the person who started them (ADR-021, decision 3). The key is the rule,
    // as in the saves table: nothing is looked up without a person, so there is no filter to forget, and somebody
    // else's id is the 404 an unknown one gets.
    private readonly ConcurrentDictionary<(string Person, string Id), Interview> _interviews = new();
    private readonly ConcurrentDictionary<(string Person, string Id), KeptDraft> _drafts = new();

    // One interview. Its run, with the cap and dice inside it, lives and dies with it, so a roll again
    // takes the next dice and draws on the same allowance, as in the console (ADR-013, decision 3). The
    // gate lets one request at a time work on it, because the run is no safer across threads than its
    // Dice and SpendingCap are. The run's report is here too, so each roll can point the steps at its own
    // stream.
    internal sealed class Interview(CharacterRun run, ApiReport report, SceneDraft draft)
    {
        public CharacterRun Run { get; } = run;
        public ApiReport Report { get; } = report;
        public SceneDraft Draft { get; } = draft;
        public SemaphoreSlim Gate { get; } = new(1, 1);
    }

    // A written draft and the task of its first save. A second save of the draft finds the task and
    // waits for it, so a double click or a retry converges on one save (principle-make-operations-idempotent).
    private sealed class KeptDraft(Draft draft)
    {
        public Draft Draft { get; } = draft;
        public Task<int>? Saving { get; set; }
    }

    // The scene in one go: the model's turns over it, then the first step.
    public async Task<IResult> StartAsync(Person person, string? scene, CancellationToken ct)
    {
        // Trimmed as the console trims what the GM types, and a blank one is no scene.
        scene = scene?.Trim();
        if (string.IsNullOrEmpty(scene))
            return Problems.Of(StatusCodes.Status400BadRequest, "No scene", "Describe the scene first.");

        // The 503 is mapped around the client's creation and nothing else: its error type is one a bug
        // elsewhere throws too (ADR-019, decision 4).
        IChatClient client;
        try
        {
            client = _client.Value;
        }
        catch (InvalidOperationException fault)
        {
            return Problems.Of(StatusCodes.Status503ServiceUnavailable, "No model to call", fault.Message);
        }

        // The id comes first, so the run's own lines, the dice line and the reading of the scene among
        // them, are logged under it.
        var id = NewId();
        var report = new ApiReport(log, id);

        // Inside the run's token cap, which CharacterRun puts outermost, so a call that cap refuses never reads the
        // spend, and a call this cap refuses is never counted or sent. The person is the interview's for its life,
        // so every call it makes, its rolls included, is charged to them.
        var run = new CharacterRun(cap is null ? client : cap.Around(client, person), model.Provider, model.Model, seed, report);
        switch (await run.ReadAsync(scene, ct))
        {
            case Read.Drafted drafted:
                _interviews[(person.Id, id)] = new Interview(run, report, drafted.Draft);
                return StepOf(id, drafted.Draft);
            case Read.Stopped stopped:
                return Results.Ok(new StoppedStep(stopped.Message));
            default:
                throw new UnreachableException();
        }
    }

    // The GM's reply to the open question. Answering calls no model.
    public async Task<IResult> AnswerAsync(Person person, string id, string? text, CancellationToken ct)
    {
        if (!_interviews.TryGetValue((person.Id, id), out var interview))
            return NoInterview(id);

        await interview.Gate.WaitAsync(ct);
        try
        {
            var recorded = interview.Draft.Answer(text ?? "");
            return recorded.Accepted
                ? StepOf(id, interview.Draft)
                : Problems.Of(StatusCodes.Status422UnprocessableEntity, "Answer refused", recorded.Message);
        }
        finally
        {
            interview.Gate.Release();
        }
    }

    // The GM's yes: roll, name and write, as the console's loop does. A second call on one interview is
    // a roll again, and takes the interview's next dice. The answer is a stream of events, and a fault found
    // here, before the first of them, keeps its status (ADR-021, decision 8).
    public async Task<IResult> RollAsync(Person person, string id, CancellationToken ct)
    {
        if (!_interviews.TryGetValue((person.Id, id), out var interview))
            return NoInterview(id);

        // The gate is let go between this and the roll, which takes it again for as long as it runs. A
        // question once answered stays answered, so the ask still stands.
        Ask ask;
        await interview.Gate.WaitAsync(ct);
        try
        {
            // The console never rolls before every question is answered, and RollArguments could not be
            // built with a hole in it.
            if (interview.Draft.NextQuestion is { } open)
                return Problems.Of(StatusCodes.Status409Conflict, "A question is still open",
                    $"Answer every question before rolling. {open.Name} has no answer.");

            ask = new Ask(interview.Draft.RollArguments(), interview.Draft.Scene);
        }
        finally
        {
            interview.Gate.Release();
        }

        return TypedResults.ServerSentEvents(RollEvents(person, interview, ask, ct));
    }

    // One roll as its events: a `step` as each step begins, then one `result` or one `failed`. The gate is
    // let go only once the roll has unwound, so no late step of a roll whose reader left reaches the next
    // roll, and the two never share the run's dice.
    internal async IAsyncEnumerable<SseItem<object>> RollEvents(
        Person person, Interview interview, Ask ask, [EnumeratorCancellation] CancellationToken ct)
    {
        await interview.Gate.WaitAsync(ct);
        try
        {
            var events = Channel.CreateUnbounded<SseItem<object>>();
            interview.Report.OnStep = step => events.Writer.TryWrite(new SseItem<object>(RollStep.Of(step), "step"));

            var roll = RollInto(events.Writer, person, interview, ask, ct);
            try
            {
                // Not cancelled with the request: the roll is, and it ends the channel when it stops.
                await foreach (var item in events.Reader.ReadAllAsync(CancellationToken.None))
                    yield return item;
            }
            finally
            {
                await roll;
            }
        }
        finally
        {
            interview.Gate.Release();
        }
    }

    // Runs the roll and writes its last event. A fault by now is past the first event, so it is an event too.
    private async Task RollInto(
        ChannelWriter<SseItem<object>> events, Person person, Interview interview, Ask ask, CancellationToken ct)
    {
        try
        {
            events.TryWrite(await interview.Run.RollAndWriteAsync(ask, ct) switch
            {
                Rolled.Written written => Result(Kept(person, written.Draft)),
                // No name followed the dice, so the writer was never called: nothing is written to keep.
                Rolled.NoName noName => Result(new NoNameRun(noName.Message)),
                Rolled.Refused refused => Failed(Problems.Of(StatusCodes.Status422UnprocessableEntity, "The dice refused the roll", refused.Reason)),
                Rolled.Stopped stopped => Result(new StoppedStep(stopped.Message)),
                _ => throw new UnreachableException(),
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // The reader left, so there is nobody to tell.
        }
        catch (Exception fault)
        {
            interview.Report.Fault(fault);
            events.TryWrite(Failed(Problems.Unexpected()));
        }
        finally
        {
            events.Complete();
        }
    }

    private static SseItem<object> Result(object body) => new(body, "result");

    private static SseItem<object> Failed(ProblemHttpResult problem) => new(problem.ProblemDetails, "failed");

    // Keeps a draft in the store the route hands in, which is the asking person's. Only the first call saves:
    // the rest get its number.
    public async Task<IResult> SaveAsync(Person person, string id, ICharacterStore store)
    {
        if (!_drafts.TryGetValue((person.Id, id), out var kept))
            return Problems.Of(StatusCodes.Status404NotFound, "No such draft", "No draft with that id is held. A restart of the API forgets every draft.");

        Task<int> saving;
        lock (kept)
        {
            // Not cancelled with the request: the task is shared, and the first caller leaving must
            // not cancel the save a second caller is waiting on.
            saving = kept.Saving ??= CharacterRun.SaveAsync(store, kept.Draft, CancellationToken.None);
        }

        try
        {
            return Results.Ok(new SavedAs(await saving));
        }
        catch
        {
            // A save that faulted is not the draft's save, so a retry, once the database answers again,
            // can save it.
            lock (kept)
            {
                if (ReferenceEquals(kept.Saving, saving))
                    kept.Saving = null;
            }
            throw;
        }
    }

    // The next question, or the confirmation once every question is answered.
    private static IResult StepOf(string id, SceneDraft draft) =>
        draft.NextQuestion is { } field
            ? Results.Ok(new QuestionStep(id, field.Name, field.Description))
            : Results.Ok(new ConfirmStep(id, [.. draft.Settled().Select(line => new ConfirmEntry(line.Field.Name, line.Value))]));

    // A written draft is held under a new id, which a save is made from.
    private WrittenRun Kept(Person person, Draft draft)
    {
        var id = NewId();
        _drafts[(person.Id, id)] = new KeptDraft(draft);
        return new WrittenRun(id, draft.Written.Name.Full, draft.Written.Text);
    }

    private static IResult NoInterview(string id) =>
        Problems.Of(StatusCodes.Status404NotFound, "No such interview", $"No interview with id {id} is held. A restart of the API forgets every interview.");

    private static string NewId() => Guid.NewGuid().ToString("N");
}
