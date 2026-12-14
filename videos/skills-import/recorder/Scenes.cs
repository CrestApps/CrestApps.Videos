using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Skills: import skills and competency frameworks" video, one method per "clip" of storyboard.json.
/// The clips run in order on one copy of the site (restore seeded): each import builds on the one before.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-page", PageAsync),
        ("04-plain", PlainAsync),
        ("05-moodle", MoodleAsync),
        ("06-again", AgainAsync),
        ("07-who", WhoAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
