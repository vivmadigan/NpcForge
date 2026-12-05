using System.Net;
using System.Net.Http.Json;
using System.Net.ServerSentEvents;                  // SseParser
using System.Runtime.CompilerServices;              // EnumeratorCancellation
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;                     // ProblemDetails
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.AI;                      // IChatClient
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;    // NullLogger
using NpcForge.Api;

namespace NpcForge.Tests;

// ADR-019, decisions 3, 4 and 10: the forge's four routes, run in-process (ApiHost), all in the fast part.
// Every expected value is read off the roll's own field list, the store or the core called directly,
// never off the API's code.
public class ForgeApiTests
{
    // One choice word, "Wall", which the stand-in finds and records as the difficulty, in a sentence of its
    // own. The scene says nothing of the fields the interview must ask for, so each is asked. No digit and
    // no other choice of any field is in it, so nothing else is recorded.
    internal const string Scene = "The players meet a baker in a market town and ask about a stolen cart. She is a Wall.";

    private const string Model = "stand-in-model";
    private const int Seed = 7;

    private static readonly List<RollField> Asked = [.. Dice.Fields.Where(field => field.WhenMissing == WhenMissing.Ask)];

    // What the GM types for a question, from the field's name.
    private static string TypedFor(string field) => $"typed for {field}";

    private static async Task<JsonElement> Body(HttpResponseMessage response)
    {
        using var stream = await response.Content.ReadAsStreamAsync();
        return (await JsonDocument.ParseAsync(stream)).RootElement.Clone();
    }

    internal static async Task<JsonElement> Ok(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Body(response);
    }

    internal static string? Text(JsonElement element, string property) =>
        element.GetProperty(property).ValueKind == JsonValueKind.Null ? null : element.GetProperty(property).GetString();

    internal static async Task<JsonElement> Start(HttpClient client, string scene = Scene) =>
        await Ok(await client.PostAsJsonAsync("/api/interviews", new { scene }));

    // Answers every question the interview asks, in the order it asks them, and returns the confirmation.
    internal static async Task<JsonElement> AnswerEverything(HttpClient client, JsonElement step)
    {
        while (Text(step, "kind") == "question")
        {
            var answer = await client.PostAsJsonAsync(
                $"/api/interviews/{Text(step, "interview")}/answers", new { text = TypedFor(Text(step, "field")!) });
            step = await Ok(answer);
        }
        return step;
    }

    // A roll's events as they come. Disposing the enumerator before the end is the tab closing.
    private static async IAsyncEnumerable<SseItem<string>> RollEvents(
        HttpClient client, string interview, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/interviews/{interview}/characters");
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/event-stream", response.Content.Headers.ContentType?.MediaType);
        await using var body = await response.Content.ReadAsStreamAsync(ct);
        await foreach (var item in SseParser.Create(body).EnumerateAsync(ct))
            yield return item;
    }

    // An event's type and the one word that says which it is: "step naming", "result written", "failed 500".
    private static string Shown(SseItem<string> item)
    {
        var data = JsonDocument.Parse(item.Data).RootElement;
        var word = item.EventType switch { "step" => "step", "result" => "kind", "failed" => "status", _ => throw new ArgumentException(item.EventType) };
        return $"{item.EventType} {data.GetProperty(word)}";
    }

    // How long a test waits for what it says must come.
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private static async Task<string> Next(IAsyncEnumerator<SseItem<string>> events)
    {
        var moved = events.MoveNextAsync().AsTask();
        if (await Task.WhenAny(moved, Task.Delay(Limit)) != moved)
            return "nothing came";
        return await moved ? Shown(events.Current) : "the end";
    }

    internal static async Task<JsonElement> Roll(HttpClient client, string interview)
    {
        var last = (await RollEvents(client, interview).ToListAsync())[^1];
        Assert.Equal("result", last.EventType);
        return JsonDocument.Parse(last.Data).RootElement;
    }

