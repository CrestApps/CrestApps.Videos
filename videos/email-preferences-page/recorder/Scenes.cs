using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "E-mail preferences page" video, one method per "clip" of storyboard.json. The clips run in order on
/// one copy of the seeded site (restore "seeded"): each one builds on what the one before changed.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-subscriptions", SubscriptionsAsync),
        ("05-stopall", StopAllAsync),
        ("06-oldlink", OldLinkAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
