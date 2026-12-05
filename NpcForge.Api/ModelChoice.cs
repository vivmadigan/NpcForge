using Microsoft.Extensions.AI;

namespace NpcForge.Api;

// The model the API calls: which provider and model, and how to make the client behind them. A record
// registered in DI, so a test can put its own client under the forge without a setting (ADR-019,
// decision 10). `Create` is called at the first model call and never at start-up, so the saved page
// works with no key, as the console's --list does (decision 3). `Prices` is what the model's tokens cost,
// which the monthly caps count in dollars with (ADR-021, decision 4). Null means nothing the model answers
// costs anything, and only the stand-in may say so.
public sealed record ModelChoice(string Provider, string Model, Func<IChatClient> Create, Prices? Prices = null)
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

        // Both prices or neither, and a paid provider never neither, so no paid call goes uncounted by the monthly
        // caps (ADR-021, decision 4). One price alone is a mistake in the deploy, not a choice, so it is refused
        // too. The words are not the sign-in lock's, "a paid model", which a test tells the two apart by (lesson 004).
        var input = ForgeSettings.Dollars(settings, ForgeSettings.InputPrice);
        var output = ForgeSettings.Dollars(settings, ForgeSettings.OutputPrice);
        Prices? prices = null;
        if (input is { } perMillionIn && output is { } perMillionOut)
            prices = new Prices(perMillionIn, perMillionOut);
        else if (input is not null || output is not null || provider != StandIn)
            throw new InvalidOperationException(
                $"The monthly caps need the prices of {provider}'s model {model}: set both {ForgeSettings.InputPrice} and "
                + $"{ForgeSettings.OutputPrice}, in dollars per million tokens as the vendor lists them.");

        // The stand-in is picked here, before ModelClients.Create, which knows no such provider, so the
        // console's providers do not change (ADR-019, decision 7). Any other provider is the console's, built
        // at the forge's first model call. The offline stop is read from configuration, which holds the
        // environment too, so a test can set it with a setting and not on its own process.
        return new ModelChoice(provider, model, provider == StandIn
            ? () => new StandInChatClient()
            : () => ModelClients.Create(provider, model, settings, offline: settings[ModelClients.OfflineVariable] == "1"),
            prices);
    }
}
