using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing lists" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed1, which has Product Updates and Trade Fair Contacts but not Weekly News).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-general", GeneralAsync),
        ("04-confirmation", ConfirmationAsync),
        ("05-provider", ProviderAsync),
        ("06-lists", ListsAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
