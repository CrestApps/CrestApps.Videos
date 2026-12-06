using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Plaid video, one method per "clip" of storyboard.json. The site of the Direct Deposit video, its
/// bank accounts and two pending payments are prepared outside the capture; see README.md. Plaid is never reached. The clips change the
/// site and must run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-link", LinkAsync),
        ("06-transfer", TransferAsync),
        ("07-send", SendAsync),
    ];

    private const string Accounts = "/Admin/banking/accounts";
    private const string Secrets = "/Admin/Secrets/Index";
    private const string PlaidSettings = "/Admin/Settings/plaid";
    private const string SecretText = "not-a-real-plaid-secret";

    public static async Task PrepareAsync(IBrowser browser)
    {
        await SaveSignInAsync(browser, "jamie.chen");
    }

    // Signs the scene's browser in as the user of a saved sign-in, by taking over that sign-in's cookies.
    private static async Task SwitchUserAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var cookie in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = cookie.GetProperty("name").GetString(),
                Value = cookie.GetProperty("value").GetString(),
                Domain = cookie.GetProperty("domain").GetString(),
                Path = cookie.GetProperty("path").GetString(),
                HttpOnly = cookie.GetProperty("httpOnly").GetBoolean(),
                Secure = cookie.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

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

    // A date box takes its digits segment by segment, so the click goes on the month, the left part of the box.
    private static async Task TypeDateAsync(Scene scene, ILocator box, string digits)
    {
        await scene.ClickAsync(box, offsetX: -48, pauseAfter: 400);
        await scene.Page.Keyboard.TypeAsync(digits, new() { Delay = 120 });
        await scene.PauseAsync(500);
    }

    private static ILocator Notice(Scene scene, string text)
        => scene.Page.Locator(".notification, .alert, .toast, .message-error").Filter(new() { HasTextString = text }).First;

    private static ILocator PlaidField(Scene scene, string name) => scene.Page.Locator($"#ISite_PlaidSettings_{name}");

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pset-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Security"], Secrets);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Secret\s*$") }).First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href*='TextSecret']").First);
            await scene.PauseAsync(700);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Plaid.Secret", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#TextValue"), SecretText, delay: 60);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1800);
            await ShowAsync(scene, RowOf(scene, "Plaid.Secret"), "The secret", 2200);
        });

        await scene.StepAsync("pset-2", async () =>
        {
            await MenuPathAsync(scene, ["Settings"], PlaidSettings);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, PlaidField(scene, "Environment"), "Sandbox: Plaid's test banks", 2800);
            await ShowAsync(scene, Hint(scene, "Sandbox links Plaid's test banks only"), "One secret for each environment", 2600);
            await scene.TypeAsync(PlaidField(scene, "ClientId"), "contoso-sandbox-client-id", delay: 70);
            await ShowAsync(scene, Hint(scene, "Leave it empty to turn Plaid off"), "Empty turns Plaid off", 2800);
        });

        await scene.StepAsync("pset-3", async () =>
        {
            await scene.SelectAsync(PlaidField(scene, "SecretName"), "Plaid.Secret", 900);
            await ShowAsync(scene, Hint(scene, "The Orchard secret (a text secret)"), "Never kept in these settings", 3600);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("pset-4", async () =>
        {
            var webhook = scene.Page.Locator("#plaid-webhook-url");
            await webhook.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, webhook, "The Webhook URL", 3000);
            await ShowAsync(scene, Hint(scene, "Sent to Plaid with each link"), "Plaid must reach it", 4600);
        });

        await scene.StepAsync("pset-5", async () =>
        {
            var test = scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Test the Connection" }).First;
            await test.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Hint(scene, "Asks Plaid for a link token"), "Save your changes first", 2800);
            await scene.ClickAndWaitForNavigationAsync(test);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Notice(scene, "Plaid"), "Plaid could not be reached", 4200);
        });

        await scene.StepAsync("pset-6", async () =>
        {
            await scene.PauseAsync(1500);
        });
    }

    private static async Task LinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("plink-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], "/Admin/banking/my-accounts");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".alert, .callout, .bg-info-subtle, .card").Filter(new() { HasTextString = "Link Your Bank" }).First, "Link Your Bank", 5200);
            await scene.ScrollAsync(0, 600);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("plink-2", async () =>
        {
            await scene.NavigateAsync("/Admin/banking/my-accounts");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Jamie Chen's Checking", "Edit"));
            await scene.PauseAsync(800);
            var instead = scene.Page.Locator("a, button").Filter(new() { HasTextString = "Link Your Bank Instead" }).First;
            await ShowAsync(scene, instead, "Link Your Bank Instead", 3600);
            await SwitchUserAsync(scene, StatePath);
            await scene.NavigateAsync(Accounts);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Jamie Chen's Checking", "Edit"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Link With Plaid" }).First, "Link With Plaid", 4400);
        });

        await scene.StepAsync("plink-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Link With Plaid" }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Notice(scene, "can't be linked"), "Plaid did not answer", 4800);
        });
    }

    private static async Task TransferAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("xset-1", async () =>
        {
            await MenuPathAsync(scene, ["Settings"], PlaidSettings);
            await scene.PauseAsync(1000);
            var card = CardOf(scene, "Transfer");
            await card.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, card, "Paid from your Plaid Ledger", 5200);
        });

        await scene.StepAsync("xset-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Send by Same Day ACH" }).First, "Same Day ACH: off", 4600);
        });

        await scene.StepAsync("xset-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Pay accounts entered by number" }).First, "Only linked accounts: off", 5200);
        });

        await scene.StepAsync("xset-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Send at most this many days early" }).First, "Days early", 3800);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Plaid Ledger id" }).First, "Ledger: empty", 3600);
        });
    }

    private static async Task SendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("xsend-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Payments);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "All methods" }).First, pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.ClickAsync(RowOf(scene, "Priya Patel", "900.00").Locator("input[type=checkbox]").First, pauseAfter: 600);
            await scene.ClickAsync(RowOf(scene, "Jamie Chen", "640.00").Locator("input[type=checkbox]").First, pauseAfter: 700);
            await TypeDateAsync(scene, scene.Page.Locator("#EffectiveDate"), "12152026");
            await scene.ClickAsync(scene.Page.Locator("button.btn-light.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First, "One way for each provider");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu a, .dropdown-menu button").Filter(new() { HasTextString = "Batch to send by Plaid Transfer" }).First, pauseAfter: 1600);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "batch"), "A batch of two", 2600);
        });

        await scene.StepAsync("xsend-2", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Batches);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "1,540.00"), "Open, sent by Plaid Transfer", 3400);
            await RowMenuAsync(scene, "1,540.00", "Release");
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Notice(scene, "Plaid sends the money"), "Too early to release", 4200);
        });

        await scene.StepAsync("xsend-3", async () =>
        {
            await RowMenuAsync(scene, "1,540.00", "Show Its Disbursements");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=ancestor::ul[1]"), "Still Batched: nothing was sent", 6000);
        });

        await scene.StepAsync("xsend-4", async () =>
        {
            await MenuPathAsync(scene, ["Settings"], PlaidSettings);
            await scene.PauseAsync(1000);
            var webhook = scene.Page.Locator("#plaid-webhook-url");
            await webhook.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, webhook, "The Webhook URL", 3000);
            await ShowAsync(scene, Hint(scene, "In the Plaid dashboard, set the Transfer webhook"), "Set it in the Plaid dashboard", 4200);
        });
    }
}
