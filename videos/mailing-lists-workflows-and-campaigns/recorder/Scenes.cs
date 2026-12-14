using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing lists in workflows and campaigns" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed9). Every clip starts from the same seed.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-subscribe", SubscribeAsync),
        ("04-unsubscribe", UnsubscribeAsync),
        ("05-events", EventsAsync),
        ("06-campaign", CampaignAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
