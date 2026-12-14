using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing list e-mails and consent settings" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed4: no base URL yet).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-baseurl", BaseUrlAsync),
        ("04-proof", ProofAsync),
        ("05-layout", LayoutAsync),
        ("06-templates", TemplatesAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
