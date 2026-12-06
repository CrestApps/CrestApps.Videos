using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Settings and Automation video (the invoicing settings, approval, workflows, the AI assistant, reports and a deployment plan), one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-settings", SettingsAsync),
        ("04-text", TextAsync),
        ("05-approval", ApprovalAsync),
        ("06-workflows", WorkflowsAsync),
        ("07-ai", AiAsync),
        ("08-reports", ReportsAsync),
        ("09-move", MoveAsync),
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

    // ----- Helpers of this video -----

    private static ILocator Id(Scene scene, string name) => scene.Page.Locator("#ISite_InvoicingSettings_" + name);

    // A checkbox with its label and hint: the block that is pointed at.
    private static ILocator Check(Scene scene, string name) => Id(scene, name).Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    private static ILocator SettingsCommerce(Scene scene) => Nav(scene).Locator("ul[data-title='Settings'] button").Filter(new() { HasTextRegex = new Regex(@"^\s*Commerce\s*$") }).First;

    private static async Task SaveAsync(Scene scene, ILocator fallback)
    {
        await ClickAndWaitAsync(scene, Btn(scene, "Save"));
        await ShowMessageAsync(scene, new Regex("updated|saved", RegexOptions.IgnoreCase), fallback);
    }

    private static async Task ShowMessageAsync(Scene scene, Regex text, ILocator fallback, int ms = 2500)
    {
        var message = scene.Page.GetByText(text).Locator("visible=true").First;

        try
        {
            await message.WaitForAsync(new() { Timeout = 1500 });
            await HoldAsync(scene, message, ms);
        }
        catch (TimeoutException)
        {
            await HoldAsync(scene, fallback, ms);
        }
    }

    private static async Task OpenSettingsQuietlyAsync(Scene scene)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/Settings/invoicing", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // A click on a link that loads a page, with the wait cut out and no long pauses around it.
    private static async Task GoAsync(Scene scene, ILocator link)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 50);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 150);
        await scene.PauseAsync(250);
    }

    // ----- Clips -----

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Settings/invoicing");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await OpenAsync(scene, "Settings");
            await scene.ClickAsync(SettingsCommerce(scene), pauseAfter: 350);
            await SubmitAsync(scene, Link(scene, "/Admin/Settings/invoicing"));
            await scene.PauseAsync(300);
            await HoldAsync(scene, Id(scene, "DefaultPaymentTermId"), 1800);
            await HoldAsync(scene, Hint(Id(scene, "DefaultPaymentTermId")), 2500);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await HoldAsync(scene, Id(scene, "DefaultCurrency"), 2200);
            await HoldAsync(scene, Id(scene, "CashRoundingIncrement"), 1800);
            await HoldAsync(scene, Hint(Id(scene, "CashRoundingIncrement")), 2500);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await GoToAsync(scene, Card(scene, "Behavior"));
            await HoldAsync(scene, Check(scene, "PricesIncludeTax"), 2800);
            await HoldAsync(scene, Check(scene, "AllowPartialPayment"), 2800);
        });

        await scene.StepAsync("set-4", async () =>
        {
            await HoldAsync(scene, Check(scene, "IssueOnSend"), 2600);
            await HoldAsync(scene, Check(scene, "AllowFutureIssueDate"), 2600);
            await HoldAsync(scene, Check(scene, "ChronologicalIssueDates"), 2600);
        });
    }

    private static async Task TextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenSettingsQuietlyAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("txt-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Links and Validity"));
            await HoldAsync(scene, Id(scene, "ShareLinkDays"), 1500);
            await HoldAsync(scene, Hint(Id(scene, "ShareLinkDays")), 2200);
            await HoldAsync(scene, Id(scene, "EstimateValidDays"), 1500);
            await HoldAsync(scene, Hint(Id(scene, "EstimateValidDays")), 2200);
        });

        await scene.StepAsync("txt-2", async () =>
        {
            await GoToAsync(scene, Card(scene, "Printed Text"));
            await HoldAsync(scene, Id(scene, "DefaultNotes"), 800);
            await HoldAsync(scene, Id(scene, "DefaultTerms"), 800);
            await HoldAsync(scene, Id(scene, "DefaultFooter"), 800);
            await Id(scene, "DefaultTerms").FillAsync("");
            await scene.TypeAsync(Id(scene, "DefaultTerms"), "Please pay by bank transfer within the payment term. Our bank details are on contoso.example.com.", 2);
            await SaveAsync(scene, Card(scene, "Printed Text"));
        });
    }

    private static async Task ApprovalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await OpenSettingsQuietlyAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("app-1", async () =>
        {
            await GoToAsync(scene, Card(scene, "Behavior"));
            await Id(scene, "ApprovalThreshold").FillAsync("");
            await scene.TypeAsync(Id(scene, "ApprovalThreshold"), "5000", 60);
            await HoldAsync(scene, Hint(Id(scene, "ApprovalThreshold")), 1800);
            await ClickAndWaitAsync(scene, Btn(scene, "Save"));
            await ShowMessageAsync(scene, new Regex("updated|saved", RegexOptions.IgnoreCase), Id(scene, "ApprovalThreshold"), 1200);
            await GoToAsync(scene, Id(scene, "ApprovalThreshold"));
            await HoldAsync(scene, Id(scene, "ApprovalThreshold"), 1000);
        });

        await scene.StepAsync("app-2", async () =>
        {
            await GoAsync(scene, Link(scene, "/Admin/invoices"));
            await GoAsync(scene, Row(scene, "6,480").Locator("a").Filter(new() { HasTextString = "View" }).First);
            await HoldAsync(scene, Text(scene, "Its total needs approval"), 1300);
            await scene.ClickAsync(Btn(scene, "Submit for Approval"), pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await ShowMessageAsync(scene, new Regex("submitted for approval"), DCard(scene, "Awaiting approval"), 1800);
        });

        await scene.StepAsync("app-3", async () =>
        {
            var url = scene.Page.Url;
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, "priya");
                await scene.Page.GotoAsync(url, new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await HoldAsync(scene, DCard(scene, "Waiting for approval"), 2600);
            await HoldAsync(scene, Btn(scene, "Approve and Issue"), 1500);
            await HoldAsync(scene, Btn(scene, "Reject"), 1500);
        });

        await scene.StepAsync("app-4", async () =>
        {
            await ClickFormAsync(scene, Btn(scene, "Approve and Issue"), "Approve", 1200);
            await HoldAsync(scene, Text(scene, "Approved by"), 3000);
        });
    }

    private static ILocator Category(Scene scene) => scene.Page.Locator("main button, main a").Filter(new() { HasTextRegex = new Regex(@"^\s*Invoicing\s*\d+\s*$") }).First;

    private static ILocator Visible(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = true }).Locator("visible=true").First;

    // Points at the cards of the designer's picker, one after the other.
    private static async Task PointCardsAsync(Scene scene, int ms, params string[] names)
    {
        foreach (var name in names)
        {
            await PointAsync(scene, Visible(scene, name), ms);
        }
    }

    private static async Task WorkflowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/Workflows/Types/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, "/Admin/Workflows/Types"));
            await SubmitAsync(scene, Btn(scene, "Create Workflow"));
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Invoice follow-up", 30);
            await ClickAndWaitAsync(scene, Btn(scene, "Create and open the designer"));
            await scene.ClickAsync(Visible(scene, "Events"), pauseAfter: 600);
            await scene.ClickAsync(Category(scene), pauseAfter: 500);
            await PointCardsAsync(scene, 650, "Credit Note Issued", "Invoice Created", "Invoice Issued", "Invoice Overdue", "Invoice Paid", "Invoice Payment Received", "Invoice Sent", "Invoice Viewed", "Invoice Voided");
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await PointCardsAsync(scene, 600, "Estimate Accepted", "Estimate Declined", "Estimate Expired", "Estimate Sent", "Recurring Invoice Generated", "Recurring Run Failed");
            await scene.ClickAsync(Visible(scene, "Invoice Overdue"), pauseAfter: 800);
            await scene.ClickAsync(Btn(scene, "Apply"), pauseAfter: 600);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await scene.ClickAsync(Visible(scene, "Tasks"), pauseAfter: 600);
            await scene.ClickAsync(Category(scene), pauseAfter: 500);
            await PointCardsAsync(scene, 1100, "Create Credit Note", "Create Invoice", "Issue Invoice", "Record Invoice Payment", "Send Invoice", "Void Invoice");
        });
    }

    private static Task _unused() => Task.CompletedTask;

    private static ILocator ToolGroup(Scene scene, string group) => scene.Page.Locator(".tool-group").Filter(new() { Has = scene.Page.Locator($"input[data-group='{group}']") }).First;

    private static ILocator Tool(Scene scene, string name) => scene.Page.Locator($".tool-item[data-tool-name='{name}']").First;

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/profiles");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await OpenAsync(scene, "Artificial Intelligence");
            await SubmitAsync(scene, Link(scene, "/Admin/ai/profiles"));
            var row = scene.Page.Locator("main li, main tr, main .list-group-item").Filter(new() { HasTextString = "Billing helper" }).Last;
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 600);
            await GoToAsync(scene, ToolGroup(scene, "Invoicing"));
            foreach (var tool in new[] { "Find invoices", "Draft an invoice", "Issue an invoice", "Approve or reject an invoice", "Void an invoice", "Record an invoice payment", "Issue a credit note" })
            {
                await PointAsync(scene, Tool(scene, tool), 800);
            }
        });

        await scene.StepAsync("ai-2", async () =>
        {
            foreach (var tool in new[] { "Find invoices", "Get an invoice", "Summarize receivables" })
            {
                await GoToAsync(scene, Tool(scene, tool));
                await scene.ClickAsync(Tool(scene, tool).Locator("input[type=checkbox]").First, pauseAfter: 500);
            }

            await ClickAndWaitAsync(scene, Btn(scene, "Save"));
            await ShowMessageAsync(scene, new Regex("updated|saved", RegexOptions.IgnoreCase), scene.Page.Locator("main").First);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1000);
            await scene.TypeAsync(scene.Page.Locator("#AiAdminWidget_Prompt"), "Which customers owe us the most, and how much is overdue?", 40);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("#AiAdminWidget_Container").GetByText("Northwind Traders").Locator("visible=true").First.WaitForAsync(new() { Timeout = 90000 });
                await scene.Page.WaitForTimeoutAsync(8000);
            }, 300);
            await scene.PauseAsync(1500);
        });
    }

    private static ILocator ReportsCommerce(Scene scene) => Nav(scene).Locator("ul[data-title='Reports'] button").Filter(new() { HasTextRegex = new Regex(@"^\s*Commerce\s*$") }).First;

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Reports/view/invoicing-receivables-aging", "/Admin/Reports/view/invoicing-invoice-register", "/Admin/Reports/view/invoicing-payments-collected", "/Admin/reports/designs", "/Admin/reports/builder/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await OpenAsync(scene, "Reports");
            await scene.ClickAsync(ReportsCommerce(scene), pauseAfter: 400);
            await SubmitAsync(scene, Link(scene, "/Admin/Reports/view/invoicing-receivables-aging"));
            await scene.PauseAsync(500);
            await HoldAsync(scene, Text(scene, "Owed today"), 1800);
            await GoToAsync(scene, Text(scene, "By customer"));
            await HoldAsync(scene, Text(scene, "By customer"), 1800);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/Reports/view/invoicing-invoice-register"));
            await scene.PauseAsync(500);
            await HoldAsync(scene, Btn(scene, "Show"), 1500);
            await PointAtAsync(scene, 700, "/Admin/Reports/view/invoicing-payments-collected", "/Admin/Reports/view/invoicing-sales-by-customer", "/Admin/Reports/view/invoicing-sales-by-item", "/Admin/Reports/view/invoicing-tax-summary");
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await OpenAsync(scene, "Reports");
            await SubmitAsync(scene, Link(scene, "/Admin/reports/designs"));
            await SubmitAsync(scene, Btn(scene, "New Report"));
            await scene.ClickAsync(Btn(scene, "Add data set"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextString = "Invoicing" }).First, pauseAfter: 400);
            foreach (var name in new[] { "Invoices", "Invoice lines", "Invoice taxes", "Credit notes", "Estimates", "Recurring plans" })
            {
                var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(name) + @"\s*$") }) }).First;
                await PointAsync(scene, card, 650);
            }
        });
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Index");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Tools");
        await scene.ClickAsync(Nav(scene).Locator("ul[data-title='Tools'] button").Filter(new() { HasTextRegex = new Regex(@"^\s*Deployments\s*$") }).First, pauseAfter: 300);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mv-1", async () =>
        {
            await GoAsync(scene, Link(scene, "/Admin/DeploymentPlan/Index"));
            await GoAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Move invoicing" }).First);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 400);
            await scene.TypeAsync(scene.Page.Locator(".modal.show input[type=search]").First, "invoice", 25);
            await scene.PauseAsync(300);
            await GoAsync(scene, StepCard(scene, "Invoices").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            await HoldAsync(scene, scene.Page.Locator("form input[type=checkbox]").First.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 900);
            await GoAsync(scene, Btn(scene, "Create"));
            await HoldAsync(scene, scene.Page.GetByText("With their transactions").Locator("visible=true").First, 800);
        });

        await scene.StepAsync("mv-2", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 600);
            foreach (var name in new[] { "Credit notes", "Estimates", "Recurring invoices", "Late fees", "Usage meters" })
            {
                await PointAsync(scene, StepCard(scene, name), 1100);
            }
        });
    }

    private static ILocator StepCard(Scene scene, string name) => scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(name) + @"\s*$") }) }).First;
}
