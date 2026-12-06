using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Check Register video, one method per "clip" of storyboard.json. They start from the checks the
/// previous video left, an old hand-written check and a workflow that marks stale checks; see README.md. The clips
/// change the checks and run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-read", ReadAsync),
        ("04-clear", ClearAsync),
        ("05-void", VoidAsync),
        ("06-reissue", ReissueAsync),
        ("07-stale", StaleAsync),
        ("08-positive", PositiveAsync),
        ("09-permissions", PermissionsAsync),
    ];

    private const string Checks = "/Admin/banking/checks";
    private const string Recipes = "/Admin/Recipes";
    private const string Pipelines = "/Admin/DataPipelines";
    private const string Roles = "/Admin/Roles/Index";

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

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

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator AddButton(Scene scene, string name = "Add Bank Account")
        => scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card, fieldset, .ta-card").Filter(new() { Has = scene.Page.Locator("h1,h2,h3,h4,h5,h6,.card-header,legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // The picker with a live search (bootstrap-select): open it, type, pick an option.
    private static async Task PickOwnerAsync(Scene scene, string buttonText, string search, string option)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = buttonText }).First, pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 800);
    }

    // Off the camera: the list, then a row's Edit.
    private static async Task OpenEditOffCameraAsync(Scene scene, string listPath, string row)
    {
        await scene.Page.GotoAsync(BaseUrl + listPath);
        await RowButton(scene, row, "Edit").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/edit/", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs a fake user in off the camera, and saves the session as state-<user>.json in the workspace.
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

    // The confirmation dialog of the admin: its last button confirms.
    private static async Task ConfirmAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .modal-footer button").Last);

    private static async Task RowMenuAsync(Scene scene, string row, string item)
    {
        await scene.ClickAsync(RowOf(scene, row).Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 900);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(item)}\s*$") }).First, pauseAfter: 1400);
    }

    // A date box takes its digits segment by segment, so the click goes on the month, the left part of the box.
    private static async Task TypeDateAsync(Scene scene, ILocator box, string digits)
    {
        await scene.ClickAsync(box, offsetX: -48, pauseAfter: 400);
        await scene.Page.Keyboard.TypeAsync(digits, new() { Delay = 120 });
        await scene.PauseAsync(500);
    }

    private static ILocator Notice(Scene scene, string text)
        => scene.Page.Locator(".notification, .alert, .toast, .message-error").Filter(new() { HasTextString = text }).First;




    private static ILocator ActionsMenu(Scene scene) => scene.Page.Locator(".actions-menu.show").First;

    private static ILocator CheckRow(Scene scene, params string[] texts) => RowOf(scene, texts);

    // Opens the Actions of a row and clicks one of its items.
    private static async Task CheckActionAsync(Scene scene, ILocator row, string item, bool confirm, bool navigates = false)
    {
        await scene.ClickAsync(row.Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
        var entry = ActionsMenu(scene).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(item)}\s*$") }).First;

        if (navigates)
        {
            await scene.ClickAndWaitForNavigationAsync(entry);
            return;
        }

        await scene.ClickAsync(entry, pauseAfter: 1400);

        if (confirm)
        {
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body").First, item, 3000);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1400);
        }
    }

    private static ILocator StatusFilter(Scene scene) => scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All statuses" }).First;

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Checks);
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(CheckRow(scene, "Fabrikam Inc"));
            await ShowAsync(scene, CheckRow(scene, "Fabrikam Inc"), "Number, account, payee, amount, date, memo", 4200);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await ShowAsync(scene, CheckRow(scene, "Check 5004"), "Voided, spoiled, with its void date", 3600);
            await ShowAsync(scene, CheckRow(scene, "Check 214"), "Written by hand", 2800);
            await ShowAsync(scene, CheckRow(scene, "Check 187"), "Stale", 2800);
        });

        await scene.StepAsync("read-3", async () =>
        {
            var search = scene.Page.GetByPlaceholder("Search by payee or check number");
            await scene.TypeAsync(search, "Fabrikam", delay: 90);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(2200);
            await ShowAsync(scene, CheckRow(scene, "Check 5001"), "One row", 2400);
            await search.FillAsync("");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1800);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All bank accounts" }).First, pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await scene.ClickAsync(StatusFilter(scene), pauseAfter: 1400);
        });

        await scene.StepAsync("read-4", async () =>
        {
            foreach (var status in new[] { "Waiting to print", "Issued", "Printed", "Cleared", "Voided", "Stop payment", "Reissued", "Stale" })
            {
                await scene.MoveToAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(status)}\s*$") }).First);
                await scene.PauseAsync(500);
            }

            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex(@"^\s*All statuses\s*$") }).First, pauseAfter: 1800);
        });
    }

    private static async Task ClearAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("clr-1", async () =>
        {
            await scene.PauseAsync(1000);
            await CheckActionAsync(scene, CheckRow(scene, "Check 5002"), "Mark Cleared", confirm: true);
            await ShowAsync(scene, Notice(scene, "paid by the bank"), "Recorded as paid", 2400);
            await ShowAsync(scene, CheckRow(scene, "Check 5002"), "Cleared", 2800);
        });

        await scene.StepAsync("clr-2", async () =>
        {
            await CheckActionAsync(scene, CheckRow(scene, "Check 5002"), "Mark Not Cleared", confirm: true);
            await ShowAsync(scene, Notice(scene, "no longer recorded as paid"), "Not paid after all", 2400);
            await ShowAsync(scene, CheckRow(scene, "Check 5002"), "Printed again", 2800);
        });
    }

    private static async Task VoidAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("void-1", async () =>
        {
            await scene.PauseAsync(1000);
            await CheckActionAsync(scene, CheckRow(scene, "Check 5005"), "Void", confirm: false, navigates: true);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".alert, .callout, .bg-warning-subtle").Filter(new() { HasTextString = "once it is voided" }).First, "It keeps its number", 5200);
        });

        await scene.StepAsync("void-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "What the check paid is reversed on this date"), "The void date", 6200);
        });

        await scene.StepAsync("void-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Wrong amount", delay: 80);
            await ShowAsync(scene, Hint(scene, "Such as a wrong amount or a lost check"), "Why it is voided", 2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Void\s*$") }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "keeps its number"), "Voided", 2800);
            await ShowAsync(scene, CheckRow(scene, "Check 5005"), "Voided, with its void date", 3400);
        });
    }

    private static async Task ReissueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stop-1", async () =>
        {
            await scene.PauseAsync(1000);
            await CheckActionAsync(scene, CheckRow(scene, "Check 5003"), "Stop Payment", confirm: true);
            await ShowAsync(scene, Notice(scene, "Stop payment recorded"), "Ask the bank to stop it too", 3200);
            await ShowAsync(scene, CheckRow(scene, "Check 5003"), "Stop payment", 2800);
        });

        await scene.StepAsync("stop-2", async () =>
        {
            await CheckActionAsync(scene, CheckRow(scene, "Check 5003"), "Reissue", confirm: true);
            await ShowAsync(scene, Notice(scene, "replaces check 5003"), "A new check replaces it", 3000);
            await ShowAsync(scene, CheckRow(scene, "Check 5003"), "Reissued", 2400);
            await ShowAsync(scene, CheckRow(scene, "Jamie Chen", "Waiting to print"), "Waiting to print", 3000);
        });

        await scene.StepAsync("stop-3", async () =>
        {
            await CheckActionAsync(scene, CheckRow(scene, "Check 5003"), "Mark Cleared", confirm: true);
            var row = CheckRow(scene, "Check 5003");
            await ShowAsync(scene, row, "Cleared: paid after reissue", 3000);
            await scene.MoveToAsync(row.Locator(".badge, [title]").Filter(new() { HasTextString = "Paid after reissue" }).First);
            await scene.PauseAsync(2600);
        });
    }

    private static async Task StaleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stale-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAsync(StatusFilter(scene), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex(@"^\s*Stale\s*$") }).First, pauseAfter: 600);
            await scene.PauseAsync(2000);
            await ShowAsync(scene, CheckRow(scene, "Check 187"), "Stale: older than 180 days", 4200);
        });

        await scene.StepAsync("stale-2", async () =>
        {
            await scene.ClickAsync(CheckRow(scene, "Check 187").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
            await ShowAsync(scene, ActionsMenu(scene), "Reissue, Mark Cleared, Void", 4200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Stale" }).First, pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex(@"^\s*All statuses\s*$") }).First, pauseAfter: 1800);
        });
    }

    private static async Task PositiveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pos-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], Recipes);
            await scene.PauseAsync(1200);
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "positive", delay: 90);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Checks: positive pay file"), "Checks: positive pay file", 3400);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-ChecksPositivePay"), pauseAfter: 1500);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, Notice(scene, "recipe"), "The recipe ran", 2800);
        });

        await scene.StepAsync("pos-2", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Data Pipelines"], Pipelines);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Positive pay file"), "Positive pay file: a draft", 3000);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Positive pay file", "Edit"));
            await scene.PauseAsync(2000);
            await ShowAsync(scene, scene.Page.Locator(".dpd-node").First, "Check register", 2600);
            await scene.ClickAsync(scene.Page.Locator(".dpd-node-edit").First, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".dpd-step-panel").First, "Source: Checks. Data set: Check register", 5200);
            var panel = scene.Page.Locator(".dpd-step-panel").First;
            await scene.ClickAsync(panel.GetByText("Fields", new() { Exact = true }).First, pauseAfter: 1200);
            var isVoid = panel.GetByText("[IsVoid]").First;
            await isVoid.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, isVoid.Locator("xpath=.."), "Void: checks that were voided", 4200);
        });

        await scene.StepAsync("pos-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".dpd-node").Last, "Positive pay CSV", 3000);
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Publish\s*$") }).First, "Publish when a delivery step is added", 3600);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], Roles);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Bank Clerk", "Edit"));
            await scene.PauseAsync(1200);
            await scene.Page.Locator("label").Filter(new() { HasTextString = "View the check register" }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            foreach (var name in new[] { "View the check register", "Issue and print checks", "Manage check layouts" })
            {
                await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = name }).First, name, 3000);
            }
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }
}
