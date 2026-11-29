namespace NpcForge.Api;

// The API's report (ADR-021, decision 8). For now each line goes to stderr, as the core wrote it before the
// report existed.
internal sealed class ApiReport : IRunReport
{
    public void Trace(string line) => Console.Error.WriteLine(line);
}
