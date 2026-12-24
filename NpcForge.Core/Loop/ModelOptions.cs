using Microsoft.Extensions.AI;

namespace NpcForge;

// What every model call of a run is sent besides its messages and tools. One place builds it, so the
// console and the website's API cannot drift apart (ADR-019, decision 2).
public static class ModelOptions
{
    // The one model the owner has read sheets from at this temperature, and it is the app's default
    // (ModelSettingsTests holds that). Another model may refuse a temperature, so it keeps its own settings.
    private const string TunedModel = "gpt-6.1-terra";
    private const float WritingTemperature = 1.6f;

    // Shared by every request. Each loop sets its own Tools on a copy before its first turn.
    public static ChatOptions New(string modelId) => new()
    {
        ModelId = modelId,
        // No Temperature: claude-opus-5 and claude-sonnet-5 reject it with a 400.
        MaxOutputTokens = 5000,
    };

    // The writer's own settings, on a copy: more surprise in the wording than the interview and the namer
    // want, because those must be right and not new (ADR-024, decision 5). A temperature lab has set its own
    // number, which stays. Thinking goes off, because the model refuses a temperature while it thinks.
    public static ChatOptions ForWriting(ChatOptions options)
    {
        var writing = options.Clone();
        if (options.ModelId == TunedModel)
        {
            writing.Temperature ??= WritingTemperature;
            writing.Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None };
        }
        return writing;
    }
}
