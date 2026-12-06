using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Late Fees and Statements video (the policy editor, a charged fee, sparing a party and a statement), one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-policy", PolicyAsync),
        ("04-fee", FeeAsync),
        ("05-schedule", ScheduleAsync),
        ("06-charge", ChargeAsync),
        ("07-spare", SpareAsync),
        ("08-statement", StatementAsync),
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

    // ----- Helpers of the policy editor -----

    private const string PolicyName = "1.5% a month after 10 days";

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    // Opens the New Late-Fee Policy page off camera and fills the cards before the one the clip is about.
    // Level 1: Policy; 2: Fee; 3: Schedule.
    private static async Task OpenNewPolicyQuietlyAsync(Scene scene, int level)
    {
        var page = scene.Page;
        await page.GotoAsync(scene.BaseUrl + "/Admin/commerce/late-fees/create", new() { WaitUntil = WaitUntilState.NetworkIdle });

        if (level >= 1)
        {
            await page.Locator("#LateFeePolicy_Name").FillAsync(PolicyName);
            await page.Locator("#LateFeePolicy_Description").FillAsync("Agreed in the standard terms of sale.");
        }

        if (level >= 2)
        {
            await page.Locator("#LateFeePolicy_Kind").SelectOptionAsync(new SelectOptionValue { Index = 1 });
            await page.Locator("#LateFeePolicy_Percent").FillAsync("1.5");
        }

        if (level >= 3)
        {
            await page.Locator("#LateFeePolicy_GraceDays").FillAsync("10");
            await page.Locator("#LateFeePolicy_RepeatEveryDays").FillAsync("30");
            await page.Locator("#LateFeePolicy_MaxFees").FillAsync("6");
        }

        await page.Mouse.MoveAsync(900, 500);
    }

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

    // ----- Clips -----

    private static async Task PolicyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/commerce/late-fees", "/Admin/commerce/late-fees/create");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pol-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/commerce/late-fees"));
            await scene.PauseAsync(300);
            await HoldAsync(scene, scene.Page.GetByText("Nothing here").First, 1100);
            await SubmitAsync(scene, Btn(scene, "Add Late-Fee Policy"));
            await scene.TypeAsync(Field(scene, "LateFeePolicy_Name"), PolicyName, 10);
            await scene.TypeAsync(Field(scene, "LateFeePolicy_Description"), "Agreed in the standard terms of sale.", 6);
        });

        await scene.StepAsync("pol-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "LateFeePolicy_Enabled"), 2200);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_Enabled")), 2500);
        });
    }

    private static async Task FeeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPolicyQuietlyAsync(scene, 1);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fee-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Fee"));
            await HoldAsync(scene, Field(scene, "LateFeePolicy_Kind"), 1500);
            await scene.SelectAsync(Field(scene, "LateFeePolicy_Kind"), "A percent of what is still due", 500);
            await scene.TypeAsync(Field(scene, "LateFeePolicy_Percent"), "1.5", 60);
            await HoldAsync(scene, Field(scene, "LateFeePolicy_Amount"), 1200);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_Amount")), 1500);
        });

        await scene.StepAsync("fee-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "LateFeePolicy_Taxable"), 2500);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_Taxable")), 2500);
        });
    }

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenNewPolicyQuietlyAsync(scene, 2);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sched-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Schedule"));
            await Field(scene, "LateFeePolicy_GraceDays").FillAsync("");
            await scene.TypeAsync(Field(scene, "LateFeePolicy_GraceDays"), "10", 60);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_GraceDays")), 2500);
        });

        await scene.StepAsync("sched-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "LateFeePolicy_RepeatEveryDays"), "30", 60);
            await scene.TypeAsync(Field(scene, "LateFeePolicy_MaxFees"), "6", 60);
            await HoldAsync(scene, Field(scene, "LateFeePolicy_CapAmount"), 1500);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_CapAmount")), 1800);
        });

        await scene.StepAsync("sched-3", async () =>
        {
            await scene.TypeAsync(Field(scene, "LateFeePolicy_MinimumBalance"), "50", 60);
            await HoldAsync(scene, Field(scene, "LateFeePolicy_SendDebitNote"), 1500);
            await HoldAsync(scene, Hint(Field(scene, "LateFeePolicy_SendDebitNote")), 1500);
            await SubmitAsync(scene, Btn(scene, "Save"));
            await scene.PauseAsync(3000);
        });
    }

    private static async Task ChargeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chg-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(600);
            await ViewAsync(scene, "INV-1015");
            await GoToAsync(scene, DCard(scene, "Late fees"));
            await HoldAsync(scene, DCard(scene, "Late fees"), 2500);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await ClickFormAsync(scene, Btn(scene, "Charge the Late Fee Due Now"), "Charge the Late Fee Due Now");
            await ShowMessageAsync(scene, new Regex("Late fee .* was charged"), DCard(scene, "Late fees"));
            await GoToAsync(scene, DCard(scene, "Late fees"));
            await SubmitAsync(scene, DCard(scene, "Late fees").Locator("a[href*='/invoices/Detail/']").First);
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.GetByText("Late fee on invoice").First, 2500);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            await HoldAsync(scene, DCard(scene, "This debit note charges a late fee").First, 2000);
            await SubmitAsync(scene, DCard(scene, "This debit note charges a late fee").Locator("a[href*='/invoices/Detail/']").First);
            await scene.PauseAsync(800);
            await HoldAsync(scene, DCard(scene, "Late fees"), 3000);
        });
    }

    // Clicks a button of the statement page: the capture follows the page that answers.
    private static async Task ClickAndSettleAsync(Scene scene, ILocator button, int wait = 0)
    {
        await scene.ClickAndWaitForNavigationAsync(button);
        await scene.PauseAsync(500);
    }

    private static async Task SpareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices", "/Admin/Contents/ContentItems/Account?q=b2b%3Atrue");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("spare-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(500);
            await SubmitAsync(scene, Row(scene, "324.00").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(500);
            await GoToAsync(scene, Card(scene, "Payment"));
            await scene.ClickAsync(Field(scene, "LateFeesExempt"), pauseAfter: 500);
            await HoldAsync(scene, Field(scene, "LateFeesExempt"), 2500);
        });

        await scene.StepAsync("spare-2", async () =>
        {
            // The draft is left unsaved: the page is simply left.
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Account?q=b2b%3Atrue"));
            await scene.PauseAsync(500);
            await SubmitAsync(scene, Row(scene, "Adventure Works").Locator("a[href$='/Display?returnUrl=%2FAdmin%2FContents%2FContentItems%2FAccount%3Fq%3Db2b%253Atrue']").First);
            await scene.PauseAsync(500);
            await GoToAsync(scene, DCard(scene, "Reminders and late fees"));
            await HoldAsync(scene, DCard(scene, "Reminders and late fees"), 1500);
            await scene.ClickAsync(Field(scene, "party-late-fees-exempt"), pauseAfter: 500);
            await ClickAndWaitAsync(scene, scene.Page.Locator("form[action*='party-collection/Save'] button[type='submit']").First);
            await HoldAsync(scene, DCard(scene, "Reminders and late fees"), 2500);
        });
    }

    private static async Task StatementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/statements");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/statements"));
            await scene.PauseAsync(500);
            await PickPartyAsync(scene, "statement-party", "North", "Northwind Traders");
            await HoldAsync(scene, Field(scene, "Kind"), 1500);
            await scene.ClickAsync(Field(scene, "Kind"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("st-2", async () =>
        {
            await HoldAsync(scene, Field(scene, "From"), 1200);
            await HoldAsync(scene, Field(scene, "To"), 1200);
            await HoldAsync(scene, Field(scene, "Currency"), 1200);
            await ClickAndSettleAsync(scene, Btn(scene, "Show the Statement"));
            await GoToAsync(scene, scene.Page.GetByText("Statement of open invoices").First);
            await HoldAsync(scene, scene.Page.GetByText("Statement of open invoices").First, 2000);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("table").First, 3000);
            await GoToAsync(scene, scene.Page.GetByText("Balance due").Last);
            await HoldAsync(scene, scene.Page.GetByText("Balance due").Last, 2500);
        });

        await scene.StepAsync("st-4", async () =>
        {
            await GoToAsync(scene, Field(scene, "Kind"));
            await scene.SelectAsync(Field(scene, "Kind"), "What was charged and paid in a period", 300);
            await Field(scene, "From").FillAsync(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-3).ToString("yyyy-MM-dd"));
            await ClickAndSettleAsync(scene, Btn(scene, "Show the Statement"), 4500);
            await GoToAsync(scene, Btn(scene, "Download PDF"));
            await HoldAsync(scene, Btn(scene, "Download PDF"), 1000);
            await Btn(scene, "E-mail").Locator("xpath=ancestor::form//input[not(@type='hidden')]").First.FillAsync("billing@example.com");
            await ClickAndSettleAsync(scene, Btn(scene, "E-mail"), 3500);
            await ShowMessageAsync(scene, new Regex("e-mailed"), Btn(scene, "Download PDF"));
        });
    }
}
