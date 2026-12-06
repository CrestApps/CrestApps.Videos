using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Tickets Portal video, one method per "clip" of storyboard.json. The site is the batch's help desk
/// site, seeded outside the capture (see README.md). The clips run in this order on one site: 03-setup ticks what
/// the later ones need.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5503";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-setup", SetupAsync),
        ("04-send", SendAsync),
        ("05-follow", FollowAsync),
        ("06-account", AccountAsync),
        ("07-rate", RateAsync),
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

    // ----- Helpers -----

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(600);
    }

    // Submits a form that comes back to the same address (the page reloads, so the flag set before the click is gone).
    private static async Task SubmitSameAsync(Scene scene, ILocator button)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(700);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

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

    // A menu link, found by the end of its address.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500, string caption = null)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    // The field group (label, input and hint) that holds an input.
    private static ILocator GroupOf(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'form-check') or contains(@class,'mb-3')][1]");

    private static async Task SignInQuietlyAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("input[name='LoginForm.UserName'], #LoginForm_UserName").First.FillAsync(user);
        await scene.Page.Locator("input[name='LoginForm.Password'], #LoginForm_Password").First.FillAsync(Password);
        await scene.Page.Locator("input[name='LoginForm.Password'], #LoginForm_Password").First.PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // Opens a ticket of the agents' list by its Open button: the title link wraps over two lines.
    private static Task OpenTicketAsync(Scene scene, string subject)
        => SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = subject }).First.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Open\s*$") }).First);

    private static ILocator RequestRow(Scene scene, string text) => scene.Page.Locator(".commerce-account a, .commerce-account tr, .commerce-account .list-group-item").Filter(new() { HasTextString = text }).First;

    private static string Asset(string name) => Path.Combine(Environment.GetEnvironmentVariable("VIDEO_ASSETS") ?? "C:/cavideo/r4/L3/assets", name);

    // ----- Clips -----

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("setup-1", async () =>
        {
            await OpenAsync(scene, "Design", "Content Definition");
            await SubmitAsync(scene, Link(scene, "/Admin/ContentTypes/List"));
            await SubmitAsync(scene, scene.Page.Locator("a[href*='/Admin/ContentTypes/Edit/Ticket']").First);
            await GoToAsync(scene, scene.Page.Locator("a[href$='/Ticket/ContentParts/TicketPart/Edit']").First);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("a[href$='/Ticket/ContentParts/TicketPart/Edit']").First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("setup-2", async () =>
        {
            var tick = scene.Page.Locator("#Ticket_TicketPart_TicketPartSettingsDisplayDriver_CustomerSubmittable");
            await tick.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(scene.Page.Locator("label[for='Ticket_TicketPart_TicketPartSettingsDisplayDriver_CustomerSubmittable']"), pauseAfter: 600);
            await HoldAsync(scene, GroupOf(tick), 1800);
            var description = scene.Page.Locator("#Ticket_TicketPart_TicketPartSettingsDisplayDriver_PortalDescription");
            await GoToAsync(scene, description);
            await scene.ClickAsync(description, pauseAfter: 300);
            await scene.TypeAsync(description, "A question or a problem with a product or an order.");
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
        });

        await scene.StepAsync("setup-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a[href*='/Fields/OrderNumber/Edit']").First);
            var tick = scene.Page.Locator("#Ticket_OrderNumber_TicketFieldCustomerSettingsDisplayDriver_CustomerEditable");
            await tick.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(scene.Page.Locator("label[for='Ticket_OrderNumber_TicketFieldCustomerSettingsDisplayDriver_CustomerEditable']"), pauseAfter: 600);
            await HoldAsync(scene, GroupOf(tick), 1800);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
        });

        await scene.StepAsync("setup-4", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets/desks"));
            var row = scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Support" }).First;
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var serves = scene.Page.Locator("[name='TicketDesk.Audience']").First;
            await GoToAsync(scene, serves);
            await HoldAsync(scene, GroupOf(serves), 2600);
        });
    }

    private static async Task SendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInQuietlyAsync(scene, "jamie");
        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("send-1", async () =>
        {
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests']").First);
            await HoldAsync(scene, scene.Page.Locator("a[href='/account/requests/T-2']").First, 1300);
            await HoldAsync(scene, scene.Page.Locator("a[href='/account/requests/T-1']").First, 1300);
            await HoldAsync(scene, scene.Page.Locator("a[href='/account/requests/new']").First, 1500);
        });

        await scene.StepAsync("send-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests/new']").First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.Locator(".commerce-account a.card").Nth(0), 1700);
            await HoldAsync(scene, scene.Page.Locator(".commerce-account a.card").Nth(1), 2300);
        });

        await scene.StepAsync("send-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator(".commerce-account a.card").Filter(new() { HasTextString = "A question or a problem with a product or an order." }).First);
            var subject = scene.Page.Locator("input[name='Title'], input[name='TitlePart.Title'], #request-title").First;
            await scene.ClickAsync(subject, pauseAfter: 300);
            await scene.TypeAsync(subject, "Wrong item in my order");
            var order = scene.Page.Locator("input[name$='OrderNumber.Text']").First;
            await scene.ClickAsync(order, pauseAfter: 300);
            await scene.TypeAsync(order, "SO-10482");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("send-4", async () =>
        {
            var message = scene.Page.Locator("textarea").First;
            await scene.ClickAsync(message, pauseAfter: 300);
            await scene.TypeAsync(message, "I ordered the blue desk lamp and received the black one. Can you swap it?", 35);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("#request-files").SetInputFilesAsync(Asset("lamp.jpg")), 200);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.Locator("summary").Filter(new() { HasTextString = "Share a login or other secret" }).First, 2200);
        });

        await scene.StepAsync("send-5", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Send Request"));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task FollowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInQuietlyAsync(scene, "jamie");
        await scene.OpenAsync("/account/requests/T-4");
        await scene.StartCaptureAsync();

        await scene.StepAsync("follow-1", async () =>
        {
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests']").First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator("a[href='/account/requests/T-4']").First, 1500);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests/T-2']").First);
        });

        await scene.StepAsync("follow-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator(".commerce-account .badge").First, 1400);
            await HoldAsync(scene, scene.Page.Locator(".commerce-account span").Filter(new() { HasTextString = "Opened" }).First, 1200);
            await HoldAsync(scene, scene.Page.Locator(".card").First, 1800);
            await HoldAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "how-to-reset.pdf" }).Last, 2600);
        });

        await scene.StepAsync("follow-3", async () =>
        {
            var reply = scene.Page.Locator("#reply-body");
            await GoToAsync(scene, reply);
            await scene.ClickAsync(reply, pauseAfter: 300);
            await scene.TypeAsync(reply, "That worked, thank you. Can you also remove my old phone number?", 35);
            await scene.PauseAsync(500);
            await SubmitSameAsync(scene, Btn(scene, "Send"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("follow-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(1200);
            await OpenAsync(scene, "Service Desk");
            await OpenTicketAsync(scene, "Cannot sign in to the customer area");
            await scene.PauseAsync(600);
            await GoToAsync(scene, scene.Page.Locator("#ticket-conversation, main").Filter(new() { HasTextString = "That worked, thank you" }).First);
            await HoldAsync(scene, scene.Page.GetByText("That worked, thank you. Can you also remove my old phone number?").Locator("visible=true").First, 2600);
        });
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInQuietlyAsync(scene, "jamie");
        await scene.OpenAsync("/account/requests");
        await scene.StartCaptureAsync();

        await scene.StepAsync("account-1", async () =>
        {
            await scene.PauseAsync(600);
            var tabs = scene.Page.Locator("a[href='/account/requests?organization=True'], a[href='/account/requests']").Filter(new() { HasTextRegex = new Regex("requests") });
            await HoldAsync(scene, scene.Page.Locator(".commerce-account .nav-tabs, .commerce-account .nav").First, 3200);
        });

        await scene.StepAsync("account-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests?organization=True']").First);
            await scene.PauseAsync(800);
            await HoldAsync(scene, RequestRow(scene, "Export to spreadsheet is empty"), 2600);
        });
    }

    private static async Task RateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets/desks");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rate-1", async () =>
        {
            await scene.PauseAsync(500);
            var row = scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Support" }).First;
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var hours = scene.Page.Locator("[name='TicketDesk.RatingRequestDelayHours']").First;
            await GoToAsync(scene, hours);
            await HoldAsync(scene, GroupOf(hours), 2400);
            await scene.ClickAsync(hours, pauseAfter: 300);
            await hours.FillAsync("");
            await scene.TypeAsync(hours, "24");
            await scene.PauseAsync(500);
            await SubmitSameAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
        });

        await scene.StepAsync("rate-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, "jamie");
                await scene.Page.GotoAsync(scene.BaseUrl + "/account/requests", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(900);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests/T-1']").First);
            var card = scene.Page.GetByText("How did we do?").Locator("visible=true").First;
            await GoToAsync(scene, card);
            await HoldAsync(scene, card.Locator("xpath=ancestor::*[contains(@class,'card') or self::form][1]"), 3200);
        });

        await scene.StepAsync("rate-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button, label").Filter(new() { HasTextRegex = new Regex(@"^\s*5\s*$") }).First, pauseAfter: 500);
            var note = scene.Page.Locator("#rating-comment");
            await scene.ClickAsync(note, pauseAfter: 300);
            await scene.TypeAsync(note, "Fixed the same day.");
            await scene.PauseAsync(400);
            await SubmitSameAsync(scene, Btn(scene, "Send My Rating"));
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("rate-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/tickets?state=all", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(900);
            await OpenAsync(scene, "Service Desk");
            await OpenTicketAsync(scene, "Invoice shows the wrong address");
            await scene.PauseAsync(400);
            var history = scene.Page.Locator(".crestapps-timeline").Filter(new() { HasTextString = "Rated 5 out of 5" }).First;
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 3200);
        });
    }
}
