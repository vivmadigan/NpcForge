namespace NpcForge.Api;

// The API's settings: the forge's model and dice, how people sign in, who is invited, and the one that says
// where the API runs. The host reads every environment variable as a setting, unprefixed, so a bare name such
// as Model would take a variable some other tool set. The app's own carry its prefix, as NPCFORGE_CHARACTERS
// and NPCFORGE_OFFLINE do.
public static class ForgeSettings
{
    // Default to the console's, ModelClients.DefaultProvider and DefaultModel (ADR-019, decision 6).
    public const string Provider = "NPCFORGE_PROVIDER";
    public const string Model = "NPCFORGE_MODEL";

    // Fixes every interview's dice, as --seed fixes the console's. Unset is random.
    public const string Seed = "NPCFORGE_SEED";

    // How people sign in. There is no default, and StandInSignIn.Name is the only value (ADR-021, decision 3).
    public const string SignIn = "NPCFORGE_SIGN_IN";

    // The email addresses that may use the site, between commas. Unset invites nobody (ADR-021, decision 3).
    public const string Invited = "NPCFORGE_INVITED";

    // Azure Container Apps sets this on each app it runs, so the name is Azure's and has no prefix. The first
    // deploy confirms it (ADR-021, decision 3).
    public const string ContainerApp = "CONTAINER_APP_NAME";
}
