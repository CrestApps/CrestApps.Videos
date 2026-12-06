using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll Year End" video, one method per "clip" of storyboard.json.
/// The site is the one "Payroll Filings" leaves, with the seed of README.md: the person Riley Chen with a user, the
/// contractor Dana Brooks, two more pay runs (one still Approved) and the SSA registration.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-check", CheckAsync),
        ("04-close", CloseAsync),
        ("05-w2", W2Async),
        ("06-1099", NecAsync),
        ("07-file", FileAsync),
        ("08-efw2", Efw2Async),
        ("09-reopen", ReopenAsync),
    ];

    private const string Staff = "riley.chen";

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Off camera: signs the person Riley Chen in and saves the session as state-riley.chen.json in the workspace.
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

    private static async Task OpenFilingsAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/filings");
        await scene.PauseAsync(700);
    }

    private static ILocator FilingRow(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.First;
    }

    private static async Task OpenFilingRowAsync(Scene scene, params string[] texts)
    {
        var open = FilingRow(scene, texts).Locator("a").Filter(new() { HasTextRegex = Exact("Open") }).First;
        await scene.ClickAndWaitForNavigationAsync(open);
        await scene.PauseAsync(600);
    }

    private static ILocator CardWith(Scene scene, string header)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = Exact(header) }) }).First;

    private static ILocator Line(Scene scene, string box)
        => CardWith(scene, "Fields").Locator("tbody tr").Filter(new() { Has = scene.Page.Locator("td", new() { HasTextRegex = Exact(box) }) }).First;

    private static async Task ShowLinesAsync(Scene scene, int each, params string[] boxes)
    {
        foreach (var box in boxes)
        {
            var row = Line(scene, box);

            if (await row.CountAsync() == 0)
            {
                continue;
            }

            await row.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(row, padding: 3);
            await scene.PauseAsync(each);
            await scene.ClearHighlightsAsync();
        }
    }

    // The bottom bar button (the secondary ones may sit in a menu of the bar).
    private static async Task<ILocator> BarButtonAsync(Scene scene, string text)
    {
        var button = scene.Page.Locator(".action-bar-bottom button, .action-bar-bottom a").Filter(new() { HasTextRegex = Exact(text) }).First;

        if (!await button.IsVisibleAsync())
        {
            var more = scene.Page.Locator(".action-bar-bottom [data-bs-toggle=dropdown], .action-bar-bottom .dropdown-toggle, .action-bar-bottom .more-actions").First;

            if (await more.CountAsync() > 0)
            {
                await scene.ClickAsync(more, pauseAfter: 600);
            }
        }

        return button;
    }

    // Fills in the card Mark as filed: the day and the confirmation number.
    private static async Task FillFiledAsync(Scene scene, string day, string reference)
    {
        var date = scene.Page.Locator("#filedOn");
        await date.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(date, pauseAfter: 150);
        await date.FillAsync(day);
        await scene.PauseAsync(350);
        await scene.TypeAsync(scene.Page.Locator("#reference"), reference, 22);
        await scene.PauseAsync(400);
    }

    private static async Task MarkFiledAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(await BarButtonAsync(scene, "Mark as Filed"));
        await scene.PauseAsync(1200);
    }

    // The Year End page for a year: type it and click Show.
    private static async Task ShowYearAsync(Scene scene, string year)
    {
        var box = scene.Page.Locator("#year");
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, year, 60);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Show") }).First);
        await scene.PauseAsync(700);
    }

    // Shows the PDF the link would download as a page of a viewer (the recording browser has none): the file is fetched and
    // drawn off the camera, then put over the page. The page of the PDF scrolls inside the overlay.
    private static async Task ShowPdfAsync(Scene scene, ILocator link)
    {
        var href = await link.GetAttributeAsync("href");
        var pdf = Path.Combine(Path.GetTempPath(), "year-end-person.pdf");
        var png = Path.Combine(Path.GetTempPath(), "year-end-person.png");

        await scene.OffCameraAsync(async () =>
        {
            var response = await scene.Context.APIRequest.GetAsync(BaseUrl + href);
            await File.WriteAllBytesAsync(pdf, await response.BodyAsync());
            var script = Path.Combine(Root, "recorder", "pdf-to-png.py");
            using var process = Process.Start(new ProcessStartInfo("python", $"\"{script}\" \"{pdf}\" \"{png}\" 1.8") { UseShellExecute = false, CreateNoWindow = true });
            await process.WaitForExitAsync();
        }, 300);

        var data = Convert.ToBase64String(await File.ReadAllBytesAsync(png));
        await scene.Page.EvaluateAsync(@"data => {
            const overlay = document.createElement('div');
            overlay.id = 'pdf-viewer';
            overlay.style.cssText = 'position:fixed;inset:0;z-index:99999;background:#525659;overflow:auto;padding:24px 0;';
            const image = document.createElement('img');
            image.src = 'data:image/png;base64,' + data;
            image.style.cssText = 'display:block;margin:0 auto;width:min(980px,70vw);box-shadow:0 2px 12px rgba(0,0,0,.5);background:#fff;';
            overlay.appendChild(image);
            document.body.appendChild(overlay);
        }", data);
        await scene.PauseAsync(700);
    }

    private static async Task ScrollPdfAsync(Scene scene, int pixels)
    {
        await scene.MoveToAsync(Scene.Width / 2.0, Scene.Height / 2.0);

        for (var i = 0; i < 10; i++)
        {
            await scene.Page.Mouse.WheelAsync(0, pixels / 10f);
            await scene.PauseAsync(40);
        }
    }
}
