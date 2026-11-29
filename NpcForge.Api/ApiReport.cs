namespace NpcForge.Api;

// The API's report (ADR-021, decision 8): each trace line goes to the log at Information, under the id of
// the interview that wrote it, so two interviews running at once can be told apart. One report for each
// interview, made with its run.
internal sealed class ApiReport(ILogger log, string interview) : IRunReport
{
    public void Trace(string line) => log.LogInformation("{Interview} {Line}", interview, line);

    public void Step(RunStep step) { }
}
