using Microsoft.EntityFrameworkCore;

namespace NpcForge.Api;

// The site's database (ADR-021, decision 2). The names are lower-case, so psql needs no quotes.
internal sealed class SiteDb(DbContextOptions<SiteDb> options) : DbContext(options)
{
    public DbSet<StoredSave> Saves => Set<StoredSave>();

    protected override void OnModelCreating(ModelBuilder model) => model.Entity<StoredSave>(save =>
    {
        save.ToTable("saves");
        // The key is the rule: a number belongs to one person, once (ADR-015).
        save.HasKey(s => new { s.Person, s.Number });
        save.Property(s => s.Person).HasColumnName("person");
        save.Property(s => s.Number).HasColumnName("number");
        // Text, never jsonb, which reorders keys: an old save is never re-typed (ADR-009, ADR-021 decision 2).
        save.Property(s => s.Brief).HasColumnName("brief").HasColumnType("text");
        save.Property(s => s.Syllables).HasColumnName("syllables");
        save.Property(s => s.Family).HasColumnName("family");
        save.Property(s => s.Text).HasColumnName("text");
    });
}

// One row: one person's one save. Syllables and Family are both null in a save with no name.
internal sealed class StoredSave
{
    public required string Person { get; init; }
    public required int Number { get; init; }
    public required string Brief { get; init; }
    public string[]? Syllables { get; init; }
    public string? Family { get; init; }
    public required string Text { get; init; }
}
