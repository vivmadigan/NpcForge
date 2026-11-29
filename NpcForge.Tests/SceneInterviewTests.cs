using Microsoft.Extensions.AI;
using System.Text.Json;
using Xunit.Abstractions;

namespace NpcForge.Tests;

// The scene interview end to end, free: a scripted stand-in model, the GM as a TextReader, and the
// real dice for the roll that follows a yes. ADR-007 and the "Talk to it" epic's Done when.
public class SceneInterviewTests(ITestOutputHelper output)
{
    private static readonly IReadOnlyList<RollField> Fields = SceneDraftTests.Fields;

    // Honest answers from the tavern scene, one invented free-text trait, one inferred difficulty.
    private static readonly FunctionCallContent[] TavernAnswers =
    [
        Answer("setting", "his tavern", "at his tavern"),
        Answer("occupation", "tavern owner", "My players meet a tavern owner"),
        Answer("playersWant", "ask about a thieves guild", "to ask about a thieves guild"),
        Answer("obstacle", "Cant", "He knows nothing about the guild"),
        Answer("attitude", "doesn't want to get involved", "and doesn’t want to get involved."),
        Answer("difficulty", "Wall", "doesn't want to get involved"),
        Answer("mannerism", "taps the bar nervously", "doesn't want to get involved"),
    ];

    // Done when: the model can't reach roll_character.
    [Fact]
    public async Task The_model_is_offered_only_record_answer_and_naming_roll_character_fails()
    {
        var model = new ScriptedInterviewer(
        [
            new FunctionCallContent("call-roll", "roll_character", new Dictionary<string, object?>
            {
                ["setting"] = "an inn", ["playersWant"] = "a name", ["difficulty"] = "Wall", ["occupation"] = "innkeeper",
            }),
            Answer("setting", "his tavern", "at his tavern"),
        ]);

        await Interview(model, SceneDraftTests.Tavern + "\ninnkeeper\nno\n");

        Assert.Equal(["record_answer"], model.Offered);
        Assert.Equal("Tool failed: No tool named 'roll_character'.", model.Results["call-roll"]);
        Assert.StartsWith("Recorded setting", model.Results["call-setting"]);
    }

    // Done when: nothing is rolled before my yes.
    [Theory]
    [InlineData("no\n")]
    [InlineData("y\n")]
    [InlineData("yes please\n")]
    [InlineData("")]                    // end of input after the confirmation
    public async Task Anything_but_yes_returns_nothing_to_roll(string reply)
    {
        var model = new ScriptedInterviewer(TavernAnswers);

        var (told, _) = await Interview(model, SceneDraftTests.Tavern + "\n" + reply);

        Assert.Null(told);
        Assert.Equal(2, model.Calls);   // the interview did run: the null is the GM's answer, not a skip
    }

    [Fact]
    public async Task End_of_input_before_a_scene_never_asks_the_model()
    {
        var model = new ScriptedInterviewer(TavernAnswers);

        var (told, screen) = await Interview(model, "\n   \n");

        Assert.Null(told);
        Assert.Equal(0, model.Calls);
        Assert.StartsWith(SceneInterview.Greeting, screen);
    }

    [Theory]
    [InlineData("yes")]
    [InlineData("  YES ")]
    public async Task Yes_returns_the_arguments_only_after_the_confirmation_was_shown(string reply)
    {
        var model = new ScriptedInterviewer(TavernAnswers);
        var screen = new StringWriter();
        var gm = new WatchedReader([SceneDraftTests.Tavern, reply], screen);

        var told = await SceneInterview.RunAsync(model, new ChatOptions(), Fields, gm, screen, new ListReport(), CancellationToken.None);

        Assert.NotNull(told);
        Assert.Equal("Cant", told.RollArguments["obstacle"]);
        // What the screen held when the GM was asked the second time: the whole confirmation.
        Assert.Contains("obstacle: Cant", gm.ScreenAtEachRead[1]);
        Assert.DoesNotContain("obstacle: Cant", gm.ScreenAtEachRead[0]);
        Assert.EndsWith(SceneInterview.Question + " ", gm.ScreenAtEachRead[1]);
    }

