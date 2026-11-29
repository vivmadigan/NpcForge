namespace NpcForge;

// The console's report (ADR-021, decision 8): each trace line goes to stderr, word for word as the core
// wrote it there before the report existed, so the replay and every record in docs/runs/ read the same.
// Console.Error is looked up at each line and never kept, because a test swaps it to read the trace.
public sealed class ConsoleReport : IRunReport
{
    public void Trace(string line) => Console.Error.WriteLine(line);

    // Nothing: the trace already says where a console run is, and the steps are for the page's wait.
    public void Step(RunStep step) { }
}
