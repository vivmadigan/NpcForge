using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;     // PooledDbContextFactory
using NpcForge.Api;
using Npgsql;                                           // NpgsqlConnectionStringBuilder
using Testcontainers.PostgreSql;

namespace NpcForge.Tests;

// The one Postgres server the Database tests share, in a container they start (ADR-021, decision 9). Nothing
// here asks whether Docker is running, so without it each of them fails and none is skipped. A test that
// uses it carries [Trait("Category", "Database")], so the fast part leaves it out, as it leaves out Process.
public sealed class PostgresServer : IAsyncLifetime
{
    // The version the site runs (ADR-021, decision 2).
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16-alpine").Build();

    internal IDbContextFactory<SiteDb> Contexts { get; private set; } = null!;

    // The tables come from the migrations and never from EnsureCreated, so the stores are tested on what
    // the site runs on.
    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Contexts = new PooledDbContextFactory<SiteDb>(
            new DbContextOptionsBuilder<SiteDb>().UseNpgsql(ConnectionString("stores")).Options);
        await using var db = await Contexts.CreateDbContextAsync();
        await db.Database.MigrateAsync();
    }

    // A database of that name on this server, whether or not it is there yet.
    internal string ConnectionString(string database) =>
        new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Database = database }.ConnectionString;

    public async Task DisposeAsync() => await _container.DisposeAsync();
}

// One server for every class in the collection.
[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresServer>
{
    public const string Name = "Postgres";
}
