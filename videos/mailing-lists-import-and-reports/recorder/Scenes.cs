using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Import, reports and deployment" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed8). The clips run in order on one copy of the site.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-file", FileAsync),
        ("04-upload", UploadAsync),
        ("05-result", ResultAsync),
        ("06-report", ReportAsync),
        ("07-deploy", DeployAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
