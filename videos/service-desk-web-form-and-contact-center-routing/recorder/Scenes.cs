using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Ticket Web Form and Contact Center Routing video, one method per "clip" of storyboard.json. The
/// site is the batch's help desk site, seeded outside the capture (see README.md). The clips run in this order on one
/// site: 03-widget publishes the form that 04-visitor sends a request through, and 05-ticket opens that request.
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
        ("03-widget", WidgetAsync),
        ("04-visitor", VisitorAsync),
        ("05-ticket", TicketAsync),
        ("08-queue", QueueAsync),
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
        await scene.PauseAsync(700);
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

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First;

    // Opens a ticket of the agents' list by its Open button: the title link wraps over two lines.
    private static Task OpenTicketAsync(Scene scene, string subject)
        => SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = subject }).First.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Open\s*$") }).First);

    // ----- Clips -----

    private static async Task WidgetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("widget-1", async () =>
        {
            await OpenAsync(scene, "Content");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems"));
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("a[href*='4contactpage00000000000001/Edit']").First);
            await scene.PauseAsync(600);
            var add = scene.Page.Locator("button[title='Add Widget']").First;
            await GoToAsync(scene, add);
            await scene.ClickAsync(add, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-item.add-widget").Filter(new() { HasTextString = "Ticket Form" }).First, pauseAfter: 1500);
            await scene.HighlightAsync(scene.Page.Locator("#FlowPart-0_TicketFormPart_TicketType").Locator("xpath=ancestor::div[contains(@class,'card')][1]"));
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("widget-2", async () =>
        {
            var type = scene.Page.Locator("#FlowPart-0_TicketFormPart_TicketType");
            await GoToAsync(scene, type);
            await scene.SelectAsync(type, "Ticket");
            var desk = scene.Page.Locator("#FlowPart-0_TicketFormPart_DeskId");
            await GoToAsync(scene, desk);
            await scene.SelectAsync(desk, "Support");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("widget-3", async () =>
        {
            var after = scene.Page.Locator("#FlowPart-0_TicketFormPart_SuccessMessage");
            await HoldAsync(scene, GroupOf(after), 3600);
        });

        await scene.StepAsync("widget-4", async () =>
        {
            var warning = scene.Page.Locator(".alert").Filter(new() { HasTextString = "reCAPTCHA" }).First;
            await HoldAsync(scene, warning, 3200);
            await SubmitAsync(scene, scene.Page.Locator("button.publish").First);
            await scene.PauseAsync(1800);
        });
    }

    private static async Task VisitorAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.Page.Context.ClearCookiesAsync();
        await scene.OpenAsync("/contact");
        await scene.StartCaptureAsync();

        await scene.StepAsync("visitor-1", async () =>
        {
            await scene.PauseAsync(900);
            var name = scene.Page.Locator("input[name='name']").First;
            await scene.ClickAsync(name, pauseAfter: 300);
            await scene.TypeAsync(name, "Sofia Reyes");
            var email = scene.Page.Locator("input[name='email']").First;
            await scene.ClickAsync(email, pauseAfter: 300);
            await scene.TypeAsync(email, "sofia.reyes@example.com");
            var title = scene.Page.Locator("input[name='TitlePart.Title']").First;
            await scene.ClickAsync(title, pauseAfter: 300);
            await scene.TypeAsync(title, "Question about bulk pricing");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("visitor-2", async () =>
        {
            var order = scene.Page.Locator("input[name$='OrderNumber.Text']").First;
            await scene.ClickAsync(order, pauseAfter: 300);
            await scene.TypeAsync(order, "SO-10511");
            var body = scene.Page.Locator("textarea[name='body']").First;
            await GoToAsync(scene, body);
            await scene.ClickAsync(body, pauseAfter: 300);
            await scene.TypeAsync(body, "Do you offer a discount for 50 desk lamps or more?", 35);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("visitor-3", async () =>
        {
            var secret = scene.Page.Locator("summary").Filter(new() { HasTextString = "Share a login or other secret" }).First;
            await GoToAsync(scene, secret);
            await scene.ClickAsync(secret, pauseAfter: 900);
            await scene.HighlightAsync(scene.Page.Locator("details[open]").First);
            await scene.PauseAsync(1900);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(secret, pauseAfter: 600);
            await SubmitAsync(scene, Btn(scene, "Send"));
            var thanks = scene.Page.Locator(".alert-success, .alert").Filter(new() { HasTextString = "Thank you" }).First;
            await HoldAsync(scene, thanks, 2800);
        });

        await scene.StepAsync("visitor-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, "jamie");
                await scene.Page.GotoAsync(scene.BaseUrl + "/contact", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(900);
            await HoldAsync(scene, scene.Page.Locator("input[name='TitlePart.Title']").First, 2600);
        });
    }

    private static async Task TicketAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ticket-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(700);
            await HoldAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Question about bulk pricing" }).First, 3200);
        });

        await scene.StepAsync("ticket-2", async () =>
        {
            await OpenTicketAsync(scene, "Question about bulk pricing");
            await scene.PauseAsync(600);
            var requester = scene.Page.Locator("h2").Filter(new() { HasTextString = "Requester" }).First.Locator("xpath=ancestor::*[contains(@class,'card')][1]");
            await HoldAsync(scene, requester, 1800);
            await HoldAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Do you offer a discount" }).Last, 1800);
            await HoldAsync(scene, scene.Page.GetByText("Reply to the Requester").Locator("visible=true").First, 1800);
        });
    }

    private static async Task QueueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The agent: admin signs in to the Support queue in the agent desktop, then goes back to the desks. The docked
        // agent bar keeps the presence alive on every admin page.
        await scene.OpenAsync("/Admin/contact-center/workspace");
        await scene.Page.Locator(".telephony-soft-phone__toggle").First.ClickAsync();
        await scene.Page.Locator("button.telephony-soft-phone__tab").Filter(new() { HasTextString = "Work" }).First.ClickAsync();
        await scene.Page.Locator(".telephony-soft-phone button.dropdown-toggle").Filter(new() { HasTextString = "Select queue" }).First.ClickAsync();
        await scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Support queue" }).First.ClickAsync();
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.Page.Locator(".telephony-soft-phone button.btn-success").Filter(new() { HasTextString = "Sign In" }).First.ClickAsync();
        await scene.Page.Locator("main").Filter(new() { HasTextString = "Signed in to" }).Locator("text=Support queue").First.WaitForAsync();
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Close", Exact = true }).First.ClickAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.StartCaptureAsync();

        await scene.StepAsync("queue-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets/desks"));
            var row = scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Support" }).First;
            await SubmitAsync(scene, row.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var queue = scene.Page.Locator("[name='TicketDesk.QueueId']").First;
            await GoToAsync(scene, queue);
            await HoldAsync(scene, queue.Locator("xpath=ancestor::*[self::fieldset or contains(@class,'card')][1]"), 2600);
        });

        await scene.StepAsync("queue-2", async () =>
        {
            var queue = scene.Page.Locator("[name='TicketDesk.QueueId']").First;
            await scene.SelectAsync(queue, "Support queue");
            await HoldAsync(scene, GroupOf(queue), 3400);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1200);
        });

        string ticketUrl = null;

        await scene.StepAsync("queue-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/tickets/new/Ticket", new() { WaitUntil = WaitUntilState.NetworkIdle });
                ticketUrl = await scene.Page.EvaluateAsync<string>(@"async () => {
                    const form = document.querySelector('form[action=""/Admin/tickets/new/Ticket""]');
                    const data = new FormData(form);
                    data.set('DeskId', [...form.querySelectorAll('[name=DeskId] option')].find(o => o.text.trim() === 'Support').value);
                    data.set('Requester', 'User:4gpfm563b15tbvmcmmx7dcbhxb');
                    data.set('TitlePart.Title', 'Printer driver will not install');
                    data.set('Body', 'The installer stops at 80 percent on my new laptop.');
                    for (const key of ['status', 'presenceReason', 'selectedQueueIds', 'selectedCampaignIds']) { data.delete(key); }
                    const response = await fetch(form.action, { method: 'POST', body: data, redirect: 'follow' });
                    return response.url;
                }");
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/contact-center/workspace", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator(".cc-offer").First.WaitForAsync(new() { Timeout = 90000 });
            }, 300);

            await HoldAsync(scene, scene.Page.Locator(".cc-offer").First, 1300);
            await scene.ClickAsync(scene.Page.Locator(".cc-offer__actions button").Filter(new() { HasTextString = "Accept" }).First, pauseAfter: 1500);
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(ticketUrl, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.PauseAsync(700);
            var assignee = scene.Page.Locator("select[name='AssigneeId']").First;
            await HoldAsync(scene, GroupOf(assignee), 2400);
        });

        await scene.StepAsync("queue-4", async () =>
        {
            var status = scene.Page.Locator("select[name='StatusId']").First;
            await HoldAsync(scene, GroupOf(status), 2000);
            var assignee = scene.Page.Locator("select[name='AssigneeId']").First;
            await HoldAsync(scene, GroupOf(assignee), 2400);
        });
    }
}
