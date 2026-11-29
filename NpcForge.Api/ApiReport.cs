namespace NpcForge.Api;

// The API's report (ADR-021, decision 8): each trace line goes to the log at Information, under the id of
// the interview that wrote it, so two interviews running at once can be told apart. One report for each
// interview, made with its run.
internal sealed class ApiReport(ILogger log, string interview) : IRunReport
{
    // Where the steps go. The report is an interview's and a stream is one roll's, so each roll sets this
    // to its own stream, under the interview's gate.
    public Action<RunStep>? OnStep { get; set; }

    public void Trace(string line) => log.LogInformation("{Interview} {Line}", interview, line);

    public void Step(RunStep step) => OnStep?.Invoke(step);

    // A roll's fault reaches the page as an event, so the host never sees it. Without this line it would
    // be nowhere.
    public void Fault(Exception fault) => log.LogError(fault, "{Interview} The roll failed.", interview);
}
