using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Recurring Invoices video (the plans list, the editor, a run and the life of a plan), one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-list", ListAsync),
        ("04-schedule", ScheduleAsync),
        ("05-lines", LinesAsync),
        ("06-usage", UsageAsync),
        ("07-invoice", InvoiceAsync),
        ("08-run", RunAsync),
        ("09-life", LifeAsync),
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

    // ----- Helpers of the plan editor -----

    private const string PlanName = "Managed IT support";

    // The 1st of the month two months before today: three runs are due (that day, the 1st of last month, the 1st of this month).
    private static string StartDateIso() => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2).ToString("yyyy-MM-dd");

    private static string StartDateTyped() => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2).ToString("MMddyyyy");

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    // Opens the New Recurring Plan page off camera and fills the cards before the one the clip is about, so that the clips
    // of one plan follow each other. Level 1: Schedule; 2: Bill To; 3: Lines; 4: Usage.
    private static async Task OpenNewPlanQuietlyAsync(Scene scene, int level)
    {
        var page = scene.Page;
        await page.GotoAsync(scene.BaseUrl + "/Admin/recurring-invoices/create", new() { WaitUntil = WaitUntilState.NetworkIdle });

        if (level >= 1)
        {
            await page.Locator("#Name").FillAsync(PlanName);
            await page.Locator("#StartDate").FillAsync(StartDateIso());
            await page.Locator("#Mode").SelectOptionAsync("Issue");
        }

        if (level >= 2)
        {
            await page.Locator("button[data-id='recurring-bill-to']").ClickAsync();
            await page.Locator(".bs-searchbox input").First.FillAsync("Adv");
            var result = page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Adventure Works" }).First;
            await result.WaitForAsync();
            await result.ClickAsync();
            await page.Locator("#ContactName").FillAsync("Adventure Works");
            await page.Locator("#ContactEmail").FillAsync("accounts@example.com");
        }

        if (level >= 3)
        {
            var row = page.Locator("tr[data-line-row]").Nth(0);
            await row.Locator("[data-line-field='kind']").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            await row.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
            await row.Locator("[data-line-field='name']").FillAsync("Managed IT support, {{ period.month }} {{ period.year }}");
            await row.Locator("input[name$='.Unit']").FillAsync("month");
            await row.Locator("[data-line-field='unitPrice']").FillAsync("800");
            await page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 300 } });
        }

        if (level >= 4)
        {
            await page.Locator("#usage-meter-0").SelectOptionAsync(new SelectOptionValue { Label = "API calls" });
            await page.Locator("#usage-name-0").FillAsync("API calls");
            await page.Locator("input[name='UsageCharges[0].Tiers[0].UpTo']").FillAsync("1000");
            await page.Locator("input[name='UsageCharges[0].Tiers[0].UnitPrice']").FillAsync("0.03");
            await page.Locator("input[name='UsageCharges[0].Tiers[1].UnitPrice']").FillAsync("0.02");
        }

        await page.Mouse.MoveAsync(900, 500);
    }

    // A card of the plan's page by the exact text of its header ("Runs" must not match "Next runs").
    private static ILocator HCard(Scene scene, string header) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(header) + "\\s*$") }) }).First;

    // The page that answers a click is drawn while the capture is off, and a still page sends no frame: pointing at the message
    // (or, if it is gone, at a card) brings the answer into the video.
    private static async Task ShowMessageAsync(Scene scene, Regex text, ILocator fallback)
    {
        var message = scene.Page.GetByText(text).First;

        try
        {
            await message.WaitForAsync(new() { Timeout = 1500 });
            await HoldAsync(scene, message, 3000);
        }
        catch (TimeoutException)
        {
            await HoldAsync(scene, fallback, 3000);
        }
    }

    private static ILocator PlanRow(Scene scene, string name) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = name }).First;

    // Opens a plan's page from the list, off camera.
    private static async Task OpenPlanQuietlyAsync(Scene scene, string name)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/recurring-invoices", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await PlanRow(scene, name).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // ----- Clips -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/recurring-invoices", "/Admin/recurring-invoices/create");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/recurring-invoices"));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, PlanRow(scene, "Website hosting"), 1800);
            var badges = PlanRow(scene, "Website hosting").Locator(".badge, .text-bg-light, [class*='badge']");
            var count = Math.Min(await badges.CountAsync(), 5);

            for (var i = 0; i < count; i++)
            {
                await scene.MoveToAsync(badges.Nth(i));
                await scene.PauseAsync(800);
            }
        });

        await scene.StepAsync("list-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("#search-box, input[type='search'], input[name*='earch']").First, 1200);
            await scene.ClickAsync(Btn(scene, "Any status"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await HoldAsync(scene, PlanRow(scene, "Website hosting").Locator("a").Filter(new() { HasTextString = "View" }).First, 900);
            await HoldAsync(scene, PlanRow(scene, "Website hosting").Locator("a").Filter(new() { HasTextString = "Edit" }).First, 900);
            await SubmitAsync(scene, Btn(scene, "New Recurring Plan"));
            await scene.PauseAsync(800);
        });
    }

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPlanQuietlyAsync(scene, 0);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sch-1", async () =>
        {
            await scene.TypeAsync(Field(scene, "Name"), PlanName, 35);
            await HoldAsync(scene, Hint(Field(scene, "Name")), 1500);
            await HoldAsync(scene, Field(scene, "Interval"), 1200);
            await scene.ClickAsync(Field(scene, "Frequency"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("sch-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "StartDate"), StartDateTyped(), 60);
            await HoldAsync(scene, Hint(Field(scene, "StartDate")), 1500);
            await HoldAsync(scene, Field(scene, "EndDate"), 1000);
            await HoldAsync(scene, Field(scene, "MaxRuns"), 1000);
            await HoldAsync(scene, Field(scene, "CustomRule"), 1000);
            await HoldAsync(scene, Hint(Field(scene, "CustomRule")), 1500);
        });

        await scene.StepAsync("sch-3", async () =>
        {
            await HoldAsync(scene, Field(scene, "Mode"), 2000);
            await scene.SelectAsync(Field(scene, "Mode"), "Issue", 600);
            await HoldAsync(scene, Hint(Field(scene, "Mode")), 2000);
        });

        await scene.StepAsync("sch-4", async () =>
        {
            await HoldAsync(scene, Field(scene, "PriceIncreasePercent"), 1500);
            await HoldAsync(scene, Hint(Field(scene, "PriceIncreasePercent")), 1800);
            await HoldAsync(scene, Field(scene, "BillUnbilledCharges"), 1500);
            await HoldAsync(scene, Hint(Field(scene, "BillUnbilledCharges")), 1800);
        });
    }

    private static async Task LinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPlanQuietlyAsync(scene, 1);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bl-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Bill To"));
            await PickPartyAsync(scene, "recurring-bill-to", "Adv", "Adventure Works");
            await scene.TypeAsync(Field(scene, "ContactName"), "Adventure Works", 8);
            await scene.TypeAsync(Field(scene, "ContactEmail"), "accounts@example.com", 8);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("bl-2", async () =>
        {
            await GoToAsync(scene, Card(scene, "Lines"));
            await HoldAsync(scene, Card(scene, "Lines").Locator("span.small.text-muted").First, 900);
            var row = scene.Page.Locator("tr[data-line-row]").Nth(0);
            await scene.SelectAsync(row.Locator("[data-line-field='kind']"), "Service", 300);
            await scene.TypeAsync(row.Locator("[data-line-field='name']"), "Managed IT support, {{ period.month }} {{ period.year }}", 8);
            await row.Locator("input[name$='.Unit']").FillAsync("month");
            await scene.TypeAsync(row.Locator("[data-line-field='unitPrice']"), "800", 8);
            await scene.PauseAsync(500);
        });
    }

    private static async Task UsageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPlanQuietlyAsync(scene, 3);
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Usage"));
            await HoldAsync(scene, Card(scene, "Usage").Locator("p.hint").First, 2500);
            await scene.SelectAsync(Field(scene, "usage-meter-0"), "API calls", 400);
            await scene.TypeAsync(Field(scene, "usage-name-0"), "API calls", 40);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "usage-mode-0"), 1200);
            await scene.TypeAsync(scene.Page.Locator("input[name='UsageCharges[0].Tiers[0].UpTo']"), "1000", 40);
            await scene.TypeAsync(scene.Page.Locator("input[name='UsageCharges[0].Tiers[0].UnitPrice']"), "0.03", 40);
            await ClickAndWaitAsync(scene, Btn(scene, "Update"));
            await scene.TypeAsync(scene.Page.Locator("input[name='UsageCharges[0].Tiers[1].UnitPrice']"), "0.02", 40);
            await HoldAsync(scene, Card(scene, "Usage").Locator("table").First, 1500);
        });

        await scene.StepAsync("use-3", async () =>
        {
            await scene.ClickAsync(Field(scene, "usage-mode-0"), pauseAfter: 2000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await HoldAsync(scene, Card(scene, "Usage").Locator("p.hint").First, 3000);
        });
    }

    private static async Task InvoiceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPlanQuietlyAsync(scene, 4);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Invoice"));
            await HoldAsync(scene, Field(scene, "Currency"), 1000);
            await HoldAsync(scene, Hint(Field(scene, "Currency")), 1200);
            await HoldAsync(scene, Field(scene, "PaymentTermId"), 1200);
            await HoldAsync(scene, Field(scene, "PricesIncludeTax"), 1000);
            await scene.TypeAsync(Field(scene, "PurchaseOrderNumber"), "PO-7731", 45);
            await HoldAsync(scene, Field(scene, "Reference"), 1000);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "Notes"), 1000);
            await HoldAsync(scene, Hint(Field(scene, "Notes")), 1200);
            await HoldAsync(scene, Field(scene, "Terms"), 1000);
            await scene.TypeAsync(Field(scene, "InternalNote"), "Contract renewed every January.", 25);
            await SubmitAsync(scene, Btn(scene, "Save"));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenPlanQuietlyAsync(scene, PlanName);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.PauseAsync(1200);
            await HoldAsync(scene, DCard(scene, "Schedule"), 2200);
            await HoldAsync(scene, DCard(scene, "Lines of each invoice"), 1500);
            await HoldAsync(scene, DCard(scene, "Usage billed each run"), 2200);
            await HoldAsync(scene, HCard(scene, "Runs"), 1200);
            await HoldAsync(scene, DCard(scene, "First runs once started"), 1500);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await ClickFormAsync(scene, Btn(scene, "Start the Plan"), "Start the Plan");
            await scene.PauseAsync(1500);
            await HoldAsync(scene, DCard(scene, "Next runs"), 2500);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Run What Is Due Now"), 4500);
            await ClickFormAsync(scene, Btn(scene, "Run What Is Due Now"), "Run What Is Due Now");
            await ShowMessageAsync(scene, new Regex("invoices? w(as|ere) made"), HCard(scene, "Next runs"));
        });

        await scene.StepAsync("run-4", async () =>
        {
            await GoToAsync(scene, HCard(scene, "Runs"));
            await HoldAsync(scene, HCard(scene, "Runs"), 2500);
            await scene.MoveToAsync(HCard(scene, "Runs").Locator(".badge").First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("run-5", async () =>
        {
            await SubmitAsync(scene, HCard(scene, "Runs").Locator("a[href*='/invoices/']").First);
            await scene.PauseAsync(1000);
            await HoldAsync(scene, scene.Page.Locator("table").First, 3500);
        });
    }

    private static async Task LifeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenPlanQuietlyAsync(scene, PlanName);
        await WarmAsync(scene, "/Admin/Workflows/Types");
        await OpenPlanQuietlyAsync(scene, PlanName);
        await scene.StartCaptureAsync();

        await scene.StepAsync("life-1", async () =>
        {
            await ClickFormAsync(scene, Btn(scene, "Pause"), "Pause", 800);
            await scene.PauseAsync(1500);
            await ClickFormAsync(scene, Btn(scene, "Resume From Today"), "Resume From Today", 800);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("life-2", async () =>
        {
            // The button is only pointed at: it cancels the plan at once (no dialog), and the plan has to stay for the next video.
            await GoToAsync(scene, Btn(scene, "Cancel the Plan"));
            await HoldAsync(scene, Btn(scene, "Cancel the Plan"), 3500);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("life-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/Workflows/Types/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("#Name").FillAsync("Recurring run alerts");
                await scene.Page.Locator("button").Filter(new() { HasTextString = "Create and open the designer" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.Locator("main button, main a").Filter(new() { HasTextRegex = new Regex(@"^\s*Invoicing\s*\d+\s*$") }).First.WaitForAsync(new() { Timeout = 30000 });
            }, 300);
            await scene.ClickAsync(scene.Page.Locator("main button, main a").Filter(new() { HasTextRegex = new Regex(@"^\s*Invoicing\s*\d+\s*$") }).First, pauseAfter: 900);
            await HoldAsync(scene, scene.Page.GetByText("Recurring Invoice Generated").Locator("visible=true").First, 1800);
            await HoldAsync(scene, scene.Page.GetByText("Recurring Run Failed").Locator("visible=true").First, 1800);
        });
    }
}
