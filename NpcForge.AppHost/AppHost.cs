// The one command: `dotnet run --project NpcForge.AppHost` starts the database, the API and the website's
// pages together (ADR-019, decision 9; ADR-021, decision 2).
var builder = DistributedApplication.CreateBuilder(args);

// How an agent's run stays out of the owner's saves: with no volume the database starts empty and goes with
// its container.
var scratch = builder.Configuration["NPCFORGE_SCRATCH"] == "1";

// A Postgres container on the owner's machine, and Azure's Flexible Server when deployed (ADR-021, decision 2).
var database = builder.AddAzurePostgresFlexibleServer("postgres")
    .RunAsContainer(postgres =>
    {
        // 16 is Azure's default. Aspire's own is 18, which keeps its data at another path, and WithDataVolume
        // picks the path from the image's tag when it is called. So the tag comes first: after the volume, the
        // saves land in an unnamed volume that goes with the container.
        postgres.WithImageTag("16-alpine");

        // Named here, because the name Aspire would make up depends on the checkout's path, and the owner's
        // saves are the same ones from any checkout.
        if (!scratch)
            postgres.WithDataVolume("npcforge-postgres");
    })
    .AddDatabase("npcforge");

// WithReference gives the API the connection string ConnectionStrings__npcforge, which it refuses to start
// without. The API waits, because it stops when it cannot reach the database.
var api = builder.AddProject<Projects.NpcForge_Api>("api")
    .WithReference(database)
    .WaitFor(database);

// A plain run starts on both stand-ins (ADR-021, decision 3). The `external-id` launch profile
// (Properties/launchSettings.json) signs people in through the owner's tenant, still on the stand-in model, so
// it costs nothing. A run that sets one of these itself keeps its own value. Run mode only, so a publish never
// carries a stand-in with it.
if (builder.ExecutionContext.IsRunMode)
{
    var signIn = builder.Configuration["NPCFORGE_SIGN_IN"] ?? "stand-in";
    api.WithEnvironment("NPCFORGE_SIGN_IN", signIn)
        .WithEnvironment("NPCFORGE_PROVIDER", builder.Configuration["NPCFORGE_PROVIDER"] ?? "stand-in");

    // The stand-in's two people. External ID's list holds real addresses, which this public repository never
    // does, so that run leaves the list to the API, which reads NPCFORGE_INVITED from its user secrets beside
    // the client secret.
    if (signIn == "stand-in")
        api.WithEnvironment("NPCFORGE_INVITED", builder.Configuration["NPCFORGE_INVITED"] ?? "local@example.com,friend@example.com");
}

// Aspire adds its own --port to the dev script, and Vite honours the last one, so the scripts keep
// their fixed 5173 for `npm start` and need no change (ADR-019, "Context"). WithReference gives Vite
// the API's address as API_HTTP, which vite.config.ts proxies /api to.
builder.AddViteApp("web", "../NpcForge.Web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
