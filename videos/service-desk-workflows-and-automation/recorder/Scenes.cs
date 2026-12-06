using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Service Desk Workflows and Automation video, one method per "clip" of storyboard.json. The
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
        ("03-events", EventsAsync),
        ("04-tasks", TasksAsync),
        ("05-action", ActionAsync),
        ("06-elapsed", ElapsedAsync),
        ("07-move", MoveAsync),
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

    private const string T3 = "/Admin/ticket/42jxewey1gwjstzq67wa835hwf";

    private const string Types = "/Admin/Workflows/Types";

    // The field group of a label in the activity panel.
    private static ILocator FieldOf(Scene scene, string label)
        => scene.Page.GetByText(label, new() { Exact = true }).Locator("visible=true").First.Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'ocat-wrapper') or contains(@class,'form-check')][1]");

    // A bootstrap-select picker of the panel: open it, tick one option by its text, close it.
    private static async Task PickAsync(Scene scene, string selectId, string option, bool close = true)
    {
        var toggle = scene.Page.Locator("#" + selectId).Locator("xpath=..").Locator("button.dropdown-toggle");
        await toggle.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.ClickAsync(toggle, pauseAfter: 700);

        if (option is not null)
        {
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(option) + "\\s*$") }).First, pauseAfter: 700);
        }

        if (close)
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
        }
    }

    private static async Task ShowFieldsAsync(Scene scene, int ms, params string[] labels)
    {
        foreach (var label in labels)
        {
            var text = scene.Page.GetByText(label, new() { Exact = true }).Locator("visible=true");

            if (await text.CountAsync() == 0)
            {
                Console.WriteLine("  (no field " + label + ")");
                continue;
            }

            var field = FieldOf(scene, label);
            await field.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(500);
            await scene.HighlightAsync(field);
            await scene.PauseAsync(ms);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task ShowCardsAsync(Scene scene, int ms, params string[] titles)
    {
        foreach (var title in titles)
        {
            var card = AddCard(scene, title);
            await card.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(400);
            await scene.HighlightAsync(card);
            await scene.PauseAsync(ms);
            await scene.ClearHighlightsAsync();
        }
    }

    private static async Task DeleteActivityAsync(Scene scene)
        => await scene.ClickAsync(scene.Page.Locator("[data-cy=activity-panel-delete]"), pauseAfter: 700);

    private static async Task WaitForEditorAsync(Scene scene)
        => await scene.OffCameraAsync(async () => await scene.Page.Locator("button.wfd-toolbox-toggle").First.WaitForAsync(new() { Timeout = 60000 }), 600);

    private static async Task CreateWorkflowAsync(Scene scene, string name)
    {
        await SubmitAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Create Workflow" }).First);
        await scene.PauseAsync(600);
        await scene.TypeAsync(scene.Page.Locator("#Name"), name, delay: 60);
        await scene.PauseAsync(500);
        await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create and open" }).First);
        await WaitForEditorAsync(scene);
        await PrepareEditorAsync(scene);
    }

    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await SubmitAsync(scene, scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = name }).Last.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
        await WaitForEditorAsync(scene);
        await PrepareEditorAsync(scene);
    }

    private static async Task ToolboxAsync(Scene scene, string tab, string group)
    {
        await scene.ClickAsync(ToolboxTab(scene, tab), pauseAfter: 600);
        var title = GroupTitle(scene, group);
        var toggle = title.Locator("xpath=ancestor-or-self::*[@aria-expanded][1]");

        if (await toggle.CountAsync() == 0 || await toggle.First.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(title, pauseAfter: 900);
        }
    }

    private static async Task AddActivityAsync(Scene scene, string title, double lift = 250)
    {
        var card = AddCard(scene, title);
        await card.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.ClickAsync(card, pauseAfter: 900);
        await GrowPanelAsync(scene, lift);
    }

    private static async Task ApplyAsync(Scene scene)
    {
        await scene.ClickAsync(ApplyButton(scene), pauseAfter: 900);
        await ClosePanelIfOpenAsync(scene);
    }

    private static async Task MoveNodeAsync(Scene scene, ILocator node, double dx, double dy = 0)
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

    private static async Task GrowPanelAsync(Scene scene, double lift = 250)
    {
        var separator = scene.Page.Locator("[role=separator][aria-label='Resize the activity panel']");
        await separator.WaitForAsync();
        var box = await separator.BoundingBoxAsync();

        if (box is { Y: > 330 })
        {
            var x = box.X + (box.Width / 2);
            await scene.MoveToAsync(x, box.Y + 3);
            await scene.Page.Mouse.DownAsync();
            await scene.MoveToAsync(x, box.Y + 3 - lift, 30);
            await scene.Page.Mouse.UpAsync();
            await scene.PauseAsync(500);
        }
    }

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, Types));
            await scene.PauseAsync(700);
            await CreateWorkflowAsync(scene, "Escalate to tier 2");
            await ToolboxAsync(scene, "Events", "Tickets");
            await scene.PauseAsync(600);
            var list = scene.Page.Locator(".wfd-toolbox").First;
            await scene.MoveToAsync(list);

            for (var i = 0; i < 5; i++)
            {
                await scene.ScrollAsync(0, 220);
                await scene.PauseAsync(700);
            }
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await ShowCardsAsync(scene, 1000, "Ticket Created", "Ticket Updated", "Ticket Status Changed", "Ticket Assigned", "Ticket Solved", "Ticket Reopened", "Ticket Closed", "Ticket Merged");
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await ShowCardsAsync(scene, 1000, "Ticket Customer Replied", "Ticket Agent Replied", "Ticket Note Added", "Ticket Rated", "Ticket Service Level Warning", "Ticket Service Level Breached", "Ticket Time Elapsed", "Ticket Action Requested");
        });

        await scene.StepAsync("evt-4", async () =>
        {
            await AddActivityAsync(scene, "Ticket Updated", 300);
            await ShowFieldsAsync(scene, 1800, "Desks", "Ticket types", "Ticket categories");
            await PickAsync(scene, "TicketUpdatedEvent_DeskIds", "IT");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("evt-5", async () =>
        {
            await ShowFieldsAsync(scene, 600, "Only when these change");
            await PickAsync(scene, "TicketUpdatedEvent_ChangedFields", "Priority", close: false);
            await scene.PauseAsync(3000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await DeleteActivityAsync(scene);
            await AddActivityAsync(scene, "Ticket Status Changed", 300);
            await ShowFieldsAsync(scene, 3500, "Status categories");
            await DeleteActivityAsync(scene);
        });
    }

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        await OpenAsync(scene, "Design");
        await SubmitAsync(scene, Link(scene, Types));
        await scene.PauseAsync(600);
        await OpenWorkflowAsync(scene, "Escalate to tier 2");

        await scene.StepAsync("task-1", async () =>
        {
            await ToolboxAsync(scene, "Tasks", "Tickets");
            var list = scene.Page.Locator(".wfd-toolbox").First;
            await scene.MoveToAsync(list);

            for (var i = 0; i < 4; i++)
            {
                await scene.ScrollAsync(0, 200);
                await scene.PauseAsync(600);
            }

            await AddActivityAsync(scene, "Update Ticket", 300);
            await ShowFieldsAsync(scene, 2600, "Ticket");
        });

        await scene.StepAsync("task-2", async () =>
        {
            await ShowFieldsAsync(scene, 1300, "Status", "Priority", "Desk", "Team", "Assignee", "Subject", "Category");
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-3", async () =>
        {
            await AddActivityAsync(scene, "Assign Ticket", 300);
            await ShowFieldsAsync(scene, 1700, "Team", "Agent", "Then");
            await DeleteActivityAsync(scene);
            await AddActivityAsync(scene, "Escalate Ticket", 300);
            await ShowFieldsAsync(scene, 3000, "Escalation level");
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-4", async () =>
        {
            await AddActivityAsync(scene, "Add Ticket Reply", 300);
            await ShowFieldsAsync(scene, 1800, "Reply", "Then set the status");
            await DeleteActivityAsync(scene);
            await AddActivityAsync(scene, "Add Ticket Note", 300);
            await ShowFieldsAsync(scene, 2200, "Note");
            await DeleteActivityAsync(scene);
            await AddActivityAsync(scene, "Notify About Ticket", 300);
            await ShowFieldsAsync(scene, 1500, "Who", "Subject", "Message");
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-5", async () =>
        {
            await AddActivityAsync(scene, "Create Ticket", 300);
            await ShowFieldsAsync(scene, 900, "Subject", "First message", "Desk", "Priority", "Ticket type", "Requester", "Requester's name", "Requester's e-mail");
            await DeleteActivityAsync(scene);
            await ShowCardsAsync(scene, 1500, "Link Tickets", "Get Ticket", "Find Tickets", "Check Ticket Service Level");
        });
    }

    private static async Task ActionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        await OpenAsync(scene, "Design");
        await SubmitAsync(scene, Link(scene, Types));
        await scene.PauseAsync(600);
        await OpenWorkflowAsync(scene, "Escalate to tier 2");

        await scene.StepAsync("act-1", async () =>
        {
            await ToolboxAsync(scene, "Events", "Tickets");
            await AddActivityAsync(scene, "Ticket Action Requested", 300);
            var name = scene.Page.Locator("#TicketActionRequestedEvent_ActionName");
            await scene.ClickAsync(name, pauseAfter: 400);
            await scene.TypeAsync(name, "Escalate to tier 2", delay: 60);
            await HoldAsync(scene, FieldOf(scene, "Action name"), 3500);
            await ApplyAsync(scene);
            await MoveNodeAsync(scene, Node(scene, "Ticket Action Requested"), -330);
        });

        await scene.StepAsync("act-2", async () =>
        {
            await ToolboxAsync(scene, "Tasks", "Tickets");
            await AddActivityAsync(scene, "Escalate Ticket", 300);
            await ApplyAsync(scene);
            await AddActivityAsync(scene, "Add Ticket Note", 300);
            var note = scene.Page.Locator("#AddTicketNoteTask_Fields_0__Value");
            await scene.ClickAsync(note, pauseAfter: 400);
            await scene.TypeAsync(note, "Escalated to tier 2 by an agent.", delay: 45);
            await scene.PauseAsync(600);
            await ApplyAsync(scene);
            await MoveNodeAsync(scene, Node(scene, "Add Ticket Note"), 330);
            await scene.ClickAsync(FitZoom(scene), pauseAfter: 800);
            await scene.DragToAsync(Outcome(Node(scene, "Ticket Action Requested"), "Done"), Node(scene, "Escalate Ticket"));
            await scene.PauseAsync(800);
            await scene.DragToAsync(Outcome(Node(scene, "Escalate Ticket"), "Done"), Node(scene, "Add Ticket Note"));
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("button.publish, button:has-text('Publish')").First, pauseAfter: 1800);
            var anyway = scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Publish" }).Last;

            if (await anyway.IsVisibleAsync())
            {
                await scene.ClickAsync(anyway, pauseAfter: 1500);
            }

            await scene.PauseAsync(1500);
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, Types));
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Escalate to tier 2" }).Last, 2500);
        });

        await scene.StepAsync("act-3", async () =>
        {
            await OpenAsync(scene, "Service Desk");
            await SubmitAsync(scene, Link(scene, "/Admin/tickets"));
            await scene.PauseAsync(500);
            await OpenTicketAsync(scene, "Export to spreadsheet is empty");
            await scene.PauseAsync(900);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            var actions = scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*Actions\s*$") }).Locator("visible=true").First;
            await scene.ClickAsync(actions, pauseAfter: 1000);
            var item = scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Escalate to tier 2" }).First;
            await scene.ClickAsync(item, pauseAfter: 600);
            await scene.OffCameraAsync(async () =>
            {
                for (var i = 0; i < 20; i++)
                {
                    await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                    if (await scene.Page.GetByText("Escalated to tier 2 by an agent.").CountAsync() > 0)
                    {
                        return;
                    }

                    await scene.Page.WaitForTimeoutAsync(1500);
                    await scene.Page.ReloadAsync();
                }
            }, 400);
            var noteText = scene.Page.GetByText("Escalated to tier 2 by an agent.").First;
            await GoToAsync(scene, noteText);
            await scene.PauseAsync(600);
            await HoldAsync(scene, noteText, 3500);
        });
    }

    private static async Task ElapsedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ela-1", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, Types));
            await scene.PauseAsync(700);
            await CreateWorkflowAsync(scene, "Remind a silent requester");
            await ToolboxAsync(scene, "Events", "Tickets");
            await AddActivityAsync(scene, "Ticket Time Elapsed", 300);
            var hours = scene.Page.Locator("#TicketTimeElapsedEvent_Hours");
            await scene.ClickAsync(hours, pauseAfter: 300);
            await hours.FillAsync(string.Empty);
            await scene.TypeAsync(hours, "72", delay: 120);
            await scene.PauseAsync(700);
            await ShowFieldsAsync(scene, 600, "Since");
            await OpenSinceAsync(scene);
        });

        await scene.StepAsync("ela-2", async () =>
        {
            var business = scene.Page.GetByText("Count the desk's business hours only").Locator("visible=true").First;
            await GoToAsync(scene, business);
            await scene.ClickAsync(business, pauseAfter: 600);
            await HoldAsync(scene, FieldOf(scene, "Count the desk's business hours only"), 2800);
            await ShowFieldsAsync(scene, 600, "Status categories");
            await PickAsync(scene, "TicketTimeElapsedEvent_Categories", "Pending", close: false);
            await scene.PauseAsync(1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            var cats = FieldOf(scene, "Status categories");
            await cats.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await HoldAsync(scene, cats, 2500);
            await ApplyAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ela-3", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, Types));
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Escalate a ticket whose target is breached" }).Last, 2000);
            await HoldAsync(scene, scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Note a ticket reopened by its requester" }).Last, 2000);
            var first = scene.Page.Locator("main .list-group-item, main tr").Filter(new() { HasTextString = "Escalate a ticket whose target is breached" }).Last;
            await scene.ClickAsync(first.Locator("button.dropdown-toggle, button.actions").First, pauseAfter: 2800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await OpenWorkflowAsync(scene, "Escalate a ticket whose target is breached");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task OpenSinceAsync(Scene scene)
    {
        var select = scene.Page.Locator("#TicketTimeElapsedEvent_Since");
        var picker = select.Locator("xpath=ancestor::div[contains(@class,'bootstrap-select')]");

        if (await picker.CountAsync() > 0)
        {
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle"), pauseAfter: 3000);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "The last agent reply" }).First, pauseAfter: 900);
        }
        else
        {
            await scene.SelectAsync(select, "The last agent reply", 1500);
        }
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("move-1", async () =>
        {
            await OpenAsync(scene, "Tools", "Deployments");
            await SubmitAsync(scene, Link(scene, "/Admin/DeploymentPlan/Index"));
            await scene.PauseAsync(700);
            await SubmitAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Deployment Plan" }).First);
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#Name, #DeploymentPlan_Name").First, "Service desk setup", delay: 60);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Create\s*$") }).First);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("main a, main button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 900);
            var filter = scene.Page.Locator("#search-box");
            await scene.ClickAsync(filter, pauseAfter: 300);
            await scene.TypeAsync(filter, "ticket", delay: 120);
            await scene.PauseAsync(2800);
            await filter.FillAsync(string.Empty);
            await filter.PressAsync("Space");
            await filter.PressAsync("Backspace");
            await scene.PauseAsync(1200);
            var desks = scene.Page.Locator("main .card, main .list-group-item").Filter(new() { HasTextString = "Exports every desk" }).Last;
            await HoldAsync(scene, desks, 1800);
            await scene.ClickAsync(desks.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First, pauseAfter: 900);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            var confirm = scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*(Add|Create|Save)\s*$") }).First;

            if (await confirm.IsVisibleAsync())
            {
                await SubmitAsync(scene, confirm);
            }

            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("move-2", async () =>
        {
            await OpenAsync(scene, "Settings");
            await SubmitAsync(scene, Link(scene, "/Admin/webhooks"));
            await scene.PauseAsync(900);
            await SubmitAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Webhook" }).First);
            await scene.PauseAsync(700);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Ticket events", delay: 60);
            await scene.TypeAsync(scene.Page.Locator("#Url"), "https://hooks.example.com/tickets", delay: 40);
            await scene.PauseAsync(600);
            var first = scene.Page.Locator("label[for='event-ticket-assigned']");
            await first.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(700);

            foreach (var id in new[] { "created", "updated", "assigned", "reply_added", "solved", "closed" })
            {
                await scene.HighlightAsync(scene.Page.Locator($"label[for='event-ticket-{id}']"));
                await scene.PauseAsync(1100);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("move-3", async () =>
        {
            await scene.OpenAsync("/Admin");
            await OpenAsync(scene, "Settings");
            await SubmitAsync(scene, Link(scene, "/Admin/Settings/AuditTrail"));
            await scene.PauseAsync(900);
            var moved = scene.Page.Locator("label").Filter(new() { HasTextString = "Ticket moved to another desk" }).First;
            await moved.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(700);

            foreach (var text in new[] { "Ticket moved to another desk", "Ticket merged", "Ticket deleted" })
            {
                var label = scene.Page.Locator("label").Filter(new() { HasTextString = text }).First;
                await scene.HighlightAsync(label.Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"));
                await scene.PauseAsync(1700);
                await scene.ClearHighlightsAsync();
            }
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
