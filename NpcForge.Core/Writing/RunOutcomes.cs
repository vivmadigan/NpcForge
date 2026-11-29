namespace NpcForge;

// How each step of a CharacterRun can end, one closed record for each step (ADR-021, decision 7). A case
// is one way it ends, so a front end names every ending, and a stop is never an exception that crosses
// this seam. A case carries the text a front end shows. A fault is still an exception: a dropped
// connection, a missing key, the offline stop. The private constructor is what keeps each set closed:
// only the cases nested here can derive. C# cannot check that a switch names every case, so each front
// end ends its switch with an arm that throws.

// The model's turns over a scene, with no GM (CharacterRun.ReadAsync): the draft the scene made, or the
// spending cap's stop.
public abstract record Read
{
    private Read() { }

    public sealed record Drafted(SceneDraft Draft) : Read;

    // The cap's own message, which says how much was used.
    public sealed record Stopped(string Message) : Read;
}

// The console's whole interview (CharacterRun.InterviewAsync): the GM said yes, said anything else, or
// the spending cap stopped it. End of input is a no, so a pipe with nothing left in it can never roll.
public abstract record Interviewed
{
    private Interviewed() { }

    // What every roll in the run is made from.
    public sealed record Told(Ask Ask) : Interviewed;

    public sealed record NotYes : Interviewed;

    public sealed record Stopped(string Message) : Interviewed;
}

// One roll, name and write (CharacterRun.RollAndWriteAsync). Only Written has a character to keep. The
// other three come before the writer is paid for or stop it, so nothing is written to save.
public abstract record Rolled
{
    private Rolled() { }

    public sealed record Written(Draft Draft) : Rolled;

    // No name followed the dice, so the writer was never called.
    public sealed record NoName(string Message) : Rolled;

    // The dice refused a field before any die was cast. The reason names the field and what it takes, so
    // the GM can mend the flag.
    public sealed record Refused(string Reason) : Rolled;

    public sealed record Stopped(string Message) : Rolled;
}
