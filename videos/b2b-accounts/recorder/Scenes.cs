using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the B2B accounts video, one method per "clip" of storyboard.json. The users, the account Fabrikam Supply with its
/// members and locations, two other business accounts, the products, the shipping rate and the bank transfer are seeded outside
/// the capture; see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-enable", EnableAsync),
        ("04-terms", TermsAsync),
        ("05-checkout", CheckoutAsync),
        ("06-buyer", BuyerAsync),
        ("07-owed", OwedAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs a fake buyer in off the camera, and saves the session as state-<user>.json in the workspace.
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
        foreach (var user in new[] { "priya.patel", "jamie.chen" })
        {
            await SaveSignInAsync(browser, user);
        }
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

    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[role=tab]").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task ToAsync(Scene scene, ILocator target, int pause = 500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(pause);
    }

    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await scene.Page.Locator("#" + id).FillAsync("");
        await scene.TypeAsync(scene.Page.Locator("#" + id), value, delay: 120);
    }

    // From the Accounts list: the row's Edit link.
    private static async Task EditAccountAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, name).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
    }

    private static async Task EnableAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("en-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Contents/ContentItems/Account']").First);
            await scene.PauseAsync(900);
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 1200);
        });

        await scene.StepAsync("en-2", async () =>
        {
            var block = Block(scene, "B2BAccountPart_Enabled");
            await ShowAsync(scene, block, "Business buying", 2000);
            await scene.ClickAsync(scene.Page.Locator("label[for=B2BAccountPart_Enabled]").First, pauseAfter: 1500);
        });

        await scene.StepAsync("en-3", async () =>
        {
            await ToAsync(scene, Block(scene, "B2BAccountPart_TaxId"));
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_TaxId"), "Tax or VAT number");
            await scene.TypeAsync(scene.Page.Locator("#B2BAccountPart_TaxId"), "US-88-5550142", delay: 70);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_BillingEmail"), "Billing email");
            await scene.TypeAsync(scene.Page.Locator("#B2BAccountPart_BillingEmail"), "accounts.fabrikam@example.com", delay: 60);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("en-4", async () =>
        {
            var buyers = scene.Page.Locator("div, fieldset").Filter(new() { HasTextString = "The account's members buy for it" }).Last;
            await ToAsync(scene, buyers, 700);
            await ShowAsync(scene, buyers, "Buyers", 3000);
            await scene.ClickAsync(Tab(scene, "Members"), pauseAfter: 3000);
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
        });

        await scene.StepAsync("en-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1500);
            await MenuPathAsync(scene, ["Commerce"], "/Admin/Contents/ContentItems/Account?q=b2b%3Atrue");
            await scene.PauseAsync(3000);
        });
    }

    private static async Task TermsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Account?q=b2b%3Atrue");
        await scene.StartCaptureAsync();

        await scene.StepAsync("terms-1", async () =>
        {
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            await ToAsync(scene, Block(scene, "B2BAccountPart_NetDays"), 700);
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_NetDays"), "Net days");
            await TypeNumberAsync(scene, "B2BAccountPart_NetDays", "30");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("terms-2", async () =>
        {
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_DepositPercent"), "Deposit (%)");
            await TypeNumberAsync(scene, "B2BAccountPart_DepositPercent", "20");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("terms-3", async () =>
        {
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_CreditLimit"), "Credit limit (USD)");
            await TypeNumberAsync(scene, "B2BAccountPart_CreditLimit", "5000");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("terms-4", async () =>
        {
            var po = Block(scene, "B2BAccountPart_RequirePurchaseOrder");
            await ToAsync(scene, po, 600);
            await scene.ClickAsync(scene.Page.Locator("label[for=B2BAccountPart_RequirePurchaseOrder]").First, pauseAfter: 600);
            await ShowAsync(scene, po, "Purchase order number", 2800);
        });

        await scene.StepAsync("terms-5", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Locations"), pauseAfter: 3500);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task CheckoutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("priya.patel"));
        await scene.OpenAsync("/shop");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/products/safety-helmet']").First);
            await scene.PauseAsync(900);
            await scene.Page.Locator("input[name=quantity]").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("input[name=quantity]"), "2", delay: 150);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }), pauseAfter: 2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Checkout" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("chk-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label[for^='Shipping_AddressId_account-location']").First, "A location of the account", 2600);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Warehouse" }).First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
        });

        await scene.StepAsync("chk-3", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator("#CheckoutFlow_PurchaseOrderNumber"), "Purchase order number");
            await scene.TypeAsync(scene.Page.Locator("#CheckoutFlow_PurchaseOrderNumber"), "PO-4471", delay: 110);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
        });

        await scene.StepAsync("chk-4", async () =>
        {
            await scene.PauseAsync(1200);
            var card = scene.Page.Locator("div, section").Filter(new() { HasTextString = "Pay on account" }).Filter(new() { Has = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Pay on Account" }) }).Last;
            await ShowAsync(scene, card, "Pay on account", 3500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Pay on Account" }));
            await scene.PauseAsync(900);
            await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Remove" }).First.HoverAsync();
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("chk-5", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#checkout-submit").Locator("xpath=ancestor::*[contains(.,'Due now')][last()]").First, "Due now is the deposit", 1);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("label[for='payment-method-bank-transfer']").First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(3500);
        });
    }

    private static async Task BuyerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("priya.patel"));
        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("buyer-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/account/business']").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText("You buy as").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), "You buy as", 2600);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText("Payment terms").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), "Payment terms", 4200);
        });

        await scene.StepAsync("buyer-2", async () =>
        {
            var heading = scene.Page.Locator("main").GetByText("Your Orders for the Account").First;
            await ToAsync(scene, heading, 900);
            await ShowAsync(scene, heading.Locator("xpath=ancestor::*[self::section or contains(@class,'card')][1]"), "Your Orders for the Account", 4200);
        });

        await scene.StepAsync("buyer-3", async () =>
        {
            await SwitchToAsync(scene, State("jamie.chen"));
            await scene.NavigateAsync("/account/business");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText("You buy as").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), "An admin of the account", 2600);
            var buyers = scene.Page.Locator("main h2").Filter(new() { HasTextString = "Buyers" }).First;
            await ToAsync(scene, buyers, 700);
            await ShowAsync(scene, buyers.Locator("xpath=following-sibling::*[1]"), "Buyers", 3000);
            var orders = scene.Page.Locator("main").GetByText("The Account's Orders").First;
            await ToAsync(scene, orders, 700);
            await ShowAsync(scene, orders, "The Account's Orders", 3000);
        });
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchToAsync(Scene scene, string statePath)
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

    private static ILocator SideButton(Scene scene, string name)
        => scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    // From the Accounts list: the account's own page (the row's title link).
    private static async Task OpenAccountPageAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, name).Locator("a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First);
    }

    private static async Task OwedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Account?q=b2b%3Atrue");
        await scene.StartCaptureAsync();

        await scene.StepAsync("owed-1", async () =>
        {
            await scene.PauseAsync(900);
            await OpenAccountPageAsync(scene, "Fabrikam Supply");
            await scene.PauseAsync(900);
            await scene.ClickAsync(SideButton(scene, "Business buying"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#account-business"), "Business buying", 4200);
            await scene.ClickAsync(SideButton(scene, "Orders"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#account-orders"), "Orders", 3200);
        });

        await scene.StepAsync("owed-2", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/transactions");
            await scene.PauseAsync(1200);
            var row = RowOf(scene, "on account");
            await ShowAsync(scene, row, "Owed by the account", 4200);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextString = "on account" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("owed-3", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Record an offline payment" }).Last;
            await ToAsync(scene, card, 700);
            await scene.HighlightAsync(card, "Record an offline payment");
            await scene.PauseAsync(2500);
            await scene.TypeAsync(scene.Page.Locator("#PaymentMethod"), "Bank transfer", delay: 80);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#Reference"), "TRANSFER-2291", delay: 80);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Record Payment" }).First, pauseAfter: 2200);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Record Payment\s*$") }).First, pauseAfter: 100));
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("owed-4", async () =>
        {
            await MenuPathAsync(scene, [], "/Admin/Contents/ContentItems/Account");
            await scene.PauseAsync(800);
            await OpenAccountPageAsync(scene, "Fabrikam Supply");
            await scene.PauseAsync(900);
            await scene.HighlightAsync(scene.Page.Locator("#account-overview").Locator("xpath=ancestor::*[contains(@class,'row') or contains(@class,'col')][1]"), "The sections");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(SideButton(scene, "Business buying"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#account-business"), "Owes $0.00 on its terms", 4500);
        });

        await scene.StepAsync("owed-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit Account" }));
            await scene.PauseAsync(700);
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 1000);
            await ShowAsync(scene, Block(scene, "B2BAccountPart_Enabled"), "This account buys as a business", 4500);
        });
    }
}
