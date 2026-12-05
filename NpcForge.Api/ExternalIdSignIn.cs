using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;                  // AuthenticationBuilder, AuthenticationProperties
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;      // OpenIdConnectResponseType

namespace NpcForge.Api;

// Friends sign in through the owner's Microsoft Entra External ID tenant, and the API does the OpenID Connect
// sign-in, so the browser holds the site's own cookie and never a token (ADR-021, decision 3). The ids below are
// the tenant's and its app registration's, set up by the owner on 2026-12-05. Neither is a secret: Microsoft shows
// both to anyone who opens its sign-in page. The deployed site uses the same two. Only the client secret is a
// secret, and it is a setting (ForgeSettings.ExternalIdSecret).
internal static class ExternalIdSignIn
{
    // The value of ForgeSettings.SignIn that picks it.
    public const string Name = "external-id";

    // The metadata is at this address plus /.well-known/openid-configuration. Its issuer names the tenant id's
    // host and not npcforge's, and the handler checks tokens against the metadata's issuer, so that is right.
    public const string Authority = "https://npcforge.ciamlogin.com/98a45ac9-5888-4972-8e73-b50b0dd6fc27/v2.0";

    public const string ClientId = "b643be55-25e3-4b79-a7e4-1dc0c29f4f50";

    // The path of the registration's one redirect URI, http://localhost:5173/api/signin-oidc. Under /api, so the
    // dev server forwards it. Microsoft ignores a localhost URI's port, so the AppHost's port matches too.
    public const string CallbackPath = "/api/signin-oidc";

    // Adds the OpenID Connect scheme beside the cookie. The cookie stays the default scheme and the default
    // challenge, so a call with no cookie is still a 401 problem and never a redirect to Microsoft; only
    // GET /api/sign-in challenges this scheme. Refuses to start without the client secret, naming the setting
    // and never a value.
    public static void Add(AuthenticationBuilder authentication, IConfiguration settings)
    {
        var secret = settings[ForgeSettings.ExternalIdSecret];
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException(
                $"{ForgeSettings.ExternalIdSecret} is not set. {Name} redeems Microsoft's code with it. On the owner's "
                + "machine it is in the API's user secrets, which the API reads only in Development.");

        authentication.AddOpenIdConnect(options =>
        {
            options.Authority = Authority;
            options.ClientId = ClientId;
            options.ClientSecret = secret;
            options.CallbackPath = CallbackPath;

            // PKCE is on for the code flow by default.
            options.ResponseType = OpenIdConnectResponseType.Code;

            // The code comes back in the query, so the callback is a top-level GET and Lax cookies reach it. The
            // framework's form_post needs SameSite=None, so Secure, which only Chromium takes on http://localhost.
            // SameAsRequest keeps the cookies Secure on the https site the deploy will be.
            options.ResponseMode = OpenIdConnectResponseMode.Query;
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.NonceCookie.SameSite = SameSiteMode.Lax;
            options.NonceCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

            // Signing out ends the site's cookie and not Microsoft's session, so every sign-in asks for the
            // password: "sign in with another address" works, and the next person on a shared device types their own.
            options.Prompt = "login";

            // openid and profile are there already, and profile brings oid.
            options.Scope.Add("email");

            // oid and email keep Microsoft's names, which TokenValidated reads. No token is kept anywhere: the
            // browser holds the site's cookie and nothing of Microsoft's.
            options.MapInboundClaims = false;
            options.SaveTokens = false;

            // The handler would answer Microsoft's sign-out paths, and a GET to one signs a friend out. The site
            // does not use Microsoft's sign-out, so both are off and fall to the 401 every unmapped path gets.
            options.RemoteSignOutPath = default;
            options.SignedOutCallbackPath = default;

            options.Events.OnTokenValidated = TokenValidated;
            options.Events.OnRemoteFailure = RemoteFailure;
        });
    }

    // GET /api/sign-in, where the door's SIGN IN leads: off to Microsoft, then back to the forge page. Always
    // "/" and never an address the request names, so nothing can redirect a friend off the site.
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/sign-in", () => Results.Challenge(
            new AuthenticationProperties { RedirectUri = "/" },
            [OpenIdConnectDefaults.AuthenticationScheme])).AllowAnonymous();

    // The token's oid and email become the Person the cookie holds, and nothing else of the token is kept. A token
    // without either fails the sign-in, naming the claim, so the owner can tell which one the registration stopped
    // sending. Never a claim's value: an address is the friend's. No fallback to sub, because the shelf a person's
    // saves are on is named by the id, and two ids for one person would be two shelves.
    private static Task TokenValidated(TokenValidatedContext validated)
    {
        var token = validated.Principal!;
        if (Claim(token, "oid") is not { } oid)
            validated.Fail("The ID token has no oid claim.");
        else if (Claim(token, "email") is not { } email)
            validated.Fail("The ID token has no email claim.");
        else
            validated.Principal = new Person(oid, email).AsPrincipal();
        return Task.CompletedTask;
    }

    private static string? Claim(ClaimsPrincipal token, string type) =>
        token.FindFirstValue(type) is { } value && !string.IsNullOrWhiteSpace(value) ? value : null;

    // Every way a sign-in can fail ends on the forge page, which shows what is true: the forge to someone already
    // signed in (Back, then a second sign-in), the door to anyone else. The reason goes to the log as a warning,
    // because an expired secret (AADSTS7000222) looks the same as a cancel from the door. Only the failure's
    // message is logged, never the request's query or form, which carry the code and the state.
    private static Task RemoteFailure(RemoteFailureContext failed)
    {
        failed.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(ExternalIdSignIn))
            .LogWarning("The External ID sign-in did not finish: {Reason}", failed.Failure?.Message);
        failed.Response.Redirect("/");
        failed.HandleResponse();
        return Task.CompletedTask;
    }
}
