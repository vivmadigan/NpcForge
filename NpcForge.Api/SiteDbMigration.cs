using Microsoft.EntityFrameworkCore;

namespace NpcForge.Api;

// Brings the database to the newest migration. The host starts a hosted service before the server listens, so
// no request meets an old table, and a database that cannot be reached stops the API at start-up, as a missing
// tone file does. Migrating an up-to-date database changes nothing, so every start does it.
internal sealed class SiteDbMigration(IDbContextFactory<SiteDb> contexts) : IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await db.Database.MigrateAsync(ct);
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
