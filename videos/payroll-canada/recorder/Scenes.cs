using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll: Canada" video, one method per "clip" of storyboard.json.
/// The site is the batch site with Multiple Employers and Canada Payroll Filings on, a CAD bank account, the staff member
/// Noah Martin and his user, but no Canadian rules and no Canadian employer yet (see README.md).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-rules", RulesAsync),
        ("04-employer", EmployerAsync),
        ("05-claims", ClaimsAsync),
        ("06-statement", StatementAsync),
        ("07-remit", RemitAsync),
        ("08-t4", T4Async),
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

    // Off camera: opens a pay run, which asks for the password once (and for 10 minutes), and confirms it.
    private static async Task ConfirmPasswordAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextRegex = Exact("Open") }).First);

        if (scene.Page.Url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase))
        {
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("#Password").PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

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

    private static ILocator Wrapper(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    // Types into the search box of the Recipes and Features pages, which filters the list as it is typed.
    private static async Task SearchListAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.TypeAsync(box, text, 40);
        await scene.PauseAsync(700);
    }
}
