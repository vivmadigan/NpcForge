using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;
using NpcForge.Api;
using static NpcForge.Tests.RollArgumentsTests;    // RollArgs: the four answers every roll here starts from

namespace NpcForge.Tests;

// One interview's run (ADR-021, decision 7), called directly on the API's stand-in model: each way a
// step ends, that a fault does not turn into one, and that the run's trace goes to its report. That the
// API turns each ending into its HTTP answer is ForgeApiTests'. The stand-in reports 1,000 tokens a call
// unless a test raises it to reach the cap.
public class CharacterRunTests
{
    private const string Model = "stand-in-model";
    private const int Seed = 7;

    // One choice word, "Wall", which the stand-in finds and records as the difficulty. The scene says
    // nothing of the fields the interview must ask for, so each is asked.
    private const string Scene = "The players meet a baker in a market town and ask about a stolen cart. She is a Wall.";

    private static CharacterRun Run(IChatClient model, IRunReport? report = null, int? seed = Seed) =>
        new(model, "stand-in", Model, seed, report ?? new ListReport());

    // What the GM types: the scene, an answer to each question the scene leaves open, then the answer to
    // "Roll this character?". A null answer is end of input.
    private static StringReader Typed(string? rollIt) => new(
        Scene + "\n"
        + string.Concat(Dice.Fields.Where(field => field.WhenMissing == WhenMissing.Ask).Select(field => $"typed for {field.Name}\n"))
        + (rollIt is null ? "" : rollIt + "\n"));

    // A roll the dice refuse names the field and what it takes, and no model is called: the writer is
    // never reached, so a bad flag costs nothing.
    [Fact]
    public async Task A_roll_the_dice_refuse_is_Refused_with_the_dice_own_reason_and_no_model_is_called()
    {
        var log = new RequestLog(new StandInChatClient());
        var run = Run(log);
        var noArguments = new Dictionary<string, object?>();
        var reason = Assert.Throws<RollRefusedException>(() => new Dice(Seed).Roll(noArguments)).Reason;

        var rolled = await run.RollAndWriteAsync(new Ask(noArguments, null), CancellationToken.None);

        Assert.Equal(reason, Assert.IsType<Rolled.Refused>(rolled).Reason);
        Assert.Empty(log.Requests);
    }

    // Each roll after the first takes the next dice: the run holds one Dice from its seed, so a roll again
    // is a new character and the same run twice is the same two characters (ADR-013, decision 3).
    [Fact]
    public async Task The_next_roll_takes_the_next_dice_of_the_seed()
    {
        var ask = new Ask(RollArgs(), null);
        var dice = new Dice(Seed);
        var expected = new[] { dice.Roll(ask.RollArguments), dice.Roll(ask.RollArguments) }.Select(BriefJson.Of).ToList();
        var run = Run(new StandInChatClient());

        var first = Assert.IsType<Rolled.Written>(await run.RollAndWriteAsync(ask, CancellationToken.None));
        var second = Assert.IsType<Rolled.Written>(await run.RollAndWriteAsync(ask, CancellationToken.None));

        Assert.NotEqual(expected[0], expected[1]);
        Assert.Equal(expected, new[] { first.Draft.Brief, second.Draft.Brief }.Select(BriefJson.Of));
    }

    // ADR-021, decision 8: the steps are what a front end shows while a roll runs, so each is reported when
    // it happens and one the roll never reached is not reported at all. A character that was written went
    // through all three.
    [Fact]
    public async Task A_written_roll_reports_rolling_naming_and_writing_in_that_order()
    {
        var report = new ListReport();

        var rolled = await Run(new StandInChatClient(), report).RollAndWriteAsync(new Ask(RollArgs(), null), CancellationToken.None);

        Assert.IsType<Rolled.Written>(rolled);
        Assert.Equal([RunStep.Rolling, RunStep.Naming, RunStep.Writing], report.Steps);
    }

    // No name followed the dice, so the writer was never called and its step never comes.
    [Fact]
    public async Task A_roll_with_no_name_after_the_dice_reports_naming_last()
    {
        var report = new ListReport();

        var rolled = await Run(NamerStandIn.Always(new NamerStandIn.Turn((["Qq", "q"], "Q"))), report)
            .RollAndWriteAsync(new Ask(RollArgs(), null), CancellationToken.None);

        Assert.IsType<Rolled.NoName>(rolled);
        Assert.Equal([RunStep.Rolling, RunStep.Naming], report.Steps);
    }