    // Done when: a scene, a question, its answer, the confirmation, a roll, a save, the list and a load.
    [Fact]
    public async Task A_scene_is_walked_to_a_saved_character_that_the_list_and_a_load_read_back()
    {
        using var api = new ApiHost();
        var client = await api.SignedInAsync();

        // The questions, one at a time, each as the roll's own field says it.
        var step = await Start(client);
        var interview = Text(step, "interview")!;
        var questions = new List<(string Field, string Question)>();
        while (Text(step, "kind") == "question")
        {
            Assert.Equal(interview, Text(step, "interview"));
            var field = Text(step, "field")!;
            questions.Add((field, Text(step, "question")!));
            step = await Ok(await client.PostAsJsonAsync($"/api/interviews/{interview}/answers", new { text = TypedFor(field) }));
        }
        Assert.Equal(Asked.Select(field => (field.Name, field.Description)), questions);

        // The confirmation holds what was settled in the roll's order: the answers typed, the choice the
        // scene named, and a null for the want the scene never gave. A field the dice will pick has none.
        var settled = new Dictionary<string, string> { ["difficulty"] = "Wall" };
        foreach (var field in Asked)
            settled[field.Name] = TypedFor(field.Name);
        Assert.Equal("confirm", Text(step, "kind"));
        Assert.Equal(interview, Text(step, "interview"));
        var entries = step.GetProperty("entries").EnumerateArray().Select(entry => (Text(entry, "field")!, Text(entry, "value")));
        Assert.Equal(
            Dice.Fields
                .Where(field => settled.ContainsKey(field.Name) || field.WhenMissing == WhenMissing.NotGiven)
                .Select(field => (field.Name, settled.GetValueOrDefault(field.Name))),
            entries);

        // The roll, and the character it wrote.
        var written = await Roll(client, interview);
        Assert.Equal("written", Text(written, "kind"));
        var name = Text(written, "name")!;
        Assert.False(string.IsNullOrWhiteSpace(name));
        Assert.Equal(StandInChatClient.Sheet, Text(written, "sheet"));

        // The save, and what the store holds of it.
        var saved = await Ok(await client.PutAsync($"/api/drafts/{Text(written, "draft")}/save", null));
        Assert.Equal(1, saved.GetProperty("number").GetInt32());
        var kept = (await api.Saves.LoadAsync(1, CancellationToken.None))!;
        Assert.Equal(StandInChatClient.Sheet, kept.Text);
        Assert.Equal("Wall", Text(kept.Brief, "difficulty"));
        Assert.Equal(TypedFor("setting"), Text(kept.Brief, "setting"));
        Assert.Null(Text(kept.Brief, "playersWant"));

        // The list and a load read that save back.
        var rows = (await Ok(await client.GetAsync("/api/saves"))).EnumerateArray().ToList();
        var row = Assert.Single(rows);
        Assert.Equal(1, row.GetProperty("number").GetInt32());
        Assert.Equal(name, Text(row, "name"));
        Assert.Equal(TypedFor("occupation"), Text(row, "occupation"));
        Assert.Equal(TypedFor("setting"), Text(row, "setting"));
        var opened = await Ok(await client.GetAsync("/api/saves/1"));
        Assert.Equal(name, Text(opened, "name"));
        Assert.Equal(StandInChatClient.Sheet, Text(opened, "sheet"));
    }

