using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;          // GetTokens
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;                 // UseSetting
using Microsoft.AspNetCore.Mvc.Testing;             // WebApplicationFactoryClientOptions
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.AspNetCore.WebUtilities;            // QueryHelpers
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;                 // IOptionsMonitor
using NpcForge.Api;
using static NpcForge.Tests.ForgeApiTests;          // Ok and Text

namespace NpcForge.Tests;

// ADR-021, decision 3: the External ID sign-in, run in-process (ApiHost) behind FakeExternalId, so no test reaches
// Microsoft, types a password or costs anything, and all of them are in the fast part. The stand-ins' own tests are
// SignInTests.
public class ExternalIdSignInTests
{
    private const string Oid = "the-friends-object-id";
    private const string Email = "friend@example.com";

    private static SavedCharacter Sheet => new(JsonSerializer.SerializeToElement(new { setting = "a tiny bakery" }), null, "A sheet.");

    // A browser at the address the page is served from. A redirect is an answer to read, as in ApiHost.SignedOut,
    // and the cookies stay with this one browser, as they do with a person's.
    private static HttpClient BrowserAt(ApiHost api, string site = "http://localhost") =>
        api.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri(site) });

    // The value of the site's own cookie, which a reply sets only when it signs somebody in.
    private static string? SiteCookie(HttpResponseMessage answer) =>
        answer.Headers.TryGetValues("Set-Cookie", out var cookies)
            ? cookies.FirstOrDefault(cookie => cookie.StartsWith("npcforge="))?.Split(';')[0]["npcforge=".Length..]
            : null;

    private static (HttpStatusCode, string?) Went(HttpResponseMessage answer) => (answer.StatusCode, answer.Headers.Location?.OriginalString);

    // The object id is the person, and the address is what the list holds (ADR-021, decision 3). The ID token's sub
    // is another id, and the shelf of saves it names holds the other save, so a person made from sub lists save 9.
    [Fact]
    public async Task A_friend_signs_in_through_External_ID_and_the_sites_cookie_holds_their_object_id_and_address_and_no_token()
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.UseSetting(ForgeSettings.Invited, Email);
        });
        api.SavesOf(Oid).Put(7, Sheet);
        api.SavesOf(FakeExternalId.Subject).Put(9, Sheet);
        var friend = BrowserAt(api);

        var back = await tenant.SignInAsync(friend, Oid, Email);

        Assert.Equal((HttpStatusCode.Redirect, "/"), Went(back));
        var cookie = SiteCookie(back);
        Assert.NotNull(cookie);
        var listed = await Ok(await friend.GetAsync("/api/saves"));
        Assert.Equal([7], listed.EnumerateArray().Select(row => row.GetProperty("number").GetInt32()));

        // The cookie holds the Person and nothing of Microsoft's: the browser carries no token.
        var ticket = api.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme).TicketDataFormat.Unprotect(cookie);
        Assert.NotNull(ticket);
        Assert.Equal(
            new[] { (ClaimTypes.NameIdentifier, Oid), (ClaimTypes.Email, Email) },
            ticket.Principal.Claims.Select(claim => (claim.Type, claim.Value)));
        Assert.Empty(ticket.Properties.GetTokens());

        // A stranger who signed up at the tenant has a cookie too, and is told whose address is not invited.
        var stranger = BrowserAt(api);
        await tenant.SignInAsync(stranger, "the-strangers-object-id", "stranger@example.com");
        var refused = await stranger.GetAsync("/api/saves");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal("stranger@example.com is not on the invite list.", Text(await refused.Content.ReadFromJsonAsync<JsonElement>(), "detail"));
    }

    // What Microsoft observes is the boundary's behavior: the registration it knows, a code with PKCE, the query
    // for the answer, the password every time, and a redirect_uri on the address the page used. The Host the dev
    // server hands the API is the page's (proxy.spec.ts), so the same API serves any port of localhost.
    [Theory]
    [InlineData("http://localhost:5173")]
    [InlineData("http://localhost:5382")]
    public async Task The_sign_in_asks_Microsoft_for_a_code_with_PKCE_and_the_password_and_comes_back_to_the_address_the_page_used(string site)
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(tenant.Behind);

        var toMicrosoft = await BrowserAt(api, site).GetAsync("/api/sign-in");

        Assert.Equal(HttpStatusCode.Redirect, toMicrosoft.StatusCode);
        var location = toMicrosoft.Headers.Location!;
        Assert.Equal(FakeExternalId.AuthorizeEndpoint, location.GetLeftPart(UriPartial.Path));
        var asked = QueryHelpers.ParseQuery(location.Query);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["client_id"] = FakeExternalId.ClientId,
                ["response_type"] = "code",
                ["prompt"] = "login",
                ["code_challenge_method"] = "S256",
                ["scope"] = "openid profile email",
                ["redirect_uri"] = $"{site}/api/signin-oidc",
            },
            asked.Where(pair => pair.Key is "client_id" or "response_type" or "prompt" or "code_challenge_method" or "scope" or "redirect_uri")
                .ToDictionary(pair => pair.Key, pair => pair.Value.ToString()));
        // The framework leaves response_mode out when it is query, which is the default for a code, so the answer
        // comes in the query unless the request names another mode.
        Assert.Equal("query", asked.TryGetValue("response_mode", out var mode) ? mode.ToString() : "query");
        Assert.DoesNotContain(FakeExternalId.Secret, location.OriginalString);

        // The correlation and nonce cookies are Lax and not Secure on http, or Chromium drops them on
        // http://localhost and every sign-in fails its correlation check.
        var cookies = toMicrosoft.Headers.GetValues("Set-Cookie").ToList();
        Assert.Equal(2, cookies.Count);
        Assert.All(cookies, cookie =>
        {
            Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("secure", cookie, StringComparison.OrdinalIgnoreCase);
        });
    }

    // The two claims the Person is made from. A claim the token lacks, or leaves blank, signs nobody in, and the
    // log says which, so the owner can tell what the registration stopped sending.
    [Theory]
    [InlineData(null, Email, "oid")]
    [InlineData("  ", Email, "oid")]
    [InlineData(Oid, null, "email")]
    [InlineData(Oid, "", "email")]
    public async Task A_token_without_an_object_id_or_an_address_signs_nobody_in_and_the_log_names_the_claim(
        string? oid, string? email, string missing)
    {
        var tenant = new FakeExternalId();
        var log = new CapturedLog();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.ConfigureTestServices(services => services.AddSingleton<ILoggerProvider>(log));
        });
        var browser = BrowserAt(api);

        var back = await tenant.SignInAsync(browser, oid, email);

        Assert.Equal((HttpStatusCode.Redirect, "/"), Went(back));
        Assert.Null(SiteCookie(back));
        Assert.Equal(HttpStatusCode.Unauthorized, (await browser.GetAsync("/api/saves")).StatusCode);
        var warning = Assert.Single(log.Entries, entry => entry.Category == typeof(ExternalIdSignIn).FullName);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Contains($"no {missing} claim", warning.Message);
        Assert.All(log.Entries, entry => Assert.DoesNotContain(Email, entry.Message));
    }

    public enum Failure { CorrelationCookieGone, CancelledAtMicrosoft, SecretRefused }

    // Every way a sign-in can fail ends on the forge page with no cookie, and the log says why: an expired secret
    // looks the same as a cancel from the door. The log never holds the client secret.
    [Theory]
    [InlineData(Failure.CorrelationCookieGone, "Correlation failed")]
    [InlineData(Failure.CancelledAtMicrosoft, "access_denied")]
    [InlineData(Failure.SecretRefused, "AADSTS7000215")]
    public async Task A_sign_in_that_fails_at_Microsoft_or_on_the_way_back_ends_on_the_forge_page_and_the_log_says_why(
        Failure failure, string reason)
    {
        var tenant = new FakeExternalId();
        var log = new CapturedLog();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.ConfigureTestServices(services => services.AddSingleton<ILoggerProvider>(log));
        });
        if (failure == Failure.SecretRefused)
            tenant.AcceptedSecret = "the-secret-Microsoft-holds";
        var browser = BrowserAt(api);
        var toMicrosoft = (await browser.GetAsync("/api/sign-in")).Headers.Location!;
        var comesBack = failure == Failure.CancelledAtMicrosoft ? FakeExternalId.Cancel(toMicrosoft) : tenant.Approve(toMicrosoft, Oid, Email);
        // A browser that lost its cookies on the way, as one does after fifteen minutes at Microsoft's page.
        var returning = failure == Failure.CorrelationCookieGone ? BrowserAt(api) : browser;

        var back = await returning.GetAsync(comesBack);

        Assert.Equal((HttpStatusCode.Redirect, "/"), Went(back));
        Assert.Null(SiteCookie(back));
        Assert.Equal(HttpStatusCode.Unauthorized, (await returning.GetAsync("/api/saves")).StatusCode);
        var warning = Assert.Single(log.Entries, entry => entry.Category == typeof(ExternalIdSignIn).FullName);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Contains(reason, warning.Message);
        Assert.All(log.Entries, entry =>
        {
            Assert.DoesNotContain(FakeExternalId.Secret, entry.Message);
            Assert.DoesNotContain(FakeExternalId.Secret, entry.Exception?.ToString() ?? "");
        });
    }

    // The refusal names the setting and never a value: a blank one has none to name.
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void External_ID_refuses_to_start_without_its_client_secret_and_names_the_setting(string secret)
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.UseSetting(ForgeSettings.ExternalIdSecret, secret);
        });

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains(ForgeSettings.ExternalIdSecret, refusal.Message);
    }

    // The stand-in's form is not the sign-in here: its POST is not mapped, so no name is a person, and its GET
    // is the way to Microsoft.
    [Fact]
    public async Task With_External_ID_the_stand_in_form_is_not_there_and_no_name_signs_anyone_in()
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(tenant.Behind);
        var browser = BrowserAt(api);

        var posted = await browser.PostAsync("/api/sign-in", ApiHost.Named("local"));

        Assert.Null(SiteCookie(posted));
        Assert.Equal(HttpStatusCode.Unauthorized, (await browser.GetAsync("/api/saves")).StatusCode);
        var toMicrosoft = await browser.GetAsync("/api/sign-in");
        Assert.Equal((HttpStatusCode.Redirect, FakeExternalId.AuthorizeEndpoint), (toMicrosoft.StatusCode, toMicrosoft.Headers.Location!.GetLeftPart(UriPartial.Path)));
    }

    // The second lock, for the stand-in model: with External ID the model is the only stand-in left, and the
    // deployed site never runs it. The next test is the other half, so together they pin "refuse if either".
    [Fact]
    public void External_ID_on_the_stand_in_model_refuses_to_start_in_Azure_Container_Apps()
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.UseSetting(ForgeSettings.ContainerApp, "npcforge-api");
        });

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains(ForgeSettings.ContainerApp, refusal.Message);
        Assert.Contains("the stand-in model", refusal.Message);
    }

    // Row 9's configuration: External ID and a paid model in Container Apps. Both prices are set, or the API would
    // stop on the missing prices first, and the offline stop is the second stop, so a lost lock still reaches no
    // paid model. No forge route is called (lesson 004).
    [Fact]
    public async Task External_ID_on_a_paid_model_starts_in_Azure_Container_Apps()
    {
        var tenant = new FakeExternalId();
        using var api = new ApiHost(builder =>
        {
            tenant.Behind(builder);
            builder.UseSetting(ForgeSettings.ContainerApp, "npcforge-api");
            builder.UseSetting(ForgeSettings.Provider, "openai");
            builder.UseSetting(ForgeSettings.InputPrice, "0.10");
            builder.UseSetting(ForgeSettings.OutputPrice, "0.50");
            builder.UseSetting(ModelClients.OfflineVariable, "1");
        });

        var answer = await api.SignedOut().GetAsync("/api/saves");

        Assert.Equal((HttpStatusCode.Unauthorized, "application/problem+json"), (answer.StatusCode, answer.Content.Headers.ContentType?.MediaType));
    }
}
