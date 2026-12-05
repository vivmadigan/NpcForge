using Microsoft.AspNetCore.Authentication.Cookies;  // CookieAuthenticationOptions
using Microsoft.AspNetCore.Hosting;             // UseSetting
using Microsoft.AspNetCore.TestHost;            // ConfigureTestServices
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using NpcForge.Api;
using static NpcForge.Tests.ForgeApiTests;      // Start, AnswerEverything, Roll and Text

namespace NpcForge.Tests;

// ADR-021, decisions 4 and 9: the monthly caps, on the stand-in with prices set, so no model is called. The spend is
// a table, so these run on Postgres. Each API test has a database of its own; the two that call the cap directly
// share the server's, under a person nobody else has.
[Trait("Category", "Database")]
[Collection(PostgresCollection.Name)]
public class MonthlyCapTests(PostgresServer postgres)
{
    private const string Model = "stand-in-model";

    // $1 and $4 a million. The stand-in's call is 1,000 tokens, 750 in and 250 out, which cost $0.00075 and $0.001.
    private static readonly Prices Dollars = new(InputPerMillion: 1m, OutputPerMillion: 4m);
    private const decimal PerCall = 0.00175m;

    private static readonly DateOnly October = new(2026, 10, 1);
    private static readonly DateOnly November = new(2026, 11, 1);

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    // 30 November 2026 at noon in UTC, on a machine whose zone is UTC+14, where it is already 1 December. The month
    // is the UTC one, so a cap that read the local month would be a day and a month ahead of every friend's reset.
    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone { get; } =
            TimeZoneInfo.CreateCustomTimeZone("UTC+14", TimeSpan.FromHours(14), "UTC+14", "UTC+14");
    }

    // The API on its own database, calling `model` at the prices above, on the fixed clock. `settings` are the
    // owner's, as the deploy would set them.
    private ApiHost CappedApi(IChatClient model, string database, params (string Name, string Value)[] settings) =>
        new(builder =>
        {
            foreach (var (name, value) in settings)
                builder.UseSetting(name, value);
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(new ModelChoice("stand-in", Model, () => model, Dollars));
                services.AddSingleton<TimeProvider>(new FixedClock());

                // The cookie keeps the real clock. On the fixed one it would expire 14 days after it, and the test's
                // client judges that by the real date, so from 14 December 2026 it would drop the cookie and every
                // test here that signs in would get a 401 (lesson 024).
                services.Configure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme,
                    options => options.TimeProvider = TimeProvider.System);
            });
        }, postgres.ConnectionString(database));

    private static async Task SetSpend(ApiHost api, params (DateOnly Month, string Person, decimal Dollars)[] rows)
    {
        await using var db = await api.Services.GetRequiredService<IDbContextFactory<SiteDb>>().CreateDbContextAsync();
        foreach (var (month, person, dollars) in rows)
        {
            await db.Spend.Where(spend => spend.Month == month && spend.Person == person).ExecuteDeleteAsync();
            db.Spend.Add(new StoredSpend { Month = month, Person = person, Dollars = dollars });
        }
        await db.SaveChangesAsync();
    }

    private static async Task<List<StoredSpend>> Spent(IDbContextFactory<SiteDb> contexts, Func<StoredSpend, bool>? of = null)
    {
        await using var db = await contexts.CreateDbContextAsync();
        return [.. (await db.Spend.AsNoTracking().ToListAsync()).Where(of ?? (_ => true))];
    }

    // ADR-021, decision 9: a run is refused, and the model is not called, once a person's cap or the site's is
    // reached. `local` runs it. In the first case `local` has spent their own $2, and in the second `friend` has
    // spent $10 of the site's. Each has its control a cent short of the limit, where the model is called. The
    // October spend is past both limits, and counts against neither: it is another month. The clock is on 30
    // November UTC, which is 1 December in the machine's zone, so the "for November" in the words is the UTC month.
    // The model is under the cap, so a call the cap refuses never reaches it, and its log would show one.
    [Theory]
    [InlineData("local", 2, "Your $2.00 for November is used up. It resets on 1 December, UTC.")]
    [InlineData("friend", 10, "The site's $10.00 for November is used up. It resets on 1 December, UTC.")]
    public async Task A_run_is_refused_with_no_model_call_once_the_persons_or_the_sites_month_is_used_up(
        string spender, int limit, string refusal)
    {
        var log = new RequestLog(new StandInChatClient());
        using var api = CappedApi(log, $"cap-{spender}");
        var local = await api.SignedInAsync();
        await SetSpend(api, (October, "local", 10m), (November, spender, limit - 0.01m));

        Assert.Equal("question", Text(await Start(local), "kind"));
        var called = log.Requests.Count;
        Assert.NotEqual(0, called);

        await SetSpend(api, (November, spender, limit));
        var step = await Start(local);

        Assert.Equal("stopped", Text(step, "kind"));
        Assert.Equal(refusal, Text(step, "reason"));
        Assert.Equal(called, log.Requests.Count);
    }

    // The limits are the owner's settings, and $2 and $10 only when they set none. Here they are 50 and 75 cents,
    // so the site's is reached first by `friend`'s spend, and then the person's by `local`'s own.
    [Fact]
    public async Task The_limits_are_the_owners_settings_when_they_are_set()
    {
        var log = new RequestLog(new StandInChatClient());
        using var api = CappedApi(log, "cap-settings",
            (ForgeSettings.MonthlyCapPerPerson, "0.50"), (ForgeSettings.MonthlyCapTotal, "0.75"));
        var local = await api.SignedInAsync();

        await SetSpend(api, (November, "friend", 0.75m));
        var site = await Start(local);
        await SetSpend(api, (November, "friend", 0m), (November, "local", 0.50m));
        var person = await Start(local);

        Assert.Equal("stopped", Text(site, "kind"));
        Assert.Equal("The site's $0.75 for November is used up. It resets on 1 December, UTC.", Text(site, "reason"));
        Assert.Equal("stopped", Text(person, "kind"));
        Assert.Equal("Your $0.50 for November is used up. It resets on 1 December, UTC.", Text(person, "reason"));
        Assert.Empty(log.Requests);
    }

    // A whole run, start to written character, charges each call to the person who started it, so a friend's
    // rolls are theirs and the site's total is the sum of every friend's.
    [Fact]
    public async Task Every_call_a_run_makes_is_charged_to_the_person_who_ran_it()
    {
        var log = new RequestLog(new StandInChatClient());
        using var api = CappedApi(log, "cap-charged");
        var friend = await api.SignedInAsync("friend");

        var confirm = await AnswerEverything(friend, await Start(friend));
        await Roll(friend, Text(confirm, "interview")!);

        Assert.NotEmpty(log.Requests);
        var row = Assert.Single(await Spent(api.Services.GetRequiredService<IDbContextFactory<SiteDb>>()));
        Assert.Equal((November, "friend", log.Requests.Count * PerCall), (row.Month, row.Person, row.Dollars));
    }

    // Two interviews of one person, charging at the same moment. Each call waits in the model for the other, so
    // the two charges start together, round after round, on two real threads: one task running the other's turn
    // after its own could pass with no atomic add (lesson 022, as the stores' test). The sum is exact, so a lost
    // add or a duplicate key fails it.
    [Fact]
    public async Task Two_interviews_charging_at_the_same_moment_both_count()
    {
        const int rounds = 50;
        var person = new Person(Guid.NewGuid().ToString(), "two@example.com");
        using var barrier = new Barrier(2);
        var cap = new MonthlyCap(Dollars, 1_000m, 1_000m, postgres.Contexts, new FixedClock());
        var model = new MeetsInTheMiddle(new StandInChatClient(), barrier);
        IChatClient[] interviews = [cap.Around(model, person), cap.Around(model, person)];

        Task CallsOnItsOwnThread(int which) => Task.Factory.StartNew(() =>
        {
            try
            {
                for (var round = 1; round <= rounds; round++)
                    interviews[which].GetResponseAsync([new(ChatRole.User, "hi")]).GetAwaiter().GetResult();
            }
            catch
            {
                // The other thread would wait in the model for a partner that is gone, and the test would hang
                // instead of failing with this exception.
                barrier.RemoveParticipant();
                throw;
            }
        }, TaskCreationOptions.LongRunning);

        await Task.WhenAll(CallsOnItsOwnThread(0), CallsOnItsOwnThread(1)).WaitAsync(TimeSpan.FromSeconds(60));

        var row = Assert.Single(await Spent(postgres.Contexts, spend => spend.Person == person.Id));
        Assert.Equal(2 * rounds * PerCall, row.Dollars);
    }

    // A friend who closes the tab while the writer runs has still spent that call, and a model's client may carry
    // on after its token is cancelled. The answer comes back to the cap, which charges it. The call is held until
    // the request is cancelled, and the charge is awaited, so no timer is raced.
    [Fact]
    public async Task An_answer_that_arrives_after_its_request_was_cancelled_is_still_charged()
    {
        var held = new HeldChatClient(new StandInChatClient()) { Holding = true, IgnoresItsToken = true };
        var person = new Person(Guid.NewGuid().ToString(), "held@example.com");
        var cap = new MonthlyCap(Dollars, 1_000m, 1_000m, postgres.Contexts, new FixedClock());
        using var request = new CancellationTokenSource();

        // The held client tells a namer's call from a writer's by the system message, so the call has one.
        ChatMessage[] writersCall = [new(ChatRole.System, "A writer."), new(ChatRole.User, "hi")];
        var asking = cap.Around(held, person).GetResponseAsync(writersCall, cancellationToken: request.Token);
        var call = await held.NextAsync();
        await request.CancelAsync();
        Assert.True(await call.WasCancelledAsync(), "The model call never heard that the request was cancelled.");
        call.Release();
        await asking.WaitAsync(Limit);

        var row = Assert.Single(await Spent(postgres.Contexts, spend => spend.Person == person.Id));
        Assert.Equal(PerCall, row.Dollars);
    }

    // Answers as the model does, then waits for the other interview's call to answer, so both return together.
    private sealed class MeetsInTheMiddle(IChatClient inner, Barrier barrier) : DelegatingChatClient(inner)
    {
        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var response = await base.GetResponseAsync(messages, options, cancellationToken);
            barrier.SignalAndWait();
            return response;
        }
    }
}
