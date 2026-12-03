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
            (ForgeSettings.Provider, "openai"), (ForgeSettings.Model, Model), (ModelClients.OfflineVariable, "1")));

        Assert.Equal(("openai", Model), (choice.Provider, choice.Model));
        Assert.Equal(expected, Assert.Throws<InvalidOperationException>(() => choice.Create()).Message);
    }
}