    // ADR-008: a yes hands the scene on for the writer, as the GM typed it, trimmed.
    [Fact]
    public async Task A_yes_hands_back_the_scene_as_typed()
    {
        var (told, _) = await Interview(new ScriptedInterviewer(TavernAnswers), "  " + SceneDraftTests.Tavern + "  \nyes\n");

        Assert.Equal(SceneDraftTests.Tavern, told!.Scene);
    }

    // A real model may send one call per turn and keep going. Out of turns, the GM still sees what
    // was recorded and decides; the paid run is not lost to a stack trace.
    [Fact]
    public async Task A_model_that_runs_out_of_turns_still_reaches_the_confirmation()
    {
        var model = new OneCallPerTurn(Answer("obstacle", "Cant", "He knows nothing about the guild"));
        var screen = new StringWriter { NewLine = "\n" };

        var told = await SceneInterview.RunAsync(model, new ChatOptions(), Fields,
            new StringReader(SceneDraftTests.Tavern + "\nhis tavern\ntavern owner\nyes\n"), screen, new ListReport(), CancellationToken.None);

        Assert.Equal(Fields.Count + 3, model.Calls);
        Assert.Contains("  obstacle: Cant   [inferred]", screen.ToString());
        Assert.Equal("Cant", told!.RollArguments["obstacle"]);
    }

