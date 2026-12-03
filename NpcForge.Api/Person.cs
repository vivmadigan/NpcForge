using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace NpcForge.Api;

// Who is asking (ADR-021, decision 3). `Id` is what a person's saves, interviews and drafts are kept under.
// `Email` is what the invite list holds. The cookie carries both as claims, and only this type knows which.
public sealed record Person(string Id, string Email)
{
    public ClaimsPrincipal AsPrincipal() => new(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, Id), new Claim(ClaimTypes.Email, Email)], CookieAuthenticationDefaults.AuthenticationScheme));

    // Null when nobody is signed in.
    public static Person? Of(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) is { } id && user.FindFirstValue(ClaimTypes.Email) is { } email
            ? new Person(id, email)
            : null;
}
