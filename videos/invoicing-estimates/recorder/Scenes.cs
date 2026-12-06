using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Estimates video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-write", WriteAsync),
        ("04-send", SendAsync),
        ("05-revise", ReviseAsync),
        ("06-customer", CustomerAsync),
        ("07-answer", AnswerAsync),
        ("08-invoice", InvoiceAsync),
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
        await row0.Locator("[data-line-field='kind']").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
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


    // ----- Helpers of this video -----

    private static ILocator Form(Scene scene, string action) => scene.Page.Locator($"form[action*='{action}']").First;

    private static ILocator CardOf(ILocator inner) => inner.Locator("xpath=ancestor::*[contains(@class,'card')][1]");

    private static ILocator Hint(ILocator field) => field.Locator("xpath=following::*[contains(@class,'hint')][1]");

    // Clicks a button of a form; a dialog that asks to confirm is held for a moment and confirmed off camera.
    private static async Task ClickFormAsync(Scene scene, ILocator button, string confirm, int hold = 1200)
    {
        await scene.ClickAsync(button, pauseAfter: 400);

        var dialog = false;

        try
        {
            await Modal(scene).First.WaitForAsync(new() { Timeout = 900 });
            dialog = true;
        }
        catch (TimeoutException)
        {
        }

        if (dialog)
        {
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(hold);
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(confirm) + "\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 200);
        }
        else
        {
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        }

        await scene.PauseAsync(600);
    }

    private static async Task PickPreparedForAsync(Scene scene, string query, string name)
    {
        var card = Card(scene, "Prepared For");
        await scene.ClickAsync(card.Locator("button.dropdown-toggle").First, pauseAfter: 150);
        await scene.TypeAsync(scene.Page.Locator(".bs-searchbox input").First, query, 30);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.ClickAsync(result, pauseAfter: 200);
    }

    private static string ValidUntil() => DateTime.Today.AddDays(21).ToString("yyyy-MM-dd");

    // The whole editor of the estimate for Northwind Traders, filled off camera, for the clips that start with it in place.
    private static async Task FillEstimateQuietlyAsync(IPage page)
    {
        await page.Locator("fieldset.card button.dropdown-toggle").First.ClickAsync();
        await page.Locator(".bs-searchbox input").First.FillAsync("North");
        var result = page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Northwind Traders" }).First;
        await result.WaitForAsync();
        await result.ClickAsync();
        await page.Locator("#ContactName").FillAsync("Jamie Chen");
        await page.Locator("#ContactEmail").FillAsync("jamie.chen@example.com");
        var row0 = page.Locator("tr[data-line-row]").Nth(0);
        await row0.Locator("[data-line-field='kind']").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
        await row0.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
        await row0.Locator("[data-line-field='name']").FillAsync("Kitchen remodel design");
        await row0.Locator("input[name$='.Quantity']").FillAsync("1");
        await row0.Locator("input[name$='.Unit']").FillAsync("project");
        await row0.Locator("[data-line-field='unitPrice']").FillAsync("2400");
        await page.Locator("[data-line-add]").ClickAsync();
        var row1 = page.Locator("tr[data-line-row]").Nth(1);
        await row1.Locator("[data-line-field='kind']").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
        await row1.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
        await row1.Locator("[data-line-field='name']").FillAsync("Site visits");
        await row1.Locator("input[name$='.Quantity']").FillAsync("4");
        await row1.Locator("input[name$='.Unit']").FillAsync("visit");
        await row1.Locator("[data-line-field='unitPrice']").FillAsync("150");
        await page.Locator("#Currency").FillAsync(string.Empty);
        await page.Locator("#ExpiryDate").FillAsync(ValidUntil());
        await page.Locator("#DepositPercent").FillAsync("25");
        await page.Locator("#OnAcceptance").SelectOptionAsync("None");
        await page.Locator("#PurchaseOrderNumber").FillAsync("PO-7781");
        await page.Locator("#Reference").FillAsync("Kitchen, Main Street");
        await page.Locator("#Terms").FillAsync("Prices are valid for the dates shown. Work starts within two weeks of acceptance.");
        await page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 300 } });
    }

    private static async Task OpenEstimateQuietlyAsync(Scene scene, string text)
    {
        await scene.OpenAsync("/Admin/estimates");
        await Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // ----- Clips -----

    private static async Task WriteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/estimates", "/Admin/estimates/Create");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("est-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/estimates"));
            await SubmitAsync(scene, Btn(scene, "New Estimate"));
            await PickPreparedForAsync(scene, "North", "Northwind Traders");
            await scene.Page.Locator("#ContactName").FillAsync("Jamie Chen");
            await scene.Page.Locator("#ContactEmail").FillAsync("jamie.chen@example.com");
            await HoldAsync(scene, scene.Page.Locator("#ContactName"), 600);
            await HoldAsync(scene, scene.Page.Locator("#ContactEmail"), 600);
        });

        await scene.StepAsync("est-2", async () =>
        {
            var row = LineRow(scene, 0);
            await GoToAsync(scene, Card(scene, "Lines"));
            await scene.SelectAsync(Field(row, "kind"), "Service", 200);
            await scene.TypeAsync(Field(row, "name"), "Kitchen remodel design", 20);
            await row.Locator("input[name$='.Unit']").FillAsync("project");
            await scene.TypeAsync(Field(row, "unitPrice"), "2400", 30);
            await scene.ClickAsync(scene.Page.Locator("[data-line-add]"), pauseAfter: 200);
            var row2 = LineRow(scene, 1);
            await Field(row2, "kind").SelectOptionAsync("Service");
            await Field(row2, "name").FillAsync("Site visits");
            await row2.Locator("input[name$='.Quantity']").FillAsync("4");
            await row2.Locator("input[name$='.Unit']").FillAsync("visit");
            await Field(row2, "unitPrice").FillAsync("150");
            await Field(row2, "unitPrice").PressAsync("Tab");
            await scene.PauseAsync(300);
            await HoldAsync(scene, scene.Page.Locator("[data-lines-total]").First, 800);
        });

        await scene.StepAsync("est-3", async () =>
        {
            var offer = Card(scene, "Offer");
            await GoToAsync(scene, offer);
            await HoldAsync(scene, Hint(scene.Page.Locator("#Currency")), 2200);
            await scene.ClickAsync(scene.Page.Locator("#ExpiryDate"), pauseAfter: 300);
            await scene.Page.Locator("#ExpiryDate").FillAsync(ValidUntil());
            await scene.PauseAsync(600);
            await HoldAsync(scene, Hint(scene.Page.Locator("#ExpiryDate")), 2800);
        });

        await scene.StepAsync("est-4", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#DepositPercent"), "25", 60);
            await HoldAsync(scene, scene.Page.Locator("#DepositAmount"), 2500);
        });

        await scene.StepAsync("est-5", async () =>
        {
            await GoToAsync(scene, scene.Page.Locator("#OnAcceptance"));
            await HoldAsync(scene, scene.Page.Locator("#OnAcceptance"), 3000);
            await scene.SelectAsync(scene.Page.Locator("#OnAcceptance"), "None", 2000);
        });

        await scene.StepAsync("est-6", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator(".form-check").Filter(new() { HasTextString = "Prices include tax" }).First, 1000);
            await scene.TypeAsync(scene.Page.Locator("#PurchaseOrderNumber"), "PO-7781", 40);
            await scene.TypeAsync(scene.Page.Locator("#Reference"), "Kitchen, Main Street", 40);
            await GoToAsync(scene, Card(scene, "Printed Text"));
            foreach (var id in new[] { "Notes", "Terms", "Footer", "InternalNote" })
            {
                await HoldAsync(scene, scene.Page.Locator("#" + id), 400);
            }

            await scene.TypeAsync(scene.Page.Locator("#Terms"), "Prices are valid for the dates shown. Work starts within two weeks of acceptance.", 8);
            await scene.PauseAsync(500);
        });
    }

    private static async Task SendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/estimates/Create");
        await FillEstimateQuietlyAsync(scene.Page);
        await scene.StartCaptureAsync();

        await scene.StepAsync("send-1", async () =>
        {
            await scene.PauseAsync(300);
            await SubmitAsync(scene, scene.Page.Locator("button[value='save']").First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, Text(scene, "Download PDF"), 1200);
            await HoldAsync(scene, Btn(scene, "Edit"), 800);
            await HoldAsync(scene, Btn(scene, "Delete Draft"), 1200);
        });

        await scene.StepAsync("send-2", async () =>
        {
            await ClickFormAsync(scene, Form(scene, "/Admin/estimates/Send/").Locator("button[type='submit']").First, "Send");
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.Locator("h1, h2, .navbar-brand, header").Filter(new() { HasTextString = "Estimate EST-" }).First, 1800);
        });

        await scene.StepAsync("send-3", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Awaiting answer" }).First, 1800);
            var link = DCard(scene, "Link for the customer");
            await GoToAsync(scene, link);
            await scene.ClickAsync(link.Locator("input").First, pauseAfter: 600);
            await HoldAsync(scene, link, 1500);
            var history = DCard(scene, "History");
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 2500);
        });
    }

    private static async Task ReviseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenEstimateQuietlyAsync(scene, "EST-1001");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await ClickFormAsync(scene, Form(scene, "/Admin/estimates/Revise/").Locator("button[type='submit']").First, "Revise", 500);
            var price = Field(LineRow(scene, 1), "unitPrice");
            await GoToAsync(scene, price);
            await scene.ClickAsync(price, pauseAfter: 100);
            await price.FillAsync("125");
            await price.PressAsync("Tab");
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("button[value='send']").First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("text=EST-1001-2").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("h1, h2, .navbar-brand, header").Filter(new() { HasTextString = "EST-1001-2" }).First, 1500);
            await SubmitAsync(scene, Btn(scene, "Back to Estimates"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, Row(scene, "EST-1001-2"), 1200);
            await SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Canceled" }).Locator("a").Filter(new() { HasTextString = "View" }).First);
            await scene.PauseAsync(500);
            var replaced = scene.Page.Locator("a").Filter(new() { HasTextString = "Open the Revision That Replaced It" }).First;
            await HoldAsync(scene, replaced, 1500);
            await SubmitAsync(scene, replaced);
            await scene.PauseAsync(800);
        });
    }

    private static async Task CustomerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSignedOutSceneAsync(browser, directory, durations);

        await SignInQuietlyAsync(scene, UserName);
        await OpenEstimateQuietlyAsync(scene, "EST-1001-2");
        var admin = scene.Page.Url;
        var link = await scene.Page.Locator("input").EvaluateAllAsync<string>("els => els.map(e => e.value).find(v => v && v.includes('/estimates/view/')) || ''");
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.StartCaptureAsync();

        await scene.StepAsync("cust-1", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(link, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(1200);
            await scene.ScrollAsync(0, -400);
            await HoldAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Download PDF" }).First, 1200);
            await HoldAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Print" }).First, 1200);
            await scene.ScrollAsync(0, -600);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("cust-2", async () =>
        {
            var name = scene.Page.Locator("#estimate-accept-name");
            await GoToAsync(scene, name);
            await scene.TypeAsync(name, "Jordan Blake", 55);
            await HoldAsync(scene, Text(scene, "By accepting, you agree to the terms"), 1500);
            await HoldAsync(scene, Text(scene, "Not for you?"), 1300);
            await HoldAsync(scene, Btn(scene, "Decline"), 1000);
            await scene.ClickAsync(Btn(scene, "Accept"), pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("cust-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(admin, new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 200);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Accepted" }).First, 1500);
            var accepted = DCard(scene, "By Jordan Blake");
            await GoToAsync(scene, accepted);
            await HoldAsync(scene, accepted, 2500);
            var history = DCard(scene, "History");
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 2000);
        });
    }

    private static async Task OpenEstimateAsync(Scene scene, string number)
    {
        await SubmitAsync(scene, Row(scene, number).Locator("a").Filter(new() { HasTextString = "View" }).First);
    }

    // Presses Enter in the search box or changes the filter; the reload is cut out of the video.
    private static async Task ReloadAfterAsync(Scene scene, Func<Task> action)
    {
        await action();
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        await scene.PauseAsync(200);
    }

    private static async Task AnswerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/estimates");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ans-1", async () =>
        {
            await OpenEstimateAsync(scene, "EST-1002");
            await HoldAsync(scene, Text(scene, "Accepted outside the site?"), 450);
            await scene.TypeAsync(scene.Page.Locator("#accept-name"), "Morgan Diaz", 35);
            await HoldAsync(scene, Btn(scene, "Mark Accepted"), 350);
            await HoldAsync(scene, scene.Page.Locator("input[name='reason']").First, 350);
            await HoldAsync(scene, Btn(scene, "Mark Declined"), 350);
            await ClickFormAsync(scene, Btn(scene, "Mark Accepted"), "Mark Accepted", 400);
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("ans-2", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Back to Estimates"));
            await OpenEstimateAsync(scene, "EST-1003");
            await ClickFormAsync(scene, Btn(scene, "Cancel the Estimate"), "Cancel the Estimate", 800);
            await scene.ScrollAsync(0, -2000);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Canceled" }).First, 1500);
        });

        await scene.StepAsync("ans-3", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Back to Estimates"));
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "Jamie", 30);
            await ReloadAfterAsync(scene, async () => await search.PressAsync("Enter"));
            await search.FillAsync(string.Empty);
            await ReloadAfterAsync(scene, async () => await search.PressAsync("Enter"));
            var status = scene.Page.Locator("select[name='Options.Status']");
            await ReloadAfterAsync(scene, async () => await scene.SelectAsync(status, "Accepted", 150));
            await ReloadAfterAsync(scene, async () => await scene.Page.Locator("select[name='Options.Status']").SelectOptionAsync(new SelectOptionValue { Label = "Any status" }));
            await HoldAsync(scene, Row(scene, "EST-1001").Locator("a").Filter(new() { HasTextString = "View" }).First, 500);
        });
    }

    private static async Task InvoiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/estimates");
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await OpenEstimateAsync(scene, "EST-1001-2");
            await ClickFormAsync(scene, Btn(scene, "Invoice the Deposit"), "Invoice the Deposit", 600);
            await scene.ScrollAsync(0, -2000);
            await HoldAsync(scene, Text(scene, "Deposit on estimate EST-1001-2"), 1500);
            await scene.OffCameraAsync(async () => { await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); }, 200);
            var card = DCard(scene, "Draft invoice");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card, 1500);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            var part = DCard(scene, "Invoice in part");
            await GoToAsync(scene, part);
            await scene.TypeAsync(scene.Page.Locator("input[name^='percents[']").First, "50", 60);
            await ClickFormAsync(scene, Btn(scene, "Invoice These Percents"), "Invoice These Percents", 600);
            await scene.OffCameraAsync(async () => { await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); }, 200);
            await GoToAsync(scene, DCard(scene, "Invoice in part"));
            await HoldAsync(scene, DCard(scene, "Invoice in part"), 2000);
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Back to Estimates"));
            await OpenEstimateAsync(scene, "EST-1002");
            await ClickFormAsync(scene, Btn(scene, "Make the Invoice"), "Make the Invoice", 600);
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(1200);
            await scene.OffCameraAsync(async () => { await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }); }, 200);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Invoiced" }).First, 1500);
            var card = DCard(scene, "Invoices");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card, 1500);
        });
    }
}