    // The rehearsal of the tavern scene. Its screen is in the test output, and in the PR.
    [Fact]
    public async Task The_tavern_scene_shows_every_field_with_its_label_and_words()
    {
        var model = new ScriptedInterviewer(TavernAnswers);

        var (told, screen) = await Interview(model, SceneDraftTests.Tavern + "\nyes\n");
        output.WriteLine(screen);

        Assert.Contains("  setting: his tavern   [my words]\n    from \"at his tavern\"\n    in   \"My players meet a tavern owner at his tavern to ask about a thieves guild.\"", screen);
        Assert.Contains("  difficulty: Wall   [inferred]\n    from \"doesn't want to get involved\"", screen);
        Assert.Contains("  obstacle: Cant   [inferred]\n    from \"He knows nothing about the guild\"", screen);
        // The quote as the GM typed it, straight apostrophe and all, not as the model sent it.
        Assert.Contains("  attitude: doesn't want to get involved   [my words]\n    from \"and doesn't want to get involved\"", screen);
        Assert.Contains("  playersWant: ask about a thieves guild   [my words]", screen);
        // The invention was refused, so the dice roll it.
        Assert.Contains("  mannerism: [rolled]", screen);
        Assert.StartsWith("Rejected:", model.Results["call-mannerism"]);

        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["setting"] = "his tavern",
                ["playersWant"] = "ask about a thieves guild",
                ["difficulty"] = "Wall",
                ["occupation"] = "tavern owner",
                ["obstacle"] = "Cant",
                ["attitude"] = "doesn't want to get involved",
            },
            told!.RollArguments);
    }

    // ADR-009: a stand-in interviewer that records a tone gives "tone: Comic [inferred]" on the screen,
    // and the five new fields the scene is silent about are rolled.
    [Fact]
    public async Task A_tone_read_from_the_scene_shows_as_inferred_and_the_silent_new_fields_are_rolled()
    {
        const string scene = "The players meet a clown at a fair. Everything about him is a joke.";
        var model = new ScriptedInterviewer([Answer("tone", "Comic", "Everything about him is a joke")]);

        var (told, screen) = await Interview(model, scene + "\na fair\na clown\nyes\n");

        Assert.Contains("  tone: Comic   [inferred]\n    from \"Everything about him is a joke\"", screen);
        foreach (var field in new[] { "race", "nameLetter", "nameSyllables", "familyLetter" })
            Assert.Contains($"  {field}: [rolled]", screen);
        Assert.Equal("Comic", told!.RollArguments["tone"]);
        Assert.False(told.RollArguments.ContainsKey("race"));
    }

    // ADR-011: a look the scene states, quoted, and a gender and an age from quotes, reach the confirmation
    // with their labels and the real dice's brief. A scene with no word for a gender leaves it rolled.
    [Fact]
    public async Task A_look_a_gender_and_an_age_the_scene_states_reach_the_confirmation_and_the_brief()
    {
        const string scene = "The players meet a bald old baker at her shop.";
        var model = new ScriptedInterviewer(
        [
            Answer("look", "bald", "a bald old baker"),
            Answer("age", "Old", "a bald old baker"),
            Answer("gender", "Female", "at her shop"),
        ]);

        var (told, screen) = await Interview(model, scene + "\nthe market\nbaker\nyes\n");
        output.WriteLine(screen);
        var brief = Roll(1, told!.RollArguments);

        Assert.Contains("  look: bald   [my words]\n    from \"a bald old baker\"", screen);
        Assert.Contains("  age: Old   [inferred]\n    from \"a bald old baker\"", screen);
        Assert.Contains("  gender: Female   [inferred]\n    from \"at her shop\"", screen);
        Assert.Equal(("bald", "Old", "Female"), (told.RollArguments["look"], told.RollArguments["age"], told.RollArguments["gender"]));
        Assert.Equal("bald", brief.GetProperty("look").GetString());
        Assert.Equal("Old", brief.GetProperty("age").GetString());
        Assert.Equal("Female", brief.GetProperty("gender").GetString());
        // The interviewer is told about all three, and the look is free text, not a choice.
        Assert.Contains("- `gender` (choice: Male, Female):", model.Told);
        Assert.Contains("- `age` (choice: Teenager, Adult, MiddleAged, Old):", model.Told);
        Assert.Contains("- `look` (free text):", model.Told);
    }

    [Fact]
    public async Task A_gender_quote_the_GM_never_typed_leaves_gender_age_and_look_rolled()
    {
        var model = new ScriptedInterviewer([Answer("gender", "Male", "he runs the shop")]);

        var (told, screen) = await Interview(model, "The players meet a baker at her shop.\nthe market\nbaker\nyes\n");

        Assert.StartsWith("Rejected:", model.Results["call-gender"]);
        foreach (var field in new[] { "gender", "age", "look" })
        {
            Assert.Contains($"  {field}: [rolled]", screen);
            Assert.False(told!.RollArguments.ContainsKey(field));
        }
    }

    // ADR-009, amended 2026-10-26: a name letter is never recorded from a scene, even when the GM
    // says it outright, so no sentence can be made to look like it named one. It stays rolled.
    [Fact]
    public async Task A_name_letter_is_never_recorded_from_a_scene_even_when_the_GM_says_it()
    {
        foreach (var (scene, quote) in new[]
        {
            ("My players meet a tavern owner.", "meet a tavern owner"),
            ("My players meet a baker whose name starts with K.", "whose name starts with K"),
        })
        {
            var model = new ScriptedInterviewer([Answer("nameLetter", "K", quote)]);
            var (told, screen) = await Interview(model, scene + "\nthe market\nbaker\nyes\n");

            Assert.StartsWith("Rejected:", model.Results["call-nameLetter"]);
            Assert.Contains("  nameLetter: [rolled]", screen);
            Assert.False(told!.RollArguments.ContainsKey("nameLetter"));
        }
    }

    // Done when: a trait I described reaches the brief instead of a roll. The real dice, with a
    // seed whose plain roll gives a different obstacle, so the brief can only say Cant if the
    // interview's answer got there.
    [Fact]
    public async Task A_described_trait_reaches_the_brief_from_the_real_dice()
    {
        const int seed = 1;
        var plain = Roll(seed, RunOptions.Parse([]).RollArguments());
        Assert.NotEqual("Cant", plain.GetProperty("obstacle").GetString());

        var (told, _) = await Interview(new ScriptedInterviewer(TavernAnswers), SceneDraftTests.Tavern + "\nyes\n");
        var brief = Roll(seed, told!.RollArguments);

        Assert.Equal("Cant", brief.GetProperty("obstacle").GetString());
        Assert.Equal("doesn't want to get involved", brief.GetProperty("attitude").GetString());
        Assert.Equal("tavern owner", brief.GetProperty("occupation").GetString());
        // Done when: a field I said nothing about is rolled. The dice picked one.
        Assert.False(string.IsNullOrWhiteSpace(brief.GetProperty("mannerism").GetString()));
    }

    // A scene piped in from a UTF-8 file reaches the interviewer as the GM wrote it. A curly
    // apostrophe is three bytes in UTF-8; decoded in the console's OEM code page it became "ÔÇÖ",
    // so the model was sent, and quoted back, words the GM never typed. The recording is made here,
    // in process, from the scene as it should arrive, so the console's one model call matches it
    // only if stdin was decoded as UTF-8; when it was not, the replay names the line that differs.
    // It is also Program.cs's interview run as a process: no answer flag means the interview, and a
    // GM who does not say yes gets no brief, no answer and no save. End of input stops it the same
    // way, which this class's two End_of_input tests hold in process. Free: the replay provider.
    [Fact]
    [Trait("Category", "Process")]
    public async Task A_piped_scene_reaches_the_interviewer_with_its_curly_apostrophe()
    {
        const string scene = "The players meet a baker at her shop. It’s her daughter’s bakery now, and she wants it back.";
        var recording = Path.Combine(Path.GetTempPath(), $"npcforge-utf8-{Guid.NewGuid():N}.jsonl");
        var saveFile = Path.Combine(Path.GetTempPath(), $"npcforge-utf8-{Guid.NewGuid():N}.json");
        try
        {
            await RecordInterview(new ScriptedInterviewer([]), recording, scene + "\nno\n");

            var run = await ConsoleProcess.RunAsync(
                ["--provider", "replay", "--recording", recording],
                offline: true,
                environment: new() { ["NPCFORGE_CHARACTERS"] = saveFile },
                input: scene + "\nno\n");

            // The stderr is the message, so a failure shows the replay's "recorded:" and "now:" lines.
            Assert.False(run.Stderr.Contains("differs from the recording"), run.Stderr);
            Assert.True(run.ExitCode == 0, run.Stderr);
            Assert.Contains(SceneInterview.Greeting, run.Stderr);
            Assert.Contains("[app] not rolled: the GM did not say yes", run.Stderr);
            Assert.DoesNotContain("[app] brief", run.Stderr);
            Assert.Equal("", run.Stdout.Trim());
            Assert.False(File.Exists(saveFile));
        }
        finally
        {
            File.Delete(recording);
            File.Delete(saveFile);
        }
    }

    // The spending cap can stop the interview itself. Program.cs then ends the run with the cap's one line
    // and exit code 1, before the GM is shown a confirmation, and rolls nothing. The recording's first call
    // reports the whole session's allowance, so the console's second call is refused before it is sent.
    [Fact]
    [Trait("Category", "Process")]
    public async Task An_interview_the_spending_cap_stops_ends_the_run_with_the_reason_and_rolls_nothing()
    {
        const string typed = "The players meet a baker in a market town. She is a Wall.\na market town\nbaker\nyes\n";
        var recording = Path.Combine(Path.GetTempPath(), $"npcforge-interview-cap-{Guid.NewGuid():N}.jsonl");
        var saveFile = Path.Combine(Path.GetTempPath(), $"npcforge-interview-cap-{Guid.NewGuid():N}.json");
        try
        {
            await RecordInterview(new Api.StandInChatClient { TokensPerCall = SpendingCap.TokensPerSession }, recording, typed);

            var run = await ConsoleProcess.RunAsync(
                ["--provider", "replay", "--recording", recording],
                offline: true,
                environment: new() { ["NPCFORGE_CHARACTERS"] = saveFile },
                input: typed);

            Assert.False(run.Stderr.Contains("differs from the recording"), run.Stderr);
            Assert.True(run.ExitCode == 1, $"Exit code {run.ExitCode}.\n{run.Stderr}");
            Assert.Matches(@"(?m)^\[app\] stopped: Spending cap reached: .* Nothing was saved\.\s*$", run.Stderr);
            Assert.DoesNotContain("Unhandled", run.Stderr);
            // The interview started and never reached its confirmation.
            Assert.Contains(SceneInterview.Greeting, run.Stderr);
            Assert.DoesNotContain(SceneInterview.Question, run.Stderr);
            Assert.DoesNotContain("[app] brief", run.Stderr);
            Assert.Equal("", run.Stdout.Trim());
            Assert.False(File.Exists(saveFile));
        }
        finally
        {
            File.Delete(recording);
            File.Delete(saveFile);
        }
    }

    // Records the interview `model` gives for what the GM types, in process, so a console run can replay it.
    private static async Task RecordInterview(IChatClient model, string recording, string typed)
    {
        // The options the console sends, read from the fixture it wrote, so this copies no setting.
        var fixtureCall = JsonSerializer.Deserialize<RecordedCall>(
            File.ReadLines(RecordedRun.Fixture).Skip(1).First(), Recording.Json)!;
        var options = fixtureCall.Request.Options.Deserialize<ChatOptions>(Recording.Json)!;
        // And the fields from the roll, as the run reads them, so the instructions match too.
        await SceneInterview.RunAsync(
            new RecordingChatClient(model, recording, []), options, Dice.Fields,
            new StringReader(typed), TextWriter.Null, new ListReport(), CancellationToken.None);
    }

    // ADR-009, amended 2026-10-26: a letter field is never read from a scene, so the interviewer is
    // not told about it and spends no turn on it. The confirmation still shows it, rolled.
    [Fact]
    public async Task The_interviewer_is_not_told_about_the_letter_fields_and_they_show_as_rolled()
    {
        var model = new ScriptedInterviewer([]);

        var (_, screen) = await Interview(model, SceneDraftTests.Tavern + "\nhis tavern\ntavern owner\nno\n");

        Assert.Contains("- `tone` (choice:", model.Told);
        Assert.DoesNotContain("`nameLetter`", model.Told);
        Assert.DoesNotContain("`familyLetter`", model.Told);
        Assert.Contains("  nameLetter: [rolled]", screen);
        Assert.Contains("  familyLetter: [rolled]", screen);
    }

    // A scene with no place and no role: the model records nothing, so the interview asks, setting
    // before occupation (the schema's order), and the screen says whose words they are (ADR-010, decision 4).
    [Fact]
    public async Task A_scene_with_no_place_and_no_role_asks_two_questions_in_schema_order()
    {
        var (told, screen) = await Interview(
            new ScriptedInterviewer([]), "The players meet a stranger.\n  the docks \n a smith\nyes\n");
        output.WriteLine(screen);

        const string intro = "\nYour scene does not say this, and the dice cannot pick it:\n";
        var setting = screen.IndexOf(intro + "  setting: Where\n> ", StringComparison.Ordinal);
        var occupation = screen.IndexOf(intro + "  occupation: Who\n> ", StringComparison.Ordinal);
        Assert.True(setting >= 0, screen);
        Assert.True(occupation > setting, screen);
        Assert.Contains("  setting: the docks   [my words]\n    typed when asked", screen);
        Assert.Contains("  occupation: a smith   [my words]\n    typed when asked", screen);
        Assert.DoesNotContain("[default]", screen);
        Assert.Equal("the docks", told!.RollArguments["setting"]);
        Assert.Equal("a smith", told.RollArguments["occupation"]);
    }

    // A scene that names both, with a want and without one, gets no question (the want is never asked).
    [Fact]
    public async Task A_scene_that_names_both_gets_no_question_with_a_want_and_without_one()
    {
        FunctionCallContent[] both = [Answer("setting", "his tavern", "at his tavern"), Answer("occupation", "tavern owner", "meet a tavern owner")];
        var withWant = both.Append(Answer("playersWant", "ask about a thieves guild", "to ask about a thieves guild"));

        var (_, plain) = await Interview(new ScriptedInterviewer(both), SceneDraftTests.Tavern + "\nno\n");
        var (_, wanted) = await Interview(new ScriptedInterviewer([.. withWant]), SceneDraftTests.Tavern + "\nno\n");

        Assert.DoesNotContain("does not say this", plain);
        Assert.DoesNotContain("does not say this", wanted);
        Assert.Contains("  playersWant: [not given]", plain);
        Assert.Contains("  playersWant: ask about a thieves guild   [my words]", wanted);
    }

    // A scene with no want shows [not given] and rolls with a null want, the key present.
    [Fact]
    public async Task A_scene_with_no_want_shows_not_given_and_sends_a_null_want()
    {
        FunctionCallContent[] both = [Answer("setting", "his tavern", "at his tavern"), Answer("occupation", "tavern owner", "meet a tavern owner")];

        var (told, screen) = await Interview(new ScriptedInterviewer(both), SceneDraftTests.Tavern + "\nyes\n");

        Assert.Contains("  playersWant: [not given]\n    nothing recorded, so the character is written around winning their goodwill", screen);
        Assert.True(told!.RollArguments.ContainsKey("playersWant"));
        Assert.Null(told.RollArguments["playersWant"]);
    }

    [Fact]
    public async Task An_empty_answer_asks_again()
    {
        var (told, screen) = await Interview(
            new ScriptedInterviewer([]), "The players meet a stranger.\n\n   \nthe docks\na smith\nyes\n");

        Assert.Equal(2, screen.Split("does not say this").Length - 1);   // setting once, occupation once
        Assert.Contains("  setting: Where\n> > > ", screen);             // the prompt came back after each blank
        Assert.Equal("the docks", told!.RollArguments["setting"]);
    }

    [Theory]
    [InlineData("The players meet a stranger.\n")]                   // end of input at the first question
    [InlineData("The players meet a stranger.\nthe docks\n")]        // and at the second
    public async Task End_of_input_at_a_question_rolls_nothing(string typed)
    {
        var (told, screen) = await Interview(new ScriptedInterviewer([]), typed);

        Assert.Null(told);
        Assert.DoesNotContain("Roll this character?", screen);
    }

    private static FunctionCallContent Answer(string field, string value, string quote) =>
        new($"call-{field}", "record_answer", new Dictionary<string, object?>
        {
            ["field"] = field, ["value"] = value, ["quote"] = quote,
        });

    private static async Task<(Ask? Ask, string Screen)> Interview(IChatClient model, string typed)
    {
        var screen = new StringWriter { NewLine = "\n" };
        var told = await SceneInterview.RunAsync(
            model, new ChatOptions(), Fields, new StringReader(typed), screen, new ListReport(), CancellationToken.None);
        return (told, screen.ToString());
    }

    private static JsonElement Roll(int seed, Dictionary<string, object?> arguments)
    {
        using var brief = JsonDocument.Parse(BriefJson.Of(new Dice(seed).Roll(arguments)));
        return brief.RootElement.Clone();
    }

    // A stand-in interviewer: its first turn is the calls it was given, its second a closing line.
    // It keeps what it was offered and what each call got back.
    private sealed class ScriptedInterviewer(IReadOnlyList<FunctionCallContent> calls) : IChatClient
    {
        public int Calls { get; private set; }
        public IReadOnlyList<string> Offered { get; private set; } = [];
        public string Told { get; private set; } = "";
        public Dictionary<string, string> Results { get; } = [];

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Calls++;
            if (Calls == 1)
            {
                Offered = [.. (options?.Tools ?? []).Select(t => t.Name)];
                Told = messages.First(m => m.Role == ChatRole.System).Text;
                return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, [.. calls])));
            }

            foreach (var result in messages.SelectMany(m => m.Contents).OfType<FunctionResultContent>())
                Results[result.CallId] = result.Result?.ToString() ?? "";
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "Done.")));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    // Records the same answer every turn and never stops on its own.
    private sealed class OneCallPerTurn(FunctionCallContent call) : IChatClient
    {
        public int Calls { get; private set; }

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Calls++;
            var next = new FunctionCallContent($"call-{Calls}", call.Name, call.Arguments);
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, [next])));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    // The GM's lines, one per read, noting what the screen held at each read.
    private sealed class WatchedReader(IReadOnlyList<string> lines, StringWriter screen) : TextReader
    {
        private int _next;
        public List<string> ScreenAtEachRead { get; } = [];

        public override string? ReadLine()
        {
            ScreenAtEachRead.Add(screen.ToString());
            return _next < lines.Count ? lines[_next++] : null;
        }

        public override ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken) => new(ReadLine());
        public override Task<string?> ReadLineAsync() => Task.FromResult(ReadLine());
    }
}
