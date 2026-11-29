namespace NpcForge;

// Where a run's trace goes, and how a front end hears the step a roll is at (ADR-021, decision 8). The
// core hands each trace line to the report it is given and never writes to the console, so each front
// end chooses where the lines land: the console on stderr, the website's API in its log under the
// interview's id. A seam inside the process, as IToolSource is, and not a port: nothing behind it lives
// outside the process.
public interface IRunReport
{
    // One trace line as the core words it, such as "[loop] turn 1: ...", with no line ending.
    void Trace(string line);

    // The step a roll has just begun. A step that is not reached is never reported.
    void Step(RunStep step);
}

// The steps of one roll, in the order they happen: the dice, the namer, the writer.
public enum RunStep { Rolling, Naming, Writing }
