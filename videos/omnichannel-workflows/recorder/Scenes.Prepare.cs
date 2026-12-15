using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The workflow of the "Runs" chapter is made outside the capture with the same screens (see README.md), so there is nothing to prepare here.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
