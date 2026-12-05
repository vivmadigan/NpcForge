using System.Globalization;
using Microsoft.AspNetCore.Hosting;             // UseSetting
using NpcForge.Api;

namespace NpcForge.Tests;

// ADR-021, decision 4: what the monthly caps' words and settings are, with no database and no model. The caps
// themselves are MonthlyCapTests', which need Postgres.
public class MonthlyCapRulesTests
{
    // The friend reads these on the page, so the words are the contract. English whatever the machine's culture:
    // on a Swedish one the amounts would print "2,00" and the months in lower case.
    [Theory]
    [InlineData("Your", 2, 2026, 11, "Your $2.00 for November is used up. It resets on 1 December, UTC.")]
    [InlineData("The site's", 10, 2026, 12, "The site's $10.00 for December is used up. It resets on 1 January, UTC.")]
    public void The_refusal_names_whose_limit_the_month_and_the_day_it_resets(
        string whose, int limit, int year, int month, string expected)
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");

            Assert.Equal(expected, MonthlyCap.UsedUp(whose, limit, new DateOnly(year, month, 1)));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    // The limits are read as the API starts, so a bad one stops it there, naming the setting, and not at the first
    // interview of a friend who is then refused for a reason that is the owner's.
    [Theory]
    [InlineData(ForgeSettings.MonthlyCapPerPerson, "ten")]
    [InlineData(ForgeSettings.MonthlyCapPerPerson, "0")]
    [InlineData(ForgeSettings.MonthlyCapTotal, "2,50")]
    [InlineData(ForgeSettings.MonthlyCapTotal, "-1")]
    public void A_limit_that_is_not_an_amount_of_dollars_stops_the_API_as_it_starts(string setting, string value)
    {
        using var api = new ApiHost(builder => builder.UseSetting(setting, value));

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains(setting, refusal.Message);
    }
}
