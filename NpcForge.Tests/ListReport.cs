namespace NpcForge.Tests;

// The report a test hands the core (ADR-021, decision 8): it keeps each trace line, in order, for the test to
// read, and writes nothing to stderr.
internal sealed class ListReport : IRunReport
{
    public List<string> Lines { get; } = [];

    public void Trace(string line) => Lines.Add(line);
}
