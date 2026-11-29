namespace NpcForge.Tests;

// A saves path that is not a full path is refused before the run, through the whole app as a process:
// before the fix the console saved a /c/Users/... path under C:\c\Users\... and then said it had saved
// in /c/Users/.... FileCharacterStoreTests holds each form's refusal in process, and this is the one
// console run that shows the console reaches the store's refusal before anything is paid for. Free: a
// replay with the offline stop and the dead proxy.
[Trait("Category", "Process")]
public class SavesPathRefusalTests : IDisposable
{
    // On Windows, the temp file with its drive cut off, the shape of a Git Bash path. On Linux a path from
    // the root is a full path, so the store rightly takes /tmp/... and the shape it refuses is a relative
    // one, which Windows refuses as well. The child inherits this process's folder, so a broken guard
    // saves at this path's GetFullPath here: that is the file the test checks and deletes, on whichever
    // drive it lands.
    private static readonly string TempFile = Path.Combine(Path.GetTempPath(), $"npcforge-not-full-path-{Guid.NewGuid():N}.json");

    private static readonly string NotFullPath = OperatingSystem.IsWindows()
        ? "/" + TempFile[Path.GetPathRoot(TempFile)!.Length..].Replace('\\', '/')
        : Path.GetFileName(TempFile);

    private readonly string _whereABrokenGuardSaves = Path.GetFullPath(NotFullPath);

    public void Dispose() => File.Delete(_whereABrokenGuardSaves);

    [Fact]
    public async Task A_saves_path_that_is_not_a_full_path_stops_the_run_and_saves_nothing()
    {
        var flags = System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadLines(RecordedRun.Fixture).First())!;

        var run = await ConsoleProcess.RunAsync(
            ["--provider", "replay", "--recording", RecordedRun.Fixture, .. flags],
            offline: true, environment: new() { ["NPCFORGE_CHARACTERS"] = NotFullPath }, input: "save\n");

        Assert.NotEqual(0, run.ExitCode);
        Assert.Contains($"\"{NotFullPath}\" is not a full path with its drive", run.Stderr);
        Assert.Contains("NPCFORGE_CHARACTERS", run.Stderr);
        Assert.DoesNotContain("[app] saved as", run.Stderr);
        Assert.False(File.Exists(_whereABrokenGuardSaves));
    }
}
