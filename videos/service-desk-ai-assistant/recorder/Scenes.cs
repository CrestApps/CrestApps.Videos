using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Service Desk AI Assistant video, one method per "clip" of storyboard.json. The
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
        ("03-setup", SetupAsync),
        ("04-reply", ReplyAsync),
        ("05-triage", TriageAsync),
        ("06-tools", ToolsAsync),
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

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator("fieldset, .card").Filter(new() { Has = scene.Page.Locator("legend, .card-header, h1, h2, h3, h4, h5, h6").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).Last;

    private static ILocator HintGroup(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    private static ILocator Assistant(Scene scene) => CardOf(scene, "AI Assistant");

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("setup-1", async () =>
        {
            await OpenAsync(scene, "Settings");
            await SubmitAsync(scene, Link(scene, "/Admin/Settings/service-desk"));
            await scene.PauseAsync(700);
            var select = scene.Page.Locator("#ISite_TicketAISettings_ReplyProfileId");
            await GoToAsync(scene, select);
            await scene.PauseAsync(900);
            await scene.SelectAsync(select, "Support assistant");
            await HoldAsync(scene, HintGroup(select), 1500);
        });

        await scene.StepAsync("setup-2", async () =>
        {
            var select = scene.Page.Locator("#ISite_TicketAISettings_ReplyProfileId");
            await HoldAsync(scene, HintGroup(select).Locator(".hint, small, .form-text").Last, 4200);
            await SubmitSameAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("setup-3", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets/desks"));
            await scene.PauseAsync(600);
            await SubmitAsync(scene, scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Support" }).First.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(700);
            var profile = scene.Page.Locator("#TicketDesk_ProfileId");
            await GoToAsync(scene, profile);
            await HoldAsync(scene, HintGroup(profile), 5200);
        });

        await scene.StepAsync("setup-4", async () =>
        {
            var apply = scene.Page.Locator("#TicketDesk_ApplyPriority");
            await GoToAsync(scene, apply);
            await scene.ClickAsync(apply, pauseAfter: 600);
            await HoldAsync(scene, HintGroup(apply), 4200);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ReplyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("reply-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await OpenTicketAsync(scene, "Cannot sign in to the customer area");
            await scene.PauseAsync(800);
            var card = Assistant(scene);
            await card.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(900);
            await scene.HighlightAsync(card);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(card.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Suggest a Reply\s*$") }).First, pauseAfter: 2300);
        });

        await scene.StepAsync("reply-2", async () =>
        {
            var body = scene.Page.Locator("textarea[name='Body'], textarea#reply-body, form[action$='/reply'] textarea").First;
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => [...document.querySelectorAll('textarea')].some(t => t.closest('form') && t.closest('form').action.endsWith('/reply') && t.value.length > 20)", null, new() { Timeout = 120000 }), 300);
            await GoToAsync(scene, body);
            await scene.PauseAsync(600);
            await HoldAsync(scene, body, 3000);
            var status = scene.Page.GetByText("Check the reply, then send it").Locator("visible=true").First;
            await GoToAsync(scene, status);
            await scene.PauseAsync(500);
            await HoldAsync(scene, Assistant(scene), 2800);
        });

        await scene.StepAsync("reply-3", async () =>
        {
            var body = scene.Page.Locator("form[action$='/reply'] textarea").First;
            await scene.ClickAsync(body, pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.TypeAsync(body, " I have also removed your old phone number.", 40);
            var toggles = scene.Page.Locator("form[action$='/reply'] label").Filter(new() { HasTextRegex = new Regex(@"^\s*(Reply to the Requester|Internal Note)\s*$") });
            await HoldAsync(scene, toggles.First, 1500);
            await HoldAsync(scene, toggles.Last, 1500);
        });

        await scene.StepAsync("reply-4", async () =>
        {
            var send = scene.Page.Locator("form[action$='/reply'] button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Send\s*$") }).First;
            await GoToAsync(scene, send);
            await SubmitSameAsync(scene, send);
            await scene.PauseAsync(800);
            var sent = scene.Page.GetByText("I have also removed your old phone number").Last;
            await GoToAsync(scene, sent);
            await scene.PauseAsync(600);
            await HoldAsync(scene, sent, 3600);
        });
    }

    private static async Task TriageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tri-1", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await OpenTicketAsync(scene, "Whole office cannot sign in");
            await scene.PauseAsync(900);
            await HoldAsync(scene, scene.Page.GetByText("Normal", new() { Exact = true }).Locator("visible=true").First, 1500);
            var card = Assistant(scene);
            await card.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(700);
            var button = card.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Triage\s*$") }).First;
            await scene.MoveToAsync(button);
            await scene.PauseAsync(500);
            await SubmitSameAsync(scene, button);
        });

        await scene.StepAsync("tri-2", async () =>
        {
            var note = scene.Page.GetByText("Triage:").Locator("visible=true").First;
            await HoldAsync(scene, note, 4800);
        });

        await scene.StepAsync("tri-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(700);
            var badge = scene.Page.Locator("#ticket-priority, [data-ticket-priority], .badge").Filter(new() { HasTextRegex = new Regex(@"^\s*(Low|Normal|High|Urgent)\s*$") }).First;
            await HoldAsync(scene, badge, 2500);
            var line = scene.Page.GetByText("Suggested priority").Locator("visible=true").First;
            await HoldAsync(scene, line, 3500);
        });

        await scene.StepAsync("tri-4", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, "/Admin/Workflows/Types"));
            await scene.PauseAsync(700);
            await SubmitAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Create Workflow" }).First);
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Triage every ticket", delay: 60);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create and open" }).First);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("button.wfd-toolbox-toggle").First.WaitForAsync(new() { Timeout = 60000 }), 600);
            await PrepareEditorAsync(scene);
            await scene.ClickAsync(ToolboxTab(scene, "Events"), pauseAfter: 600);
            await scene.ClickAsync(GroupTitle(scene, "Tickets"), pauseAfter: 900);
            await scene.ClickAsync(AddCard(scene, "Ticket Created"), pauseAfter: 900);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 900);
            await ClosePanelIfOpenAsync(scene);
            await scene.ClickAsync(ToolboxTab(scene, "Tasks"), pauseAfter: 600);
            await scene.ClickAsync(GroupTitle(scene, "Tickets"), pauseAfter: 900);
            await scene.ClickAsync(AddCard(scene, "Triage Ticket With AI"), pauseAfter: 900);
            await scene.ClickAsync(ApplyButton(scene), pauseAfter: 900);
            await ClosePanelIfOpenAsync(scene);
            await MoveNodeAsync(scene, Node(scene, "Triage Ticket With AI"), 330);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 800);
            await scene.DragToAsync(Outcome(Node(scene, "Ticket Created"), "Done"), Node(scene, "Triage Ticket With AI"));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button.publish, button:has-text('Publish')").First, pauseAfter: 1800);
            var anyway = scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Publish" }).Last;

            if (await anyway.IsVisibleAsync())
            {
                await scene.ClickAsync(anyway, pauseAfter: 1500);
            }

            await scene.PauseAsync(1500);
        });
    }

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tool-1", async () =>
        {
            await OpenAsync(scene, "Artificial Intelligence");
            await SubmitAsync(scene, Link(scene, "/Admin/ai/profiles"));
            await scene.PauseAsync(700);
            await SubmitAsync(scene, scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Desk helper" }).Last.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']"), pauseAfter: 900);
            var tickets = scene.Page.Locator("#AIProfile_SelectedToolNames_Tickets_3");
            await GoToAsync(scene, tickets);
            foreach (var index in new[] { 3, 4, 2 })
            {
                var tool = scene.Page.Locator($"#AIProfile_SelectedToolNames_Tickets_{index}");
                await GoToAsync(scene, tool);
                await scene.ClickAsync(tool, pauseAfter: 500);
                await HoldAsync(scene, HintGroup(tool), 1300);
            }
        });

        await scene.StepAsync("tool-2", async () =>
        {
            foreach (var index in new[] { 1, 0, 5 })
            {
                var tool = scene.Page.Locator($"#AIProfile_SelectedToolNames_Tickets_{index}");
                await HoldAsync(scene, HintGroup(tool), 1800);
            }

            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tool-3", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1200);
            var prompt = scene.Page.Locator("#AiAdminWidget_Prompt");
            await scene.ClickAsync(prompt, pauseAfter: 400);
            await scene.TypeAsync(prompt, "Which tickets have \"sign in\" in their subject, and what are their statuses?", 45);
            await scene.PauseAsync(500);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => document.body.innerText.includes('Search tickets') && !!document.querySelector('#AiAdminWidget_Send .fa-arrow-up') && document.querySelector('#AiAdminWidget_Body').innerText.includes('T-2')", null, new() { Timeout = 120000 }), 1500);
            await scene.PauseAsync(3500);
        });
    }

    // ----- workflow editor helpers -----

    private static ILocator Node(Scene scene, string title) => scene.Page.Locator("main [role=group].wfd-node").Filter(new() { HasTextString = title }).First;

    private static ILocator Outcome(ILocator node, string name) => node.Locator("button[aria-label^='Outcome " + name + ":']").First;

    private static ILocator AddCard(Scene scene, string title) => scene.Page.Locator("button[aria-label='Add " + title + "']").First;

    private static ILocator ToolboxTab(Scene scene, string name) => scene.Page.Locator(".wfd-toolbox label").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s*$") }).First;

    private static ILocator GroupTitle(Scene scene, string title) => scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }).First;

    private static ILocator ApplyButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }).First;

    private static ILocator FitZoom(Scene scene) => scene.Page.Locator("[role=group][aria-label=Zoom] button").Last;

    // A new activity lands where the last one is: drag it aside by its title bar.
    private static async Task MoveNodeAsync(Scene scene, ILocator node, double dx, double dy = -60)
    {
        // A drag moves the selected activity: click the title bar first, then drag it.
        var box = await node.Locator(".wfd-node-header").BoundingBoxAsync();
        var x = box.X + 10;
        var y = box.Y + (box.Height / 2);
        await scene.MoveToAsync(x, y);
        await scene.Page.Mouse.ClickAsync((float)x, (float)y);
        await scene.PauseAsync(400);
        await scene.Page.Mouse.DownAsync();
        await scene.Page.Mouse.MoveAsync((float)x + 5, (float)y + 2);
        await scene.MoveToAsync(x + dx, y + dy, 40);
        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(700);
    }

    private static async Task ClosePanelIfOpenAsync(Scene scene)
    {
        var close = scene.Page.Locator("button[aria-label='Close the activity panel']").First;

        if (await close.IsVisibleAsync())
        {
            await scene.ClickAsync(close, pauseAfter: 600);
        }
    }

    private static async Task PrepareEditorAsync(Scene scene)
    {
        if (!await scene.Page.Locator("#wfd-toolbox-search").IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-toolbox-toggle").First, pauseAfter: 500);
        }

        if (await scene.Page.GetByText("The variables of this workflow").First.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.wfd-panel-toggle").First, pauseAfter: 500);
        }
    }
}
