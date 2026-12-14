using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Mailing list welcome coupon" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore seed5). The clips run in order on one copy of the site.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-coupon", CouponAsync),
        ("04-card", CardAsync),
        ("05-subscriber", SubscriberAsync),
        ("06-codes", CodesAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
