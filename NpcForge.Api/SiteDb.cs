using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;  // DataProtectionKey
using Microsoft.EntityFrameworkCore;

namespace NpcForge.Api;

// The site's database (ADR-021, decision 2). The names are lower-case, so psql needs no quotes.
internal sealed class SiteDb(DbContextOptions<SiteDb> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<StoredSave> Saves => Set<StoredSave>();

    public DbSet<StoredSpend> Spend => Set<StoredSpend>();

    // The keys that protect the sign-in cookie. The type is the framework's, which reads and writes them.
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<StoredSave>(save =>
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
        model.Entity<StoredSpend>(spend =>
        {
            spend.ToTable("spend");
            // The key is the rule: a person has one running sum a month, so a new month starts at nothing and no
            // job resets it (ADR-021, decision 4). The month comes first, so the key's index finds a month's rows
            // for the site's total as well as one person's.
            spend.HasKey(s => new { s.Month, s.Person });
            spend.Property(s => s.Month).HasColumnName("month").HasColumnType("date");
            spend.Property(s => s.Person).HasColumnName("person");
            // numeric with no precision is exact, so a month of calls that each cost a fraction of a cent sums to
            // what was spent. Cents would round every call away, and a float would drift.
            spend.Property(s => s.Dollars).HasColumnName("dollars").HasColumnType("numeric");
        });
        model.Entity<DataProtectionKey>(key =>
        {
            key.ToTable("keys");
            key.Property(k => k.Id).HasColumnName("id");
            key.Property(k => k.FriendlyName).HasColumnName("friendly_name");
            key.Property(k => k.Xml).HasColumnName("xml");
        });
    }
}

// One row: what one person's model calls cost in one UTC month, in dollars. Month is that month's first day. The
// monthly caps add to it with one upsert (MonthlyCap), never a read and a write, so two charges at the same
// moment both count.
internal sealed class StoredSpend
{
    public required DateOnly Month { get; init; }
    public required string Person { get; init; }
    public required decimal Dollars { get; init; }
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
