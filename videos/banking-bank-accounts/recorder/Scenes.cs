using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Bank Accounts video, one method per "clip" of storyboard.json. The site, its users, staff, roles and
/// the four seeded bank accounts are prepared outside the capture; see README.md. The clips change the site and must run
/// in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-business", BusinessAsync),
        ("04-payee", PayeeAsync),
        ("05-verify", VerifyAsync),
        ("06-reveal", RevealAsync),
        ("07-remove", RemoveAsync),
        ("08-permissions", PermissionsAsync),
        ("09-mine", MineAsync),
    ];

    private const string Accounts = "/Admin/banking/accounts";

    public static async Task PrepareAsync(IBrowser browser)
    {
        await SaveSignInAsync(browser, "jamie.chen");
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

    private static async Task BusinessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("biz-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Accounts);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "The accounts so far", 1800);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene));
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Name"), "Contoso Operating", delay: 100);
            await ShowAsync(scene, Hint(scene, "The name the account is listed by"), "What the account is listed by", 2600);
        });

        await scene.StepAsync("biz-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Choose an owner" }).First, "Owner left empty", 2200);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_HolderName"), "Contoso Ltd", delay: 100);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("#BankAccount_Kind"), "Account type", 3800);
        });

        await scene.StepAsync("biz-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_BankName"), "Woodgrove Bank", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Country"), "US", delay: 120);
            await ShowAsync(scene, Hint(scene, "two-letter country code"), "Decides how the routing number is checked", 2200);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Currency"), "USD", delay: 120);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("biz-4", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_RoutingNumber"), "110000000", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_AccountNumber"), "000123456789", delay: 90);
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "A payee's account needs both numbers"), "Both numbers", 3600);
            await ShowAsync(scene, scene.Page.Locator("#BankAccount_AccountNumberLastFour"), "Last four digits", 2600);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2200);
        });
    }

    private static async Task PayeeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Accounts);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene));
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Name"), "Jamie Chen's Checking", delay: 90);
            await PickOwnerAsync(scene, "Choose an owner", "Jamie", "(Staff)");
            await ShowAsync(scene, Hint(scene, "Who the account belongs to"), "Who the account belongs to", 2800);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_HolderName"), "Jamie Chen", delay: 100);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_BankName"), "Woodgrove Bank", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Country"), "US", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Currency"), "USD", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_RoutingNumber"), "110000001", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_AccountNumber"), "000111222333", delay: 90);
            await scene.PauseAsync(500);
            await scene.WaitForNavigationAsync(() => SaveBtn(scene).ClickAsync());
            await scene.PauseAsync(800);
            await ShowAsync(scene, Hint(scene, "The routing number is not valid"), "The page refuses it", 2800);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            var routing = scene.Page.Locator("#BankAccount_RoutingNumber");
            await routing.FillAsync("");
            await scene.TypeAsync(routing, "110000000", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_AccountNumber"), "000111222333", delay: 90);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Jamie Chen's Checking"), "Holder, bank and the last digits", 3200);
            await ShowAsync(scene, RowOf(scene, "Contoso Operating"), "The business", 1800);
            await ShowAsync(scene, RowOf(scene, "Petty Cash"), "No numbers yet", 1800);
        });
    }

    private static async Task VerifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Accounts);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Jamie Chen's Checking", "Edit"));
            await scene.PauseAsync(1000);
            await scene.Page.Locator("#BankAccount_Status").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.SelectAsync(scene.Page.Locator("#BankAccount_Status"), "Verified", 800);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_StatusReason"), "Called Woodgrove Bank", delay: 90);
            await ShowAsync(scene, Hint(scene, "Payments go only to a verified account"), "Payments go only to a verified account", 3000);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#BankAccount_Status"), "Unverified, Verification sent, Verified, Failed, Closed", 5500);
        });

        await scene.StepAsync("ver-3", async () =>
        {
            await scene.Page.Locator("#BankAccount_AccountNumber").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Hint(scene, "Stored:"), "What is stored", 4200);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task RevealAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenEditOffCameraAsync(scene, Accounts, "Jamie Chen's Checking");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await scene.ScrollAsync(0, 3000);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*Show the Full Number\s*$") }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Routing number" }).Last, "In full", 3000);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Your viewing it has been recorded"), "Your viewing is recorded", 4200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Back\s*$") }).First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task RemoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(Accounts);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rem-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(RowButton(scene, "Old Savings", "Edit"));
            await ShowAsync(scene, RowButton(scene, "Old Savings", "Edit"), "Edit opens it", 1800);
            await scene.ClickAsync(RowButton(scene, "Old Savings", "Actions"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First, pauseAfter: 1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes|Delete)\s*$") }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.OffCameraAsync(() => scene.NavigateAsync(Accounts), 500);

        await scene.StepAsync("rem-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Petty Cash", "Edit"));
            await scene.PauseAsync(900);
            await scene.Page.Locator("#BankAccount_Status").ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(scene.Page.Locator("#BankAccount_Status"), "Closed", 800);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_StatusReason"), "Replaced by the cash drawer", delay: 90);
            await ShowAsync(scene, Hint(scene, "A closed account never opens again"), "A closed account never opens again", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).Last);
            await scene.PauseAsync(1000);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Bank Clerk", "Edit"));
            await scene.PauseAsync(1000);
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "bank account", delay: 100);
            await scene.PauseAsync(1500);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage bank accounts" }).Last;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.ManageBankAccounts']"), pauseAfter: 700);
            await ShowAsync(scene, row, "Manage bank accounts", 3200);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Reveal bank account numbers" }).Last, "Reveal bank account numbers", 4000);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage one's own bank accounts" }).Last, "Manage one's own bank accounts", 4500);
        });
    }

    private static async Task MineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], "/Admin/banking/my-accounts");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Jamie Chen's Checking"), "Verified", 2400);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Name"), "Jamie's Savings", delay: 90);
            await ShowAsync(scene, Field(scene, "Whose account"), "Whose account", 3600);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_HolderName"), "Jamie Chen", delay: 90);
            await scene.SelectAsync(scene.Page.Locator("#BankAccount_Kind"), "Savings", 600);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_BankName"), "Woodgrove Bank", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Country"), "US", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_Currency"), "USD", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_RoutingNumber"), "110000000", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#BankAccount_AccountNumber"), "000777888999", delay: 70);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "Jamie's Savings"), "Unverified", 1800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Jamie's Savings", "Edit"));
            await scene.PauseAsync(800);
            await scene.Page.Locator("text=Payments go to the account once it is verified").First.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Hint(scene, "Payments go to the account once it is verified"), "Status only", 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).Last);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("mine-4", async () =>
        {
            await scene.ClickAsync(RowButton(scene, "Jamie's Savings", "Actions"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Close\s*$") }).First, pauseAfter: 1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes|Close)\s*$") }).Last);
            await scene.PauseAsync(2500);
        });
    }
}