    // ADR-019, decision 10: one seed and one scene, through a CharacterRun used as Program.cs uses it and
    // through the API, and every request each side sends a model is the same, in order. A difference here
    // is the website sending a model something the console would not.
    [Fact]
    public async Task The_API_sends_a_model_the_requests_the_console_sends_for_the_same_seed_and_scene()
    {
        // Spaces round the scene, because the console trims what the GM types and the API trims what the
        // page sends, and a request that went untrimmed would differ.
        var typed = "  " + Scene + "  ";

        // The console's way: the whole interview, then two rolls on the one run, over the recorder where
        // RecordingChatClient sits.
        var coreLog = new RequestLog(new StandInChatClient());
        var run = new CharacterRun(coreLog, "stand-in", Model, Seed, new ListReport());
        var gm = new StringReader(typed + "\n" + string.Concat(Asked.Select(field => TypedFor(field.Name) + "\n")) + "yes\n");
        var told = Assert.IsType<Interviewed.Told>(await run.InterviewAsync(gm, TextWriter.Null, CancellationToken.None));
        await run.RollAndWriteAsync(told.Ask, CancellationToken.None);
        await run.RollAndWriteAsync(told.Ask, CancellationToken.None);

        // Through the API, with the same seed: the start, the answers and two rolls.
        var apiLog = new RequestLog(new StandInChatClient());
        using var api = new ApiHost(builder =>
        {
            builder.UseSetting(ForgeSettings.Seed, Seed.ToString());
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => apiLog)));
        });
        var http = await api.SignedInAsync();
        var confirm = await AnswerEverything(http, await Start(http, typed));
        await Roll(http, Text(confirm, "interview")!);
        await Roll(http, Text(confirm, "interview")!);

        // The control: both rolls reached the writer, so the comparison below covers the whole run.
        Assert.Equal(2, coreLog.Requests.Count(request => request.Contains("name: npc-writer")));
        Assert.Equal(coreLog.Requests.Count, apiLog.Requests.Count);
        for (var at = 0; at < coreLog.Requests.Count; at++)
            Assert.True(coreLog.Requests[at] == apiLog.Requests[at],
                $"Model call {at + 1} differs.\nconsole: {coreLog.Requests[at]}\nAPI: {apiLog.Requests[at]}");
    }

    // ADR-021, decision 8: the API's trace goes to its log, each line under the id of the interview that wrote
    // it, so two interviews running at once can be told apart. The scenes differ in length and the writer
    // traces that length, so a line is known to belong to an interview by what it says, not by its id alone.
    [Fact]
    public async Task Two_interviews_log_each_their_own_trace_lines_under_their_own_id()
    {
        var log = new CapturedLog();
        using var api = new ApiHost(builder =>
        {
            builder.UseSetting(ForgeSettings.Seed, Seed.ToString());
            builder.ConfigureTestServices(services => services.AddSingleton<ILoggerProvider>(log));
        });
        var client = await api.SignedInAsync();
        var longer = Scene + " She smiles.";
        var first = Text(await AnswerEverything(client, await Start(client)), "interview")!;
        var second = Text(await AnswerEverything(client, await Start(client, longer)), "interview")!;

        await Task.WhenAll(Roll(client, first), Roll(client, second));

        var entries = log.Entries.Where(entry => entry.Category == typeof(Forge).FullName).ToList();
        Assert.NotEmpty(entries);
        Assert.All(entries, entry => Assert.Equal(LogLevel.Information, entry.Level));
        var logged = entries.Select(entry => entry.Message).ToList();
        Assert.All(logged, message => Assert.True(
            message.StartsWith(first + " ") || message.StartsWith(second + " "), $"A trace line with no interview's id: {message}"));

        List<string> LinesOf(string id) => [.. logged.Where(message => message.StartsWith(id + " ")).Select(message => message[(id.Length + 1)..])];
        var firstLines = LinesOf(first);
        var secondLines = LinesOf(second);
        Assert.Contains($"[app] scene sent ({Scene.Length} chars)", firstLines);
        Assert.DoesNotContain($"[app] scene sent ({longer.Length} chars)", firstLines);
        Assert.Contains($"[app] scene sent ({longer.Length} chars)", secondLines);
        Assert.DoesNotContain($"[app] scene sent ({Scene.Length} chars)", secondLines);
        // What was traced while the scene was read, before any roll, carries the id too: the id is made
        // before the run.
        foreach (var lines in new[] { firstLines, secondLines })
        {
            Assert.Single(lines, $"[app] dice: seed {Seed}");
            Assert.Single(lines, line => line.StartsWith("[interview] "));
        }
    }

    // ADR-019, decision 3: a draft is saved once, by construction. Two saves at once, as a double click
    // sends them, both answer with the one number and the store holds one save.
    [Fact]
    public async Task Two_saves_of_one_draft_at_once_return_one_number_and_save_once()
    {
        using var api = new ApiHost();
        var client = await api.SignedInAsync();
        var confirm = await AnswerEverything(client, await Start(client));
        var draft = Text(await Roll(client, Text(confirm, "interview")!), "draft");

        var both = await Task.WhenAll(client.PutAsync($"/api/drafts/{draft}/save", null), client.PutAsync($"/api/drafts/{draft}/save", null));

        var numbers = new List<int>();
        foreach (var response in both)
            numbers.Add((await Ok(response)).GetProperty("number").GetInt32());
        Assert.Equal([1, 1], numbers);
        Assert.Single(await api.Saves.ListAsync(CancellationToken.None));
    }

    // The task of a save that faulted is not the draft's save: the database answers again and the retry saves.
    // The fault is the host's own, as any store fault is, so it reaches the test as itself.
    [Fact]
    public async Task A_save_that_faulted_is_forgotten_and_a_retry_saves()
    {
        using var api = new ApiHost(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<ICharacterStore>(new FaultsOnceStore())));
        var client = await api.SignedInAsync();
        var confirm = await AnswerEverything(client, await Start(client));
        var draft = Text(await Roll(client, Text(confirm, "interview")!), "draft");

        var fault = await Assert.ThrowsAsync<TimeoutException>(() => client.PutAsync($"/api/drafts/{draft}/save", null));
        var retried = await Ok(await client.PutAsync($"/api/drafts/{draft}/save", null));

        Assert.Equal(FaultsOnceStore.Fault, fault.Message);
        Assert.Equal(1, retried.GetProperty("number").GetInt32());
    }

    // A faulted task, as a database store gives. A store that throws before it gives a task leaves the draft
    // none to forget, and the test would pass with that code gone.
    private sealed class FaultsOnceStore : ICharacterStore
    {
        public const string Fault = "the database did not answer";

        private readonly InMemoryCharacterStore _saves = new();
        private bool _faulted;

        public Task<int> SaveAsync(SavedCharacter character, CancellationToken ct)
        {
            if (_faulted)
                return _saves.SaveAsync(character, ct);
            _faulted = true;
            return Task.FromException<int>(new TimeoutException(Fault));
        }

        public Task<SavedCharacter?> LoadAsync(int number, CancellationToken ct) => _saves.LoadAsync(number, ct);

        public Task<IReadOnlyList<ListedCharacter>> ListAsync(CancellationToken ct) => _saves.ListAsync(ct);
    }

    // ADR-019, decision 3: each interview has its own spending cap. The stand-in reports a whole cap's
    // tokens in one call, so the interviewer's first call spends it and the next is refused, before the
    // model is asked.
    [Fact]
    public async Task An_interview_that_reaches_the_cap_stops_and_no_model_call_follows_the_one_that_spent_it()
    {
        var log = new RequestLog(new StandInChatClient { TokensPerCall = SpendingCap.TokensPerSession });
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => log))));

        var step = await Start(await api.SignedInAsync());

        Assert.Equal("stopped", Text(step, "kind"));
        Assert.Equal(new SpendingCapReachedException(SpendingCap.TokensPerSession, SpendingCap.TokensPerSession).Message, Text(step, "reason"));
        Assert.Single(log.Requests);
    }

    // The same cap on the roll: five calls spend it exactly (the interview's two, the namer's two and the
    // writer's one), so the character is written and the roll again is refused at its first call.
    [Fact]
    public async Task A_roll_again_that_reaches_the_cap_stops_and_the_first_character_stands()
    {
        var log = new RequestLog(new StandInChatClient { TokensPerCall = SpendingCap.TokensPerSession / 5 });
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => log))));
        var client = await api.SignedInAsync();
        var confirm = await AnswerEverything(client, await Start(client));
        var interview = Text(confirm, "interview")!;

        var first = await Roll(client, interview);
        var again = await Roll(client, interview);

        Assert.Equal("written", Text(first, "kind"));
        Assert.Equal("stopped", Text(again, "kind"));
        Assert.Equal(5, log.Requests.Count);
    }

    [Theory]
    [InlineData("POST", "/api/interviews/nope/answers")]
    [InlineData("POST", "/api/interviews/nope/characters")]
    [InlineData("PUT", "/api/drafts/nope/save")]
    public async Task An_interview_or_draft_the_API_does_not_hold_is_a_404_problem(string method, string path)
    {
        using var api = new ApiHost();
        var request = new HttpRequestMessage(new HttpMethod(method), path)
        {
            Content = method == "POST" && path.EndsWith("answers") ? JsonContent.Create(new { text = "x" }) : null,
        };

        var response = await (await api.SignedInAsync()).SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // ADR-021, decision 3: an interview and a draft belong to the person who started them. To anyone else each
    // is the 404 that an id nobody holds gets, in the same words. The control of each 404 is the same call from
    // the person it belongs to.
    [Theory]
    [InlineData("local", "friend")]
    [InlineData("friend", "local")]
    public async Task An_interview_and_a_draft_are_unknown_ids_to_anyone_but_the_person_who_started_them(string starts, string asks)
    {
        using var api = new ApiHost();
        var owner = await api.SignedInAsync(starts);
        var other = await api.SignedInAsync(asks);
        var interview = Text(await Start(owner), "interview")!;

        await IsUnknown(id => other.PostAsJsonAsync($"/api/interviews/{id}/answers", new { text = "an inn" }), interview);
        var next = await Ok(await owner.PostAsJsonAsync($"/api/interviews/{interview}/answers", new { text = "an inn" }));
        Assert.Equal(Asked[1].Name, Text(next, "field"));
        await AnswerEverything(owner, next);

        await IsUnknown(id => other.PostAsync($"/api/interviews/{id}/characters", null), interview);
        var written = await Roll(owner, interview);
        Assert.Equal("written", Text(written, "kind"));
        var draft = Text(written, "draft")!;

        await IsUnknown(id => other.PutAsync($"/api/drafts/{id}/save", null), draft);
        Assert.Empty(await api.SavesOf(asks).ListAsync(CancellationToken.None));
        await Ok(await owner.PutAsync($"/api/drafts/{draft}/save", null));
        Assert.Single(await api.SavesOf(starts).ListAsync(CancellationToken.None));

        static async Task IsUnknown(Func<string, Task<HttpResponseMessage>> ask, string held)
        {
            var somebodys = await ask(held);
            Assert.Equal(HttpStatusCode.NotFound, somebodys.StatusCode);
            var nobodys = await ask("nope");
            Assert.Equal(await nobodys.Content.ReadAsStringAsync(), (await somebodys.Content.ReadAsStringAsync()).Replace(held, "nope"));
        }
    }

    [Theory]
    [InlineData("""{ "scene": "" }""")]
    [InlineData("""{ "scene": "   " }""")]
    [InlineData("{}")]
    public async Task A_blank_scene_is_a_400_problem(string body)
    {
        using var api = new ApiHost();

        var response = await (await api.SignedInAsync()).PostAsync("/api/interviews", new StringContent(body, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // The console never rolls before every question is answered, and RollArguments cannot be built with a
    // hole in it, so the API refuses and the interview stays as it was.
    [Fact]
    public async Task A_roll_with_a_question_still_open_is_a_409_problem_and_the_question_stays_open()
    {
        using var api = new ApiHost();
        var client = await api.SignedInAsync();
        var step = await Start(client);
        Assert.Equal("question", Text(step, "kind"));

        var response = await client.PostAsync($"/api/interviews/{Text(step, "interview")}/characters", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(Text(step, "field")!, (await Body(response)).GetProperty("detail").GetString());
    }

    // A blank answer is the draft's own refusal, and the same question is still the next.
    [Fact]
    public async Task A_blank_answer_is_a_422_problem_and_the_same_question_is_still_open()
    {
        using var api = new ApiHost();
        var client = await api.SignedInAsync();
        var step = await Start(client);
        var interview = Text(step, "interview");

        var response = await client.PostAsJsonAsync($"/api/interviews/{interview}/answers", new { text = "   " });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var next = await Ok(await client.PostAsJsonAsync($"/api/interviews/{interview}/answers", new { text = "an inn" }));
        Assert.Equal(Asked[1].Name, Text(next, "field"));
    }

    // A model that cannot be built, as with a missing key or the offline stop, which ModelChoiceTests reads off
    // the settings.
    private const string NoModel = "no model can be built";

    private static ApiHost WithNoModel() => new(builder => builder.ConfigureTestServices(services =>
        services.AddSingleton(new ModelChoice("stand-in", Model, () => throw new InvalidOperationException(NoModel)))));

    // ADR-019, decision 4: the answer is a 503 with the refusal's own message.
    [Fact]
    public async Task A_model_that_cannot_be_built_is_a_503_problem_with_the_refusals_message()
    {
        using var api = WithNoModel();

        var response = await (await api.SignedInAsync()).PostAsJsonAsync("/api/interviews", new { scene = Scene });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(NoModel, (await Body(response)).GetProperty("detail").GetString());
    }

    // ADR-019, decision 3: the key is read at the first model call, so the saved page works with a model
    // that cannot be built.
    [Fact]
    public async Task The_saved_page_still_works_when_the_model_cannot_be_built()
    {
        using var api = WithNoModel();

        var response = await (await api.SignedInAsync()).GetAsync("/api/saves");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // A refused build is not kept: a key the owner sets after the first refusal is found on the next
    // interview, without a restart. The factory refuses once, as a missing key does, then builds.
    [Fact]
    public async Task A_model_that_could_not_be_built_is_built_on_the_next_interview()
    {
        var tries = 0;
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () =>
                ++tries == 1 ? throw new InvalidOperationException("no key yet") : new StandInChatClient()))));
        var client = await api.SignedInAsync();

        var refused = await client.PostAsJsonAsync("/api/interviews", new { scene = Scene });
        var step = await Start(client);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, refused.StatusCode);
        Assert.Equal("question", Text(step, "kind"));
    }

    // ADR-021, decisions 8 and 9: each step is read while the model call it names is still held, so the
    // page hears a step as it begins and not when the roll is over.
    [Fact]
    public async Task A_rolls_steps_are_read_one_by_one_while_the_model_is_still_at_work_and_the_result_comes_last()
    {
        var model = new HeldChatClient(new StandInChatClient());
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => model))));
        var client = await api.SignedInAsync();
        var interview = Text(await AnswerEverything(client, await Start(client)), "interview")!;
        model.Holding = true;

        var events = RollEvents(client, interview).GetAsyncEnumerator();

        Assert.Equal("step rolling", await Next(events));
        Assert.Equal("step naming", await Next(events));
        (await model.NextAsync()).Release();                // the namer's name
        (await model.NextAsync()).Release();                // the namer's last word
        Assert.Equal("step writing", await Next(events));
        (await model.NextAsync()).Release();                // the writer's sheet
        Assert.Equal("result written", await Next(events));
        Assert.Equal("the end", await Next(events));
    }

    // ADR-021, decision 8: a fault after the first event is a `failed` event with the problem the host would
    // have answered. The host never sees it, so the forge logs it, under the interview's id. The exception's
    // own words stay in the log. The fault here is a model's timeout, because .NET throws one as a
    // cancellation, and it must not be taken for the reader leaving.
    [Fact]
    public async Task A_fault_after_the_first_event_is_a_failed_500_that_is_logged_and_the_next_roll_works()
    {
        var model = new HeldChatClient(new StandInChatClient());
        var log = new CapturedLog();
        using var api = new ApiHost(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(new ModelChoice("stand-in", Model, () => model));
            services.AddSingleton<ILoggerProvider>(log);
        }));
        var client = await api.SignedInAsync();
        var interview = Text(await AnswerEverything(client, await Start(client)), "interview")!;
        var fault = new TaskCanceledException("the model's own words");
        model.Holding = true;

        var rolling = RollEvents(client, interview).ToListAsync().AsTask();
        (await model.NextAsync()).Release();
        (await model.NextAsync()).Release();
        (await model.NextAsync()).Fail(fault);              // the writer's call
        var events = await rolling.WaitAsync(Limit);

        Assert.Equal(["step rolling", "step naming", "step writing", "failed 500"], events.Select(Shown));
        var problem = JsonDocument.Parse(events[^1].Data).RootElement;
        Assert.Equal("Internal Server Error", Text(problem, "title"));
        Assert.DoesNotContain(fault.Message, events[^1].Data);
        var logged = Assert.Single(log.Entries, entry => entry.Level == LogLevel.Error);
        Assert.StartsWith(interview + " ", logged.Message);
        Assert.Same(fault, logged.Exception);

        model.LetGo();
        Assert.Equal("written", Text(await Roll(client, interview), "kind"));
    }

    // Whoever asks for what no request can be made to reach.
    private static readonly Person Anyone = new("local", "local@example.com");

    // A forge, and an interview of the real run and the real dice, for what no request can be made to reach.
    private static async Task<(Forge, Forge.Interview)> OffTheWire(IChatClient model)
    {
        var forge = new Forge(new ModelChoice("stand-in", Model, () => model), null, Seed, NullLogger<Forge>.Instance);
        var report = new ApiReport(NullLogger.Instance, "off the wire");
        var run = new CharacterRun(model, "stand-in", Model, Seed, report);
        var read = Assert.IsType<Read.Drafted>(await run.ReadAsync(Scene, CancellationToken.None));
        return (forge, new Forge.Interview(run, report, read.Draft));
    }

    // ADR-021, decision 8: today's 422, past the rolling step, so it is a `failed` event. No interview hands
    // the dice arguments they refuse, so this one is made here.
    [Fact]
    public async Task A_roll_the_dice_refuse_is_a_failed_422_after_the_rolling_step()
    {
        var (forge, interview) = await OffTheWire(new StandInChatClient());
        var noArguments = new Dictionary<string, object?>();
        var reason = Assert.Throws<RollRefusedException>(() => new Dice(Seed).Roll(noArguments)).Reason;

        var events = await forge.RollEvents(Anyone, interview, new Ask(noArguments, null), CancellationToken.None).ToListAsync();

        Assert.Equal(["step", "failed"], events.Select(item => item.EventType));
        Assert.Equal(new RollStep("rolling"), events[0].Data);
        var problem = Assert.IsType<ProblemDetails>(events[1].Data);
        Assert.Equal(((int)HttpStatusCode.UnprocessableEntity, reason), (problem.Status, problem.Detail));
    }

    // ADR-021, decision 8: the report is the interview's, so a roll that waits for another must not point
    // the steps at its own stream yet. Two requests get here together only by a race, because the second
    // waits in RollAsync once the first holds the gate, so the two streams are read directly.
    [Fact]
    public async Task Two_rolls_at_once_on_one_interview_each_hear_only_their_own_steps()
    {
        var model = new HeldChatClient(new StandInChatClient());
        var (forge, interview) = await OffTheWire(model);
        while (interview.Draft.NextQuestion is { } field)
            interview.Draft.Answer(TypedFor(field.Name));
        var ask = new Ask(interview.Draft.RollArguments(), interview.Draft.Scene);
        static string Heard(SseItem<object> item) => item.Data is RollStep step ? step.Step : item.EventType;
        model.Holding = true;
        var first = forge.RollEvents(Anyone, interview, ask, CancellationToken.None).ToListAsync().AsTask();
        await model.NextAsync();                            // the namer's call

        // Runs as far as the gate before it returns, so nothing here waits for it to get there.
        var second = forge.RollEvents(Anyone, interview, ask, CancellationToken.None).GetAsyncEnumerator();
        var began = second.MoveNextAsync().AsTask();
        Assert.False(began.IsCompleted, "The second roll began before the first had ended.");
        model.LetGo();

        Assert.Equal(["rolling", "naming", "writing", "result"], (await first.WaitAsync(Limit)).Select(Heard));
        var heard = new List<string>();
        for (var more = await began.WaitAsync(Limit); more; more = await second.MoveNextAsync().AsTask().WaitAsync(Limit))
            heard.Add(Heard(second.Current));
        Assert.Equal(["rolling", "naming", "writing", "result"], heard);
    }

    // ADR-021, decision 8: closing the tab cancels the model call that is out. Nobody is left to tell, and it
    // is no fault, so none is logged. The control is the next roll, which answers whole.
    [Fact]
    public async Task Closing_the_tab_cancels_the_model_call_and_the_next_roll_answers_whole()
    {
        var model = new HeldChatClient(new StandInChatClient());
        var log = new CapturedLog();
        using var api = new ApiHost(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(new ModelChoice("stand-in", Model, () => model));
            services.AddSingleton<ILoggerProvider>(log);
        }));
        var client = await api.SignedInAsync();
        var interview = Text(await AnswerEverything(client, await Start(client)), "interview")!;
        model.Holding = true;
        var events = RollEvents(client, interview).GetAsyncEnumerator();
        Assert.Equal("step rolling", await Next(events));
        var call = await model.NextAsync();

        await events.DisposeAsync();

        Assert.True(await call.WasCancelledAsync(), "The model call never heard that the tab had closed.");
        model.LetGo();
        var next = await RollEvents(client, interview).ToListAsync().AsTask().WaitAsync(Limit);
        Assert.Equal(["step rolling", "step naming", "step writing", "result written"], next.Select(Shown));
        Assert.DoesNotContain(log.Entries, entry => entry.Level == LogLevel.Error);
    }

    // ADR-021, decision 8: the report is the interview's and the stream is one roll's. A model that ignores
    // its token keeps a closed roll going, so the next roll waits until it has unwound, or the first roll's
    // writing step could land in the second one's stream. It is closed while the namer's last call is out:
    // the name is already accepted, so the roll goes on to its writing step.
    [Fact]
    public async Task The_roll_after_a_closed_one_waits_until_it_has_unwound_and_hears_only_its_own_steps()
    {
        var model = new HeldChatClient(new StandInChatClient()) { IgnoresItsToken = true };
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => model))));
        var client = await api.SignedInAsync();
        var interview = Text(await AnswerEverything(client, await Start(client)), "interview")!;
        model.Holding = true;
        var first = RollEvents(client, interview).GetAsyncEnumerator();
        Assert.Equal("step rolling", await Next(first));
        (await model.NextAsync()).Release();
        var namersLast = await model.NextAsync();
        await first.DisposeAsync();
        Assert.True(await namersLast.WasCancelledAsync(), "The first roll never heard that the tab had closed.");

        var second = RollEvents(client, interview).GetAsyncEnumerator();
        var began = second.MoveNextAsync().AsTask();
        namersLast.Release();
        while (!(await model.NextAsync()).IsTheWriters) { }  // the first roll has told its writing step

        // Nothing says that the second roll is waiting, so it is given half a second to get past a gate that
        // should hold it.
        await Task.WhenAny(began, Task.Delay(500));
        Assert.False(began.IsCompleted, "The second roll began before the first had unwound.");

        model.LetGo();
        Assert.True(await began.WaitAsync(Limit));
        Assert.Equal("step rolling", Shown(second.Current));
        foreach (var expected in new[] { "step naming", "step writing", "result written", "the end" })
            Assert.Equal(expected, await Next(second));
    }

    // No name followed the dice: a result with the page's no-name body, the namer's own reason, and no
    // writer call, so there is no draft to save. The namer always gives a name the dice refuse.
    [Fact]
    public async Task A_roll_with_no_name_after_the_dice_is_the_no_name_body_and_calls_no_writer()
    {
        var model = NamerStandIn.Always(new NamerStandIn.Turn((["Qq", "q"], "Q")));
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", Model, () => model))));
        var client = await api.SignedInAsync();
        var confirm = await AnswerEverything(client, await Start(client));
        // The interviewer's calls land with the writer's in this stand-in, so the count before the roll
        // is the baseline.
        var before = model.WriterCalls.Count;

        var run = await Roll(client, Text(confirm, "interview")!);

        Assert.Equal("no-name", Text(run, "kind"));
        Assert.StartsWith("no name followed the dice", Text(run, "reason"));
        Assert.Equal(before, model.WriterCalls.Count);
        Assert.NotEmpty(model.NamerCalls);
    }
}
