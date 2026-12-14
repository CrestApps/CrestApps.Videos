using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing lists and Mailchimp" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed6). 06-sync needs the members of README.md "06-sync", made off camera.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-connect", ConnectAsync),
        ("04-list", ListAsync),
        ("05-webhook", WebhookAsync),
        ("06-sync", SyncAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
