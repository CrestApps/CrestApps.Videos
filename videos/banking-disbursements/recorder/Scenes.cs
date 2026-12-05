using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Disbursements video, one method per "clip" of storyboard.json. The site of the Bank Accounts video, its
/// bank accounts and the two seeded disbursements are prepared outside the capture; see README.md. The clips change the
/// site and must run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-record", RecordPaymentAsync),
        ("04-list", ListAsync),
        ("05-batch", BatchAsync),
        ("06-release", ReleaseAsync),
        ("08-permissions", PermissionsAsync),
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

    private static async Task RecordPaymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Payments);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "The two payments so far", 1800);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Record a Disbursement"));
            await scene.PauseAsync(900);
            await scene.SelectAsync(scene.Page.Locator("#Disbursement_Method"), "Paid outside the system", 800);
            await ShowAsync(scene, Hint(scene, "A bank file pays into the payee's bank account"), "How the money goes", 3200);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#Disbursement_SourceBankAccountId"), "The business's account", 2600);
            await scene.TypeAsync(scene.Page.Locator("#Disbursement_Amount"), "1850.00", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#Disbursement_Memo"), "Consulting, paid by wire", delay: 80);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#Disbursement_DestinationBankAccountId"), "None, or a verified account", 2800);
            await ShowAsync(scene, Hint(scene, "The payee's verified bank account"), "Only verified accounts are listed", 2600);
            await scene.TypeAsync(scene.Page.Locator("#Disbursement_PayeeName"), "Northwind Traders", delay: 90);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("rec-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Disbursement_IsBusinessPayee"), pauseAfter: 700);
            await ShowAsync(scene, Hint(scene, "A bank file pays a business with a corporate entry"), "A company, not a person", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Record\s*$") }).Last);
            await scene.PauseAsync(2200);
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Payments);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowAsync(scene, RowOf(scene, "Northwind Traders"), "Pending, and how it is sent", 5200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "Adventure", delay: 110);
            await scene.PauseAsync(400);
            await scene.WaitForNavigationAsync(() => search.PressAsync("Enter"));
            await scene.PauseAsync(1500);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.WaitForNavigationAsync(() => scene.Page.Locator("#search-box").PressAsync("Enter"));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All methods" }).First, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All statuses" }).First, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await RowMenuAsync(scene, "Adventure Works", "Cancel");
            await ConfirmAsync(scene);
            await scene.PauseAsync(2200);
        });
    }

    private static async Task BatchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Payments);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bat-1", async () =>
        {
            await scene.PauseAsync(600);
            await scene.ClickAsync(RowOf(scene, "Northwind Traders").Locator("input[type=checkbox]").First, pauseAfter: 600);
            await scene.ClickAsync(RowOf(scene, "Fabrikam Inc").Locator("input[type=checkbox]").First, pauseAfter: 700);
            await ShowAsync(scene, scene.Page.GetByText("2 selected").First, "Two ticked", 1800);
            await ShowAsync(scene, scene.Page.Locator("#EffectiveDate"), "Arrives", 3600);
        });

        await scene.StepAsync("bat-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1500);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu a, .dropdown-menu button").Filter(new() { HasTextString = "Batch to send by" }).First, pauseAfter: 1800);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("bat-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".notification, .alert, .toast").Filter(new() { HasTextString = "batch" }).First, "The batch is made", 2600);
            await ShowAsync(scene, RowOf(scene, "Northwind Traders"), "Batched", 1800);
            await scene.ClickAsync(RowOf(scene, "Fabrikam Inc").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1800);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First, "Show Its Batch");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
        });
    }

    private static async Task ReleaseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Payments);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rel-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Batches);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Contoso Operating"), "The batch", 3000);
            await ShowAsync(scene, scene.Page.Locator("#Status"), "Open, Released, Settled, Cancelled", 2600);
        });

        await scene.StepAsync("rel-2", async () =>
        {
            var row = RowOf(scene, "Contoso Operating");
            await scene.ClickAsync(row.Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1500);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First, "Show, Release, Cancel");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Release\s*$") }).First, pauseAfter: 1800);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rel-3", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "Contoso Operating"), "Settled at once", 6000);
        });

        await scene.StepAsync("rel-4", async () =>
        {
            var row = RowOf(scene, "Contoso Operating");
            await scene.ClickAsync(row.Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Show Its Disbursements" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Both Settled", 2600);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dperm-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Bank Clerk", "Edit"));
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "disbursements", delay: 100);
            await scene.PauseAsync(1500);
            var view = scene.Page.Locator("tr").Filter(new() { HasTextString = "View disbursements" }).Last;
            await view.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, view, "View disbursements", 3800);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage disbursements" }).Last, "Manage disbursements", 4200);
        });

        await scene.StepAsync("dperm-2", async () =>
        {
            await scene.NavigateAsync(Payments);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Recorded by hand: everyone who may view sees them", 4500);
        });
    }
}
