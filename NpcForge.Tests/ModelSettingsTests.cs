using Microsoft.Extensions.AI;

namespace NpcForge.Tests;

// ADR-024, decision 5: what each step of a run asks of the model, read from the calls a stand-in was sent.
public class ModelSettingsTests
{
    private static async Task<NamerStandIn> NamedAndWrittenOn(ChatOptions options)
    {
        var model = NamerStandIn.FollowsTheDice();
        var report = new ListReport();
        var brief = BriefJson.Of(new Dice(7).Roll(RunOptions.Parse([]).RollArguments()));

        await ChatAgent.WriteAsync(
            model, options, CharacterRun.WriterTools(report), new WriterInput(brief, null, WriterInput.DefaultSkillDir), report, CancellationToken.None);
        return model;
    }

    [Fact]
    public async Task On_the_default_model_the_writer_alone_gets_the_temperature_with_thinking_off()
    {
        var model = await NamedAndWrittenOn(ModelOptions.New(ModelClients.DefaultModel));

        var writer = Assert.Single(model.WriterCalls).Options!;
        Assert.Equal(1.6f, writer.Temperature);
        Assert.Equal(ReasoningEffort.None, writer.Reasoning?.Effort);

        Assert.NotEmpty(model.NamerCalls);
        Assert.All(model.NamerCalls, call =>
        {
            Assert.Null(call.Options!.Temperature);
            Assert.Null(call.Options.Reasoning);
        });
    }

    // claude-opus-5 and claude-sonnet-5 answer a temperature with a 400.
    [Fact]
    public async Task Another_model_keeps_its_own_settings()
    {
        var model = await NamedAndWrittenOn(ModelOptions.New("claude-opus-5"));

        var writer = Assert.Single(model.WriterCalls).Options!;
        Assert.Null(writer.Temperature);
        Assert.Null(writer.Reasoning);
    }

    [Fact]
    public async Task A_temperature_the_lab_has_set_is_kept()
    {
        var options = ModelOptions.New(ModelClients.DefaultModel);
        options.Temperature = 0.9f;

        var model = await NamedAndWrittenOn(options);

        Assert.Equal(0.9f, Assert.Single(model.WriterCalls).Options!.Temperature);
    }
}
