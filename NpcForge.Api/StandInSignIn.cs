using System.Text;
using Microsoft.AspNetCore.Authentication;          // SignInAsync
using Microsoft.AspNetCore.Mvc;                     // FromForm

namespace NpcForge.Api;

// Stands in for External ID's own page and callback, so a free run and a free test can sign in (ADR-021,
// decision 3). It asks for a name and no password, so anyone can be anyone. Program's two locks keep it off
// the deployed site.
internal static class StandInSignIn
{
    // The value of ForgeSettings.SignIn that picks it.
    public const string Name = "stand-in";

    // The box starts as "local", the one person everyone was before there was a sign-in, so the saves made
    // then are one click away.
    private const string Form = """
        <!doctype html>
        <html lang="en">
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>Sign in</title>
        <p>This is the stand-in sign-in. It takes any name, and no password.</p>
        <form method="post" action="/api/sign-in">
          <label>Name <input name="name" value="local"></label>
          <button>SIGN IN</button>
        </form>
        </html>
        """;

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/sign-in", Ask).AllowAnonymous();

        // No antiforgery: a forged sign-in here only makes somebody a name that anyone can be.
        app.MapPost("/api/sign-in", async ([FromForm] string? name, HttpContext http) =>
        {
            // Lower-cased, because a phone capitalises the first letter and "Local" must not be a second shelf.
            name = name?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(name))
                return Ask();

            await http.SignInAsync(new Person(name, $"{name}@example.com").AsPrincipal());

            // Always the forge page and never an address the request names, so nothing can redirect a friend
            // off the site.
            return Results.Redirect("/");
        }).AllowAnonymous().DisableAntiforgery();
    }

    private static IResult Ask() => Results.Text(Form, "text/html", Encoding.UTF8);
}
