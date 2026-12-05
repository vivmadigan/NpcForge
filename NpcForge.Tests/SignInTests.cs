using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;                 // UseSetting
using Microsoft.AspNetCore.Routing;                 // EndpointDataSource
using Microsoft.AspNetCore.Routing.Patterns;        // RoutePatternLiteralPart
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NpcForge.Api;
using static NpcForge.Tests.ForgeApiTests;          // Start, AnswerEverything, Roll, Ok, Text and Scene

namespace NpcForge.Tests;

// ADR-021, decisions 3 and 9: who may ask, run in-process (ApiHost), all in the fast part. ApiHost invites
// local@example.com and friend@example.com. Every other name the stand-in sign-in takes is a stranger's.
public class SignInTests
{
    // Read off the host, so a route somebody adds is walked without a word here. The sign-in's own three are
    // left out by their paths and never by the AllowAnonymous on them, which would let a route exempt itself.
    private static List<string> ClosedRoutes(ApiHost api) =>
        [.. from endpoint in api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            let path = string.Concat(endpoint.RoutePattern.PathSegments.Select(segment =>
                "/" + string.Concat(segment.Parts.Select(part => part is RoutePatternLiteralPart literal ? literal.Content : "1"))))
            where path is not ("/api/sign-in" or "/api/sign-out")
            from method in endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["GET"]
            select $"{method} {path}"];

    private static async Task EveryRouteAnswers(HttpStatusCode expected, ApiHost api, HttpClient client)
    {
        var routes = ClosedRoutes(api);
        // The control: the walk found the routes there are.
        Assert.Superset(
            new HashSet<string>
            {
                "GET /api/saves", "GET /api/saves/1", "POST /api/interviews", "POST /api/interviews/1/answers",
                "POST /api/interviews/1/characters", "PUT /api/drafts/1/save",
            },
            routes.ToHashSet());

        // The rest match no route. The last two are the paths the OpenID Connect handler answers by default.
        await Assert.AllAsync([.. routes, "GET /api/nothing", "GET /", "GET /signout-oidc", "GET /signout-callback-oidc"], async route =>
        {
            var words = route.Split(' ');
            var answer = await client.SendAsync(new HttpRequestMessage(new HttpMethod(words[0]), words[1]));
            Assert.Equal((expected, "application/problem+json"), (answer.StatusCode, answer.Content.Headers.ContentType?.MediaType));
        });
    }

    // On both sign-ins, so External ID's scheme, added beside the cookie, is never the default challenge: no route
    // sends someone who is not signed in to Microsoft, whatever its path.
    [Theory]
    [InlineData(StandInSignIn.Name)]
    [InlineData(ExternalIdSignIn.Name)]
    public async Task Every_route_and_every_path_with_no_route_is_a_401_problem_to_someone_not_signed_in(string signIn)
    {
        using var api = new ApiHost(builder =>
        {
            if (signIn == ExternalIdSignIn.Name)
                new FakeExternalId().Behind(builder);
        });

        await EveryRouteAnswers(HttpStatusCode.Unauthorized, api, api.SignedOut());
    }

    [Fact]
    public async Task Every_route_and_every_path_with_no_route_is_a_403_problem_to_a_stranger()
    {
        using var api = new ApiHost();

        await EveryRouteAnswers(HttpStatusCode.Forbidden, api, await api.SignedInAsync("stranger"));
    }

    // The control is the invited person's own interview and save, on the same host.
    [Fact]
    public async Task A_stranger_is_told_their_address_is_not_invited_and_calls_no_model_and_saves_nothing()
    {
        var log = new RequestLog(new StandInChatClient());
        using var api = new ApiHost(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(new ModelChoice("stand-in", "stand-in-model", () => log))));
        var local = await api.SignedInAsync();
        var confirm = await AnswerEverything(local, await Start(local));
        var draft = Text(await Roll(local, Text(confirm, "interview")!), "draft");
        var called = log.Requests.Count;
        Assert.NotEqual(0, called);
        var stranger = await api.SignedInAsync("stranger");

