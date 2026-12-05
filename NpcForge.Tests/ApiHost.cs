using System.Collections.Concurrent;
using System.Net;
using System.Xml.Linq;                              // XElement
using Microsoft.AspNetCore.DataProtection.KeyManagement;    // KeyManagementOptions
using Microsoft.AspNetCore.DataProtection.Repositories;     // IXmlRepository
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;                 // Environments
using NpcForge.Api;

namespace NpcForge.Tests;

// The API in-process on both stand-ins and an in-memory store for each person, for the tests of its routes, so
// none of them starts a process or a port, calls a model or needs a database (ADR-019, decision 10; ADR-021,
// decision 9). Keyed on a type inside the API, because the console has a Program too. A test that needs another
// provider, a seed, or a store or a client of its own says so in `configure`, which runs after these defaults
// and so wins. A test that names a database gets the API's own store, migration and keys on it. It sets no
// prices, so the forge has no monthly cap and reads no spend: a cap would ask the database that a host with
// none never answers. A test of the cap gives its model prices, and a database, in `configure` (MonthlyCapTests).
internal sealed class ApiHost(Action<IWebHostBuilder>? configure = null, string? database = null) : WebApplicationFactory<Forge>
{
    private readonly ConcurrentDictionary<string, InMemoryCharacterStore> _saves = new();

    public InMemoryCharacterStore SavesOf(string person) => _saves.GetOrAdd(person, _ => new InMemoryCharacterStore());

    public InMemoryCharacterStore Saves => SavesOf("local");

    // A redirect is an answer to read. Followed, it would land on a page this host does not serve.
    public HttpClient SignedOut() => CreateClient(new() { AllowAutoRedirect = false });

    // Signed in as a page's form signs in, through the stand-in's own route.
    public async Task<HttpClient> SignedInAsync(string name = "local")
    {
        var client = SignedOut();
        Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync("/api/sign-in", Named(name))).StatusCode);
        return client;
    }

    public static FormUrlEncodedContent Named(string name) => new(new Dictionary<string, string> { ["name"] = name });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Production, so a fault the API does not catch reaches the test as the exception, and so no user
        // secret is loaded: a key on the owner's machine is never found from here.
        builder.UseEnvironment(Environments.Production);
        builder.UseSetting(ForgeSettings.Provider, "stand-in");
        builder.UseSetting(ForgeSettings.SignIn, StandInSignIn.Name);
        builder.UseSetting(ForgeSettings.Invited, "local@example.com,friend@example.com");
        builder.UseSetting(ForgeSettings.ContainerApp, "");
        builder.UseSetting("ConnectionStrings:npcforge", database ?? "Host=never-asked");
        if (database is null)
            builder.ConfigureTestServices(services =>
            {
                services.AddScoped<ICharacterStore>(request => SavesOf(request.GetRequiredService<Person>().Id));
                services.Configure<KeyManagementOptions>(options => options.XmlRepository = new InMemoryKeys());
                services.Remove(services.Single(service => service.ImplementationType == typeof(SiteDbMigration)));
            });
        configure?.Invoke(builder);
    }
}

// The keys that protect the sign-in cookie, for a host with no database to keep them in.
internal sealed class InMemoryKeys : IXmlRepository
{
    private readonly ConcurrentQueue<XElement> _keys = new();

    public IReadOnlyCollection<XElement> GetAllElements() => [.. _keys];

    public void StoreElement(XElement element, string friendlyName) => _keys.Enqueue(element);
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
