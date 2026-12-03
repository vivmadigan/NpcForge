using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.DependencyInjection;
using Npgsql;                                       // NpgsqlException

namespace NpcForge.Tests;

// ADR-019, decisions 3, 4 and 10: the API's two save routes, run in-process (ApiHost), all in the fast part.
// Every expected value is read off the saves the test put in the store, never off the API's code.
public class SavesApiTests
{
    private static SavedCharacter Saved(object brief, CharacterName? name, string text) =>
        new(JsonSerializer.SerializeToElement(brief), name, text);

    private static ApiHost Holding(Dictionary<int, SavedCharacter> saves)
    {
        var api = new ApiHost();
        foreach (var (number, saved) in saves)
            api.Saves.Put(number, saved);
        return api;
    }

    // The numbers are not in order as text (10 and 11 sort before 2 and 9). Save 2 has no name and no
    // setting, 9 has an occupation that is a JSON null and no name, 10 has no occupation, and 11 has all four.
    private static readonly Dictionary<int, SavedCharacter> FourSaves = new()
    {
        [11] = Saved(new { setting = "a river barge", occupation = "ferryman", tone = "Heartfelt" },
            new CharacterName(["Tam"], "Reed"), SavedFile.TextMarker),
        [2] = Saved(new { occupation = "goblin baker" }, null, SavedFile.TextMarker),
        [10] = Saved(new { setting = "an inn in a major city", playersWant = "the name of a fence" },
            new CharacterName(["Har", "grim"], "Rockhammer"), SavedFile.TextMarker),
        [9] = Saved(new { setting = "a tiny bakery", occupation = (string?)null }, null, SavedFile.TextMarker),
    };

    // CRLF, curly quotes, a dash and a line that ends in two spaces: what a normalising layer would change.
    private const string Sheet = "## The Baker\r\n\r\nShe says “don’t” — twice.  \nAnd leaves.\n";

    private static readonly Dictionary<int, SavedCharacter> TwoSavesWithSheets = new()
    {
        [4] = Saved(new { setting = "a tiny bakery", occupation = "baker" }, new CharacterName(["Aldo", "Bun"], "Sourdough"), Sheet),
        [5] = Saved(new { setting = "a market" }, null, "An old save, with no name."),
    };

    private static JsonElement Parse(string body) => JsonDocument.Parse(body).RootElement;

    private static string? Text(JsonElement element, string property) =>
        element.GetProperty(property).ValueKind == JsonValueKind.Null ? null : element.GetProperty(property).GetString();

    [Fact]
    public async Task The_list_is_every_save_in_number_order_with_the_name_joined_and_a_gap_left_as_null()
    {
        using var api = Holding(FourSaves);

        var response = await (await api.SignedInAsync()).GetAsync("/api/saves");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var rows = Parse(body).EnumerateArray().ToList();
        Assert.Equal([2, 9, 10, 11], rows.Select(row => row.GetProperty("number").GetInt32()));
        Assert.Equal(
            [
                (null, "goblin baker", null),
                (null, null, "a tiny bakery"),
                ("Hargrim Rockhammer", null, "an inn in a major city"),
                ("Tam Reed", "ferryman", "a river barge"),
            ],
            rows.Select(row => (Text(row, "name"), Text(row, "occupation"), Text(row, "setting"))));

        // The page's type has these four fields, and a gap is a null in the field, not a missing key.
        Assert.All(rows, row => Assert.Equivalent(new[] { "number", "name", "occupation", "setting" }, row.EnumerateObject().Select(field => field.Name).ToArray(), strict: true));
        // A list reads the name and the brief, never the text.
        Assert.DoesNotContain(SavedFile.TextMarker, body);
    }

