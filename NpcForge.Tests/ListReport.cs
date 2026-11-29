namespace NpcForge.Tests;

// The report a test hands the core (ADR-021, decision 8): it keeps each trace line and each step, in order,
// for the test to read, and writes nothing to stderr.
internal sealed class ListReport : IRunReport
{
    public List<string> Lines { get; } = [];
    public List<RunStep> Steps { get; } = [];

    public void Trace(string line) => Lines.Add(line);
    public void Step(RunStep step) => Steps.Add(step);
}
