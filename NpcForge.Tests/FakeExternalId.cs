using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.AspNetCore.WebUtilities;            // QueryHelpers, WebEncoders
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;              // StringValues
using Microsoft.IdentityModel.JsonWebTokens;        // JsonWebTokenHandler
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using NpcForge.Api;

namespace NpcForge.Tests;

// Stands in for Microsoft's External ID in the test's process, so a test of the sign-in reaches no network and
// types no password (ADR-021, decision 3). Every address it holds is under https://external-id.test, so a bug
// that challenged the wrong scheme would redirect there and go nowhere. The API is pointed at it by a static
// configuration set through the options, so no metadata for the real tenant is ever built, and the fake is the API's
// backchannel, so it answers the token endpoint itself. It redeems a code as Microsoft does: only with the client
// secret, a verifier whose S256 is the challenge, and the redirect_uri the code was asked for, and the token it
// returns is signed with a key of its own and carries the nonce from the request.
internal sealed class FakeExternalId : HttpMessageHandler
{
    // The one the API is given. The fake accepts another when a test changes AcceptedSecret, as when the tenant's
    // secret has expired.
    public const string Secret = "the-tests-own-secret";

    // The registration the fake knows. A client id the API sent that is not this one is Microsoft's "application not
    // found", so a wrong id stops the sign-in here as it would at the tenant.
    public const string ClientId = "b643be55-25e3-4b79-a7e4-1dc0c29f4f50";

    // The ID token's sub, which is not its oid: the pairwise id of this registration, as Microsoft's is.
    public const string Subject = "the-subject-and-not-the-object-id";

    public const string AuthorizeEndpoint = "https://external-id.test/authorize";
    private const string TokenEndpoint = "https://external-id.test/token";
    private const string Issuer = "https://external-id.test/tenant/v2.0";

    private readonly RsaSecurityKey _key = new(RSA.Create(2048)) { KeyId = "the-tests-key" };
    private readonly ConcurrentDictionary<string, Granted> _codes = new();

    public string AcceptedSecret { get; set; } = Secret;

    // What the person typed at Microsoft's page, kept for the token endpoint to sign.
    private sealed record Granted(string Nonce, string CodeChallenge, string RedirectUri, string? Oid, string? Email);

    // The API signing people in through External ID, with the secret, and the fake in place of the tenant. Services
    // are changed in the test host and never the API's own, so the API's wiring is what runs.
    public void Behind(IWebHostBuilder builder)
    {
        builder.UseSetting(ForgeSettings.SignIn, ExternalIdSignIn.Name);
        builder.UseSetting(ForgeSettings.ExternalIdSecret, Secret);
        builder.ConfigureTestServices(services => services.Configure<OpenIdConnectOptions>(
            OpenIdConnectDefaults.AuthenticationScheme,
            options =>
            {
                options.Configuration = new OpenIdConnectConfiguration
                {
                    Issuer = Issuer,
                    AuthorizationEndpoint = AuthorizeEndpoint,
                    TokenEndpoint = TokenEndpoint,
                    SigningKeys = { _key },
                };
                options.BackchannelHttpHandler = this;
            }));
    }

    // The browser's side of a sign-in: ask the API, go where it says, type the right password, and come back with
    // a code. Answers the API's reply to the callback.
    public async Task<HttpResponseMessage> SignInAsync(HttpClient browser, string? oid, string? email)
    {
        var toMicrosoft = await browser.GetAsync("/api/sign-in");
        return await browser.GetAsync(Approve(toMicrosoft.Headers.Location!, oid, email));
    }

    // Microsoft's page when the right password is typed: a code for the person, and the callback to send the
    // browser to. A claim that is null is a claim the token does not carry.
    public Uri Approve(Uri authorize, string? oid, string? email)
    {
        var asked = QueryHelpers.ParseQuery(authorize.Query);
        var code = Guid.NewGuid().ToString("N");
        _codes[code] = new Granted(asked["nonce"].ToString(), asked["code_challenge"].ToString(), asked["redirect_uri"].ToString(), oid, email);
        return Callback(asked, ("code", code));
    }

    // Microsoft's page when the person cancels: the error and the state, and no code.
    public static Uri Cancel(Uri authorize) =>
        Callback(QueryHelpers.ParseQuery(authorize.Query), ("error", "access_denied"), ("error_description", "AADSTS65004: The user declined to consent."));

    // Microsoft hands the state back as it was sent, with the answer, to the redirect_uri it was asked for.
    private static Uri Callback(Dictionary<string, StringValues> asked, params (string Name, string Value)[] answer)
    {
        var query = answer.ToDictionary(pair => pair.Name, pair => (string?)pair.Value);
        query["state"] = asked["state"].ToString();
        return new Uri(QueryHelpers.AddQueryString(asked["redirect_uri"].ToString(), query));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Post || request.RequestUri?.AbsoluteUri != TokenEndpoint)
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        var form = QueryHelpers.ParseQuery(await request.Content!.ReadAsStringAsync(cancellationToken));
        string Sent(string name) => form[name].ToString();

        if (Sent("client_id") != ClientId)
            return Refused("invalid_client", $"AADSTS700016: Application with identifier '{Sent("client_id")}' was not found in the directory.");
        if (Sent("client_secret") != AcceptedSecret)
            return Refused("invalid_client", "AADSTS7000215: Invalid client secret provided. Ensure the secret being sent in the request is the client secret value.");
        if (!_codes.TryRemove(Sent("code"), out var granted))
            return Refused("invalid_grant", "AADSTS54005: OAuth2 Authorization code was already redeemed, please retry with a new valid code.");
        if (Sent("redirect_uri") != granted.RedirectUri)
            return Refused("invalid_grant", "AADSTS50011: The redirect URI specified in the request does not match the one the code was asked for.");
        if (WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.ASCII.GetBytes(Sent("code_verifier")))) != granted.CodeChallenge)
            return Refused("invalid_grant", "AADSTS501481: The Code_Verifier does not match the code_challenge supplied in the authorization request.");

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Dictionary<string, object>
                {
                    ["token_type"] = "Bearer",
                    ["expires_in"] = 3599,
                    ["access_token"] = "an-access-token-the-site-never-keeps",
                    ["id_token"] = IdToken(granted),
                }),
                Encoding.UTF8, "application/json"),
        };
    }

    private string IdToken(Granted granted)
    {
        var now = DateTime.UtcNow;
        var claims = new Dictionary<string, object> { ["nonce"] = granted.Nonce, ["sub"] = Subject };
        if (granted.Oid is { } oid)
            claims["oid"] = oid;
        if (granted.Email is { } email)
            claims["email"] = email;

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = ClientId,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddHours(1),
            Claims = claims,
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.RsaSha256),
        });
    }

    private static HttpResponseMessage Refused(string error, string description) =>
        new(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { error, error_description = description }), Encoding.UTF8, "application/json"),
        };
}
