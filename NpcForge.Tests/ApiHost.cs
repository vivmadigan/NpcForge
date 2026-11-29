using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;                 // Environments
using NpcForge.Api;

namespace NpcForge.Tests;

// The API in-process on the stand-in model and an in-memory store, for the tests of its routes, so none of
// them starts a process or a port, calls a model or needs a database (ADR-019, decision 10; ADR-021,
// decision 9). Keyed on a type inside the API, because the console has a Program too. A test that needs another
// provider, a seed, or a store or a client of its own says so in `configure`, which runs after these defaults
// and so wins. A test that names a database gets the API's own store and migration on it.
internal sealed class ApiHost(Action<IWebHostBuilder>? configure = null, string? database = null) : WebApplicationFactory<Forge>
{
    public InMemoryCharacterStore Saves { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Production, so a fault the API does not catch reaches the test as the exception, and so no user
        // secret is loaded: a key on the owner's machine is never found from here.
        builder.UseEnvironment(Environments.Production);
        builder.UseSetting(ForgeSettings.Provider, "stand-in");
        builder.UseSetting("ConnectionStrings:npcforge", database ?? "Host=never-asked");
        if (database is null)
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<ICharacterStore>(Saves);
                services.Remove(services.Single(service => service.ImplementationType == typeof(SiteDbMigration)));
            });
        configure?.Invoke(builder);
    }
}

// Keeps what every model call was sent, as the text a replay compares (Recording.Describe), then lets
// the call through. Sits where the console's RecordingChatClient sits, under the spending cap.
internal sealed class RequestLog(IChatClient inner) : DelegatingChatClient(inner)
{
    public List<string> Requests { get; } = [];

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Requests.Add(Recording.Describe(RecordedRequest.From(messages, options)));
        return base.GetResponseAsync(messages, options, cancellationToken);
    }
}
