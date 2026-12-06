using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll: Reports and History" video, one method per "clip" of storyboard.json.
/// The site is the batch site with Audit Trail, Reports, Report Subscriptions, Admin Dashboard and Calendars on, one regular
/// pay run processed after that, Avery Lee's tax id shown once, and the empty plan "Contoso payroll history" (see README.md).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-reports", ReportsAsync),
        ("04-subscribe", SubscribeAsync),
        ("04-dashboard", DashboardAsync),
        ("05-audit", AuditAsync),
        ("06-history", HistoryAsync),
    ];

    private const string Staff = "riley.chen";

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Everything is seeded through the pages before recording (see README.md). Off camera, this signs the person Riley Chen in
    // and saves the session as state-riley.chen.json in the workspace: the calendar shows a person their own pay days.
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(Staff);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State(Staff) });
        await context.CloseAsync();
    }

    // Signs the scene's browser in as another user (or back as the admin), between two steps: the cut is invisible.
    private static async Task SignInAsAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await scene.HighlightAsync(target, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(Exact(text)).First;

    // Opens the menus (the ones that are closed) without clicking an item.
    private static async Task OpenMenusAsync(Scene scene, params string[] menus)
    {
        for (var i = 0; i < menus.Length; i++)
        {
            var texts = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact(menus[i]) });
            var toggle = i == 0 ? texts.First : texts.Last;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 150);
            }
        }
    }

    private static ILocator MenuLink(Scene scene, string item)
        => scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact(item) }).First;

    // The header cells of the first report table, or the cells named.
    private static ILocator Header(Scene scene, string text)
        => scene.Page.Locator("th").Filter(new() { HasTextRegex = Exact(text) }).First;

    private static ILocator TableRow(Scene scene, string text)
        => scene.Page.Locator("table tbody tr").Filter(new() { HasTextString = text }).First;
}
