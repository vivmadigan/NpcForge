using System.Globalization;     // NumberStyles, CultureInfo

namespace NpcForge.Api;

// The API's settings: the forge's model and its prices, the dice, how people sign in, who is invited, and the
// one that says where the API runs. The host reads every environment variable as a setting, unprefixed, so a
// bare name such as Model would take a variable some other tool set. The app's own carry its prefix, as
// NPCFORGE_CHARACTERS and NPCFORGE_OFFLINE do.
public static class ForgeSettings
{
    // Default to the console's, ModelClients.DefaultProvider and DefaultModel (ADR-019, decision 6).
    public const string Provider = "NPCFORGE_PROVIDER";
    public const string Model = "NPCFORGE_MODEL";

    // Fixes every interview's dice, as --seed fixes the console's. Unset is random.
    public const string Seed = "NPCFORGE_SEED";

    // How people sign in: StandInSignIn.Name or ExternalIdSignIn.Name. There is no default (ADR-021, decision 3).
    public const string SignIn = "NPCFORGE_SIGN_IN";

    // The secret the External ID sign-in redeems Microsoft's code with. On the owner's machine it is in the API's
    // user secrets under this key, which the API reads only in Development. A section name, so no bare word another
    // tool's variable could take. Only its name is ever printed (ADR-021, decision 3).
    public const string ExternalIdSecret = "ExternalId:ClientSecret";

    // The email addresses that may use the site, between commas. Unset invites nobody (ADR-021, decision 3).
    public const string Invited = "NPCFORGE_INVITED";

    // Azure Container Apps sets this on each app it runs, so the name is Azure's and has no prefix. The first
    // deploy confirms it (ADR-021, decision 3).
    public const string ContainerApp = "CONTAINER_APP_NAME";

    // What the model's tokens cost, in dollars per million as the vendor's page lists them, so the monthly caps
    // can count in dollars. The unit is in the name, because a price per token would make a cap a million times
    // too loose. They have no default: a paid model's prices are the owner's to read off the page, and a new
    // model needs its prices changed with it (ADR-021, decision 4). Both or neither (ModelChoice.From).
    public const string InputPrice = "NPCFORGE_INPUT_PRICE_PER_MILLION";
    public const string OutputPrice = "NPCFORGE_OUTPUT_PRICE_PER_MILLION";

    // The most a person's model calls may cost in a UTC calendar month, and the most all of them may cost together,
    // in dollars. Unset is MonthlyCap's defaults, $2 and $10 (ADR-021, decision 4). They count only when the prices
    // are set, which only the stand-in may leave out.
    public const string MonthlyCapPerPerson = "NPCFORGE_MONTHLY_CAP_PER_PERSON";
    public const string MonthlyCapTotal = "NPCFORGE_MONTHLY_CAP_TOTAL";

    // A setting that is an amount of dollars: null when unset, so the caller's default applies. Anything else
    // must be a number above zero, such as 2 or 0.10, with a point and never a comma for its decimals, in the
    // invariant culture. Not "0,10", which a culture that writes its point as a comma would read as ten, and not
    // zero, which would make a price free or a cap unreachable. Read as the API starts, so a bad value stops it
    // there and names the setting.
    public static decimal? Dollars(IConfiguration settings, string name)
    {
        if (settings[name] is not { } text)
            return null;

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var dollars) || dollars <= 0)
            throw new InvalidOperationException(
                $"{name} is \"{text}\". It is an amount of dollars above zero, such as 0.10 or 2, with a point and not a comma.");
        return dollars;
    }
}