        HttpResponseMessage[] answers =
        [
            await stranger.PostAsJsonAsync("/api/interviews", new { scene = Scene }),
            await stranger.PutAsync($"/api/drafts/{draft}/save", null),
        ];

        foreach (var answer in answers)
        {
            Assert.Equal(HttpStatusCode.Forbidden, answer.StatusCode);
            var problem = await answer.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("stranger@example.com is not on the invite list.", Text(problem, "detail"));
        }
        Assert.Equal(called, log.Requests.Count);
        Assert.Empty(await api.SavesOf("stranger").ListAsync(CancellationToken.None));
        await Ok(await local.PutAsync($"/api/drafts/{draft}/save", null));
        Assert.Single(await api.Saves.ListAsync(CancellationToken.None));
    }

    [Theory]
    [InlineData("friend@example.com, Local@EXAMPLE.com", HttpStatusCode.OK)]
    [InlineData("friend@example.com", HttpStatusCode.Forbidden)]
    [InlineData("not-local@example.com,local@example.com.au", HttpStatusCode.Forbidden)]
    [InlineData("", HttpStatusCode.Forbidden)]
    [InlineData(" , ", HttpStatusCode.Forbidden)]
    public async Task The_list_is_whole_addresses_between_commas_in_any_case_and_a_blank_one_invites_nobody(
        string list, HttpStatusCode expected)
    {
        using var api = new ApiHost(builder => builder.UseSetting(ForgeSettings.Invited, list));

        var answer = await (await api.SignedInAsync()).GetAsync("/api/saves");

        Assert.Equal(expected, answer.StatusCode);
    }

    // A host here would read the shell's own list, so this one is asked directly.
    [Fact]
    public void A_missing_list_invites_nobody()
    {
        var list = new InviteList(new ConfigurationBuilder().Build());

        Assert.False(list.Holds("local@example.com"));
        Assert.False(list.Holds(""));
    }

    // The list is checked on every request, so the sign-in made before the change is no way round it.
    [Fact]
    public async Task An_address_taken_off_the_list_is_locked_out_at_its_next_request()
    {
        using var api = new ApiHost();
        var friend = await api.SignedInAsync("friend");
        Assert.Equal(HttpStatusCode.OK, (await friend.GetAsync("/api/saves")).StatusCode);

        api.Services.GetRequiredService<IConfiguration>()[ForgeSettings.Invited] = "local@example.com";

        Assert.Equal(HttpStatusCode.Forbidden, (await friend.GetAsync("/api/saves")).StatusCode);
    }

    // A phone capitalises the first letter, and "Local" must not be a second shelf.
    [Fact]
    public async Task One_name_is_one_person_whatever_its_case_and_the_spaces_round_it()
    {
        using var api = new ApiHost();
        api.Saves.Put(1, new SavedCharacter(JsonSerializer.SerializeToElement(new { setting = "a tiny bakery" }), null, "A sheet."));

        var answer = await (await api.SignedInAsync(" LOCAL ")).GetAsync("/api/saves/1");

        Assert.Equal("A sheet.", Text(await Ok(answer), "sheet"));
    }

    // The sign-in's own routes are open, or nobody could reach them. A blank name is nobody, so the form comes
    // again and no cookie with it.
    [Fact]
    public async Task The_form_is_open_and_a_blank_name_gets_it_again_and_signs_nobody_in()
    {
        using var api = new ApiHost();
        var client = api.SignedOut();

        foreach (var answer in new[] { await client.GetAsync("/api/sign-in"), await client.PostAsync("/api/sign-in", ApiHost.Named("  ")) })
        {
            Assert.Equal((HttpStatusCode.OK, "text/html"), (answer.StatusCode, answer.Content.Headers.ContentType?.MediaType));
            Assert.Contains("name=\"name\"", await answer.Content.ReadAsStringAsync());
            Assert.False(answer.Headers.Contains("Set-Cookie"));
        }
    }

    // HttpOnly: no script reads it. SameSite=Lax: no other site's write carries it. An expiry: closing the
    // browser signs nobody out. Its name is its own, because every port of localhost shares one jar.
    [Fact]
    public async Task Signing_in_goes_to_the_forge_page_with_a_cookie_that_is_HttpOnly_Lax_and_persistent()
    {
        using var api = new ApiHost();

        var answer = await api.SignedOut().PostAsync("/api/sign-in", ApiHost.Named("local"));

        Assert.Equal((HttpStatusCode.Redirect, "/"), (answer.StatusCode, answer.Headers.Location?.OriginalString));
        var cookie = Assert.Single(answer.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("npcforge=", cookie);
        var attributes = cookie.Split("; ")[1..];
        Assert.Contains("httponly", attributes);
        Assert.Contains("samesite=lax", attributes);
        Assert.Contains(attributes, attribute => attribute.StartsWith("expires="));
    }

    [Fact]
    public async Task Signing_out_clears_the_cookie_and_the_next_request_is_a_401()
    {
        using var api = new ApiHost();
        var client = await api.SignedInAsync();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/saves")).StatusCode);

        var answer = await client.PostAsync("/api/sign-out", null);

        Assert.Equal((HttpStatusCode.Redirect, "/"), (answer.StatusCode, answer.Headers.Location?.OriginalString));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/saves")).StatusCode);
    }

    // The four refusals to start. Each is asked for what only its own message says, so none can pass on
    // another's. A blank sign-in is how the missing one is reached from here: a missing one would read the
    // shell's own.
    [Theory]
    [InlineData("")]
    [InlineData("entra")]
    public void Without_a_sign_in_the_API_has_it_refuses_to_start_and_names_the_setting(string signIn)
    {
        using var api = new ApiHost(builder => builder.UseSetting(ForgeSettings.SignIn, signIn));

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains($"{ForgeSettings.SignIn} is \"{signIn}\"", refusal.Message);
    }

    // The offline stop is the second one, so a lost lock still reaches no paid model. Both prices are set, or
    // the API would stop on the missing prices first and this would not reach the lock (lesson 004).
    [Theory]
    [InlineData("openai")]
    [InlineData("anthropic")]
    public void The_stand_in_sign_in_refuses_to_start_with_a_paid_model(string provider)
    {
        using var api = new ApiHost(builder =>
        {
            builder.UseSetting(ForgeSettings.Provider, provider);
            builder.UseSetting(ForgeSettings.InputPrice, "0.10");
            builder.UseSetting(ForgeSettings.OutputPrice, "0.50");
            builder.UseSetting(ModelClients.OfflineVariable, "1");
        });

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains($"{ForgeSettings.Provider} is \"{provider}\", a paid model", refusal.Message);
    }

    // ADR-021, decision 4: the API refuses to start on a paid model without its prices. It is read before the
    // sign-in is asked for, so the refusal is the prices' and not the lock's, and the offline stop is the second
    // stop here too: nothing paid is built.
    [Theory]
    [InlineData("openai")]
    [InlineData("anthropic")]
    public void The_API_refuses_to_start_with_a_paid_model_and_no_prices(string provider)
    {
        using var api = new ApiHost(builder =>
        {
            builder.UseSetting(ForgeSettings.Provider, provider);
            builder.UseSetting(ModelClients.OfflineVariable, "1");
        });

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains(ForgeSettings.InputPrice, refusal.Message);
        Assert.Contains(ForgeSettings.OutputPrice, refusal.Message);
    }

    [Fact]
    public void Neither_stand_in_starts_in_Azure_Container_Apps()
    {
        using var api = new ApiHost(builder => builder.UseSetting(ForgeSettings.ContainerApp, "npcforge-api"));

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains(ForgeSettings.ContainerApp, refusal.Message);
        Assert.Contains("the stand-in sign-in", refusal.Message);
    }
}
