using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Service Desk Protected Information video, one method per "clip" of storyboard.json. The
/// site is the batch's help desk site, seeded outside the capture (see README.md).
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
        ("03-add", AddAsync),
        ("04-show", ShowAsync),
        ("05-requester", RequesterAsync),
        ("06-control", ControlAsync),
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
        await scene.PauseAsync(700);
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        // In the middle of the page: the bar at the top of a ticket page stays on screen and would cover it.
        await target.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(500);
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

    private const string T2 = "/Admin/ticket/4avvpsk5nf7ev3td3bdmkysv43";

    private static ILocator Card(Scene scene) => scene.Page.Locator("#ticket-protected");

    private static ILocator Wrapper(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await scene.ClickAsync(Btn(scene, "New Ticket"), pauseAfter: 600);
            await SubmitAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Ticket\s*$") }).First);
            await scene.PauseAsync(600);
            var picker = scene.Page.GetByRole(AriaRole.Combobox, new() { Name = "Choose who it is for" }).Locator("visible=true").First;
            await scene.ClickAsync(picker, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("li").Filter(new() { HasTextString = "marcus (marcus.hill" }).Locator("visible=true").First, pauseAfter: 500);
            await scene.SelectAsync(scene.Page.Locator("select[name='DeskId']"), "Support");
            var title = scene.Page.Locator("input[name='TitlePart.Title']");
            await scene.ClickAsync(title, pauseAfter: 300);
            await scene.TypeAsync(title, "VPN stops after ten minutes");
            var body = scene.Page.Locator("textarea[name='Body']");
            await scene.ClickAsync(body, pauseAfter: 300);
            await scene.TypeAsync(body, "The VPN drops every ten minutes since Monday.", 35);
            await HoldAsync(scene, Wrapper(scene.Page.Locator("#ProtectedLabel")), 1600);
        });

        await scene.StepAsync("add-2", async () =>
        {
            var label = scene.Page.Locator("#ProtectedLabel");
            await scene.ClickAsync(label, pauseAfter: 300);
            await scene.TypeAsync(label, "VPN login");
            var value = scene.Page.Locator("#ProtectedValue");
            await scene.ClickAsync(value, pauseAfter: 300);
            await scene.TypeAsync(value, "marcus.hill / Winter-Example-42");
            await HoldAsync(scene, scene.Page.Locator(".hint").Filter(new() { HasTextString = "A login or other secret the requester gave" }).First, 2200);
            await SubmitAsync(scene, Btn(scene, "Create"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("add-3", async () =>
        {
            var badge = scene.Page.GetByText("Contains protected information").Locator("visible=true").First;
            await HoldAsync(scene, badge, 1300);
            await scene.ClickAsync(badge, pauseAfter: 900);
            await HoldAsync(scene, Card(scene), 3000);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAsync(Card(scene).Locator("summary"), pauseAfter: 700);
            var label = scene.Page.Locator("#ticket-protected-label");
            await scene.ClickAsync(label, pauseAfter: 300);
            await scene.TypeAsync(label, "Admin console login");
            var value = scene.Page.Locator("#ticket-protected-value");
            await scene.ClickAsync(value, pauseAfter: 300);
            await scene.TypeAsync(value, "ops-admin / Example-Key-7781");
            await scene.PauseAsync(500);
            await SubmitSameAsync(scene, Card(scene).Locator("form[action$='/protected/add'] button[type=submit]"));
            await HoldAsync(scene, Card(scene), 1800);
        });

        await scene.StepAsync("add-5", async () =>
        {
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(700);
            var row = scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "VPN stops after ten minutes" }).First;
            await HoldAsync(scene, row.Locator("[title='Contains protected information']").First, 3200);
        });
    }

    private static async Task ShowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets");
        await scene.StartCaptureAsync();

        await scene.StepAsync("show-1", async () =>
        {
            await scene.PauseAsync(600);
            await OpenTicketAsync(scene, "VPN stops after ten minutes");
            await scene.PauseAsync(600);
            var password = scene.Page.Locator("#ticket-protected-password");
            await GoToAsync(scene, password);
            await scene.ClickAsync(password, pauseAfter: 300);
            await scene.TypeAsync(password, Password);
            await HoldAsync(scene, Card(scene).Locator(".hint").First, 2200);
            await SubmitSameAsync(scene, Card(scene).Locator("form[action$='/protected/show'] button[type=submit]"));
            await HoldAsync(scene, Card(scene), 1800);
        });

        await scene.StepAsync("show-2", async () =>
        {
            await HoldAsync(scene, Card(scene).Locator("ul").First, 2400);
            var hide = Card(scene).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Hide\s*$") }).First;
            await GoToAsync(scene, hide);
            await HoldAsync(scene, hide, 1200);
            await SubmitSameAsync(scene, hide);
            await HoldAsync(scene, Card(scene), 1500);
        });

        await scene.StepAsync("show-3", async () =>
        {
            var password = scene.Page.Locator("#ticket-protected-password");
            await GoToAsync(scene, password);
            await scene.ClickAsync(password, pauseAfter: 300);
            await scene.TypeAsync(password, "not-my-password");
            await SubmitSameAsync(scene, Card(scene).Locator("form[action$='/protected/show'] button[type=submit]"));
            await HoldAsync(scene, scene.Page.GetByText("That password isn't right").Locator("visible=true").First, 3000);
        });

        await scene.StepAsync("show-4", async () =>
        {
            var history = scene.Page.Locator(".crestapps-timeline").Filter(new() { HasTextString = "History" }).Last;
            await GoToAsync(scene, history);
            await scene.PauseAsync(800);
            foreach (var text in new[] { "Protected information was added: VPN login.", "Protected information was added: Admin console login.", "The protected information was shown", "A wrong password was given" })
            {
                var entry = history.Locator("li.timeline-entry").Filter(new() { HasTextString = text }).First;
                await HoldAsync(scene, entry, 1700);
            }
        });
    }

    private static async Task RequesterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInQuietlyAsync(scene, "jamie");
        await scene.OpenAsync("/account/requests");
        await scene.StartCaptureAsync();

        await scene.StepAsync("req-1", async () =>
        {
            await scene.PauseAsync(700);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/account/requests/T-2']").First);
            await scene.PauseAsync(700);
            var summary = scene.Page.Locator("summary").Filter(new() { HasTextString = "Share a login or other secret" }).First;
            await GoToAsync(scene, summary);
            await scene.ClickAsync(summary, pauseAfter: 800);
            await HoldAsync(scene, scene.Page.Locator("details[open]").First, 3000);
        });

        await scene.StepAsync("req-2", async () =>
        {
            var reply = scene.Page.Locator("#reply-body");
            await GoToAsync(scene, reply);
            await scene.ClickAsync(reply, pauseAfter: 300);
            await scene.TypeAsync(reply, "Here is the login that gets locked.", 35);
            var what = scene.Page.Locator("details[open]").GetByLabel("What it is");
            await scene.ClickAsync(what, pauseAfter: 300);
            await scene.TypeAsync(what, "Customer area login");
            var secret = scene.Page.Locator("details[open]").GetByLabel("The secret");
            await scene.ClickAsync(secret, pauseAfter: 300);
            await scene.TypeAsync(secret, "jamie.chen / Spring-Example-19");
            await scene.PauseAsync(500);
            await SubmitSameAsync(scene, Btn(scene, "Send"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.GetByText("Contains protected information").Locator("visible=true").First, 2200);
        });

        await scene.StepAsync("req-3", async () =>
        {
            var shared = scene.Page.GetByText("What you shared under protection").Locator("visible=true").First;
            await HoldAsync(scene, shared.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 4600);
        });

        await scene.StepAsync("req-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(scene.BaseUrl + T2, new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 300);
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.GetByText("Contains protected information").Locator("visible=true").First, 1500);
            await HoldAsync(scene, Card(scene), 3200);
        });
    }

    private static async Task ControlAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ctl-1", async () =>
        {
            await OpenAsync(scene, "Access Control");
            await SubmitAsync(scene, Link(scene, "/Admin/Roles/Index"));
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/Admin/Roles/Edit/Editor']").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(1200);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "protected");
            await scene.PauseAsync(1200);
            await HoldAsync(scene, scene.Page.GetByText("View protected ticket information").Locator("visible=true").First, 3200);
        });

        await scene.StepAsync("ctl-2", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await OpenTicketAsync(scene, "VPN stops after ten minutes");
            await scene.PauseAsync(700);
            var bin = Card(scene).Locator("button[title='Remove Admin console login']");
            await GoToAsync(scene, bin);
            await scene.ClickAsync(bin, pauseAfter: 900);
            await HoldAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, 2200);
            await SubmitSameAsync(scene, scene.Page.Locator(".modal.show .btn-danger").First);
            await HoldAsync(scene, Card(scene), 1800);
        });

        await scene.StepAsync("ctl-3", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets/desks"));
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Support" }).First.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(600);
            var days = scene.Page.Locator("#TicketDesk_DeleteProtectedInformationDays");
            await GoToAsync(scene, days);
            await HoldAsync(scene, Wrapper(days), 2200);
            await scene.ClickAsync(days, pauseAfter: 300);
            await days.FillAsync("");
            await scene.TypeAsync(days, "30");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ctl-4", async () =>
        {
            var days = scene.Page.Locator("#TicketDesk_DeleteProtectedInformationDays");
            await HoldAsync(scene, Wrapper(days), 2200);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
            await scene.PauseAsync(2200);
        });
    }
}
