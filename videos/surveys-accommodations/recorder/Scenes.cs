using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, on the sample survey "General knowledge quiz" (10 minutes, one attempt per person, closes at the end of
/// the month, identified), the users jamie.chen, marcus.hill (one attempt used) and priya.patel, and the user audience "Night shift".
/// </summary>
public static partial class Scenes
{
    private const string Survey = "General knowledge quiz";
    private const string QuizLink = "zNiT-c9XpcFXHY1jMp0HiQ";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-page", PageAsync),
        ("04-time", TimeAsync),
        ("05-attempt", AttemptAsync),
        ("06-dates", DatesAsync),
        ("07-revoke", RevokeAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    private static async Task SaveSignInAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State(user) });
        await context.CloseAsync();
    }

    public static async Task PrepareAsync(IBrowser browser)
    {
        await SaveSignInAsync(browser, "marcus.hill");
    }

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator ButtonOrLink(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).Or(scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true })).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 30)
    {
        await scene.ClickAsync(box, pauseAfter: 100);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(150);
    }

    private static ILocator Wrap(ILocator input)
        => input.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check') or contains(@class,'form-group')][1]");

    // Opens the Accommodations page of the quiz from the Surveys list, through the row's Actions menu.
    private static async Task OpenAccommodationsAsync(Scene scene, bool quiet)
    {
        async Task Go()
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(quiet ? 100 : 800);
            var row = Item(scene, Survey);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: quiet ? 200 : 900);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Accommodations" }).First);
            await scene.PauseAsync(quiet ? 100 : 900);
        }

        if (quiet)
        {
            await scene.OffCameraAsync(Go);
        }
        else
        {
            await Go();
        }
    }

    // Clicks a button that sends the form; the wait for the server is cut from the clip.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await scene.ClickAsync(button, pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await navigation;
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        });
    }

    // Opens the Accommodations page off the camera, then clicks Grant Accommodation on camera.
    private static async Task OpenGrantAsync(Scene scene, bool pageIsOpen = false)
    {
        if (!pageIsOpen)
        {
            await OpenAccommodationsAsync(scene, quiet: true);
        }

        await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Grant Accommodation"));
        await scene.PauseAsync(900);
    }

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pag-1", async () =>
        {
            await scene.PauseAsync(600);
            await OpenAccommodationsAsync(scene, quiet: false);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("pag-2", async () =>
        {
            var nav = scene.Page.Locator("nav").Filter(new() { HasTextString = "Analyze" }).Last;
            await scene.HighlightAsync(nav);
            await scene.PauseAsync(4500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task TimeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccommodationsAsync(scene, quiet: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tim-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Grant Accommodation"));
            await scene.PauseAsync(600);
            await TypeInAsync(scene, scene.Page.Locator("#UserName"), "jamie.chen");
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#UserName")));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tim-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#ExtraMinutes"), "5");
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#ExtraMinutes")));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tim-3", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#Reason"), "Reads with a screen reader");
            await scene.PauseAsync(800);
            await SubmitAsync(scene, Button(scene, "Grant"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("tim-4", async () =>
        {
            var row = Item(scene, "jamie.chen").Or(scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Reads with a screen reader" })).First;
            await scene.HighlightAsync(row);
            await scene.PauseAsync(4500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task AttemptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccommodationsAsync(scene, quiet: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("att-1", async () =>
        {
            await scene.PauseAsync(200);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Grant Accommodation"));
            await scene.PauseAsync(200);
            await TypeInAsync(scene, scene.Page.Locator("#UserName"), "marcus.hill", 14);
            await TypeInAsync(scene, scene.Page.Locator("#ExtraAttempts"), "1", 14);
            await TypeInAsync(scene, scene.Page.Locator("#Reason"), "Lost his connection during the quiz", 12);
            await scene.PauseAsync(200);
            await SubmitAsync(scene, Button(scene, "Grant"));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("att-2", async () =>
        {
            await scene.PauseAsync(5500);
        });

        await scene.StepAsync("att-3", async () =>
        {
            // Marcus: the quiz link starts again.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Context.ClearCookiesAsync();
                await scene.NavigateAsync("/Login");
                await scene.Page.Locator("#LoginForm_UserName").FillAsync("marcus.hill");
                await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
                await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
                await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
                await scene.NavigateAsync("/s/" + QuizLink);
                await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            });
            await scene.PauseAsync(1800);
            await SubmitAsync(scene, Button(scene, "Start"));
            await scene.PauseAsync(3500);
        });
    }

    private static async Task DatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccommodationsAsync(scene, quiet: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dat-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Grant Accommodation"));
            await scene.PauseAsync(700);
            await OpenListAsync(scene, scene.Page.Locator("#AudienceId"), 4, 2000);
            await CloseListAsync(scene, scene.Page.Locator("#AudienceId"));
            await PickAsync(scene, scene.Page.Locator("#AudienceId"), "Night shift", 1800);
        });

        await scene.StepAsync("dat-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Closes"), pauseAfter: 300);
            await scene.Page.Locator("#Closes").FillAsync("2027-01-07T23:59");
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#Opens")));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#Closes")));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("dat-3", async () =>
        {
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#ExtraMinutes")));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#ExtraAttempts")));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await TypeInAsync(scene, scene.Page.Locator("#Reason"), "Night shift is back after the closing date");
            await scene.PauseAsync(600);
            await SubmitAsync(scene, Button(scene, "Grant"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("dat-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Grant Accommodation"));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene.Page.Locator("#ContextKind"));
            await scene.PauseAsync(500);
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#ContextKind")));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Wrap(scene.Page.Locator("#ContextId")));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Cancel"));
            await scene.PauseAsync(800);
        });
    }

    private static async Task ScrollToAsync(ILocator target, string block = "center")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static async Task RevokeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccommodationsAsync(scene, quiet: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li, tr").Filter(new() { HasTextString = "marcus.hill" }).Last;
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Revoke" }).Or(row.GetByRole(AriaRole.Link, new() { Name = "Revoke" })).First, pauseAfter: 2500);
            var ok = scene.Page.Locator(".modal.show button, .modal.show a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*(Ok|OK|Yes|Revoke|Confirm)\\s*$") }).First;
            await SubmitAsync(scene, ok);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await scene.PauseAsync(5500);
        });
    }
}
