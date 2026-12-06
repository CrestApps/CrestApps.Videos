using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Approvals: Deciding Requests video, one method per "clip" of storyboard.json. They start from the
/// Contoso site with the seed described in README.md and run in order. admin asks, priya decides.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-ask", AskAsync),
        ("04-inbox", InboxAsync),
        ("05-request", RequestAsync),
        ("06-decide", DecideAsync),
        ("07-mine", MineAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs priya in and keeps her session in state-priya.json (the recorder's `prepare`).
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync("priya");
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State("priya") });
        await context.CloseAsync();
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchUserAsync(Scene scene, string statePath)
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

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    // Off camera: opens a pay run, which asks for the password once (and for 10 minutes), and confirms it.
    private static async Task ConfirmPasswordAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextRegex = new Regex(@"^\s*Open\s*$") }).First);

        if (scene.Page.Url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase))
        {
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("#Password").PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).Last;

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Bell(Scene scene) => scene.Page.Locator(".notification-navbar-container > button[aria-label='Notifications']").First;

    private static ILocator Notification(Scene scene, string text)
        => scene.Page.Locator(".notification-navbar-container .dropdown-menu a").Filter(new() { HasTextString = text }).First;

    private static ILocator Badge(Scene scene, string text)
        => scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // One row of the card "The request": the label and its value.
    private static ILocator Pair(Scene scene, string label)
        => scene.Page.Locator("dl.row > dt").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(label)}\s*$") }).First;

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // Opens a pay run from the list of pay runs (the run's own Open button).
    private static async Task OpenRunAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(RowButton(scene, name, "Open"));
        await scene.PauseAsync(700);
    }

    // The same, with no camera: submits a calculated run for approval.
    private static async Task SubmitRunOffCameraAsync(Scene scene, string name)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await RowButton(scene, name, "Open").ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var submit = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit for Approval" });

        if (await submit.CountAsync() > 0)
        {
            await submit.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    // Picks an option of a filter drawn with a searchable list.
    private static async Task FilterAsync(Scene scene, string id, string option)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{id}']"), pauseAfter: 700);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(option)}\s*$") }).First);
        await scene.PauseAsync(600);
    }

    // ----- 03-ask -----

    private static async Task AskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-1", async () =>
        {
            await MenuPathAsync(scene, ["Payroll"], "/Admin/payroll/pay-runs");
            await scene.PauseAsync(700);
            await OpenRunAsync(scene, "Regular pay 1");
            await ShowAsync(scene, Badge(scene, "Calculated"), null, 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit for Approval" }));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ask-2", async () =>
        {
            await ShowAsync(scene, Badge(scene, "Waiting for approval"), null, 1600);
            await ShowAsync(scene, scene.Page.GetByText("Approval:").First.Locator("xpath=.."), null, 2600);
        });

        await scene.StepAsync("ask-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Open the approval request" }));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("You asked for this approval").First, null, 2600);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Withdraw\s*$") }).First.Locator("xpath=.."), null, 2600);
        });
    }

    // ----- 04-inbox -----

    private static async Task InboxAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await SubmitRunOffCameraAsync(scene, "Regular pay 2");
        await SubmitRunOffCameraAsync(scene, "Regular pay 3");
        await SwitchUserAsync(scene, State("priya"));
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("inbox-1", async () =>
        {
            await scene.ClickAsync(Bell(scene), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".notification-navbar-container .dropdown-menu a").First, null, 3200);
        });

        await scene.StepAsync("inbox-2", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await MenuPathAsync(scene, ["Approvals"], "/Admin/approvals");
            await scene.PauseAsync(800);
            await ShowAsync(scene, RowOf(scene, "Regular pay 1"), null, 2200);
            await ShowAsync(scene, RowOf(scene, "Regular pay 2"), null, 1600);
        });

        await scene.StepAsync("inbox-3", async () =>
        {
            await ShowAsync(scene, Badge(scene, "Yours to decide"), null, 2200);
            await FilterAsync(scene, "approval-requests-type", "Pay run");
            await scene.PauseAsync(1200);
        });
    }

    // ----- 05-request -----

    private static async Task RequestAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, State("priya"));
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/approvals");
        await scene.StartCaptureAsync();

        await scene.StepAsync("req-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 1", "Open"));
            await scene.PauseAsync(700);

            foreach (var label in new[] { "Type", "Asked", "Policy", "Requested by", "Amount", "Due", "Status" })
            {
                await ShowAsync(scene, Pair(scene, label).Locator("xpath=following-sibling::dd[1]"), null, 700);
            }
        });

        await scene.StepAsync("req-2", async () =>
        {
            await ShowAsync(scene, Pair(scene, "Status").Locator("xpath=following-sibling::dd[1]"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Open what this is about" }));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, CardOf(scene, "Totals"), null, 2200);
        });
    }

    // ----- 06-decide -----

    private static async Task DecideAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, State("priya"));
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/approvals");
        await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 1", "Open"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("dec-1", async () =>
        {
            await scene.PauseAsync(900);
            var card = CardOf(scene, "Your Decision");
            await ScrollToAsync(scene, card, 200);
            await ShowAsync(scene, card, null, 1800);
            await scene.TypeAsync(scene.Page.Locator("#Note"), "Totals match the time sheets.", delay: 40);
            await scene.PauseAsync(700);
            await scene.HighlightAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve", Exact = true }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("dec-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve", Exact = true }).First);
            await scene.PauseAsync(1800);
            await MenuPathAsync(scene, ["Payroll"], "/Admin/payroll/pay-runs");
            await scene.PauseAsync(600);
            await OpenRunAsync(scene, "Regular pay 1");
            await ShowAsync(scene, Badge(scene, "Approved"), null, 2200);
        });

        await scene.StepAsync("dec-3", async () =>
        {
            await MenuPathAsync(scene, ["Approvals"], "/Admin/approvals");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 2", "Open"));
            await scene.PauseAsync(600);
            var card = CardOf(scene, "Your Decision");
            await ScrollToAsync(scene, card, 200);
            await scene.TypeAsync(scene.Page.Locator("#Note"), "Jordan's overtime is missing. Add it and submit again.", delay: 35);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Reject", Exact = true }).First);
            await scene.PauseAsync(2200);
        });
    }

    // ----- 07-mine -----

    private static async Task MineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            await MenuPathAsync(scene, ["Approvals"], "/Admin/approvals");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "My requests" }));
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='approval-requests-status']"), pauseAfter: 600);

            foreach (var option in new[] { "Waiting for a decision", "Approved", "Rejected", "Withdrawn", "All requests" })
            {
                await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(option)}\s*$") }).First, null, 450);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex(@"^\s*Rejected\s*$") }).First);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Regular pay 2").Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*(View|Open)\s*$") }).First);
            await scene.PauseAsync(800);
            var card = CardOf(scene, "Decisions");
            await ScrollToAsync(scene, card, 200);
            await ShowAsync(scene, card, null, 3600);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            await scene.ClickAsync(Bell(scene), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".notification-navbar-container .dropdown-menu a").First, null, 2200);
            await ShowAsync(scene, scene.Page.Locator(".notification-navbar-container .dropdown-menu a").Nth(1), null, 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("mine-4", async () =>
        {
            await scene.NavigateAsync("/Admin/approvals?view=Mine");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Regular pay 3").Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*(View|Open)\s*$") }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Withdraw\s*$") }).First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show, .bootbox, [role=dialog]").First, null, 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button, .bootbox button").Filter(new() { HasTextRegex = new Regex(@"^\s*Withdraw\s*$") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("mine-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "All requests" }).First);
            await scene.PauseAsync(600);
            await FilterAsync(scene, "approval-requests-status", "All requests");
            await scene.PauseAsync(2400);
        });
    }
}
