using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Direct Deposit video, one method per "clip" of storyboard.json. The site of the Disbursements video, its
/// bank accounts, one pending disbursement and the pipeline draft are prepared outside the capture; see README.md. The clips change the
/// site and must run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-setup", SetupAsync),
        ("04-prenote", PrenoteAsync),
        ("05-batch", BatchAsync),
        ("06-release", ReleaseAsync),
        ("07-pipeline", PipelineAsync),
        ("08-returns", ReturnsAsync),
        ("09-settle", SettleAsync),
    ];

    private const string Payments = "/Admin/banking/disbursements";
    private const string Batches = "/Admin/banking/disbursement-batches";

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

    private const string Accounts = "/Admin/banking/accounts";
    private const string Pipelines = "/Admin/DataPipelines";
    private const string NextWorkingDay = "12072026";

    // A date box takes its digits segment by segment, so the click goes on the month, the left part of the box.
    private static async Task TypeDateAsync(Scene scene, ILocator box, string digits)
    {
        await scene.ClickAsync(box, offsetX: -48, pauseAfter: 400);
        await scene.Page.Keyboard.TypeAsync(digits, new() { Delay = 120 });
        await scene.PauseAsync(500);
    }

    private static ILocator Notice(Scene scene, string text)
        => scene.Page.Locator(".notification, .alert, .toast").Filter(new() { HasTextString = text }).First;

    private static ILocator Origin(Scene scene, string field) => scene.Page.Locator($"#NachaOriginSettings_{field}");

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Accounts);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Contoso Operating", "Edit"));
            await scene.PauseAsync(800);
            await Origin(scene, "Enabled").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(Origin(scene, "Enabled"), pauseAfter: 900);
            await ShowAsync(scene, Hint(scene, "Your bank gives you these values"), "Values from your bank", 3600);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await scene.TypeAsync(Origin(scene, "CompanyName"), "CONTOSO LTD", delay: 90);
            await ShowAsync(scene, Hint(scene, "Shown on the payee's bank statement"), "On the payee's statement", 2400);
            await scene.TypeAsync(Origin(scene, "CompanyIdentification"), "1123456789", delay: 90);
            await scene.TypeAsync(Origin(scene, "CompanyEntryDescription"), "PAYMENT", delay: 90);
            await ShowAsync(scene, Hint(scene, "Such as PAYROLL"), "Ten characters at most", 2400);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await scene.TypeAsync(Origin(scene, "ImmediateOrigin"), "1123456789", delay: 90);
            await scene.TypeAsync(Origin(scene, "ImmediateOriginName"), "CONTOSO LTD", delay: 90);
            await ShowAsync(scene, Hint(scene, "The routing number of the bank that receives the file"), "Empty: this account's bank", 3600);
            await scene.TypeAsync(Origin(scene, "ImmediateDestinationName"), "WOODGROVE BANK", delay: 90);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("set-4", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Ends each batch with a debit of this account"), "Only when your bank asks", 4200);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2200);
        });
    }

    private static async Task PrenoteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Accounts);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pre-1", async () =>
        {
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Priya Patel's Checking", "Edit"));
            await scene.PauseAsync(800);
            var card = CardOf(scene, "Verification");
            await card.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, card, "Unverified", 3200);
            var check = scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Check With Test entry" }).First;
            await check.ScrollIntoViewIfNeededAsync();
            await scene.ClickAndWaitForNavigationAsync(check);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            await ShowAsync(scene, Notice(scene, "started"), "Checking has started", 2400);
            await MenuPathAsync(scene, ["Banking"], Accounts);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Verification sent" }).First, "Verification sent", 3000);
            await MenuPathAsync(scene, ["Banking"], Payments);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Priya Patel"), "A test entry, waiting for a bank file", 4200);
        });
    }

    private static async Task BatchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Payments);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dbat-1", async () =>
        {
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Record a Disbursement"));
            await scene.PauseAsync(800);
            await scene.SelectAsync(scene.Page.Locator("#Disbursement_Method"), "Bank file (ACH)", 800);
            await scene.SelectAsync(scene.Page.Locator("#Disbursement_SourceBankAccountId"), "Contoso Operating (••••6789)", 700);
            await scene.TypeAsync(scene.Page.Locator("#Disbursement_Amount"), "1250.00", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#Disbursement_Memo"), "Expense reimbursement", delay: 70);
            await ShowAsync(scene, scene.Page.Locator("#Disbursement_DestinationBankAccountId"), "Verified accounts only", 3000);
            await scene.SelectAsync(scene.Page.Locator("#Disbursement_DestinationBankAccountId"), "Jamie Chen · Jamie Chen's Checking (••••2333)", 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Record\s*$") }).Last);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("dbat-2", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "Jamie Chen").Locator("input[type=checkbox]").First, pauseAfter: 600);
            await scene.ClickAsync(RowOf(scene, "Marcus Hill").Locator("input[type=checkbox]").First, pauseAfter: 700);
            await TypeDateAsync(scene, scene.Page.Locator("#EffectiveDate"), NextWorkingDay);
            await ShowAsync(scene, scene.Page.Locator("#EffectiveDate"), "Arrives", 2400);
            await scene.ClickAsync(scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu a, .dropdown-menu button").Filter(new() { HasTextString = "Batch to send by Bank file" }).First, pauseAfter: 1600);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "batch"), "A batch of two", 2800);
        });

        await scene.StepAsync("dbat-3", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "Priya Patel").Locator("input[type=checkbox]").First, pauseAfter: 700);
            await TypeDateAsync(scene, scene.Page.Locator("#EffectiveDate"), NextWorkingDay);
            await scene.ClickAsync(scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1300);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu a, .dropdown-menu button").Filter(new() { HasTextString = "Batch to send by Bank file" }).First, pauseAfter: 1600);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Three batched payments", 4200);
        });
    }

    private static async Task ReleaseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Payments);
        await scene.StartCaptureAsync();

        await scene.StepAsync("drel-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Batches);
            await scene.PauseAsync(1200);
            await RowMenuAsync(scene, "1,730.00", "Release");
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "released"), "Released", 2400);
            await ShowAsync(scene, RowOf(scene, "1,730.00"), "Released, with the entry description", 4200);
        });

        await scene.StepAsync("drel-2", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "1,730.00").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First, "Download the Bank File");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await scene.Page.RunAndWaitForDownloadAsync(() => scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Download the Bank File" }).First, pauseAfter: 1500));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("drel-3", async () =>
        {
            await RowMenuAsync(scene, "1,730.00", "Show Its Disbursements");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Submitted, with a trace number", 4500);
        });
    }

    private static async Task PipelineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Pipelines);

        // Off the camera: a take that was left half-way is thrown away, so the pipeline starts empty.
        await RowButton(scene, "Send bank files to Woodgrove", "Edit").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Edit", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(1500);

        if (await scene.Page.Locator(".dpd-node").CountAsync() > 0)
        {
            await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Discard draft" }).ClickAsync();
            await scene.Page.Locator(".modal.show .modal-footer button").Last.ClickAsync();
            await scene.PauseAsync(1500);
        }

        await scene.NavigateAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pipe-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Data Pipelines"], Pipelines);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Send bank files to Woodgrove", "Edit"));
            await scene.PauseAsync(2200);

            var search = scene.Page.GetByPlaceholder("Search the steps");

            if (!await search.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator(".dpd-toolbox-toggle").First, pauseAfter: 700);
            }

            await scene.TypeAsync(search, "disbursement", delay: 110);
            await scene.PauseAsync(700);
            var card = scene.Page.Locator(".dpd-toolbox-card[title='Add Read a disbursement batch file']");
            await ShowAsync(scene, card, "Reads the bank files of released batches", 4600);
            await scene.ClickAsync(card, pauseAfter: 1500);
            var header = scene.Page.Locator(".dpd-node-header").First;
            var box = await header.BoundingBoxAsync();
            await DragNodeAsync(scene, header, box.X + box.Width / 2 - 100, box.Y + box.Height / 2);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pipe-2", async () =>
        {
            var search = scene.Page.GetByPlaceholder("Search the steps");
            await search.FillAsync("");
            await scene.TypeAsync(search, "SFTP", delay: 120);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator(".dpd-toolbox-card[title='Add Upload to an SFTP server']"), pauseAfter: 1400);

            // The new step lands where the first one was moved from: put it to the right of the first one, then connect.
            var source = scene.Page.Locator(".dpd-node.is-source");
            var destination = scene.Page.Locator(".dpd-node.is-destination");
            var from = await source.BoundingBoxAsync();
            var to = await destination.BoundingBoxAsync();
            var header = destination.Locator(".dpd-node-header");
            var headerBox = await header.BoundingBoxAsync();
            await DragNodeAsync(scene, header, from.X + from.Width + 120 + headerBox.Width / 2, from.Y + headerBox.Height / 2 + (headerBox.Y - to.Y));
            await scene.PauseAsync(900);
            await scene.DragToAsync(scene.Page.Locator(".dpd-port.is-output").First, scene.Page.Locator(".dpd-port.is-input").First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[title='Fit to the steps']"), pauseAfter: 1400);
            await scene.ClickAsync(destination.Locator(".dpd-node-edit"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".dpd-step-panel").First, "Host, user and folder: left empty", 4200);
        });
    }

    // The designer's canvas follows the real mouse path: the pointer moves in small steps while the button is down.
    private static async Task DragNodeAsync(Scene scene, ILocator header, double toX, double toY)
    {
        await scene.MoveToAsync(header);
        var from = await header.BoundingBoxAsync();
        var startBox = await header.BoundingBoxAsync();
        var x0 = startBox.X + startBox.Width / 2 - 40;
        var y0 = startBox.Y + startBox.Height / 2;
        await scene.MoveToAsync(x0, y0, 10);
        await scene.Page.Mouse.DownAsync();
        await scene.PauseAsync(150);
        await scene.MoveToAsync(x0 + Math.Sign(toX - x0) * 12, y0 + 3, 6);
        await scene.MoveToAsync(toX - 40, toY, 45);
        await scene.PauseAsync(150);
        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(500);
        Console.WriteLine($"drag from {from.X:0},{from.Y:0} to {toX:0},{toY:0}: " + await scene.Page.EvaluateAsync<string>("() => [...document.querySelectorAll('.dpd-node')].map(n => n.className.split(' ')[1] + '@' + Math.round(n.getBoundingClientRect().x)).join(' ')"));
    }

    private static async Task ClosePanelAsync(Scene scene)
    {
        var close = scene.Page.Locator(".dpd-step-panel-actions button").Last;

        if (await close.IsVisibleAsync())
        {
            await scene.ClickAsync(close, pauseAfter: 800);
        }
    }

    private const string ReturnFile = "C:/cavideo/r4/L6/contoso-return.txt";

    private static async Task ReturnsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ret-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Batches);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Import a Return File"));
            await scene.PauseAsync(900);
            await ShowAsync(scene, Hint(scene, "The file your bank sends with returned entries"), "Returns and notices of change", 4200);
            await scene.Page.Locator("input[type=file]").SetInputFilesAsync(ReturnFile);
            await ShowAsync(scene, scene.Page.Locator("input[type=file]"), "The file from the bank", 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Import\s*$") }).Last);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ret-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("marked returned").First, "What was returned and corrected", 3800);
            await ShowAsync(scene, scene.Page.GetByText("Corrected accounts are unverified again").First, "Check them again", 3000);
            await MenuPathAsync(scene, ["Banking"], Payments);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Marcus Hill"), "Returned, with the bank's reason", 4600);
        });

        await scene.StepAsync("ret-3", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Accounts);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Jamie Chen's Checking" }).First, "A new number, and unverified again", 3600);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Jamie Chen's Checking", "Edit"));
            await scene.PauseAsync(800);
            var card = CardOf(scene, "Verification");
            await card.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, card, "The account number changed", 4400);
        });
    }

    private static async Task SettleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("stl-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Batches);
            await scene.PauseAsync(1200);
            await RowMenuAsync(scene, "1,730.00", "Mark Paid");
            await scene.PauseAsync(1500);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Notice(scene, "recorded as paid"), "The returned one is not counted", 2800);
            await ShowAsync(scene, RowOf(scene, "1,730.00"), "Settled", 3000);
        });

        await scene.StepAsync("stl-2", async () =>
        {
            await RowMenuAsync(scene, "1 disbursement", "Mark Paid");
            await scene.PauseAsync(1200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "1 disbursement"), "The test entry, Settled", 4400);
        });

        await scene.StepAsync("stl-3", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Payments);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Settled, Returned, Settled", 5000);
        });
    }
}
