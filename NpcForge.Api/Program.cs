using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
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
builder.Services.AddHostedService<SiteDbMigration>();

// EF's SQL lines are off, so the interviews' lines stay readable, and off at Error too: on a first start EF
// asks for a database and a history table that are not there yet and logs each answer as an error. A real
// fault is thrown as well, and the host logs that.
builder.Logging.AddFilter(DbLoggerCategory.Database.Name, LogLevel.None);

// One person's store for each request (ADR-021, decision 2). Until sign-in (row 6) everyone is this one
// person, and the stand-in sign-in keeps the id, so the saves made here carry over.
builder.Services.AddScoped<ICharacterStore>(services =>
    new PostgresCharacterStore(services.GetRequiredService<IDbContextFactory<SiteDb>>(), "local"));

// The model the forge calls, from the console's own defaults so the site calls the model the console
// calls (ADR-019, decision 6). The seed fixes the dice of every interview, as --seed does the console's.
var provider = builder.Configuration[ForgeSettings.Provider] ?? ModelClients.DefaultProvider;
var model = builder.Configuration[ForgeSettings.Model] ?? ModelClients.DefaultModel;
var seed = builder.Configuration.GetValue<int?>(ForgeSettings.Seed);

// A provider the API cannot build stops it here, as a missing tone file does, and not at the first
// interview as a bare 500. Replay is the console's: it needs a recording, which the API has no setting for.
if (provider is not ("stand-in" or "openai" or "anthropic"))
    throw new InvalidOperationException(
        $"{ForgeSettings.Provider} is \"{provider}\". The API calls stand-in, openai or anthropic.");

// The stand-in is picked here, before ModelClients.Create, which knows no such provider, so the
// console's providers do not change (ADR-019, decision 7). Any other provider is the console's, built
// at the forge's first model call. The offline stop is read from configuration, which holds the
// environment too, so a test can set it with a setting and not on its own process.
builder.Services.AddSingleton(new ModelChoice(provider, model, provider == "stand-in"
    ? () => new StandInChatClient()
    : () => ModelClients.Create(provider, model, builder.Configuration,
        offline: builder.Configuration[ModelClients.OfflineVariable] == "1")));

builder.Services.AddSingleton(services => new Forge(
    services.GetRequiredService<ModelChoice>(), seed, services.GetRequiredService<ILogger<Forge>>()));

// Every tone the dice can roll needs a file in the skill folder, and so does every field a scene can
// leave out. A gap stops the API here, before an interview is paid for and not when a roll lands on it
// (ADR-009, ADR-010, ADR-019 decision 3), as the console stops before its interview.
ToneFiles.Require(Dice.Fields, [WriterInput.DefaultSkillDir]);
NotGivenFiles.Require(Dice.Fields, [WriterInput.DefaultSkillDir]);

var app = builder.Build();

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
app.MapPost("/api/interviews", (SceneBody body, Forge forge, CancellationToken ct) => forge.StartAsync(body.Scene, ct));

app.MapPost("/api/interviews/{id}/answers", (string id, AnswerBody body, Forge forge, CancellationToken ct) => forge.AnswerAsync(id, body.Text, ct));

app.MapPost("/api/interviews/{id}/characters", (string id, Forge forge, CancellationToken ct) => forge.RollAsync(id, ct));

app.MapPut("/api/drafts/{id}/save", (string id, Forge forge, ICharacterStore store) => forge.SaveAsync(id, store));

app.Run();
