using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning: Course Seats for Business Accounts" video, one method per "clip" of storyboard.json.
/// The site is an Online store with Learning setup, Learning Commerce and the seed of README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-sell", SellAsync),
        ("04-buy", BuyAsync),
        ("05-give", GiveAsync),
        ("06-invite", InviteAsync),
        ("07-after", AfterAsync),
    ];

    // Everything is seeded through the pages before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await target.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(target, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // Highlights the targets one after the other.
    private static async Task ShowEachAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            await target.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(target, padding: 3);
            await scene.PauseAsync(milliseconds);
            await scene.ClearHighlightsAsync();
        }
    }

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(Exact(text)).First;

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;
}
