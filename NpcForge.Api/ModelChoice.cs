using Microsoft.Extensions.AI;

namespace NpcForge.Api;

// The model the API calls: which provider and model, and how to make the client behind them. A record
// registered in DI, so a test can put its own client under the forge without a setting (ADR-019,
// decision 10). `Create` is called at the first model call and never at start-up, so the saved page
// works with no key, as the console's --list does (decision 3).
public sealed record ModelChoice(string Provider, string Model, Func<IChatClient> Create)
{
    private const string StandIn = "stand-in";

    public bool IsStandIn => Provider == StandIn;

    // Read here and not in Program, so a test can read the rules of a paid provider without starting the
    // API on one. The defaults are the console's, so the site calls the model the console calls (ADR-019,
    // decision 6).
    public static ModelChoice From(IConfiguration settings)
    {
        var provider = settings[ForgeSettings.Provider] ?? ModelClients.DefaultProvider;
        var model = settings[ForgeSettings.Model] ?? ModelClients.DefaultModel;

        // A provider the API cannot build stops it here, as a missing tone file does, and not at the first
        // interview as a bare 500. Replay is the console's: it needs a recording, which the API has no setting for.
        if (provider is not (StandIn or "openai" or "anthropic"))
            throw new InvalidOperationException(
                $"{ForgeSettings.Provider} is \"{provider}\". The API calls {StandIn}, openai or anthropic.");

        // The stand-in is picked here, before ModelClients.Create, which knows no such provider, so the
        // console's providers do not change (ADR-019, decision 7). Any other provider is the console's, built
        // at the forge's first model call. The offline stop is read from configuration, which holds the
        // environment too, so a test can set it with a setting and not on its own process.
        return new ModelChoice(provider, model, provider == StandIn
            ? () => new StandInChatClient()
            : () => ModelClients.Create(provider, model, settings, offline: settings[ModelClients.OfflineVariable] == "1"));
    }
}
