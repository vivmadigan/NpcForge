using System.Globalization;     // CultureInfo
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace NpcForge.Api;

// What a model's tokens cost, in dollars per million, as the vendor's page lists them (ADR-021, decision 4). Public,
// because ModelChoice is.
public sealed record Prices(decimal InputPerMillion, decimal OutputPerMillion)
{
    // What one answer cost. Input at its price and output at its, each over a million. Cached input is inside the
    // input count and pays the full input price, so a cache that works makes the count too high and never too low.
    // An answer that reports no input count or no output count is a fault, which stops the run, and is never
    // counted as nothing: then a model that reports nothing would spend with no cap (ADR-021, decision 4). That
    // one answer was paid for and is not counted. Both vendors report both counts.
    public decimal CostOf(UsageDetails? usage) =>
        usage is { InputTokenCount: { } input, OutputTokenCount: { } output }
            ? (input * InputPerMillion + output * OutputPerMillion) / 1_000_000m
            : throw new InvalidOperationException(
                "The model's answer reported no input and output token counts, so what it cost is unknown and the monthly caps cannot count it.");
}

// The monthly caps in dollars (ADR-021, decision 4): a limit for each person and one for the site, each for a UTC
// calendar month. It wraps the model's client once for each interview, inside the run's token cap (CharacterRun
// puts that outermost), so a call the token cap refuses never reads the spend, and a call this cap refuses is
// never counted or sent. The core learns nothing of months, prices or people: this is the API's.
//
// Before every call it reads the month's spend and refuses once the person's or the site's has reached its limit.
// After every call it adds what the answer cost. A call in flight is not counted, so one call can overshoot: a
// person's cap by one call for each interview of theirs running at once, the site's by one for each interview
// running anywhere. Decision 4 accepts that, over holding a lock across a model call.
internal sealed class MonthlyCap(
    Prices prices, decimal perPerson, decimal total, IDbContextFactory<SiteDb> contexts, TimeProvider clock)
{
    // ADR-021, decision 4. The owner's settings change them (ForgeSettings.MonthlyCapPerPerson and MonthlyCapTotal).
    public const decimal PerPersonByDefault = 2m;
    public const decimal TotalByDefault = 10m;

    // For one interview of this person's. No I/O here: the first read is the first call's.
    public IChatClient Around(IChatClient model, Person person) => new Capped(this, model, person.Id);

    // The first day of the month it now is in UTC, whatever zone the machine is in, because the cap resets for
    // everyone at one moment and the message names that moment. Read once for each call, so its check, its
    // charge and its message name one month even when the answer arrives after midnight on the 1st.
    private DateOnly ThisMonth()
    {
        var now = clock.GetUtcNow();
        return new DateOnly(now.Year, now.Month, 1);
    }

    // One read of the month's rows: one for each person who used the site in it, a handful. Summed for the person,
    // then for everyone. The person's first, as theirs is the one they ran up. Reached is at the limit, not past it.
    private async Task RefuseIfUsedUpAsync(string person, DateOnly month, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        var rows = await db.Spend.AsNoTracking().Where(spend => spend.Month == month).ToListAsync(ct);

        if (rows.Where(spend => spend.Person == person).Sum(spend => spend.Dollars) >= perPerson)
            throw new SpendingCapReachedException(UsedUp("Your", perPerson, month));
        if (rows.Sum(spend => spend.Dollars) >= total)
            throw new SpendingCapReachedException(UsedUp("The site's", total, month));
    }

    // One upsert and not a read and a write, so two interviews charging at the same moment both count: the second
    // waits on the first's row and adds to what it committed. Not cancelled with the request. The answer is paid
    // for whether or not anyone stays to read it, and a friend who closes the tab while the writer runs has still
    // spent that call. The columns are named again here, beside SiteDb, for the atomic add. The database tests
    // fail if the two drift.
    private async Task ChargeAsync(string person, DateOnly month, UsageDetails? usage)
    {
        var cost = prices.CostOf(usage);
        await using var db = await contexts.CreateDbContextAsync(CancellationToken.None);
        await db.Database.ExecuteSqlAsync($"""
            insert into spend (month, person, dollars) values ({month}, {person}, {cost})
            on conflict (month, person) do update set dollars = spend.dollars + excluded.dollars
            """, CancellationToken.None);
    }

    // The words a friend reads on the page, in English whatever the machine's culture, as the token cap's are:
    // "Your $2.00 for November is used up. It resets on 1 December, UTC."
    internal static string UsedUp(string whose, decimal limit, DateOnly month) =>
        string.Create(CultureInfo.InvariantCulture,
            $"{whose} ${limit:0.00} for {month:MMMM} is used up. It resets on {month.AddMonths(1):d MMMM}, UTC.");

    private sealed class Capped(MonthlyCap cap, IChatClient model, string person) : DelegatingChatClient(model)
    {
        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var month = cap.ThisMonth();
            await cap.RefuseIfUsedUpAsync(person, month, cancellationToken);
            var response = await base.GetResponseAsync(messages, options, cancellationToken);
            await cap.ChargeAsync(person, month, response.Usage);
            return response;
        }

        // As SpendingCap: the app never streams, and a stream would pass uncounted, so it is refused, not let through.
        // The run's token cap is outermost and refuses a stream first, so this is the second wall and not the first.
        public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("MonthlyCap counts whole responses only; the app never streams.");
    }
}
