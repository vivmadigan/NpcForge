using System.Diagnostics;                           // UnreachableException
using Microsoft.AspNetCore.Authentication;          // SignOutAsync
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;           // AuthorizationPolicyBuilder
using Microsoft.AspNetCore.DataProtection;          // SetApplicationName
using Microsoft.EntityFrameworkCore;
using NpcForge;
using NpcForge.Api;

var builder = WebApplication.CreateBuilder(args);

// The site's database (ADR-021, decision 2), under the name the AppHost's WithReference gives it. A missing or
// blank value refuses to start and names the setting, so a run never saves into a database nobody chose.
var database = builder.Configuration.GetConnectionString("npcforge");
if (string.IsNullOrWhiteSpace(database))
    throw new InvalidOperationException(
        "ConnectionStrings:npcforge is not set. The API keeps the saves in the Postgres database it names, and never in "
        + "a default one. The AppHost sets it. Outside the AppHost, set the variable ConnectionStrings__npcforge.");

// No retrying execution strategy: a save whose commit's answer was lost would be sent again and kept twice.
builder.Services.AddDbContextFactory<SiteDb>(options => options.UseNpgsql(database));

// Before AddDataProtection and AddAuthentication, because either brings a hosted service that loads the cookie's
// keys. Hosted services start in the order they are registered, and in the other order the load asks a new
// database for the keys before their table is there, and logs errors.
builder.Services.AddHostedService<SiteDbMigration>();

// EF's SQL lines are off, so the interviews' lines stay readable, and off at Error too: on a first start EF
// asks for a database and a history table that are not there yet and logs each answer as an error. A real
// fault is thrown as well, and the host logs that.
builder.Logging.AddFilter(DbLoggerCategory.Database.Name, LogLevel.None);

// The host's request lines print each address with its query, and External ID's callback carries the code and
// the state there, so they are off below Warning (ADR-021, decision 3).
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);

// The model the forge calls. The seed fixes the dice of every interview, as --seed does the console's.
var model = ModelChoice.From(builder.Configuration);
builder.Services.AddSingleton(model);
var seed = builder.Configuration.GetValue<int?>(ForgeSettings.Seed);

// The monthly caps' limits (ADR-021, decision 4), read here, so a limit that is not an amount of dollars stops the
// API as it starts and not at the first interview.
var perPerson = ForgeSettings.Dollars(builder.Configuration, ForgeSettings.MonthlyCapPerPerson) ?? MonthlyCap.PerPersonByDefault;
var total = ForgeSettings.Dollars(builder.Configuration, ForgeSettings.MonthlyCapTotal) ?? MonthlyCap.TotalByDefault;

// The API's one clock, which the caps' month comes from. Before AddAuthentication, which only adds the system clock
// when none is there, so the cookie's handler reads this one too. A test that fixes the clock gives the cookie the
// real one back, or the cookie expires by a date the test's client judges by the real clock (lesson 024).
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddSingleton(services =>
{
    var chosen = services.GetRequiredService<ModelChoice>();

    // No prices, no cap: nothing the model answers costs anything, so no limit could be reached. Only the stand-in
    // may have no prices (ModelChoice.From), so no paid call goes uncapped.
    var cap = chosen.Prices is { } prices
        ? new MonthlyCap(prices, perPerson, total, services.GetRequiredService<IDbContextFactory<SiteDb>>(), services.GetRequiredService<TimeProvider>())
        : null;
    return new Forge(chosen, cap, seed, services.GetRequiredService<ILogger<Forge>>());
});

// The sign-in is named and never a default, so no run signs people in by a way nobody chose (ADR-021, decision 3).
var signIn = builder.Configuration[ForgeSettings.SignIn];
if (signIn is not (StandInSignIn.Name or ExternalIdSignIn.Name))
    throw new InvalidOperationException(
        $"{ForgeSettings.SignIn} is \"{signIn}\". The API signs people in by {StandInSignIn.Name} or {ExternalIdSignIn.Name}. "
        + "The AppHost sets it.");
var standInSignIn = signIn == StandInSignIn.Name;

// Two locks keep the stand-ins, on which anyone can be anyone, off the deployed site (ADR-021, decision 3). The
// first: the stand-in sign-in runs only with the stand-in model, and the deployed site always calls a paid one.
if (standInSignIn && !model.IsStandIn)
    throw new InvalidOperationException(
        $"{ForgeSettings.Provider} is \"{model.Provider}\", a paid model, and {ForgeSettings.SignIn} is {StandInSignIn.Name}, "
        + "on which anyone can sign in as anyone. That sign-in runs only with the stand-in model.");

// The second: neither stand-in runs in Azure Container Apps. External ID runs beside the stand-in model on the
// owner's machine and beside a paid one when deployed, so each stand-in is checked by itself.
if (!string.IsNullOrWhiteSpace(builder.Configuration[ForgeSettings.ContainerApp]) && (standInSignIn || model.IsStandIn))
    throw new InvalidOperationException(
        $"{ForgeSettings.ContainerApp} is set, so this is Azure Container Apps, where "
        + $"{(standInSignIn ? "the stand-in sign-in" : "the stand-in model")} never runs.");

// The keys that protect the cookie are in the database, so a restart signs nobody out (ADR-021, decision 2).
// The app has a name of its own, because the default is the folder it runs from and every checkout shares the
// one database. The keys are stored as they are, unencrypted, and the framework logs a warning when it makes one.
builder.Services.AddDataProtection().SetApplicationName("npcforge").PersistKeysToDbContext<SiteDb>();

