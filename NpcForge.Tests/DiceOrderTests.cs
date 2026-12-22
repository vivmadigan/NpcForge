using System.Text.Json;
using System.Text.Json.Nodes;

namespace NpcForge.Tests;

// ADR-010 moves when the wants and obstacle dice are read, not when they are cast. These tests hold
// every seed's brief where it was: a golden of seeds 1 to 12 at each difficulty, captured on the code
// before the change, and the dice rolled against it. ADR-011 adds seven casts after those, so
// a second golden pins what they rolled, captured on the code that rolls them, and the two together
// are the whole brief.
public class DiceOrderTests
{
    // Never rewritten: what the code before ADR-010 rolled, without the fields ADR-011 added.
    private static readonly string Golden = Path.Combine(ConsoleProcess.RepoRoot, "NpcForge.Tests", "Fixtures", "rolls-seeds-1-to-12.json");

    // ADR-011: gender, age and look, for the same keys.
    private static readonly string LooksGolden = Path.Combine(ConsoleProcess.RepoRoot, "NpcForge.Tests", "Fixtures", "looks-seeds-1-to-12.json");

    private static readonly string[] LookFields = ["gender", "age", "look"];

    private static readonly string[] Difficulties = ["Easy", "SomeWork", "Wall"];

    [Fact]
    public void Seeds_1_to_12_roll_the_golden_briefs_at_every_difficulty()
    {
        var cases = Enumerable.Range(1, 12).SelectMany(seed => Difficulties.Select(difficulty => (seed, difficulty)));

        var rolled = RollEach(cases, c => RollWithSeed(c.seed, c.difficulty));
        var now = new JsonObject();
        foreach (var (c, brief) in rolled)
            now[$"{c.seed}/{c.difficulty}"] = brief;

        // Missing only when the look golden is first captured, on the code that rolls the look dice.
        if (!File.Exists(LooksGolden))
        {
            var captured = new JsonObject();
            foreach (var (key, brief) in now)
            {
                var looks = new JsonObject();
                foreach (var field in LookFields)
                    looks[field] = brief![field]!.DeepClone();
                captured[key] = looks;
            }
            File.WriteAllText(LooksGolden, captured.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Assert.Fail($"Captured {LooksGolden}. Commit it, then run again.");
        }

        foreach (var path in new[] { Golden, LooksGolden })
        {
            var golden = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
            Assert.Equal(golden.Select(e => e.Key).Order(), now.Select(e => e.Key).Order());
            foreach (var (key, was) in golden)
                foreach (var (field, value) in was!.AsObject())
                    Assert.True(JsonNode.DeepEquals(value, now[key]![field]), $"{field} moved in {key}: was {value?.ToJsonString()}, now {now[key]![field]?.ToJsonString()}");
        }

        // The look golden holds the three and nothing else, so the two files never both pin one field.
        foreach (var (key, was) in JsonNode.Parse(File.ReadAllText(LooksGolden))!.AsObject())
            Assert.Equal(LookFields, was!.AsObject().Select(e => e.Key));
    }

    // ADR-010: a missing difficulty is rolled, as the thirteenth die. Seeds 1 to 12 with none handed in,
    // checked against the two goldens together, where the same seeds had each difficulty handed in:
    // - all three difficulties come up, so the die reads the whole table;
    // - every die but the wants and obstacle, which read the difficulty, matches every handed-in case,
    //   the look dice after the thirteenth among them;
    // - the case handed the difficulty the die rolled matches whole, so rolled and handed in are one;
    // - a rolled Easy never rolls Wont. Seeds 5, 8 and 11 roll Easy, and each one's obstacle cast is
    //   under a third, so the full three-row table would read it as Wont (worked out from
    //   new Random(seed) when this test was written). The Easy rule must read the rolled difficulty to
    //   pass. The test holds that those three still roll Easy, so the claim cannot go stale unseen.
    [Fact]
    public void A_missing_difficulty_is_the_thirteenth_die_and_rolls_what_handing_it_in_rolls()
    {
        var golden = WholeGolden();
        var rolled = RollEach(Enumerable.Range(1, 12), seed => RollWithSeed(seed, difficulty: null));

        Assert.Equal(Difficulties, rolled.Select(r => r.brief["difficulty"]!.GetValue<string>()).Distinct().Order());
        foreach (var seed in new[] { 5, 8, 11 })
            Assert.Equal("Easy", rolled.Single(r => r.key == seed).brief["difficulty"]!.GetValue<string>());
        foreach (var (seed, brief) in rolled)
        {
            var difficulty = brief["difficulty"]!.GetValue<string>();
            Assert.True(JsonNode.DeepEquals(golden[$"{seed}/{difficulty}"], brief), $"seed {seed} rolled {difficulty} but not the brief handed {difficulty} rolls");
            foreach (var handed in Difficulties)
                foreach (var (field, value) in golden[$"{seed}/{handed}"]!.AsObject())
                    if (field is not ("difficulty" or "characterWants" or "obstacle"))
                        Assert.True(JsonNode.DeepEquals(value, brief[field]), $"{field} moved in seed {seed} between rolled and {handed} handed in");
            if (difficulty == "Easy")
                Assert.NotEqual("Wont", brief["obstacle"]!.GetValue<string>());
        }
    }

    // ADR-022: a scene that says they refuse never meets a rolled Easy. Seeds 1 to 12 with Wont handed in and
    // no difficulty, each beside what its die rolls with nothing handed in:
    // - a seed that rolls Easy comes out SomeWork, and the rest keep the difficulty their die rolled;
    // - every field but the obstacle matches the golden at that difficulty, so the want fits the settled
    //   difficulty and no other die moves.
    [Fact]
    public void A_refusal_from_the_scene_never_meets_a_rolled_Easy()
    {
        var golden = WholeGolden();
        var rolledAlone = RollEach(Enumerable.Range(1, 12), seed => RollWithSeed(seed, difficulty: null))
            .ToDictionary(r => r.key, r => r.brief["difficulty"]!.GetValue<string>());
        Assert.Contains("Easy", rolledAlone.Values); // else no seed clashes and the test proves nothing

        foreach (var (seed, brief) in RollEach(Enumerable.Range(1, 12), seed => RollWithSeed(seed, difficulty: null, obstacle: "Wont")))
        {
            var expected = rolledAlone[seed] == "Easy" ? "SomeWork" : rolledAlone[seed];
            Assert.Equal((seed, expected), (seed, brief["difficulty"]!.GetValue<string>()));
            Assert.Equal("Wont", brief["obstacle"]!.GetValue<string>());
            foreach (var (field, value) in golden[$"{seed}/{expected}"]!.AsObject())
                if (field != "obstacle")
                    Assert.True(JsonNode.DeepEquals(value, brief[field]), $"{field} moved in seed {seed}");
        }
    }

    // ADR-022: a scene that says both is taken at its word. The rule is for the die, not for the GM.
    [Fact]
    public void A_scene_that_says_both_Easy_and_Wont_keeps_both()
    {
        var brief = JsonNode.Parse(RollWithSeed(5, "Easy", "Wont"))!;

        Assert.Equal("Easy", brief["difficulty"]!.GetValue<string>());
        Assert.Equal("Wont", brief["obstacle"]!.GetValue<string>());
    }

    // The two goldens as one: every key's whole brief, the older fields and the look fields together.
    private static JsonObject WholeGolden()
    {
        var whole = JsonNode.Parse(File.ReadAllText(Golden))!.AsObject();
        foreach (var (key, looks) in JsonNode.Parse(File.ReadAllText(LooksGolden))!.AsObject())
            foreach (var (field, value) in looks!.AsObject())
                whole[key]![field] = value!.DeepClone();
        return whole;
    }

    // The reorder rests on this: on a seeded Random, a cast read late against a table of n rows picks
    // the row Next(n) would have picked. A run of casts per seed, so a drift between them shows too.
    [Fact]
    public void A_cast_read_late_picks_the_row_Next_would_have_picked()
    {
        for (var seed = 0; seed < 200; seed++)
            for (var rows = 1; rows <= 40; rows++)
            {
                var table = Enumerable.Range(0, rows).ToArray();
                var picking = new Random(seed);
                var casting = new Random(seed);
                for (var cast = 0; cast < 5; cast++)
                    Assert.True(picking.Next(rows) == Dice.ReadCast(casting.NextDouble(), table),
                        $"seed {seed}, {rows} rows, cast {cast}");
            }
    }

    // A Dice of its own for each roll, so no roll is another's dice carrying on.
    private static (T key, JsonObject brief)[] RollEach<T>(IEnumerable<T> keys, Func<T, string> roll) =>
        [.. keys.Select(key => (key, JsonNode.Parse(roll(key))!.AsObject()))];

    // A null difficulty or obstacle is left out of the arguments, as the interview leaves out a rolled field.
    private static string RollWithSeed(int seed, string? difficulty, string? obstacle = null)
    {
        var args = new Dictionary<string, object?>
        {
            ["setting"] = "an inn in a major city",
            ["playersWant"] = "the name of a fence",
            ["occupation"] = "innkeeper",
        };
        if (difficulty is not null)
            args["difficulty"] = difficulty;
        if (obstacle is not null)
            args["obstacle"] = obstacle;
        return BriefJson.Of(new Dice(seed).Roll(args));
    }
}
