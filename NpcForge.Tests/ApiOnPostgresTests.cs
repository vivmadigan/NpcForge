using System.Net;                               // HttpStatusCode
using Microsoft.AspNetCore.Hosting;             // UseSetting
using Microsoft.AspNetCore.TestHost;            // ConfigureTestServices
using Microsoft.EntityFrameworkCore;            // GetPendingMigrationsAsync
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NpcForge.Api;
using static NpcForge.Tests.ForgeApiTests;      // Start, AnswerEverything, Roll, Ok and Text

namespace NpcForge.Tests;

// ADR-021, decisions 2, 3 and 9: the API on its own store, migration and keys. Its other tests put in-memory ones
// in their place, so these are the ones that show Program wires the database.
[Trait("Category", "Database")]
[Collection(PostgresCollection.Name)]
public class ApiOnPostgresTests(PostgresServer postgres)
{
    // No database has the name until the first start's migration makes it. The second start's changes nothing.
    [Fact]
    public async Task A_saved_character_is_still_there_after_the_API_stops_and_starts_again_on_the_same_database()
    {
        var database = postgres.ConnectionString("restarted");
        string name;
        using (var first = new ApiHost(database: database))
        {
            var client = await first.SignedInAsync();
            var confirm = await AnswerEverything(client, await Start(client));
            var written = await Roll(client, Text(confirm, "interview")!);
            name = Text(written, "name")!;
            var saved = await Ok(await client.PutAsync($"/api/drafts/{Text(written, "draft")}/save", null));
            Assert.Equal(1, saved.GetProperty("number").GetInt32());
        }

        using var second = new ApiHost(database: database);
        var again = await second.SignedInAsync();
        var row = Assert.Single((await Ok(await again.GetAsync("/api/saves"))).EnumerateArray());
        Assert.Equal((1, name), (row.GetProperty("number").GetInt32(), Text(row, "name")));
        var opened = await Ok(await again.GetAsync("/api/saves/1"));
        Assert.Equal((name, StandInChatClient.Sheet), (Text(opened, "name"), Text(opened, "sheet")));

        // The save is a row of the database, under the id the stand-in sign-in keeps for the one person everyone
        // was before it. The API alone would say all of the above of a saves file too.
        await using var db = await second.Services.GetRequiredService<IDbContextFactory<SiteDb>>().CreateDbContextAsync();
        var kept = Assert.Single(await db.Saves.ToListAsync());
        Assert.Equal(("local", 1, StandInChatClient.Sheet), (kept.Person, kept.Number, kept.Text));

        // The tables came from the migrations, so the next one lands on a database that already holds saves.
        // EnsureCreated would make the same tables here and never change them again.
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    // ADR-021, decisions 2 and 3: the cookie's keys are in the database, so a restart signs nobody out, and the
    // invite list is read again whatever the cookie says. The same cookie on another database is the control:
    // without it the keys could be in the profile of whoever runs the tests, which every host here would share.
    [Fact]
    public async Task A_sign_in_outlives_the_API_on_its_own_database_and_not_on_another_or_off_the_list()
    {
        var database = postgres.ConnectionString("signed-in");
        string cookie;
        using (var first = new ApiHost(database: database))
        {
            var signedIn = await first.SignedOut().PostAsync("/api/sign-in", ApiHost.Named("local"));
            cookie = signedIn.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        }

        // From another folder, as another checkout runs it. The keys are for the app by its name and not its folder.
        using var second = new ApiHost(builder => builder.UseContentRoot(Path.GetTempPath()), database);
        Assert.Equal(HttpStatusCode.OK, await Asks(second));
        using var elsewhere = new ApiHost(database: postgres.ConnectionString("elsewhere"));
        Assert.Equal(HttpStatusCode.Unauthorized, await Asks(elsewhere));
        using var offTheList = new ApiHost(builder => builder.UseSetting(ForgeSettings.Invited, "friend@example.com"), database);
        Assert.Equal(HttpStatusCode.Forbidden, await Asks(offTheList));

        await using var db = await second.Services.GetRequiredService<IDbContextFactory<SiteDb>>().CreateDbContextAsync();
        Assert.Single(await db.DataProtectionKeys.ToListAsync());

        async Task<HttpStatusCode> Asks(ApiHost host)
        {
            var client = host.CreateClient(new() { AllowAutoRedirect = false, HandleCookies = false });
            client.DefaultRequestHeaders.Add("Cookie", cookie);
            return (await client.GetAsync("/api/saves")).StatusCode;
        }
    }

    // The keys are loaded as the host starts, and on a first start that must come after the migration makes their
    // table. The control is the framework's warning, which it logs when it makes the first key.
    [Fact]
    public void A_first_start_on_a_database_that_is_not_there_logs_no_error()
    {
        var log = new CapturedLog();
        using var api = new ApiHost(
            builder => builder.ConfigureTestServices(services => services.AddSingleton<ILoggerProvider>(log)),
            postgres.ConnectionString("first-start"));

        api.CreateClient();

        Assert.DoesNotContain(log.Entries, entry => entry.Level >= LogLevel.Error);
        Assert.Contains(log.Entries, entry => entry.Level == LogLevel.Warning && entry.Category.Contains("DataProtection"));
    }

    // ADR-021, decision 9. The in-memory stores of the other tests take the place of the store Program builds for
    // the person asking, so only here does Program pick the person. Each call that finds nothing has its control.
    [Fact]
    public async Task Two_people_on_one_database_never_list_load_or_number_among_each_others_saves()
    {
        using var api = new ApiHost(database: postgres.ConnectionString("shared"));
        var local = await api.SignedInAsync();
        var friend = await api.SignedInAsync("friend");

        Assert.Equal(1, await SaveOne(local));
        Assert.Equal(2, await SaveOne(local));
        Assert.Equal(1, await SaveOne(friend));

        Assert.Equal([1, 2], await Listed(local));
        Assert.Equal([1], await Listed(friend));
        Assert.Equal(HttpStatusCode.OK, (await local.GetAsync("/api/saves/2")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await friend.GetAsync("/api/saves/2")).StatusCode);

        static async Task<int> SaveOne(HttpClient client)
        {
            var confirm = await AnswerEverything(client, await Start(client));
            var written = await Roll(client, Text(confirm, "interview")!);
            return (await Ok(await client.PutAsync($"/api/drafts/{Text(written, "draft")}/save", null))).GetProperty("number").GetInt32();
        }

        static async Task<IEnumerable<int>> Listed(HttpClient client) =>
            (await Ok(await client.GetAsync("/api/saves"))).EnumerateArray().Select(row => row.GetProperty("number").GetInt32());
    }
}
