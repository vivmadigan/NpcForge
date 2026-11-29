using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace NpcForge.Api;

// One person's saves in the site's database (ADR-021, decision 2). Each call opens a context of its own,
// because a context is one unit of work: a failed insert stays tracked in it and would be sent again.
internal sealed class PostgresCharacterStore(IDbContextFactory<SiteDb> contexts, string person) : ICharacterStore
{
    // One past the person's highest number, taken under a lock on the person's numbers that Postgres holds
    // until the commit. Without it two saves at the same moment read the same highest number (ADR-015,
    // ADR-021 decision 2). The read comes after the lock, so it sees the save the lock waited for.
    public async Task<int> SaveAsync(SavedCharacter character, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlAsync($"select pg_advisory_xact_lock(hashtextextended({person}, 0))", ct);

        var highest = await db.Saves.Where(save => save.Person == person).MaxAsync(save => (int?)save.Number, ct);
        var number = (highest ?? 0) + 1;
        db.Saves.Add(new StoredSave
        {
            Person = person,
            Number = number,
            Brief = character.Brief.GetRawText(),
            Syllables = character.Name is { } name ? [.. name.Syllables] : null,
            Family = character.Name?.Family,
            Text = character.Text,
        });
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return number;
    }

    public async Task<SavedCharacter?> LoadAsync(int number, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        var row = await db.Saves.AsNoTracking().SingleOrDefaultAsync(save => save.Person == person && save.Number == number, ct);
        return row is null ? null : Saved(row);
    }

    public async Task<IReadOnlyList<ListedCharacter>> ListAsync(CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        var rows = await db.Saves.AsNoTracking().Where(save => save.Person == person).OrderBy(save => save.Number).ToListAsync(ct);
        return [.. rows.Select(row => ListedCharacter.Of(row.Number, Saved(row)))];
    }

    private static SavedCharacter Saved(StoredSave row) =>
        new(JsonElement.Parse(row.Brief), row.Syllables is null ? null : new CharacterName(row.Syllables, row.Family!), row.Text);
}
