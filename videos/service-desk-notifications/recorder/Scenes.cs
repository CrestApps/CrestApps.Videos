using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Service Desk Notifications video, one method per "clip" of storyboard.json. The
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
        ("03-agent", AgentAsync),
        ("04-prefs", PrefsAsync),
        ("05-desk", DeskAsync),
        ("06-templates", TemplatesAsync),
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

    private const string T3 = "/Admin/ticket/42jxewey1gwjstzq67wa835hwf";
    private const string T2 = "/Admin/ticket/4avvpsk5nf7ev3td3bdmkysv43";

    // Another person's browser: the sign-in changes between two steps, off camera.
    private static Task AsAsync(Scene scene, string user, string path)
        => scene.OffCameraAsync(async () =>
        {
            await SignInQuietlyAsync(scene, user);
            await scene.Page.GotoAsync(scene.BaseUrl + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
        }, 300);

    private static async Task OpenBellAsync(Scene scene)
    {
        await scene.PauseAsync(1500);
        await scene.ClickAsync(scene.Page.Locator(".notification-navbar-container a.dropdown-toggle").First, pauseAfter: 900);
        await scene.Page.Locator(".notification-item").First.WaitForAsync();
        await scene.PauseAsync(600);
    }

    private static ILocator Notices(Scene scene) => scene.Page.Locator(".notification-navbar-container .dropdown-menu.show").First;

    // Writes an internal note on the open ticket and sends it.
    private static async Task NoteAsync(Scene scene, string text)
    {
        await scene.ClickAsync(scene.Page.GetByText("Internal Note").Locator("visible=true").First, pauseAfter: 400);
        var body = scene.Page.Locator("form[action$='/reply'] textarea[name='body']").First;
        await scene.ClickAsync(body, pauseAfter: 300);
        await scene.TypeAsync(body, text, 35);
        await scene.PauseAsync(500);
        await SubmitSameAsync(scene, scene.Page.Locator("form[action$='/reply'] button[type=submit]").First);
        await scene.PauseAsync(900);
    }

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator("fieldset").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static ILocator RowOf(Scene scene, string type)
        => scene.Page.Locator("#User_UserNotificationPreferencesPart_TypeMethods tbody tr").Filter(new() { Has = scene.Page.Locator("th").Filter(new() { HasTextString = type }) }).First;

    // The wrapper of a checkbox with its label and hint.
    private static ILocator HintGroup(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task AgentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("agent-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await OpenTicketAsync(scene, "Export to spreadsheet is empty");
            await scene.PauseAsync(600);
            var picker = scene.Page.GetByRole(AriaRole.Combobox, new() { Name = "Choose an agent" }).Locator("visible=true").First;
            await GoToAsync(scene, picker);
            await scene.ClickAsync(picker, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("li").Filter(new() { HasTextRegex = new Regex(@"^\s*priya\s*$") }).Locator("visible=true").First, pauseAfter: 500);
            await SubmitSameAsync(scene, scene.Page.Locator("form[action$='/update'] button[type=submit]").First);
            await scene.PauseAsync(800);
            await AsAsync(scene, "priya", "/Admin");
            await OpenBellAsync(scene);
            await HoldAsync(scene, scene.Page.Locator(".notification-item").First, 1800);
        });

        await scene.StepAsync("agent-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator(".notification-item .notification-subject").First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, scene.Page.Locator("main h1, header h1, header h2, .ta-page-title").First, 1500);
        });

        await scene.StepAsync("agent-3", async () =>
        {
            await AsAsync(scene, UserName, T3);
            await scene.PauseAsync(700);
            await NoteAsync(scene, "Checked: the export job failed last night.");
            await AsAsync(scene, "priya", "/Admin");
            await OpenBellAsync(scene);
            await HoldAsync(scene, Notices(scene), 2400);
        });

        await scene.StepAsync("agent-4", async () =>
        {
            await AsAsync(scene, "priya", T2);
            await scene.PauseAsync(700);
            await NoteAsync(scene, "@admin can you confirm the lockout policy?");
            await AsAsync(scene, UserName, "/Admin");
            await OpenBellAsync(scene);
            await HoldAsync(scene, Notices(scene), 2400);
        });
    }

    private static async Task PrefsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // Off camera: Priya has the e-mail method on for every type, as most people do.
        await scene.OffCameraAsync(async () =>
        {
            await SignInQuietlyAsync(scene, "priya");
            await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/Users/Edit", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.Page.Locator("#User_UserNotificationPreferencesPart_Methods_Method_Email").CheckAsync();
            var boxes = scene.Page.Locator("#User_UserNotificationPreferencesPart_TypeMethods input[type=checkbox]");

            for (var i = 0; i < await boxes.CountAsync(); i++)
            {
                await boxes.Nth(i).CheckAsync();
            }

            await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.GotoAsync(scene.BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
        }, 300);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prefs-1", async () =>
        {
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle.nav-link").Filter(new() { Has = scene.Page.Locator("i.fa-user") }).First, pauseAfter: 600);
            await SubmitAsync(scene, scene.Page.Locator("a[href='/Admin/Users/Edit']").First);
            await scene.PauseAsync(700);
            await HoldAsync(scene, scene.Page.Locator("#User_UserNotificationPreferencesPart_Methods").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), 1500);
            await GoToAsync(scene, RowOf(scene, "Tickets assigned to you"));
            await scene.PauseAsync(1200);
            await GoToAsync(scene, RowOf(scene, "Ticket workflow notices"));
            await scene.PauseAsync(1500);
            await GoToAsync(scene, RowOf(scene, "Mentions"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("prefs-2", async () =>
        {
            var status = scene.Page.Locator("#User_UserNotificationPreferencesPart_TypeMethods_TicketStatusChanged_Email");
            await GoToAsync(scene, status);
            await scene.ClickAsync(status, pauseAfter: 900);
            await HoldAsync(scene, RowOf(scene, "Status changes on your tickets"), 1500);
            await SubmitSameAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, RowOf(scene, "Status changes on your tickets"), 1800);
        });

        await scene.StepAsync("prefs-3", async () =>
        {
            foreach (var type in new[] { "Your requests received", "Replies to your requests", "Your requests solved", "Rating your solved requests" })
            {
                await HoldAsync(scene, RowOf(scene, type), 1500);
            }
        });
    }

    private static async Task DeskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("desk-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets/desks"));
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Support" }).First.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, HintGroup(scene.Page.Locator("#TicketDesk_NotifyRequester")), 3200);
        });

        await scene.StepAsync("desk-2", async () =>
        {
            await HoldAsync(scene, HintGroup(scene.Page.Locator("#TicketDesk_NotifyRequester")), 3600);
        });

        await scene.StepAsync("desk-3", async () =>
        {
            await HoldAsync(scene, HintGroup(scene.Page.Locator("#TicketDesk_NotifyAssignee")), 3600);
        });

        await scene.StepAsync("desk-4", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await OpenTicketAsync(scene, "Question about bulk pricing");
            await scene.PauseAsync(800);
            var notice = scene.Page.GetByText("Not delivered").Locator("visible=true").First;
            await HoldAsync(scene, notice, 3600);
        });
    }

    private static async Task TemplatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tpl-1", async () =>
        {
            await OpenAsync(scene, "Settings");
            await SubmitAsync(scene, Link(scene, "/Admin/Settings/service-desk"));
            await scene.PauseAsync(700);
            await HoldAsync(scene, CardOf(scene, "Notification Layout"), 3200);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            foreach (var title in new[] { "Ticket received", "Reply from an agent", "Ticket solved", "Rate a solved ticket" })
            {
                await HoldAsync(scene, CardOf(scene, title), 900);
            }
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            var card = CardOf(scene, "Ticket received");
            await GoToAsync(scene, card);
            var on = scene.Page.Locator("#ISite_TicketEmailSettings_Templates_0__IsEnabled");
            await scene.ClickAsync(on, pauseAfter: 600);
            var subject = scene.Page.Locator("#ISite_TicketEmailSettings_Templates_0__Subject");
            await scene.ClickAsync(subject, pauseAfter: 300);
            await scene.TypeAsync(subject, "We have your request");
            var body = scene.Page.Locator("#ISite_TicketEmailSettings_Templates_0__Body");
            await scene.ClickAsync(body, pauseAfter: 300);
            await body.FillAsync("");
            await scene.TypeAsync(body, "Thank you for writing to Contoso. We answer within one business day.", 30);
            await scene.PauseAsync(500);
            await HoldAsync(scene, card.GetByText("Off sends the e-mail as built").First, 2200);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Reply from an agent").GetByText("Also:").First, 3000);
            var save = scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;
            await GoToAsync(scene, save);
            await SubmitSameAsync(scene, save);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tpl-5", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Notification Layout"), 4200);
        });
    }
}