    [Fact]
    public async Task The_list_of_no_saves_is_empty()
    {
        using var api = new ApiHost();

        var response = await (await api.SignedInAsync()).GetAsync("/api/saves");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, Parse(await response.Content.ReadAsStringAsync()).GetArrayLength());
    }

    [Fact]
    public async Task A_save_opens_with_its_number_its_joined_name_and_its_text_exactly_as_saved()
    {
        using var api = Holding(TwoSavesWithSheets);

        var response = await (await api.SignedInAsync()).GetAsync("/api/saves/4");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var save = Parse(await response.Content.ReadAsStringAsync());
        Assert.Equivalent(new[] { "number", "name", "sheet" }, save.EnumerateObject().Select(field => field.Name).ToArray(), strict: true);
        Assert.Equal(4, save.GetProperty("number").GetInt32());
        Assert.Equal("AldoBun Sourdough", Text(save, "name"));
        Assert.Equal(Sheet, Text(save, "sheet"));
    }

    [Fact]
    public async Task An_old_save_with_no_name_opens_with_a_null_name()
    {
        using var api = Holding(TwoSavesWithSheets);

        var save = Parse(await (await api.SignedInAsync()).GetStringAsync("/api/saves/5"));

        Assert.Null(Text(save, "name"));
        Assert.Equal("An old save, with no name.", Text(save, "sheet"));
    }

    [Theory]
    [InlineData("/api/saves/6")]
    [InlineData("/api/saves/0")]
    [InlineData("/api/saves/-4")]
    public async Task A_number_no_save_holds_is_a_404_problem_that_names_it(string path)
    {
        using var api = Holding(TwoSavesWithSheets);

        var response = await (await api.SignedInAsync()).GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(404, problem.GetProperty("status").GetInt32());
        Assert.Equal($"No save numbered {path["/api/saves/".Length..]}.", problem.GetProperty("detail").GetString());
    }

    // The page sends whatever digits are in its address, and a number past an int is no save, as it was
    // before there was an API. Without the route's int constraint this is a 400, and the page has no
    // state for one.
    [Theory]
    [InlineData("/api/saves/99999999999")]
    [InlineData("/api/saves/abc")]
    public async Task A_number_that_is_no_int_is_a_404_and_not_a_bad_request(string path)
    {
        using var api = Holding(TwoSavesWithSheets);

        var response = await (await api.SignedInAsync()).GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // No fault of the store is caught. The host answers it as a 500 and logs it, and it is never told to the
    // page as something else (principle-boundary-discipline).
    [Theory]
    [InlineData("/api/saves")]
    [InlineData("/api/saves/1")]
    public async Task A_fault_in_the_store_reaches_the_host_as_it_is(string path)
    {
        using var api = new ApiHost(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<ICharacterStore>(new BrokenStore())));

        var client = await api.SignedInAsync();

        var fault = await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetAsync(path));

        Assert.Equal("the store is broken", fault.Message);
    }

    // A blank one is how the refusal is reached from here, because a missing one would read the shell's own.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void With_no_connection_string_the_API_refuses_to_start_and_names_the_setting(string blank)
    {
        using var api = new ApiHost(database: blank);

        var refusal = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains("ConnectionStrings:npcforge", refusal.Message);
    }

    // The migration runs before the server listens, so a database that cannot be reached is found at start-up
    // and not by the first request. Nothing listens on the port, and one second is all it waits.
    [Fact]
    public void With_a_database_that_cannot_be_reached_the_API_does_not_start()
    {
        using var api = new ApiHost(database: "Host=127.0.0.1;Port=1;Timeout=1;Username=postgres;Database=npcforge");

        var fault = Assert.ThrowsAny<NpgsqlException>(() => api.CreateClient());

        Assert.Contains("127.0.0.1:1", fault.Message);
    }

    private sealed class BrokenStore : ICharacterStore
    {
        public Task<int> SaveAsync(SavedCharacter character, CancellationToken ct) => throw new InvalidOperationException("the store is broken");

        public Task<SavedCharacter?> LoadAsync(int number, CancellationToken ct) => throw new InvalidOperationException("the store is broken");

        public Task<IReadOnlyList<ListedCharacter>> ListAsync(CancellationToken ct) => throw new InvalidOperationException("the store is broken");
    }
}
