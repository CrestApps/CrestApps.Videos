using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // ----- Helpers -----

    private static ILocator Menu(Scene scene, string href) => scene.Page.Locator($"#left-nav a[href$='{href}']").First;

    private static ILocator LinkNamed(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).First;

    private static ILocator ButtonNamed(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption, int pause = 2400)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
        await ClearAsync(scene);
    }

    private static async Task TabAsync(Scene scene, string name)
    {
        await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextString = name }).First, pauseAfter: 900);
    }

    // ----- Clips -----

    private static async Task TermsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems/Account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("terms-1", async () =>
        {
            await scene.HighlightAsync(Menu(scene, "/Admin/Contents/ContentItems/Account"), "Accounts");
            await scene.PauseAsync(2000);
            await ClearAsync(scene);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Northwind Traders" }).First;
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Edit", Exact = true }));
            await TabAsync(scene, "Business");
            await ShowAsync(scene, scene.Page.Locator("label[for=B2BAccountPart_Enabled]"), "Buys as a business", 2600);
            await ShowAsync(scene, Field(scene, "B2BAccountPart_OrderLimits_0__Limit").Locator("xpath=ancestor::div[contains(@class,'row')][1]"), "Riley: admin", 2200);
            await ShowAsync(scene, Field(scene, "B2BAccountPart_OrderLimits_1__Limit").Locator("xpath=ancestor::div[contains(@class,'row')][1]"), "Morgan: buyer", 2200);
        });

        await scene.StepAsync("terms-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "B2BAccountPart_OrderLimits_1__Limit"), "Order limit", 3200);
            await ShowAsync(scene, Text(scene, "The account's members buy for it."), "What a limit does", 3200);
        });

        await scene.StepAsync("terms-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "B2BAccountPart_NetDays"), "Net days", 2800);
            await ShowAsync(scene, Field(scene, "B2BAccountPart_DepositPercent"), "Deposit (%)", 2800);
            await ShowAsync(scene, Field(scene, "B2BAccountPart_MonthlyBudget"), "Monthly budget", 2800);
            await ShowAsync(scene, scene.Page.Locator("label[for=B2BAccountPart_RequirePurchaseOrder]"), "Purchase order number", 3000);
        });
    }

    private static async Task BuyerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var state = await BuyerStateAsync(browser, "morgan");
        await using var scene = await NewSceneAsync(browser, directory, durations, state);

        await scene.OpenAsync("/shop/contoso-minimal-watch");
        await scene.StartCaptureAsync();

        await scene.StepAsync("buyer-1", async () =>
        {
            var quantity = scene.Page.Locator("input[name=quantity]").First;
            await quantity.FillAsync(string.Empty);
            await scene.TypeAsync(quantity, "3", delay: 90);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Add to Cart')").First, pauseAfter: 1800);
            await scene.NavigateAsync("/cart");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Text(scene, "Subtotal (3 items)"), "More than the $300 limit", 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Checkout'), button:has-text('Checkout')").Last);
        });

        await scene.StepAsync("buyer-2", async () =>
        {
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Field(scene, "checkout-submit"));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Field(scene, "checkout-submit"));
            await ShowAsync(scene, Text(scene, "You're ordering for Northwind Traders."), "Ordering for the account", 2600);
            await ShowAsync(scene, Text(scene, "An account admin has to approve this order first"), "Why it needs approval", 3800);
        });

        await scene.StepAsync("buyer-3", async () =>
        {
            await scene.TypeAsync(Field(scene, "CheckoutFlow_PurchaseOrderNumber"), "PO-4471", delay: 90);
            await scene.HighlightAsync(Field(scene, "CheckoutFlow_PurchaseOrderNumber"), "Purchase order number");
            await scene.PauseAsync(1600);
            await ClearAsync(scene);
            await scene.ClickAsync(Field(scene, "CheckoutFlow_RequestApproval"), pauseAfter: 600);
            await ShowAsync(scene, Text(scene, "Your account's admins are emailed."), "Ask for approval", 3000);
            await scene.ClickAndWaitForNavigationAsync(Field(scene, "checkout-submit"));
            await ShowAsync(scene, Text(scene, "Sent for approval."), "Sent for approval", 3200);
        });

        await scene.StepAsync("buyer-4", async () =>
        {
            await scene.NavigateAsync("/account/orders");
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/account/orders/']").First);
            await ShowAsync(scene, Text(scene, "Waiting for approval: it's over your order limit"), "Waiting for approval", 3800);
        });
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var state = await BuyerStateAsync(browser, "riley");
        await using var scene = await NewSceneAsync(browser, directory, durations, state);

        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("approve-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Business account"));
            await ShowAsync(scene, Text(scene, "1 order waiting for your approval"), "Waiting for approval", 2600);
            await ShowAsync(scene, scene.Page.GetByText(new Regex(@"^Order \S+ · \$")).First, "The order and its amount", 2600);
            await ShowAsync(scene, Text(scene, "asked 12/"), "Who asked, and why", 3200);
            await ShowAsync(scene, Text(scene, "Field Watch"), "The items", 2200);
        });

        await scene.StepAsync("approve-2", async () =>
        {
            var note = scene.Page.Locator("input[name=note]").First;
            await scene.TypeAsync(note, "Approved for the spring launch", delay: 55);
            await scene.HighlightAsync(note, "A note for the buyer");
            await scene.PauseAsync(1600);
            await ClearAsync(scene);
            await ShowAsync(scene, ButtonNamed(scene, "Reject"), "Reject cancels the order", 2800);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "Approve"));
            await ShowAsync(scene, Text(scene, "You approved order"), "Approved", 2800);
        });

        await scene.StepAsync("approve-3", async () =>
        {
            await ShowAsync(scene, Text(scene, "Monthly budget"), "Monthly budget", 2800);
            await ShowAsync(scene, Text(scene, "Payment terms"), "Payment terms", 2800);
            await ShowAsync(scene, scene.Page.GetByText("The Account's Orders"), "Every order of the account", 3000);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var state = await BuyerStateAsync(browser, "morgan");
        await using var scene = await NewSceneAsync(browser, directory, durations, state);

        await scene.OpenAsync("/account/orders");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/account/orders/']").First);
            await ShowAsync(scene, Text(scene, "approved this order. Pay it to place it."), "Approved: pay it to place it", 2600);
            await ShowAsync(scene, Text(scene, "Approved for the spring launch"), "Riley's note", 2000);
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Pay Now"));
            await scene.TypeAsync(Field(scene, "CheckoutFlow_PurchaseOrderNumber"), "PO-4471", delay: 90);
            await scene.ClickAndWaitForNavigationAsync(Field(scene, "checkout-submit"));
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await ShowAsync(scene, Text(scene, "Pay a 20% deposit now"), "Pay on account", 4200);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "Pay on Account"));
            await ShowAsync(scene, Text(scene, "Invoiced, due in 30 days."), "On account, due in 30 days", 3000);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await ShowAsync(scene, Text(scene, "On account, net 30"), "The rest, on account", 2600);
            await ShowAsync(scene, Text(scene, "Due now"), "Due now: the deposit", 2600);
            await scene.ClickAsync(scene.Page.Locator("label[for=payment-method-test]"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Pay Now", Exact = true }).Last, pauseAfter: 300);
            await scene.Page.WaitForURLAsync(url => url.Contains("/Confirmation/", StringComparison.OrdinalIgnoreCase), new() { Timeout = 90_000 });
            await scene.PauseAsync(3200);
        });

        await scene.StepAsync("pay-4", async () =>
        {
            await scene.NavigateAsync("/account/business");
            await ShowAsync(scene, Text(scene, "Owed on account"), "Owed on account", 3200);
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Balances and invoices"));
            await ShowAsync(scene, Text(scene, "on account (Northwind Traders)"), null, 4200);
        });
    }

    private static async Task OwedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/transactions");
        await scene.StartCaptureAsync();

        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "account-terms" }).First;

        await scene.StepAsync("owed-1", async () =>
        {
            await scene.HighlightAsync(Menu(scene, "/Admin/transactions"), "Commerce > Transactions");
            await scene.PauseAsync(2200);
            await ClearAsync(scene);
            await ShowAsync(scene, row, "The rest of the order, on account", 4200);
            await ShowAsync(scene, row.GetByText("account-terms"), "Source: the account's terms", 2600);
        });

        await scene.StepAsync("owed-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Manage", Exact = true }));
            var amount = Field(scene, "Amount");
            await amount.ScrollIntoViewIfNeededAsync();
            await amount.FillAsync(string.Empty);
            await scene.TypeAsync(amount, "316", delay: 90);
            await scene.TypeAsync(Field(scene, "Reference"), "TRANSFER-9912", delay: 60);
            await scene.HighlightAsync(ButtonNamed(scene, "Record Payment"), "Record Payment");
            await scene.PauseAsync(1800);
            await ClearAsync(scene);
            await scene.ClickAsync(ButtonNamed(scene, "Record Payment"), pauseAfter: 2200);
            await scene.ClickAndWaitForNavigationAsync(Field(scene, "modalOkButton"));
        });

        await scene.StepAsync("owed-3", async () =>
        {
            await scene.ScrollAsync(0, -3000);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Text(scene, "Outstanding"), "Paid, and what is outstanding", 3600);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Account");
            var account = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Northwind Traders" }).First;
            await scene.ClickAndWaitForNavigationAsync(account.GetByRole(AriaRole.Link, new() { Name = "List Items", Exact = true }));
            await scene.ClickAsync(scene.Page.Locator(".page-sections-nav button").Filter(new() { HasTextString = "Business buying" }).First, pauseAfter: 900);
            var card = scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("div.card-header", new() { HasTextString = "Business buying" }) }).Last;
            await card.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(card, "Business buying");
            await scene.PauseAsync(4200);
        });
    }
}
