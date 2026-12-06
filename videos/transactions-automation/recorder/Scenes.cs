using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 05-mine and 06-account are recorded as the customer
/// Jamie Chen, the others as the administrator. Only 04-schedule saves anything (the reminder steps).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-schedule", ScheduleAsync),
        ("05-mine", MineAsync),
        ("06-account", AccountAsync),
        ("07-workflows", WorkflowsAsync),
        ("08-connect", ConnectAsync),
        ("09-permissions", PermissionsAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs the fake customer in off the camera, and saves the session as state-<user>.json in the workspace.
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

    public static async Task PrepareAsync(IBrowser browser) => await SaveSignInAsync(browser, "jamie.chen");

    private static ILocator NavButton(Scene scene, string text, bool last)
    {
        var buttons = scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text });
        return last ? buttons.Last : buttons.First;
    }

    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        for (var i = 0; i < groups.Length; i++)
        {
            var button = NavButton(scene, groups[i], i > 0);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(500);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3') or contains(@class,'mb-2') or contains(@class,'form-check')][1]");

    private static ILocator Setting(Scene scene, string name) => scene.Page.Locator($"[id='ISite_TransactionReminderSettings_{name}']");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("form button[type=submit].btn-primary").Last;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/transactions");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Reminders"), "Reminders", 1000);
            await ShowAsync(scene, Wrap(Setting(scene, "Enabled")), "Enable scheduled reminders", 2200);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await ShowAsync(scene, Wrap(Setting(scene, "FirstReminderDelayDays")), "First reminder delay (days)", 2400);
            await ShowAsync(scene, Wrap(Setting(scene, "ReminderIntervalDays")), "Reminder interval (days)", 2400);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ShowAsync(scene, Wrap(Setting(scene, "MaxReminders")), "Maximum reminders", 2400);
            await ShowAsync(scene, Wrap(Setting(scene, "UpcomingReminderDays")), "Remind before the due date (days)", 2400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Settings/transactions");
        await scene.StartCaptureAsync();

        await scene.StepAsync("step-1", async () =>
        {
            await ScrollToAsync(Setting(scene, "Steps"), "center");
            await scene.PauseAsync(800);
            await TypeInAsync(scene, Setting(scene, "Steps"), "-3, 0, 7, 14, 30", 90);
            await ShowAsync(scene, Wrap(Setting(scene, "Steps")), "Reminder steps (days)", 3200);
        });

        await scene.StepAsync("step-2", async () =>
        {
            await ScrollToAsync(Card(scene, "Sending Hours"), "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Card(scene, "Sending Hours"), "Sending Hours", 1000);
            await ShowAsync(scene, Wrap(Setting(scene, "SendFromHour")), "Send between", 1800);
            await ShowAsync(scene, Wrap(Setting(scene, "SendUntilHour")), "and", 1600);
        });

        await scene.StepAsync("step-3", async () =>
        {
            await ScrollToAsync(Card(scene, "Card Retries"), "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Wrap(Setting(scene, "ChargeRetryDays")), "Retry a declined card after (days)", 2400);
            await ScrollToAsync(SaveBtn(scene), "center");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task MineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/my-transactions");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1002" }).First;
            await ShowAsync(scene, row, "Invoice INV-1002", 1500);
            await ShowAsync(scene, row.Locator(".badge").First, "Status", 1300);
            var paid = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1003" }).First;
            await ShowAsync(scene, paid, "Paid", 1500);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            var search = scene.Page.Locator("input[name='Options.Search']");
            await TypeInAsync(scene, search, "1002", 80);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(1400);
            search = scene.Page.Locator("input[name='Options.Search']");
            await search.FillAsync(string.Empty);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(500);
            var status = scene.Page.Locator("select[name='Options.Status']");
            await OpenListAsync(scene, status, rows: 8, pauseAfter: 1800);
            await CloseListAsync(scene, status);
            await scene.Page.Keyboard.PressAsync("Escape");
            var view = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1002" }).First.Locator("a", new() { HasTextString = "View" }).Last;
            await scene.ClickAsync(view, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("Transaction/Detail", StringComparison.OrdinalIgnoreCase));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            var history = scene.Page.Locator("div, section").Filter(new() { HasTextString = "History" }).Last;
            await ScrollToAsync(scene.Page.GetByText("History", new() { Exact = true }).First, "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.GetByText("View receipt").First, "View receipt", 1600);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Pay Now" }).First, "Pay Now", 2000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/my-transactions']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("#my-transactions-outstanding"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, input").Filter(new() { HasTextString = "Filter" }).First);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Receipt" }).First, "Receipt", 1500);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Invoice INV" }).Last, "Invoice", 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Pay Now" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            var another = scene.Page.GetByText("Pay another amount").First;
            await ShowAsync(scene, another, "Pay another amount", 2400);
            await ShowAsync(scene, scene.Page.Locator("button, input[type=submit]").Filter(new() { HasTextString = "Pay This Amount" }).First, "Pay This Amount", 2000);
            await scene.PauseAsync(800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task WorkflowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Overdue balances" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Task.Delay(1500);
        await scene.StartCaptureAsync();


        await scene.StepAsync("wf-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-events']"), pauseAfter: 600);
            var group = scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title button", new() { HasTextString = "Transactions" }) }).First;
            if (await group.Locator(".wfd-toolbox-category-title button").GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(group.Locator(".wfd-toolbox-category-title button"), pauseAfter: 500);
            }

            await ScrollToAsync(group, "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, group, "Transactions", 3600);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".wfd-node-edit").First, pauseAfter: 1200);
            var body = scene.Page.Locator(".wfd-activity-panel-body");
            var boxes = body.Locator("input[type=text], input:not([type])");
            var box = boxes.Last;
            await ScrollToAsync(boxes.Nth(await boxes.CountAsync() - 2), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Wrap(boxes.Nth(await boxes.CountAsync() - 2)), "Sources", 2200);
            await ShowAsync(scene, Wrap(box), "Reference types", 2200);
            await TypeInAsync(scene, box, "Invoice", 80);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".wfd-activity-panel-actions button").Last, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-tasks']"), pauseAfter: 600);
            var group = scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title button", new() { HasTextString = "Transactions" }) }).First;
            if (await group.Locator(".wfd-toolbox-category-title button").GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(group.Locator(".wfd-toolbox-category-title button"), pauseAfter: 500);
            }

            await ScrollToAsync(group, "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, group, "Transactions", 3600);
        });

        await scene.HoldAsync(2);
    }

    private static ILocator Perm(Scene scene, string label)
        => scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($"^\\s*(Allow )?{Regex.Escape(label)}\\s*$") }).First;

    private static async Task ConnectAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("con-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings"], "/Admin/webhooks");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Contoso Books" }).First.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            var overdue = scene.Page.Locator("input[value='transaction.overdue']");
            await ScrollToAsync(scene.Page.Locator("input[value='transaction.created']"), "center");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Wrap(scene.Page.Locator("input[value='transaction.payment-recorded']")).Locator("label").First, pauseAfter: 600);
            await scene.ClickAsync(Wrap(overdue).Locator("label").First, pauseAfter: 600);
            await ShowAsync(scene, Wrap(scene.Page.Locator("input[value='transaction.payment-recorded']")), "Transaction payment recorded", 1800);
            await ShowAsync(scene, Wrap(overdue), "Transaction overdue", 1800);
        });

        await scene.StepAsync("con-2", async () =>
        {
            await GoMenuAsync(scene, ["Reports"], "/Admin/reports/designs");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 2500);
        });

        await scene.StepAsync("con-3", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Ledger move" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalSteps']"), pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator("#modalSteps a.nav-link[href='#commerce']"), pauseAfter: 1000);
            var card = scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextRegex = new Regex("^\\s*Transactions\\s*$") }) }).First;
            await ShowAsync(scene, card, "Transactions", 3000);
            var terms = scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextString = "Payment terms" }) }).First;
            await ShowAsync(scene, terms, "Payment terms", 1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Customer Portal" }).First.Locator("a.edit, a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            await ScrollToAsync(Perm(scene, "Manage transactions"), "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Perm(scene, "Manage transactions"), "Manage transactions", 2200);
            await ShowAsync(scene, Perm(scene, "Manage transaction settings"), "Manage transaction settings", 2200);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await ShowAsync(scene, Perm(scene, "View own transactions"), "View own transactions", 2400);
            await ScrollToAsync(Perm(scene, "Manage payment terms"), "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Perm(scene, "Manage payment terms"), "Manage payment terms", 2400);
        });

        await scene.HoldAsync(2);
    }
}
