using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Writing and Printing Checks video, one method per "clip" of storyboard.json. They run in order on
/// one site: each leaves the checks the next one uses; see README.md. The PDF files a print answers with are
/// downloaded, never shown.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-numbers", NumbersAsync),
        ("04-write", WriteAsync),
        ("05-hand", HandAsync),
        ("06-edit", EditAsync),
        ("07-print", PrintAsync),
        ("08-run", RunAsync),
        ("09-reprint", ReprintAsync),
    ];

    private const string Checks = "/Admin/banking/checks";
    private const string AccountLabel = "Contoso Operating";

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



    private static ILocator CheckField(Scene scene, string name) => scene.Page.Locator($"#CheckRecord_{name}");

    private static ILocator ActionsMenu(Scene scene) => scene.Page.Locator(".actions-menu.show").First;

    // A list whose options are told apart by their text, not by the value the site gave them.
    private static async Task PickAsync(Scene scene, ILocator select, string text, int pause = 1200)
    {
        var value = await select.Locator("option").Filter(new() { HasTextString = text }).First.GetAttributeAsync("value");
        await scene.SelectAsync(select, value, pause);
    }

    private static async Task WriteCheckOffCameraAsync(Scene scene, string payee, string amount, string memo)
    {
        var page = scene.Page;
        await page.GotoAsync(BaseUrl + Checks + "/issue");
        var select = CheckField(scene, "BankAccountId");
        await select.SelectOptionAsync(await select.Locator("option").Filter(new() { HasTextString = AccountLabel }).First.GetAttributeAsync("value"));
        await CheckField(scene, "PayeeName").FillAsync(payee);
        await CheckField(scene, "Amount").FillAsync(amount);
        await CheckField(scene, "Memo").FillAsync(memo);
        await page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Issue\s*$") }).Last.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task NumbersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("num-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Checks);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Jamie Chen"), "No number yet: waiting to print", 3200);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Next Numbers"));
            await scene.PauseAsync(1000);
            await ShowAsync(scene, CardOf(scene, "Now"), "The next number of each account", 4200);
        });

        await scene.StepAsync("num-2", async () =>
        {
            await PickAsync(scene, scene.Page.Locator("#BankAccountId"), AccountLabel);
            await scene.TypeAsync(scene.Page.Locator("#NextNumber"), "5001", delay: 120);
            await ShowAsync(scene, Hint(scene, "The number printed on the first check of the new stock"), "The first check of the new stock", 4200);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "gets number 5001"), "The next check gets 5001", 2800);
            await ShowAsync(scene, CardOf(scene, "Now"), "Now: 5001", 3000);
        });
    }

    private static async Task WriteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wri-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Write a Check"));
            await scene.PauseAsync(1200);
            await PickAsync(scene, CheckField(scene, "BankAccountId"), AccountLabel);
            await ShowAsync(scene, Hint(scene, "One of the business's own checking or savings accounts"), "The business's own accounts", 3800);
        });

        await scene.StepAsync("wri-2", async () =>
        {
            await scene.HighlightAsync(CheckField(scene, "Numbering"), "Check number");
            await scene.PauseAsync(2600);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Hint(scene, "The account's next number now"), "Three ways to number a check", 6200);
        });

        await scene.StepAsync("wri-3", async () =>
        {
            await scene.SelectAsync(CheckField(scene, "Numbering"), "AtPrint", 2600);
            await scene.SelectAsync(CheckField(scene, "Numbering"), "Next", 1800);
        });

        await scene.StepAsync("wri-4", async () =>
        {
            await scene.TypeAsync(CheckField(scene, "PayeeName"), "Fabrikam Inc", delay: 70);
            await scene.TypeAsync(CheckField(scene, "Amount"), "1250.00", delay: 90);
            await scene.TypeAsync(CheckField(scene, "Memo"), "Invoice 1042", delay: 60);
            await CheckField(scene, "PayeeAddress_Country").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Hint(scene, "Optional. It prints for a window envelope"), "Optional: for a window envelope", 3000);
            await scene.SelectAsync(CheckField(scene, "PayeeAddress_Country"), "US", 1400);
            await scene.TypeAsync(CheckField(scene, "PayeeAddress_AddressLine1"), "500 Pine Street", delay: 60);
            await scene.TypeAsync(CheckField(scene, "PayeeAddress_City"), "Seattle", delay: 70);
            await scene.SelectAsync(CheckField(scene, "PayeeAddress_Region"), "Washington", 1000);
            await scene.TypeAsync(CheckField(scene, "PayeeAddress_PostalCode"), "98101", delay: 90);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("wri-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Issue\s*$") }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "5001 has been issued"), "Check 5001 is issued", 3000);
            await ShowAsync(scene, RowOf(scene, "Fabrikam Inc"), "Issued", 3200);
        });
    }

    private static async Task HandAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("hand-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Write a Check"));
            await scene.PauseAsync(1000);
            await PickAsync(scene, CheckField(scene, "BankAccountId"), AccountLabel, 900);
            await scene.SelectAsync(CheckField(scene, "Numbering"), "Handwritten", 1500);
            await scene.TypeAsync(CheckField(scene, "Number"), "214", delay: 140);
            await scene.TypeAsync(CheckField(scene, "PayeeName"), "Northwind Traders", delay: 70);
            await scene.TypeAsync(CheckField(scene, "Amount"), "310.00", delay: 90);
            await TypeDateAsync(scene, CheckField(scene, "CheckDate"), "12012026");
            await scene.TypeAsync(CheckField(scene, "Memo"), "Office supplies", delay: 60);
            await CheckField(scene, "Number").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("hand-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "The check is recorded as printed"), "Recorded as printed", 4800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Issue\s*$") }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "written by hand"), "Check 214 is recorded", 3000);
            await ShowAsync(scene, RowOf(scene, "Northwind Traders"), "Printed, written by hand", 3600);
        });
    }

    private static async Task EditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("edit-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAsync(RowOf(scene, "Jamie Chen").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
            await ShowAsync(scene, ActionsMenu(scene), "Waiting to print: Edit, Print, Void", 3200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
            await scene.ClickAsync(RowOf(scene, "Fabrikam Inc").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
            await ShowAsync(scene, ActionsMenu(scene), "Issued: Edit, Reissue, Void", 3000);
            await scene.ClickAndWaitForNavigationAsync(ActionsMenu(scene).Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".alert, .callout, .bg-info-subtle").Filter(new() { HasTextString = "has not printed yet" }).First, "Not printed yet: it can still change", 4200);
        });

        await scene.StepAsync("edit-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "The bank account and the number don't change"), "The account and the number stay", 4600);
            await CheckField(scene, "Amount").FillAsync("");
            await scene.TypeAsync(CheckField(scene, "Amount"), "1275.00", delay: 100);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("edit-3", async () =>
        {
            var reason = CardOf(scene, "Change").Locator("input[type=text]").First;
            await reason.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(reason, "Wrong amount", delay: 70);
            await ShowAsync(scene, Hint(scene, "Optional, such as a wrong amount"), "Kept in the history of the change", 3800);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "5001 has been saved"), "Saved", 2600);
            await ShowAsync(scene, RowOf(scene, "Fabrikam Inc"), "1,275.00", 3200);
        });
    }

    private static async Task PrintAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);

        // Off the camera: the second check that prints with the first (once only).
        if (!(await scene.Page.ContentAsync()).Contains("Adventure Works", StringComparison.Ordinal))
        {
            await WriteCheckOffCameraAsync(scene, "Adventure Works", "480.00", "Invoice 1043");
            await scene.Page.GotoAsync(BaseUrl + Checks);
        }

        await scene.StartCaptureAsync();

        await scene.StepAsync("print-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAsync(RowOf(scene, "Fabrikam Inc").Locator("input[type=checkbox]").First, pauseAfter: 600);
            await scene.ClickAsync(RowOf(scene, "Adventure Works").Locator("input[type=checkbox]").First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First.Locator("xpath=ancestor::*[contains(@class,'list-management') or contains(@class,'row') or self::div][1]"), "2 selected", 1800);
            await scene.ClickAsync(scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").Last, "Print with a layout");
            await scene.PauseAsync(3600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "default layout" }).First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: 2500);
        });

        await scene.StepAsync("print-2", async () =>
        {
            await scene.PauseAsync(2500);
            await scene.NavigateAsync(Checks);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Fabrikam Inc"), "Printed", 3000);
            await ShowAsync(scene, RowOf(scene, "Adventure Works"), "Printed", 3000);
        });
    }

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Print Queued Checks"));
            await scene.PauseAsync(1200);
            await PickAsync(scene, scene.Page.Locator("#print-run-account"), AccountLabel);
            await ShowAsync(scene, Hint(scene, "A print run prints the checks of one bank account"), "One bank account at a time", 4200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Show Its Checks" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("run-2", async () =>
        {
            var card = CardOf(scene, "Checks Waiting to Print");
            await ShowAsync(scene, card, "Oldest first", 3600);
            await ShowAsync(scene, Hint(scene, "They print in this order"), "Clear a check to leave it for another run", 4200);
            var marcus = card.Locator(".form-check").Filter(new() { HasTextString = "Marcus Hill" }).Last.Locator("input[type=checkbox]").First;
            await scene.ClickAsync(marcus, pauseAfter: 1200);
            await scene.ClickAsync(marcus, pauseAfter: 1200);
        });

        await scene.StepAsync("run-3", async () =>
        {
            var card = CardOf(scene, "Check Stock");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Hint(scene, "The account's default layout is chosen for you"), "Woodgrove pre-printed", 3800);
            await ShowAsync(scene, Hint(scene, "The number printed on the top sheet"), "First sheet: 5003", 5200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Continue" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Load sheets 5003 to 5005"), "Nothing is recorded until you confirm", 5200);
            await scene.ClickAsync(scene.Page.Locator("button[type=submit], a.btn").Filter(new() { HasTextString = "Download the Checks" }).First, pauseAfter: 2500);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("run-5", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Tick each sheet that misprinted"), "Tick a sheet that misprinted", 4800);
            var sheet = scene.Page.Locator(".form-check").Filter(new() { HasTextString = "Sheet 5004 misprinted" }).Last.Locator("input[type=checkbox]").First;
            await scene.ClickAsync(sheet, pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Record as Printed" }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Notice(scene, "recorded as printed"), "2 checks are recorded as printed", 3400);
            await ShowAsync(scene, Notice(scene, "misprinted"), "Sheet 5004 is kept as spoiled", 4200);
        });

        await scene.StepAsync("run-6", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Checks);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Jamie Chen"), "Check 5003: printed", 2800);
            await ShowAsync(scene, RowOf(scene, "Priya Patel", "Voided"), "Check 5004: voided, spoiled", 3600);
            await ShowAsync(scene, RowOf(scene, "Marcus Hill"), "Check 5005: printed", 2800);
            await ShowAsync(scene, RowOf(scene, "Priya Patel", "Waiting to print"), "Waits to print again", 3200);
        });
    }

    private static async Task ReprintAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Checks);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAsync(RowOf(scene, "Fabrikam Inc").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1000);
            await ShowAsync(scene, ActionsMenu(scene), "Printed: Reprint, Reissue, Mark Cleared, Stop Payment, Void", 4200);
            await scene.ClickAndWaitForNavigationAsync(ActionsMenu(scene).Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Reprint\s*$") }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".alert, .callout, .bg-warning-subtle").Filter(new() { HasTextString = "already printed" }).First, "Print it again only if it is spoiled", 5000);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            var reason = CardOf(scene, "Print Again").Locator("input[type=text]").First;
            await ShowAsync(scene, CardOf(scene, "Print Again").Locator("select").First, "Woodgrove pre-printed", 2800);
            await scene.TypeAsync(reason, "Printer jam", delay: 80);
            await ShowAsync(scene, Hint(scene, "Such as a printer jam"), "Kept on the check", 3000);
            await scene.ClickAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Reprint\s*$") }).Last, pauseAfter: 2500);
            await scene.NavigateAsync(Checks);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Fabrikam Inc"), "Still printed, same number", 3600);
        });
    }
}
