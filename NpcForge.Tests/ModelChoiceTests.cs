using Microsoft.Extensions.Configuration;
using NpcForge.Api;

namespace NpcForge.Tests;

// ADR-019, decisions 4 and 6: what the settings make of the model, read without starting the API. No key is
// in these settings, so nothing here could reach a paid model.
public class ModelChoiceTests
{
    private static IConfiguration Settings(params (string Name, string Value)[] settings) =>
        new ConfigurationBuilder().AddInMemoryCollection(settings.ToDictionary(setting => setting.Name, string? (setting) => setting.Value)).Build();

    // The API reads its settings as it starts, so a provider it cannot build stops it then, as a missing tone
    // file does, and not at the first interview as a bare 500. Replay is the console's and needs a recording
    // the API never has.
    [Theory]
    [InlineData("replay")]
    [InlineData("stand_in")]
    public void A_provider_the_API_cannot_build_is_refused(string provider)
    {
        var refused = Assert.Throws<InvalidOperationException>(() => ModelChoice.From(Settings((ForgeSettings.Provider, provider))));

        Assert.Contains(ForgeSettings.Provider, refused.Message);
    }

    // The offline stop reaches ModelClients from the settings, so a test or a free run can set it there. The
    // second stop is that the settings hold no key. So if the offline stop were not passed through, the message
    // would be the missing key's and this would fail for free: nothing paid is reached.
    [Fact]
    public void The_offline_stop_refuses_to_build_a_paid_model()
    {
        const string Model = "a-paid-model";
        var expected = Assert.Throws<InvalidOperationException>(() => ModelClients.Create("openai", Model, Settings(), offline: true)).Message;

        var choice = ModelChoice.From(Settings(
            (ForgeSettings.Provider, "openai"), (ForgeSettings.Model, Model), (ModelClients.OfflineVariable, "1"),
            (ForgeSettings.InputPrice, "0.10"), (ForgeSettings.OutputPrice, "0.50")));

        Assert.Equal(("openai", Model), (choice.Provider, choice.Model));
        Assert.Equal(expected, Assert.Throws<InvalidOperationException>(() => choice.Create()).Message);
    }

    // The settings of one provider with the prices that are given, and none for a price that is null.
    private static IConfiguration Priced(string provider, string? input, string? output)
    {
        var settings = new List<(string Name, string Value)> { (ForgeSettings.Provider, provider) };
        if (input is not null)
            settings.Add((ForgeSettings.InputPrice, input));
        if (output is not null)
            settings.Add((ForgeSettings.OutputPrice, output));
        return Settings([.. settings]);
    }

    // ADR-021, decision 4: the monthly caps count in dollars, so a paid model with no prices would spend with no
    // cap. Both prices or neither, and the stand-in alone may have neither. The words are not the sign-in lock's,
    // so SignInTests' paid-model test goes red only for the lock (lesson 004).
    [Theory]
    [InlineData("openai", null, null)]
    [InlineData("openai", "0.10", null)]
    [InlineData("anthropic", null, "0.50")]
    [InlineData("stand-in", "0.10", null)]
    public void A_model_without_both_its_prices_is_refused_unless_it_is_the_stand_in_with_neither(
        string provider, string? input, string? output)
    {
        var refused = Assert.Throws<InvalidOperationException>(() => ModelChoice.From(Priced(provider, input, output)));

        Assert.Contains(ForgeSettings.InputPrice, refused.Message);
        Assert.Contains(ForgeSettings.OutputPrice, refused.Message);
        Assert.DoesNotContain("a paid model", refused.Message);
    }

    [Fact]
    public void Both_prices_are_read_in_dollars_per_million_for_any_provider()
    {
        Assert.Equal(new Prices(0.10m, 0.50m), ModelChoice.From(Priced("openai", "0.10", "0.50")).Prices);
        Assert.Equal(new Prices(3m, 15m), ModelChoice.From(Priced("anthropic", "3", "15")).Prices);
        Assert.Equal(new Prices(0.5m, 2m), ModelChoice.From(Priced("stand-in", "0.5", "2")).Prices);
    }

    [Fact]
    public void The_stand_in_with_neither_price_has_no_prices_so_no_monthly_cap()
    {
        Assert.Null(ModelChoice.From(Priced("stand-in", null, null)).Prices);
    }

    // A price in a culture's own writing would be read as ten, and a zero or negative one makes the call free,
    // so the cap could never be reached. Refused as the API starts, naming the setting.
    [Theory]
    [InlineData("0,10")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("ten")]
    [InlineData("")]
    public void A_price_that_is_not_a_positive_amount_written_with_a_point_is_refused_by_name(string input)
    {
        var refused = Assert.Throws<InvalidOperationException>(() => ModelChoice.From(Priced("stand-in", input, "0.50")));

        Assert.Contains(ForgeSettings.InputPrice, refused.Message);
        Assert.Contains($"\"{input}\"", refused.Message);
    }
}
