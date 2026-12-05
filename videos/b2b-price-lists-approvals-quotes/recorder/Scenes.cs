using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the B2B price lists, approvals and punchout video, one method per "clip" of storyboard.json. The users, the
/// account Fabrikam Supply with its members, locations and terms, the products and the shipping rate are seeded outside the
/// capture; see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-pricelist", PriceListAsync),
        ("04-limits", LimitsAsync),
        ("05-ask", AskAsync),
        ("06-approve", ApproveAsync),
        ("07-quote", QuoteAsync),
        ("08-punchout", PunchoutAsync),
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
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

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


    private static ILocator CardOf(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[contains(@class,'card')][1]");

    private static ILocator Order(Scene scene, string text)
        => scene.Page.Locator("main a, main li, main tr").Filter(new() { HasTextString = text }).First;

    // Off camera: empties the buyer's cart, then puts a quantity of a product in it and opens the cart.
    private static async Task FillCartAsync(Scene scene, string product, int quantity)
    {
        var page = scene.Page;
        await page.GotoAsync(BaseUrl + "/cart");

        for (var i = 0; i < 10 && await page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("^Remove") }).CountAsync() > 0; i++)
        {
            await page.RunAndWaitForNavigationAsync(() => page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("^Remove") }).First.ClickAsync());
        }

        await page.GotoAsync(BaseUrl + "/products/" + product);
        await page.Locator("input[name=quantity]").FillAsync(quantity.ToString());
        await page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }).WaitForAsync();
        await page.GotoAsync(BaseUrl + "/cart");
    }

    private static async Task PriceListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pl-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/b2b/price-lists");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Price List" }).First);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(Block(scene, "Name"), "Name");
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Wholesale", delay: 90);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pl-2", async () =>
        {
            await ToAsync(scene, Block(scene, "PercentOff"), 600);
            await scene.HighlightAsync(Block(scene, "PercentOff"), "Percentage off everything else");
            await TypeNumberAsync(scene, "PercentOff", "10");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pl-3", async () =>
        {
            await ToAsync(scene, Block(scene, "Prices"), 600);
            await scene.HighlightAsync(Block(scene, "Prices"), "Prices by SKU");
            await scene.TypeAsync(scene.Page.Locator("#Prices"), "HELMET-200, 24.00", delay: 70);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.TypeAsync(scene.Page.Locator("#Prices"), "GLOVE-100, 8.50", delay: 70);
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button.save").First);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("pl-4", async () =>
        {
            await MenuPathAsync(scene, [], "/Admin/Contents/ContentItems/Account");
            await scene.PauseAsync(700);
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            await ToAsync(scene, Block(scene, "B2BAccountPart_PriceListId"), 700);
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_PriceListId"), "Price list");
            await scene.PauseAsync(1800);
            await scene.Page.Locator("#B2BAccountPart_PriceListId").SelectOptionAsync(new SelectOptionValue { Label = "Wholesale" });
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("pl-5", async () =>
        {
            await SwitchToAsync(scene, State("priya.patel"));
            await scene.NavigateAsync("/products/safety-helmet");
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }), pauseAfter: 1800);
            await scene.NavigateAsync("/products/hi-vis-vest");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }), pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText(new Regex(@"\$24 each")).First, "The list's price", 3000);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText(new Regex(@"\$16\.2")).First, "Ten percent off", 3500);
        });
    }

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lim-1", async () =>
        {
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            var buyers = CardOf(scene, "B2BAccountPart_OrderLimits_1__Limit");
            await ToAsync(scene, buyers, 800);
            await scene.HighlightAsync(buyers, "Buyers");
            await TypeNumberAsync(scene, "B2BAccountPart_OrderLimits_1__Limit", "300");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, scene.Page.Locator("#B2BAccountPart_OrderLimits_0__Limit").Locator("xpath=ancestor::*[contains(@class,'row')][1]"), "Jamie, an admin", 3000);
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ToAsync(scene, Block(scene, "B2BAccountPart_MonthlyBudget"), 700);
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_MonthlyBudget"), "Monthly budget (USD)");
            await TypeNumberAsync(scene, "B2BAccountPart_MonthlyBudget", "2000");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("priya.patel"));
        await scene.OpenAsync("/cart");
        await FillCartAsync(scene, "safety-helmet", 15);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Checkout" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Warehouse" }).First, pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("has to approve this order first").First.Locator("xpath=ancestor-or-self::*[contains(@class,'alert') or contains(@class,'card') or contains(@class,'border')][1]"), "Over her limit", 4500);
        });

        await scene.StepAsync("ask-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#CheckoutFlow_PurchaseOrderNumber"), "Purchase order number");
            await scene.TypeAsync(scene.Page.Locator("#CheckoutFlow_PurchaseOrderNumber"), "PO-4502", delay: 110);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            var ask = scene.Page.Locator("label[for=CheckoutFlow_RequestApproval]");
            await scene.ClickAsync(ask, pauseAfter: 700);
            await ShowAsync(scene, ask.Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'mb-3')][1]"), "Ask for approval", 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Sent for approval").First, "Sent for approval", 3800);
        });

        await scene.StepAsync("ask-3", async () =>
        {
            await scene.NavigateAsync("/account");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/account/orders']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a[href^='/account/orders/']").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.GetByText("Waiting for approval").First, "Waiting for approval", 4500);
        });
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("appr-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/account/business']").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("waiting for your approval").First.Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'alert')][1]"), "Waiting for approval", 5500);
        });

        await scene.StepAsync("appr-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[name=note]"), "Approved for the Reno site.", delay: 70);
            await scene.PauseAsync(900);
            await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Reject" }).HoverAsync();
            await scene.PauseAsync(1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve" }));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("Monthly budget").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), "Monthly budget", 4200);
        });

        await scene.StepAsync("appr-3", async () =>
        {
            await SwitchToAsync(scene, State("priya.patel"));
            await scene.NavigateAsync("/account/orders");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a[href^='/account/orders/']").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("approved this order").First, "Approved", 3500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Pay Now" }));
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#CheckoutFlow_PurchaseOrderNumber"), "PO-4502", delay: 110);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Pay on Account" }));
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("label[for='payment-method-bank-transfer']").First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("appr-4", async () =>
        {
            await scene.NavigateAsync("/account/orders");
            await scene.PauseAsync(5000);
        });
    }

    private static async Task QuoteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("priya.patel"));
        await scene.OpenAsync("/cart");
        await FillCartAsync(scene, "work-gloves", 40);
        await scene.StartCaptureAsync();

        await scene.StepAsync("quote-1", async () =>
        {
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Request a quote" }));
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#QuoteMessage"), "We need these at the Sparks warehouse by the 15th.", delay: 45);
            await scene.PauseAsync(600);
            await scene.HighlightAsync(scene.Page.Locator("#QuotePurchaseOrderNumber"), "Purchase order number");
            await scene.TypeAsync(scene.Page.Locator("#QuotePurchaseOrderNumber"), "PO-4510", delay: 110);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Send the Request" }));
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("quote-2", async () =>
        {
            await scene.NavigateAsync("/account/orders");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Order(scene, "Quote"), "Asked for", 3800);
            await SwitchToAsync(scene, StatePath);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Account?q=b2b%3Atrue");
            await scene.PauseAsync(900);
            await OpenAccountPageAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(SideButton(scene, "Orders"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#account-orders"), "Orders", 4000);
        });
    }

    private static async Task PunchoutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("punch-1", async () =>
        {
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            var card = CardOf(scene, "B2BAccountPart_PunchoutEnabled");
            await ToAsync(scene, card, 800);
            await ShowAsync(scene, card, "Punchout (OCI)", 4500);
        });

        await scene.StepAsync("punch-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for=B2BAccountPart_PunchoutEnabled]").First, pauseAfter: 1200);
            await scene.HighlightAsync(Block(scene, "B2BAccountPart_PunchoutUserId"), "Punchout buyer");
            await scene.PauseAsync(1500);
            await scene.Page.Locator("#B2BAccountPart_PunchoutUserId").SelectOptionAsync(new SelectOptionValue { Label = "fabrikam.punchout@example.com" });
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        string key = null, address = null;

        await scene.StepAsync("punch-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1200);
            var message = await scene.Page.GetByText("The new punchout key is").First.InnerTextAsync();
            key = Regex.Match(message, @"key is (\S+?)\.? Copy").Groups[1].Value;
            address = Regex.Match(message, @"address is (\S+?)\.?\s*$").Groups[1].Value;
            await ShowAsync(scene, scene.Page.GetByText("The new punchout key is").First, "Shown once", 5500);
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            var card = CardOf(scene, "B2BAccountPart_PunchoutEnabled");
            await ToAsync(scene, card, 800);
            await ShowAsync(scene, card, "The key was made", 4500);
        });

        await scene.StepAsync("punch-4", async () =>
        {
            var statePath = Path.Combine(Root, "state-punchout.json");
            var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
            var page = await context.NewPageAsync();
            await page.GotoAsync($"{address}?PASSWORD={key}&HOOK_URL=http://localhost:5099/hook");
            await context.StorageStateAsync(new() { Path = statePath });
            await context.CloseAsync();

            await SwitchToAsync(scene, statePath);
            await scene.NavigateAsync("/products/safety-helmet");
            await scene.PauseAsync(900);
            await scene.Page.Locator("input[name=quantity]").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("input[name=quantity]"), "5", delay: 150);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }), pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }));
            await scene.PauseAsync(1200);
            var transfer = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Transfer to your procurement system" });
            await ShowAsync(scene, transfer.Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'d-grid') or contains(@class,'cart-action')][1]"), "Transfer to your procurement system", 5500);
        });

        await scene.StepAsync("punch-5", async () =>
        {
            await SwitchToAsync(scene, StatePath);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Account");
            await scene.PauseAsync(800);
            await EditAccountAsync(scene, "Fabrikam Supply");
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 900);
            var block = Block(scene, "B2BAccountPart_NewPunchoutKey");
            await ToAsync(scene, block, 800);
            await ShowAsync(scene, block, "Make a new key", 5000);
        });
    }
}
