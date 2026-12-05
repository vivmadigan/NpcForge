using Microsoft.Extensions.AI;

namespace NpcForge.Api;

// What a model's tokens cost, in dollars per million, as the vendor's page lists them (ADR-021, decision 4). Public,
// because ModelChoice is.
public sealed record Prices(decimal InputPerMillion, decimal OutputPerMillion)
{
    // What one answer cost. Input at its price and output at its, each over a million. Cached input is inside the
    // input count and pays the full input price, so a cache that works makes the count too high and never too low.
    // An answer that reports no input count or no output count is a fault and not free: counted as nothing, a
    // model that reports nothing would spend with no cap (ADR-021, decision 4). Both vendors report both counts.
    public decimal CostOf(UsageDetails? usage) =>
        usage is { InputTokenCount: { } input, OutputTokenCount: { } output }
            ? (input * InputPerMillion + output * OutputPerMillion) / 1_000_000m
            : throw new InvalidOperationException(
                "The model's answer reported no input and output token counts, so what it cost is unknown and the monthly caps cannot count it.");
}
