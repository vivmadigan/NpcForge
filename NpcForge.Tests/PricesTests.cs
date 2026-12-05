using Microsoft.Extensions.AI;
using NpcForge.Api;

namespace NpcForge.Tests;

// ADR-021, decision 4: what an answer costs, in dollars, worked by hand. Pure, so no database and no model.
public class PricesTests
{
    private static readonly Prices Priced = new(InputPerMillion: 0.10m, OutputPerMillion: 0.50m);

    // 1 million in at $0.10 is $0.10, and 2 million out at $0.50 is $1.00.
    [Fact]
    public void An_answer_costs_its_input_and_its_output_each_at_its_own_price()
    {
        var usage = new UsageDetails { InputTokenCount = 1_000_000, OutputTokenCount = 2_000_000 };

        Assert.Equal(1.10m, Priced.CostOf(usage));
    }

    // Cached input is inside the input count and pays the full input price, so caching never makes an
    // answer look cheaper than it was.
    [Fact]
    public void Cached_input_is_charged_at_the_full_input_price()
    {
        var usage = new UsageDetails
        {
            InputTokenCount = 1_000_000, CachedInputTokenCount = 800_000, OutputTokenCount = 2_000_000,
        };

        Assert.Equal(1.10m, Priced.CostOf(usage));
    }

    // A call of a few thousand tokens costs a fraction of a cent, which cents would round away. 750 in and
    // 250 out is $0.000075 and $0.000125.
    [Fact]
    public void A_small_answer_costs_its_exact_fraction_of_a_cent()
    {
        var usage = new UsageDetails { InputTokenCount = 750, OutputTokenCount = 250 };

        Assert.Equal(0.0002m, Priced.CostOf(usage));
    }

    // Counted as nothing, a model that reports no usage would spend with no cap. Each of these is the fault.
    [Theory]
    [InlineData(null, null, null)]
    [InlineData(null, null, 3_000_000L)]
    [InlineData(1_000_000L, null, 3_000_000L)]
    [InlineData(null, 2_000_000L, 3_000_000L)]
    public void An_answer_without_both_counts_is_a_fault_and_never_counted_as_nothing(long? input, long? output, long? total)
    {
        var usage = new UsageDetails { InputTokenCount = input, OutputTokenCount = output, TotalTokenCount = total };

        Assert.Throws<InvalidOperationException>(() => Priced.CostOf(usage));
    }

    [Fact]
    public void An_answer_with_no_usage_at_all_is_a_fault_and_never_counted_as_nothing()
    {
        Assert.Throws<InvalidOperationException>(() => Priced.CostOf(null));
    }

    // The stand-in is the model every test of the cap runs on, so it reports the shape a real answer has.
    [Fact]
    public async Task The_stand_in_reports_input_and_output_that_add_up_to_what_it_reports_in_all()
    {
        var answer = await new StandInChatClient { TokensPerCall = 1_000 }.GetResponseAsync([new(ChatRole.User, "hi")]);

        Assert.Equal(750, answer.Usage?.InputTokenCount);
        Assert.Equal(250, answer.Usage?.OutputTokenCount);
        Assert.Equal(1_000, answer.Usage?.TotalTokenCount);
    }
}
