using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "The newsletter sign-up form" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed2).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-widget", WidgetAsync),
        ("04-form", FormAsync),
        ("05-confirm", ConfirmAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
