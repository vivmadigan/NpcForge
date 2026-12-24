using Microsoft.Extensions.AI;
using System.Text.Json;                 // JsonDocument

namespace NpcForge;

// Build the loop with the tool source it is given, run it, return the answer. It never
// knows whether the tools are a test's fake or the writer's own; that is IToolSource's job. The brief arrives
// already rolled: rolling is Program.cs's business, not the loop's.

public static class ChatAgent
{
    // The one way to write (ADR-009). Returns the name and the answer; Program.cs prints the answer,
    // the same way for a run and for a load. Scene on the input is the GM's scene from the interview,
    // or null for a run with answer flags. With no name on the input the namer runs first, and its
    // NoNameException stops the run here, before the writer is paid for.
    public static async Task<Written> WriteAsync(
        IChatClient client, ChatOptions options, IToolSource tools, WriterInput input, IRunReport report, CancellationToken ct)
    {
        var name = input.Name;
        if (name is null)
        {
            report.Step(RunStep.Naming);
            name = await Namer.RunAsync(client, options, input, report, ct);
        }

        report.Step(RunStep.Writing);
        var loop = new AgentLoop(client, tools, ModelOptions.ForWriting(options), report);

        var system = SystemMessage(input.SkillDir, input.BriefJson);
        report.Trace(system.Trace);

        // The caller owns the history. Guidance at index 0, facts at index 1, and neither is
        // ever repeated. AgentLoop only appends, so the system message stays where it is put.
        var history = new List<ChatMessage>
        {
            new(ChatRole.System, system.Text),
            new(ChatRole.User, FirstMessage(input.BriefJson, input.Scene, name)),
        };

        return new Written(name, await loop.RunAsync(history, ct));
    }

    // What the model is told, and the line that proves which files that was: the skill, a blank
    // line, then the one tone file the brief names (ADR-009). The tone is read from the brief's JSON,
    // which is structured data. The other two tones are never read into the message, so the model
    // cannot blend them.
    public static (string Text, string Trace) SystemMessage(string skillDir, string briefJson)
    {
        // Read from next to the exe, not from the repo, for the default folder (see
        // WriterInput.DefaultSkillDir). Nothing here parses the files. Whatever they say is what
        // the model is told, which is the whole point of them being files and not strings.
        var skillPath = Path.Combine(skillDir, "SKILL.md");
        var tone = ToneOf(briefJson);
        // "\n" throughout, because git checks the files out with CRLF on Windows and LF on Linux: the
        // same commit then sends the same text and prints the same fingerprint on either machine.
        // A field the brief holds as null adds its not-given file after SKILL.md and before the tone
        // file, so the tone still governs (ADR-010, decision 5). A brief with no null adds nothing, so
        // its text and trace are what they were before. Fields are found from the JSON, never named.
        var notGiven = NotGivenOf(briefJson);
        var text = (SkillFiles.Read(skillPath).TrimEnd() + "\n\n"
                + string.Concat(notGiven.Select(field => SkillFiles.Read(NotGivenFiles.PathOf(skillDir, field)).TrimEnd() + "\n\n"))
                + SkillFiles.Read(ToneFiles.PathOf(skillDir, tone)))
            .ReplaceLineEndings("\n");
        var notGivenTrace = string.Concat(notGiven.Select(field => $" + not-given/{field}.md"));

        // Proves which files the model was actually given, and that they came from bin rather
        // than the repo. If editing SKILL.md changes nothing, this line is where you look.
        return (text, $"[skill] {skillPath}{notGivenTrace} + tones/{tone}.md ({text.Length} chars, {Fingerprint.Of(text)})");
    }

    // The top-level properties the brief holds as null, in brief order. A missing key is not a null.
    private static List<string> NotGivenOf(string briefJson)
    {
        using var brief = JsonDocument.Parse(briefJson);
        return [.. brief.RootElement.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Null).Select(p => p.Name)];
    }

    private static string ToneOf(string briefJson)
    {
        using var brief = JsonDocument.Parse(briefJson);
        return brief.RootElement.TryGetProperty("tone", out var tone) && tone.GetString() is { Length: > 0 } name
            ? name
            : throw new InvalidOperationException("The brief names no tone, so no tone file can be chosen for the writer.");
    }

    // The writer's facts (ADR-008). With no scene and no name, the message from before the namer, to
    // the byte. The scene goes in as typed and code never reads it. The name is told as every trait
    // is (ADR-009). The brief stays last, so a replay can find it from the end (the scene may hold a
    // brace), and it wins on a clash, so the dice keep their job. How to use the scene is the
    // skill's business, not this message's.
    public static string FirstMessage(string briefJson, string? scene, NamedCharacter? name)
    {
        var message = "Write this character. The brief is settled; do not change it.\n\n";
        if (scene is not null)
            message += "This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.\n\n" +
                       $"<scene>\n{scene}\n</scene>\n\n";
        if (name is not null)
            message += $"Their name is {name.Full}.\n\n";
        return message + briefJson;
    }
}
