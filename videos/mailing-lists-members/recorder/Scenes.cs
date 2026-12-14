using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing list members" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed3).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-find", FindAsync),
        ("04-details", DetailsAsync),
        ("05-add", AddAsync),
        ("06-actions", ActionsAsync),
        ("07-erase", EraseAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
