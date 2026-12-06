using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Lessons" video, one method per "clip" of storyboard.json.
/// The site is the end state of learning-courses: the course Workplace Safety Basics with no items (see README.md).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-page", PageAsync),
        ("04-video", VideoAsync),
        ("05-file-link", FileLinkAsync),
        ("06-ack", AckAsync),
        ("07-text", TextAsync),
        ("08-items", ItemsAsync),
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

    // Signs in again when the site asked for it (turning a feature on restarts the site's session).
    private static async Task EnsureSignedInAsync(Scene scene)
    {
        if (scene.Page.Url.Contains("/Login", StringComparison.OrdinalIgnoreCase))
        {
            await scene.Page.Locator("#LoginForm_UserName").FillAsync(UserName);
            await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
            await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    // Types into the search box of the Recipes and Features pages, which filters the list as it is typed.
    private static async Task SearchListAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.TypeAsync(box, text, 40);
        await scene.PauseAsync(700);
    }
}
