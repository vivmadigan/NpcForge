using Microsoft.Extensions.AI;

namespace NpcForge;

// What stays across a roll again: the arguments the roll is made with (from the flags or from the
// GM's scene) and the scene the writer is sent. The scene never goes to the roll. Scene is null for a run
// with answer flags, which has none.
public sealed record Ask(Dictionary<string, object?> RollArguments, string? Scene);

// One roll's result: the brief as the dice settled it, typed, and the name and text written from it. A
// save is made from the typed brief, so it cannot carry a brief missing a field (ADR-014, decision 3).
public sealed record Draft(CharacterBrief Brief, Written Written);

// One interview's run (ADR-021, decision 7): the interview, then every roll, name and write after it,
// which the GM may repeat. It holds what all of them share, so the console and the website's API cannot
// build it differently: the model inside one spending cap, one set of options, one Dice and the report
// every trace line goes to. A front end keeps the order of events; this is the middle of it. Each step
// ends in a closed outcome (RunOutcomes), so a stop is a case a front end handles and not an exception.
public sealed class CharacterRun
{
    private readonly SpendingCap _cap;
    private readonly ChatOptions _options;
    private readonly Dice _dice;
    private readonly string _provider;
    private readonly IRunReport _report;

    public CharacterRun(IChatClient model, string provider, string modelId, int? seed, IRunReport report)
    {
        // Outermost, so every model call this run makes, interview and writer alike, counts against one
        // allowance, and a refused call is never recorded or sent.
        _cap = new SpendingCap(model, SpendingCap.TokensPerSession);
        _options = ModelOptions.New(modelId);
        _provider = provider;
        _report = report;

        // The dice: one Dice for the whole run, seeded by the seed or random. Every roll in the run casts
        // from it, each roll again included, so under a seed the next roll takes the next dice and a run
        // with roll agains gives the same characters every time. A new Dice, or a re-seed, would roll the
        // first character again (ADR-013, decision 3). Only a seed seeds it.
        _dice = new Dice(seed);
        report.Trace(Dice.TraceLine(seed));
    }

    // The writer's one tool, and the only list the writer is ever offered. Roll, save, load and list are
    // plain methods, never a tool in this list, so the model cannot see them, call them or skip the roll
    // (ADR-014, decision 5). The lab writes through the same list. A method and not a property, because
    // the tool traces its calls to the report it is given.
    public static IToolSource WriterTools(IRunReport report) => new ConsoleTool(Archetypes.Lookup, report);

    // The model's turns over the scene, with no screen and no GM: what the website's API runs first. The
    // draft holds what the scene said, and the front end asks NextQuestion until it is null.
    public async Task<Read> ReadAsync(string scene, CancellationToken ct)
    {
        try
        {
            return new Read.Drafted(await SceneInterview.ReadAsync(_cap, _options, Dice.Fields, scene, _report, ct));
        }
        catch (SpendingCapReachedException stop)
        {
            return new Read.Stopped(stop.Message);
        }
    }

    // The console's interview: the greeting, the scene, the questions and the confirmation, on `screen`.
    // The scene and roll_character's arguments come back after a yes, as the Ask every roll is made from.
    // Anything but yes, end of input included, rolls nothing.
    public async Task<Interviewed> InterviewAsync(TextReader gm, TextWriter screen, CancellationToken ct)
    {
        try
        {
            return await SceneInterview.RunAsync(_cap, _options, Dice.Fields, gm, screen, _report, ct) is { } ask
                ? new Interviewed.Told(ask)
                : new Interviewed.NotYes();
        }
        catch (SpendingCapReachedException stop)
        {
            return new Interviewed.Stopped(stop.Message);
        }
    }

    // Roll: the dice settle the brief before the writer's first turn, from the arguments the run was
    // given. A trait the GM described goes in through its own parameter, and only the rest is rolled. A
    // field the roll cannot read stops the run here as Refused, before the writer is called. Then the
    // namer names the character inside its dice, and the writer writes it. No name followed the dice
    // means the writer was never called, so there is nothing to write or save. The spending cap can stop
    // the namer or the writer on any roll, a roll again included.
    public async Task<Rolled> RollAndWriteAsync(Ask ask, CancellationToken ct)
    {
        try
        {
            // Before the dice, so a roll the dice refuse has still told the front end that it began.
            _report.Step(RunStep.Rolling);
            var brief = _dice.Roll(ask.RollArguments);
            var briefJson = BriefJson.Of(brief);

            // The dice, made visible. Every trait in the writing should trace back to a value on this line,
            // and any that does not was invented by the model.
            _report.Trace($"[app] {_provider} {_options.ModelId}");
            _report.Trace($"[app] brief {briefJson}");

            // Shows in every run's record that the writer was given the scene. A count, not the text: the GM
            // typed it, and it is on the screen above.
            if (ask.Scene is not null)
                _report.Trace($"[app] scene sent ({ask.Scene.Length} chars)");

            var written = await ChatAgent.WriteAsync(
                _cap, _options, WriterTools(_report), new WriterInput(briefJson, ask.Scene, WriterInput.DefaultSkillDir), _report, ct);
            return new Rolled.Written(new Draft(brief, written));
        }
        catch (NoNameException ex)
        {
            return new Rolled.NoName(ex.Message);
        }
        catch (RollRefusedException ex)
        {
            return new Rolled.Refused(ex.Reason);
        }
        catch (SpendingCapReachedException stop)
        {
            return new Rolled.Stopped(stop.Message);
        }
    }

    // Save: the typed brief with the name the namer gave and the text written from it. The store numbers
    // the save and returns the number (ADR-015).
    public static Task<int> SaveAsync(ICharacterStore store, Draft draft, CancellationToken ct) =>
        store.SaveAsync(SavedCharacter.Of(
            draft.Brief,
            // As the namer split it, so the save shows the count the name was checked on.
            new CharacterName(draft.Written.Name.Syllables, draft.Written.Name.Family),
            draft.Written.Text), ct);
}
