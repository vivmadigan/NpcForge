namespace NpcForge.Api;

// Who may use the site (ADR-021, decision 3). Read at each request and never kept, so taking an address off
// the list locks that person out at once. With no list nobody is invited, so a lost setting opens nothing.
internal sealed class InviteList(IConfiguration settings)
{
    public bool Holds(string email) =>
        (settings[ForgeSettings.Invited] ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains(email, StringComparer.OrdinalIgnoreCase);
}