// The cookie a sign-in leaves (ADR-021, decision 3). It has a name of its own, because the cookies of localhost
// are shared by every port, and the framework's name by every ASP.NET app. It is persistent, so closing the
// browser signs nobody out.
//
// What guards the writes: HttpOnly keeps the cookie from a page's script, and SameSite=Lax from a write that
// another site sends. A "site" ignores ports, and on Azure's default domain another tenant may count as the
// same one. The rest is JSON bodies, the preflight a PUT needs, and ids nobody can guess. A sign-out, or a
// sign-in on the stand-in, can still be forced, and does no harm.
//
// Not signed in is a 401 and not invited a 403, each a problem as every fault is. The framework's own events
// would answer some of these paths with a 302 to a page the site does not have.
var authentication = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "npcforge";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Events.OnSigningIn = signingIn =>
    {
        signingIn.Properties.IsPersistent = true;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToLogin = refused =>
        Problems.Of(StatusCodes.Status401Unauthorized, "Not signed in", "Sign in first.").ExecuteAsync(refused.HttpContext);
    // Only a cookie this API wrote gets as far as a 403, and that cookie holds a person.
    options.Events.OnRedirectToAccessDenied = refused =>
        Problems.Of(StatusCodes.Status403Forbidden, "Not invited",
            $"{Person.Of(refused.HttpContext.User)!.Email} is not on the invite list.").ExecuteAsync(refused.HttpContext);
});

// External ID's scheme sits beside the cookie and is never the default, so a call with no cookie stays a 401.
if (!standInSignIn)
    ExternalIdSignIn.Add(authentication, builder.Configuration);

// Who may ask, one rule for the whole API: a person, and on the list. A fallback policy holds for a route that
// says nothing and for a path no route matches, so a new route is closed until it says it is open.
var invited = new InviteList(builder.Configuration);
builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder()
    .RequireAssertion(asking => Person.Of(asking.User) is { } person && invited.Holds(person.Email))
    .Build());

// The person asking, and that person's store, for each request (ADR-021, decision 2). No route filters by
// person, because none is ever handed another person's saves.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped(services =>
    Person.Of(services.GetRequiredService<IHttpContextAccessor>().HttpContext!.User)
    ?? throw new UnreachableException("A route that takes a person is open to someone who is not signed in."));
builder.Services.AddScoped<ICharacterStore>(services => new PostgresCharacterStore(
    services.GetRequiredService<IDbContextFactory<SiteDb>>(), services.GetRequiredService<Person>().Id));

// Every tone the dice can roll needs a file in the skill folder, and so does every field a scene can
// leave out. A gap stops the API here, before an interview is paid for and not when a roll lands on it
// (ADR-009, ADR-010, ADR-019 decision 3), as the console stops before its interview.
ToneFiles.Require(Dice.Fields, [WriterInput.DefaultSkillDir]);
NotGivenFiles.Require(Dice.Fields, [WriterInput.DefaultSkillDir]);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// The only open routes. Signing out is the API's own, whoever signs people in. With External ID the stand-in's
// POST is never mapped, so no name signs anybody in.
if (standInSignIn)
    StandInSignIn.Map(app);
else
    ExternalIdSignIn.Map(app);
app.MapPost("/api/sign-out", async (HttpContext http) =>
{
    await http.SignOutAsync();
    return Results.Redirect("/");
}).AllowAnonymous();

// The name arrives joined, as the console's list joins it. NamedCharacter.Full stays the one place that
// does it (ADR-019, decision 3).
static string? Joined(CharacterName? name) => name is null ? null : new NamedCharacter(name.Syllables, name.Family).Full;

app.MapGet("/api/saves", async (ICharacterStore store, CancellationToken ct) =>
{
    var listed = await store.ListAsync(ct);
    return Results.Ok(listed.Select(row => new SaveRow(row.Number, Joined(row.Name), row.Occupation, row.Setting)));
});

// {number:int}: a path that is no int, or no int that fits, matches no route and is a plain 404, which
// the page reads as "no such save", as it did before there was an API.
app.MapGet("/api/saves/{number:int}", async (int number, ICharacterStore store, CancellationToken ct) =>
    await store.LoadAsync(number, ct) is { } saved
        ? Results.Ok(new SaveSheet(number, Joined(saved.Name), saved.Text))
        : Problems.Of(StatusCodes.Status404NotFound, "No such save", $"No save numbered {number}."));

// The forge's four routes. Each only hands its arguments to Forge, which holds every rule.
app.MapPost("/api/interviews", (SceneBody body, Person person, Forge forge, CancellationToken ct) =>
    forge.StartAsync(person, body.Scene, ct));

app.MapPost("/api/interviews/{id}/answers", (string id, AnswerBody body, Person person, Forge forge, CancellationToken ct) =>
    forge.AnswerAsync(person, id, body.Text, ct));

app.MapPost("/api/interviews/{id}/characters", (string id, Person person, Forge forge, CancellationToken ct) =>
    forge.RollAsync(person, id, ct));

app.MapPut("/api/drafts/{id}/save", (string id, Person person, Forge forge, ICharacterStore store) =>
    forge.SaveAsync(person, id, store));

app.Run();
