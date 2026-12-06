using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Send invoices and take payments video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-send", SendAsync),
        ("04-share", ShareAsync),
        ("05-customer", CustomerAsync),
        ("06-payment", PaymentAsync),
        ("07-deposit", DepositAsync),
        ("08-orders", OrdersAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // The first clip starts signed out: a state path that does not exist gives a context with no session.
    private static Task<Scene> NewSignedOutSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath + ".none", Path.GetDirectoryName(directory), durations);

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // A menu link, found by the end of its address, so that two items with one name (Templates, Profiles) stay apart.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    // Opens the groups of the admin menu, outermost first, unless they are open already.
    private static async Task OpenAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 350);
            }
        }
    }

    // Opens the groups off camera, for a clip that starts with part of the menu open.
    private static async Task OpenQuietlyAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ClickAsync();
                await scene.PauseAsync(400);
            }
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // Highlights a menu item for a moment and clears it.
    private static async Task PointAsync(Scene scene, ILocator target, int ms = 1100)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task PointAtAsync(Scene scene, int ms, params string[] hrefEnds)
    {
        foreach (var hrefEnd in hrefEnds)
        {
            await PointAsync(scene, Link(scene, hrefEnd), ms);
        }
    }

    private static ILocator UserMenu(Scene scene) => scene.Page.Locator("#navbarDropdown");

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // ----- Helpers of the invoice editor -----

    private static ILocator Card(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(legend) + @"\s*$") }) }).First;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator LineRow(Scene scene, int index) => scene.Page.Locator("tr[data-line-row]").Nth(index);

    private static ILocator Field(ILocator scope, string field) => scope.Locator($"[data-line-field='{field}']").First;

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    // Picks the customer with the search box of the Billed To card, on camera.
    private static async Task PickCustomerAsync(Scene scene, string query, string name)
    {
        var card = Card(scene, "Billed To");
        await scene.ClickAsync(card.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.TypeAsync(scene.Page.Locator(".bootstrap-select.show .bs-searchbox input, .bs-searchbox input").First, query);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.PauseAsync(500);
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    // The same, off camera, for a clip that starts with the customer chosen.
    private static async Task PickCustomerQuietlyAsync(IPage page, string query, string name)
    {
        await page.Locator("fieldset.card button.dropdown-toggle").First.ClickAsync();
        await page.Locator(".bs-searchbox input").First.FillAsync(query);
        var result = page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await result.ClickAsync();
    }

    // Two lines of the fit-out invoice, typed off camera for the clips that start with them in place.
    private static async Task FillLinesQuietlyAsync(IPage page)
    {
        var row0 = page.Locator("tr[data-line-row]").Nth(0);
        await row0.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
        await row0.Locator("[data-line-field='name']").FillAsync("Ergonomic workspace assessment");
        await row0.Locator("input[name$='.Quantity']").FillAsync("1");
        await row0.Locator("input[name$='.Unit']").FillAsync("project");
        await row0.Locator("[data-line-field='unitPrice']").FillAsync("1500");
        await page.Locator("[data-line-add]").ClickAsync();
        var row1 = page.Locator("tr[data-line-row]").Nth(1);
        await row1.Locator("[data-line-product]").ClickAsync();
        await row1.Locator("[data-line-product-query]").FillAsync("chair");
        await row1.Locator("[data-line-product-results] > *").Filter(new() { HasTextString = "Ergonomic Desk Chair" }).First.ClickAsync();
        await row1.Locator("[data-line-field='quantity']").FillAsync("4");
        await row1.Locator("[data-line-field='discountPercent']").FillAsync("10");
        await page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 300 } });
    }

    private static async Task OpenInvoicesAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/invoices");
    }

    // ----- Helpers of this video -----

    private static ILocator DCard(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = text }).First;

    // Opens an invoice from the list by a word in its row (a number, a customer), on camera.
    private static async Task ViewAsync(Scene scene, string text)
    {
        await SubmitAsync(scene, Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First);
        await scene.PauseAsync(700);
    }

    // The same, off camera.
    private static async Task ViewQuietlyAsync(Scene scene, string text)
    {
        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ConfirmAsync(Scene scene, string button)
    {
        await scene.HighlightAsync(Modal(scene).First);
        await scene.PauseAsync(1500);
        await scene.ClearHighlightsAsync();
        await scene.OffCameraAsync(async () =>
        {
            await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(button) + "\\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
        await scene.PauseAsync(800);
    }

    // Loads the Send and Print pages once, off camera, so that their first (slow) load is not in the video.
    private static async Task WarmInvoicePagesAsync(Scene scene)
    {
        var hrefs = new List<string>();

        foreach (var part in new[] { "Send", "Document" })
        {
            hrefs.Add(await scene.Page.Locator($"a[href*='/Admin/invoices/{part}/']").First.GetAttributeAsync("href"));
        }

        foreach (var href in hrefs)
        {
            await scene.Page.GotoAsync(scene.BaseUrl + href, new() { WaitUntil = WaitUntilState.NetworkIdle });
        }
    }

    private static async Task SignInQuietlyAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // ----- Clips -----

    private static async Task SendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await ViewQuietlyAsync(scene, "INV-1005");
        await WarmInvoicePagesAsync(scene);
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("send-1", async () =>
        {
            await scene.PauseAsync(100);
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(200);
            await ViewAsync(scene, "INV-1005");
            var card = DCard(scene, "Send and share");
            await GoToAsync(scene, card);
            await SubmitAsync(scene, Btn(scene, "Send"));
            await HoldAsync(scene, scene.Page.Locator("#To"), 500);
            await scene.TypeAsync(scene.Page.Locator("#Cc"), "jamie.chen@example.com", 25);
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("send-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "The invoice is attached as a PDF"), 3200);
            await HoldAsync(scene, Text(scene, "The message is the Invoice sent"), 3800);
        });

        await scene.StepAsync("send-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("button[type='submit']").Filter(new() { HasTextRegex = new Regex("^\\s*Send\\s*$") }).First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator("text=was sent").First, 2500);
        });

        await scene.StepAsync("send-4", async () =>
        {
            var card = DCard(scene, "Send and share");
            await GoToAsync(scene, card);
            await HoldAsync(scene, Text(scene, "Sent on"), 2200);
            var history = DCard(scene, "History");
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 2500);
        });
    }

    private static async Task ShareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await ViewQuietlyAsync(scene, "INV-1005");
        var detail = scene.Page.Url;
        await WarmInvoicePagesAsync(scene);
        await scene.OpenAsync(detail.Replace(scene.BaseUrl, string.Empty));
        await scene.Page.EvaluateAsync("() => { window.__copied = ''; }");
        await scene.StartCaptureAsync();

        await scene.StepAsync("share-1", async () =>
        {
            await scene.PauseAsync(500);
            var card = DCard(scene, "Send and share");
            await GoToAsync(scene, card);
            await SubmitAsync(scene, Btn(scene, "Print"));
            await scene.PauseAsync(600);
            await HoldAsync(scene, Btn(scene, "Print"), 1400);
            await HoldAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Download PDF" }).First, 1400);
            await HoldAsync(scene, Btn(scene, "Back"), 1000);
            await SubmitAsync(scene, Btn(scene, "Back"));
            await GoToAsync(scene, DCard(scene, "Send and share"));
            await HoldAsync(scene, Btn(scene, "PDF"), 2000);
        });

        await scene.StepAsync("share-2", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Copy"), pauseAfter: 900);
            await HoldAsync(scene, Text(scene, "Anyone with this link sees the invoice"), 3500);
            await HoldAsync(scene, DCard(scene, "Send and share").Locator("input").First, 1800);
        });
    }

    private static async Task CustomerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSignedOutSceneAsync(browser, directory, durations);

        // The share link, read off camera as the admin.
        await SignInQuietlyAsync(scene, UserName);
        await ViewQuietlyAsync(scene, "INV-1005");
        var link = await scene.Page.Locator("input").EvaluateAllAsync<string>("els => els.map(e => e.value).find(v => v && v.includes('/invoices/view/')) || ''");
        var adminDetail = scene.Page.Url;
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.StartCaptureAsync();

        await scene.StepAsync("cust-1", async () =>
        {
            await scene.PauseAsync(500);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(link, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, Btn(scene, "Pay This Invoice"), 1400);
            await HoldAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Download PDF" }).First, 1200);
            await SubmitAsync(scene, Btn(scene, "Pay This Invoice"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("cust-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, "dana.reed");
                await scene.Page.GotoAsync(scene.BaseUrl + "/", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 200);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "dana.reed" }).First, pauseAfter: 700);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account']").Filter(new() { HasTextString = "Account" }).First);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/my-invoices']:visible").First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("cust-3", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "PDF" }).First, 1500);
            await HoldAsync(scene, scene.Page.Locator("input[type='checkbox']").First, 1500);
            await HoldAsync(scene, Text(scene, "Tick the invoices to pay together"), 2500);
            await HoldAsync(scene, Btn(scene, "Pay Selected"), 1500);
            await SubmitAsync(scene, scene.Page.Locator("main a[href*='/my-invoices/']").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("cust-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 200);
            await scene.PauseAsync(500);
            await OpenAsync(scene, "Commerce");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Account"));
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("main a[href*='/Display']").Filter(new() { HasTextString = "Fabrikam" }).First);
            await scene.PauseAsync(600);
            var tab = scene.Page.Locator("main .nav-link, main [role='tab'], main button, main a").Filter(new() { HasTextRegex = new Regex(@"^\s*Invoices\s*$") }).First;
            await scene.ClickAsync(tab, pauseAfter: 800);
            await HoldAsync(scene, Text(scene, "Owes $"), 1500);
            await HoldAsync(scene, Btn(scene, "New Invoice"), 1200);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(adminDetail, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await HoldAsync(scene, Text(scene, "The customer opened it"), 2500);
            await scene.OffCameraAsync(async () => await scene.Page.GoBackAsync(), 200);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task PaymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await ViewQuietlyAsync(scene, "INV-1005");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await scene.PauseAsync(200);
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open the transaction" }).First);
            var form = scene.Page.Locator("form[action='/Admin/transactions/RecordPayment']");
            await GoToAsync(scene, form);
            var amount = form.Locator("#Amount, input[name='Amount']").First;
            await amount.FillAsync(string.Empty);
            await scene.TypeAsync(amount, "500.00", 25);
            await scene.TypeAsync(form.Locator("input[name='PaymentMethod']"), "Bank transfer", 25);
            await scene.TypeAsync(form.Locator("input[name='Reference']"), "TR-3318", 25);
            await scene.ClickAsync(form.Locator("button[type='submit']").First, pauseAfter: 500);
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Record Payment\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 200);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Invoice INV-1005\\s*$") }).First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Partly paid" }).First, 1500);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Paid\\s*$") }).First, 1300);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Still due\\s*$") }).First, 1300);
            var history = DCard(scene, "History");
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 2500);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await scene.NavigateAsync("/Admin/invoices");
            await scene.PauseAsync(500);
            await SubmitAsync(scene, Row(scene, "Northwind").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(300);
            var card = Card(scene, "Payment");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card.Locator(".form-check").Filter(new() { HasTextString = "saved card" }).First, 3500);
        });
    }

    private static async Task DepositAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, "Northwind").Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var job = scene.Page.Url;
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.PauseAsync(500);
            var card = DCard(scene, "Deposits");
            await GoToAsync(scene, card);
            await scene.TypeAsync(scene.Page.Locator("#deposit-percent"), "30");
            await HoldAsync(scene, scene.Page.Locator("#deposit-amount"), 1400);
            await scene.ClickAsync(Btn(scene, "Ask for a Deposit First"), pauseAfter: 400);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.PauseAsync(500);
            await HoldAsync(scene, Text(scene, "A deposit asked before the work"), 2500);
            await scene.ClickAsync(Btn(scene, "Issue"), pauseAfter: 600);
            await ConfirmAsync(scene, "Issue");
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator("h1, h2, .navbar-brand, header").Filter(new() { HasTextString = "Deposit Invoice" }).First, 1800);
            await scene.OffCameraAsync(async () =>
            {
                var invoice = scene.Page.Url;
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Open the transaction" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                var text = await scene.Page.Locator("main").InnerTextAsync();
                var due = Regex.Match(text, @"Outstanding\s+USD\s+([\d.,]+)").Groups[1].Value.Replace(",", string.Empty);
                var form = scene.Page.Locator("form[action='/Admin/transactions/RecordPayment']");
                await form.Locator("input[name='Amount']").FillAsync(due);
                await form.Locator("input[name='PaymentMethod']").FillAsync("Bank transfer");
                await form.Locator("input[name='Reference']").FillAsync("TR-3320");
                await form.Locator("button[type='submit']").First.ClickAsync();
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Record Payment\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.GotoAsync(invoice, new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 200);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Paid" }).First, 2000);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/invoices", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await Row(scene, "Draft invoice").Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await DCard(scene, "Deposits").ScrollIntoViewIfNeededAsync();
            }, 200);
            var card = DCard(scene, "Deposits");
            await HoldAsync(scene, card, 1500);
            await scene.ClickAsync(Btn(scene, "Deduct From This Invoice"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.PauseAsync(900);
            await HoldAsync(scene, scene.Page.Locator("tr, .list-group-item").Filter(new() { HasTextString = "Deposit" }).Last, 1200);
            await scene.ClickAsync(Btn(scene, "Issue"), pauseAfter: 400);
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Issue\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 200);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task OrdersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/orders", "/Admin/invoices");
        await scene.OpenAsync("/Admin/orders");
        await scene.Page.Locator("select[name='Options.Status']").SelectOptionAsync("Drafts");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Row(scene, "Jamie Chen").WaitForAsync(new() { Timeout = 30000 });
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await scene.PauseAsync(400);
            await HoldAsync(scene, Row(scene, "Jamie Chen"), 1200);
            await SubmitAsync(scene, Row(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextString = "View" }).First);
            await scene.PauseAsync(400);
            await HoldAsync(scene, Btn(scene, "Send Invoice"), 900);
            await scene.ClickAsync(Btn(scene, "Send Invoice"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("text=emailed").First.WaitForAsync(new() { Timeout = 60000 }), 200);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "emailed to jamie.chen@example.com"), 3500);
            await HoldAsync(scene, scene.Page.Locator("#order-pay-link"), 2500);
        });

        await scene.StepAsync("ord-3", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, Row(scene, "Dana Reed"), 1500);
            await ViewAsync(scene, "Dana Reed");
            await scene.PauseAsync(2500);
        });
    }
}
