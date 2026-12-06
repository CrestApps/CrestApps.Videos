using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Billing video (charges, time and usage), one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-charge", ChargeAsync),
        ("04-invoice", InvoiceAsync),
        ("05-time", TimeAsync),
        ("06-meter", MeterAsync),
        ("07-usage", UsageAsync),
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

    // ----- Helpers of this video -----

    private static async Task PickPartyAsync(Scene scene, string selectId, string query, string name)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']").First, pauseAfter: 300);
        await scene.TypeAsync(scene.Page.Locator(".bs-searchbox input").First, query, 35);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.ClickAsync(result, pauseAfter: 300);
    }

    // A click on a button whose form answers on the same page: the wait for the answer is cut out of the video.
    private static async Task ClickAndWaitAsync(Scene scene, ILocator button)
    {
        await scene.ClickAsync(button, pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        await scene.PauseAsync(500);
    }

    // ----- Clips -----

    private static async Task ChargeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/commerce/unbilled-charges", "/Admin/commerce/unbilled-charges/create");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("charge-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/commerce/unbilled-charges"));
            await HoldAsync(scene, Row(scene, "Replacement parts").Locator(".badge").First, 900);
            await HoldAsync(scene, Row(scene, "Courier fee").Locator(".badge").First, 700);
            await SubmitAsync(scene, Btn(scene, "Add a Charge"));
        });

        await scene.StepAsync("charge-2", async () =>
        {
            await PickPartyAsync(scene, "charge-party", "Fab", "Fabrikam Inc");
            await HoldAsync(scene, Hint(scene.Page.Locator("#charge-party")), 2200);
        });

        await scene.StepAsync("charge-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#BillableItem_Description"), "Travel to the site", 35);
            await HoldAsync(scene, scene.Page.Locator("#BillableItem_Kind"), 1800);
            await scene.ClickAsync(scene.Page.Locator("#BillableItem_Date"), pauseAfter: 200);
            await scene.Page.Locator("#BillableItem_Date").FillAsync(DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("charge-4", async () =>
        {
            await GoToAsync(scene, scene.Page.Locator("#BillableItem_Quantity"));
            await scene.TypeAsync(scene.Page.Locator("#BillableItem_Unit"), "trip", 50);
            await scene.Page.Locator("#BillableItem_UnitCost").FillAsync(string.Empty);
            await scene.TypeAsync(scene.Page.Locator("#BillableItem_UnitCost"), "120.00", 50);
            await scene.Page.Locator("#BillableItem_MarkupPercent").FillAsync(string.Empty);
            await scene.TypeAsync(scene.Page.Locator("#BillableItem_MarkupPercent"), "10", 50);
            await HoldAsync(scene, Hint(scene.Page.Locator("#BillableItem_MarkupPercent")), 2500);
        });

        await scene.StepAsync("charge-5", async () =>
        {
            await HoldAsync(scene, Hint(scene.Page.Locator("#BillableItem_Currency")), 1800);
            await HoldAsync(scene, scene.Page.Locator("#BillableItem_TaxCategoryCode"), 1500);
            await scene.PauseAsync(2500);
            await SubmitAsync(scene, Btn(scene, "Save"));
            await scene.PauseAsync(1200);
        });
    }

    private static async Task InvoiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("unb-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await SubmitAsync(scene, Row(scene, "Billed to Fabrikam Inc").Locator("a").Filter(new() { HasTextString = "View" }).First);
            var card = DCard(scene, "Unbilled work");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card, 2500);
        });

        await scene.StepAsync("unb-2", async () =>
        {
            await ClickAndWaitAsync(scene, Btn(scene, "Add the Charges Chosen"));
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(600);
            await HoldAsync(scene, DCard(scene, "Website care"), 2500);
        });

        await scene.StepAsync("unb-3", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/commerce/unbilled-charges"));
            await HoldAsync(scene, Row(scene, "Replacement parts").Locator(".badge").First, 700);
            await HoldAsync(scene, Row(scene, "Travel to the site").Locator(".badge").First, 700);
            await SubmitAsync(scene, Row(scene, "Travel to the site").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await HoldAsync(scene, Text(scene, "An invoice bills this charge"), 2000);
        });
    }

    private static async Task TimeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, "Billed to Fabrikam Inc").Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("time-1", async () =>
        {
            var card = DCard(scene, "Unbilled work");
            await GoToAsync(scene, card);
            await scene.PauseAsync(300);
            await PickPartyAsync(scene, "user-picker-timeUser", "Jamie", "Jamie");
            await scene.Page.Locator("#time-from").FillAsync("2026-11-23");
            await scene.Page.Locator("#time-through").FillAsync("2026-11-27");
            await scene.PauseAsync(500);
            await scene.TypeAsync(scene.Page.Locator("#time-rate"), "95", 60);
            await HoldAsync(scene, card, 1500);
        });

        await scene.StepAsync("time-2", async () =>
        {
            await ClickAndWaitAsync(scene, Btn(scene, "Find Time"));
            var card = DCard(scene, "Unbilled work");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card, 3000);
        });

        await scene.StepAsync("time-3", async () =>
        {
            await ClickFormAsync(scene, Btn(scene, "Add the Time Chosen"), "Add the Time Chosen", 600);
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(600);
            await HoldAsync(scene, DCard(scene, "Website care"), 2500);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(800);
        });
    }

    private static async Task MeterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/commerce/usage-meters", "/Admin/commerce/usage-meters/create");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("meter-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/commerce/usage-meters"));
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, Btn(scene, "Add Usage Meter"));
        });

        await scene.StepAsync("meter-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#UsageMeter_Name"), "API calls", 40);
            await HoldAsync(scene, Hint(scene.Page.Locator("#UsageMeter_Name")), 900);
            await scene.TypeAsync(scene.Page.Locator("#UsageMeter_Code"), "api-calls", 40);
            await HoldAsync(scene, Hint(scene.Page.Locator("#UsageMeter_Code")), 900);
            await scene.TypeAsync(scene.Page.Locator("#UsageMeter_Unit"), "calls", 40);
            await HoldAsync(scene, Hint(scene.Page.Locator("#UsageMeter_Unit")), 900);
        });

        await scene.StepAsync("meter-3", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("#UsageMeter_Aggregation"), 2500);
            await scene.ClickAsync(scene.Page.Locator("#UsageMeter_Aggregation"), pauseAfter: 1500);
        });

        await scene.StepAsync("meter-4", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("#UsageMeter_Enabled"), 1500);
            await HoldAsync(scene, Hint(scene.Page.Locator("#UsageMeter_Enabled")), 2000);
            await SubmitAsync(scene, Btn(scene, "Save"));
            await scene.PauseAsync(1200);
        });
    }

    private static async Task UsageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/commerce/usage-meters");
        await scene.OpenAsync("/Admin/commerce/usage-meters");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a[href*='/usage-meters/usage/']").First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.GetByText("No usage was recorded on this meter yet."), 1500);
            await PickPartyAsync(scene, "usage-party", "Adv", "Adventure Works");
            await scene.TypeAsync(scene.Page.Locator("#usage-quantity"), "1200", 40);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("#usage-when"), 1500);
            await scene.TypeAsync(scene.Page.Locator("#usage-event"), "aw-0003", 40);
            await HoldAsync(scene, Hint(scene.Page.Locator("#usage-event")), 1800);
            await ClickAndWaitAsync(scene, Btn(scene, "Record"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("use-3", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("main table").First, 3500);
            await HoldAsync(scene, scene.Page.GetByText("Code:").First, 2500);
            await scene.PauseAsync(1500);
        });
    }
}
