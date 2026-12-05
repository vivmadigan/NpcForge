# A test that fixes the API's clock dates the sign-in cookie too, and its client drops the cookie by the real date

- **Status:** active
- **Date:** 2026-12-05
- **Applies to:** `NpcForge.Tests/MonthlyCapTests.cs`, `NpcForge.Api/Program.cs`, any test that puts its own `TimeProvider` in the API · tags: tests, api, clock, cookie, sign-in

## Symptom

The monthly caps' API tests passed on the day they were written, on a fixed clock of 30 November 2026. The
review moved that clock back ten days, and four of the six failed when they signed in, with `Expected: OK
Actual: Unauthorized`. The two that passed sign nobody in. Unchanged, the same four would fail from
14 December 2026 at 12:00 UTC, on every machine and on GitHub.

## What did not work

- **Trusting the green run on the day.** A fixed date in the past passes until the real date catches up
  with it, so nothing on the day shows the fault.
- **Reading the shared clock as a feature.** `Program.cs` registers one `TimeProvider` before
  `AddAuthentication`, which then adds none of its own, so the cookie's handler reads the same clock as the
  caps. Its comment said that a test which fixes the month fixes the sign-in's too. That holds on the server,
  which checks the cookie's ticket on the fixed clock and never objects. It does not hold for the client.

## What worked

The test gives the cookie's handler the real clock back, beside its fixed one:

```csharp
services.Configure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme,
    options => options.TimeProvider = TimeProvider.System);
```

With the clock ten days back, all six pass with that line and four fail without it. The review also moved
the clock 97 days back, past data protection's 90-day key life, with the line in: only the assertions about
the month failed, and no sign-in did. So the cookie is the only part of the sign-in that needs the real clock.

## Why it works here

The handler stamps a persistent cookie's `Expires` from its own clock plus 14 days. The test's `HttpClient`
keeps its cookies in a `CookieContainer`, which judges `Expires` by the real clock and drops an expired cookie
before it sends the request. Only the client is on the real clock, so only the cookie needs it.

## How to tell it is happening again

A test on a fixed clock that passed before now gets a 401 on its first call after it signs in. The tests that
fail are exactly the ones that sign in, and moving the fixed date nearer today makes them pass.
