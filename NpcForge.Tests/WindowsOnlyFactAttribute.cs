namespace NpcForge.Tests;

// A case that only means something on Windows, such as a path from the root with no drive. xunit 2.9.3
// cannot skip at run time, so the attribute sets Skip itself: on Linux the case is listed as skipped, with
// this reason, and an early `return` would have passed without a word.
public sealed class WindowsOnlyFactAttribute : FactAttribute
{
    public WindowsOnlyFactAttribute()
    {
        if (!OperatingSystem.IsWindows())
            Skip = "Windows only: this case depends on how Windows reads a path, and Linux reads it otherwise.";
    }
}