    // The dice refused a field before the namer, and the front end has still been told that a roll began.
    [Fact]
    public async Task A_roll_the_dice_refuse_reports_rolling_and_nothing_after()
    {
        var report = new ListReport();

        var rolled = await Run(new StandInChatClient(), report).RollAndWriteAsync(new Ask([], null), CancellationToken.None);

        Assert.IsType<Rolled.Refused>(rolled);
        Assert.Equal([RunStep.Rolling], report.Steps);
    }

    // The cap is the run's own and outermost, so the call that would pass it is never sent. The stand-in
    // reports a whole cap's tokens in one call, so the interviewer's first call spends it.
    [Fact]
    public async Task An_interview_that_reaches_the_cap_is_Stopped_with_the_caps_message_and_asks_nothing_more()
    {
        var log = new RequestLog(new StandInChatClient { TokensPerCall = SpendingCap.TokensPerSession });
        var run = Run(log);

        var interviewed = await run.InterviewAsync(Typed(null), TextWriter.Null, CancellationToken.None);

        var stopped = Assert.IsType<Interviewed.Stopped>(interviewed);
        Assert.Equal(new SpendingCapReachedException(SpendingCap.TokensPerSession, SpendingCap.TokensPerSession).Message, stopped.Message);
        Assert.Single(log.Requests);
    }

    // Anything but yes rolls nothing, end of input included, so a pipe with nothing left in it can never
    // roll. Nothing but the interviewer's own calls reaches the model.
    [Theory]
    [InlineData("no")]
    [InlineData("y")]
    [InlineData(null)]
    public async Task Anything_but_yes_is_NotYes_and_the_writer_is_never_called(string? answer)
    {
        var log = new RequestLog(new StandInChatClient());
        var run = Run(log);

        var interviewed = await run.InterviewAsync(Typed(answer), TextWriter.Null, CancellationToken.None);

        Assert.IsType<Interviewed.NotYes>(interviewed);
        Assert.DoesNotContain(log.Requests, request => request.Contains("name: npc-writer"));
    }

    // A fault is not a stop. A dropped connection reaches the caller as the exception it is, from every
    // step, and is never read as the cap's stop.
    [Theory]
    [InlineData("ReadAsync")]
    [InlineData("InterviewAsync")]
    [InlineData("RollAndWriteAsync")]
    public async Task A_model_fault_stays_an_exception_from_every_step(string step)
    {
        var fault = new HttpRequestException("500 from the model");
        var run = Run(new FaultsEveryCall(fault));

        Task attempt = step switch
        {
            "ReadAsync" => run.ReadAsync(Scene, CancellationToken.None),
            "InterviewAsync" => run.InterviewAsync(Typed("yes"), TextWriter.Null, CancellationToken.None),
            "RollAndWriteAsync" => run.RollAndWriteAsync(new Ask(RollArgs(), null), CancellationToken.None),
            _ => throw new ArgumentException($"No step named {step}."),
        };

        Assert.Same(fault, await Assert.ThrowsAsync<HttpRequestException>(() => attempt));
    }

    // The dice line is the run's first line, whether a seed fixed the dice or not.
    [Theory]
    [InlineData(7, "[app] dice: seed 7")]
    [InlineData(null, "[app] dice: random")]
    public void A_run_opens_with_the_dice_line(int? seed, string line)
    {
        var report = new ListReport();

        Run(new StandInChatClient(), report, seed);

        Assert.Equal([line], report.Lines);
    }

    // Every trace line the core writes for a run, from the interview and then one roll, goes to the run's
    // report, in the order the console showed them. The kinds are the first word of each line.
    [Fact]
    public async Task Every_line_of_a_runs_trace_goes_to_its_report_in_order()
    {
        var report = new ListReport();
        var run = Run(new StandInChatClient(), report);

        var told = Assert.IsType<Interviewed.Told>(await run.InterviewAsync(Typed("yes"), TextWriter.Null, CancellationToken.None));
        Assert.IsType<Rolled.Written>(await run.RollAndWriteAsync(told.Ask, CancellationToken.None));

        var kinds = report.Lines.Select(line => Regex.Match(line, @"^\[(\w+)\]").Groups[1].Value);
        Assert.Equal(
            [
                "app",                                          // the dice
                "skill", "loop", "tool", "tool", "loop",        // the interview's turns over the scene
                "interview",
                "app", "app", "app",                            // the model, the brief, the scene sent
                "skill", "loop", "tool", "tool", "loop",        // the namer
                "app",                                          // the name
                "skill", "loop",                                // the writer
            ],
            kinds);
        Assert.Equal("[app] dice: seed 7", report.Lines[0]);
        Assert.Contains($"[app] stand-in {Model}", report.Lines);
    }

    private sealed class FaultsEveryCall(Exception fault) : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw fault;

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }
}
