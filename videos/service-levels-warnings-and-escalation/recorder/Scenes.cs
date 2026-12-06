using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03 and 05 create a ticket while the capture is off and wait
/// for the monitor, so each takes several minutes to record; 05 turns a workflow on.
/// </summary>
public static partial class Scenes
{
    private const string Tickets = "/Admin/tickets";
    private const string ServiceLevels = "/Admin/service-levels";
    private const string WorkflowTypes = "/Admin/Workflows/Types";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-warning", WarningAsync),
        ("04-notify", NotifyAsync),
        ("05-escalate", EscalateAsync),
        ("06-check", CheckAsync),
        ("07-report", ReportAsync),
        ("08-ai", AiAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }



    private static ILocator Holder(Scene scene, string name)
        => scene.Page.Locator("div.bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[name='{name}']") }).First;

    private static async Task ChooseAsync(Scene scene, string name, string option, int pauseOpen = 1200, int pauseAfter = 800)
    {
        var holder = Holder(scene, name);
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: pauseOpen);
        await scene.ClickAsync(holder.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: pauseAfter);
    }



    private static ILocator SideCard(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("h2.h6", new() { HasTextString = title }) }).First;

    private static async Task OpenTicketAsync(Scene scene, string subject)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:not(.notification-link):visible").Filter(new() { HasTextString = subject }).First);
        await scene.PauseAsync(900);
    }

    private static async Task PickOptionAsync(ILocator select, string text)
        => await select.EvaluateAsync("(s, text) => { const o = [...s.options].find(o => o.text.trim() === text); s.value = o.value; s.dispatchEvent(new Event('change', { bubbles: true })); }", text);

    // Creates an IT request on the IT desk and takes it for the signed-in agent; used with the capture off.
    private static async Task CreateTicketAsync(Scene scene, string subject, string category, string name, string email, string body)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/tickets/new/ITRequest");
        await scene.Page.Locator("#TitlePart_Title").FillAsync(subject);
        await scene.Page.Locator("#RequesterName").FillAsync(name);
        await scene.Page.Locator("#RequesterEmail").FillAsync(email);
        await scene.Page.Locator("#Body").FillAsync(body);
        await PickOptionAsync(scene.Page.Locator("#CategoryId"), category);
        await PickOptionAsync(scene.Page.Locator("#DeskId"), "IT");
        await PickOptionAsync(scene.Page.Locator("#PriorityId"), "Normal");
        await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last.ClickAsync());
        await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Assign to Me" }).First.ClickAsync());
    }

    private static async Task ShowLineAsync(Scene scene, string target, string caption, int hold = 2600)
    {
        var line = SideCard(scene, "Service Levels").Locator("li").Filter(new() { HasTextString = target }).First;
        await ShowAsync(scene, line, caption, hold);
    }

    private static async Task WarningAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wn-1", async () =>
        {
            await GoMenuAsync(scene, "Content", ServiceLevels);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Rapid response").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var warn = scene.Page.Locator("#ServiceLevelPolicy_WarningPercent");
            await ScrollToAsync(warn, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Wrap(warn), "Warn at", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.cancel").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("wn-2", async () =>
        {
            // The ticket is made now, and the clip waits until its resolution (10 minutes) has passed its warning point (5).
            await scene.OffCameraAsync(async () =>
            {
                await CreateTicketAsync(scene, "Conference room screen is blank", "Network", "Priya Patel", "priya.patel@example.com", "The screen in the second-floor conference room shows no picture.");
                await Task.Delay(TimeSpan.FromMinutes(5.6));
                await scene.Page.GotoAsync(BaseUrl + "/Admin");
            });

            await GoMenuAsync(scene, "Service Desk", "/Admin/tickets");
            await OpenTicketAsync(scene, "Conference room screen is blank");
            var card = SideCard(scene, "Service Levels");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(900);
            await ShowLineAsync(scene, "Resolution", "Due, in the warning color", 3200);
        });

        await scene.StepAsync("wn-3", async () =>
        {
            await ShowLineAsync(scene, "First response", "Past its target", 3000);
            await ShowAsync(scene, SideCard(scene, "Service Levels"), "Service Levels", 2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task NotifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("nt-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Notifications']").First, pauseAfter: 1500);
            var menu = scene.Page.Locator(".dropdown-menu.show").First;
            await ShowAsync(scene, menu, "Notifications", 4200);
        });

        await scene.StepAsync("nt-2", async () =>
        {
            var link = scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "was missed" }).First;
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(2500);
        });

        await scene.HoldAsync(2);
    }

    private static ILocator Node(Scene scene, string title)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextString = title }).First;

    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await GoMenuAsync(scene, "Design", WorkflowTypes);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Types/Edit/']").Filter(new() { HasTextString = name }).First);
        await scene.Page.GetByPlaceholder("Search activities").First.WaitForAsync();
        await scene.PauseAsync(1200);
    }

    private static ILocator PanelClose(Scene scene) => scene.Page.Locator("button[aria-label='Close the activity panel']").First;

    private static async Task EscalateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("esc-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Escalate a ticket whose target is breached");

            foreach (var title in new[] { "A target was breached", "Escalate", "Say why" })
            {
                await ShowAsync(scene, Node(scene, title), title, 1700);
            }
        });

        await scene.StepAsync("esc-2", async () =>
        {
            await scene.DoubleClickAsync(Node(scene, "A target was breached"), pauseAfter: 1500);

            foreach (var label in new[] { "Desks", "Ticket types", "Ticket categories" })
            {
                var field = scene.Page.Locator("label").Filter(new() { HasTextString = label }).First.Locator("xpath=..");
                await ScrollToAsync(field, "center");
                await scene.PauseAsync(500);
                await ShowAsync(scene, field, label, 1900);
            }

            await scene.ClickAsync(PanelClose(scene), pauseAfter: 900);
        });

        await scene.StepAsync("esc-3", async () =>
        {
            await scene.DoubleClickAsync(Node(scene, "Escalate Ticket"), pauseAfter: 1500);

            foreach (var label in new[] { "Escalation level", "Team", "Priority" })
            {
                var field = scene.Page.Locator("label").Filter(new() { HasTextString = label }).First.Locator("xpath=..");
                await ScrollToAsync(field, "center");
                await scene.PauseAsync(500);
                await ShowAsync(scene, field, label, 1500);
            }

            await scene.ClickAsync(PanelClose(scene), pauseAfter: 900);
            await ShowAsync(scene, Node(scene, "Say why"), "Say why", 2200);
        });

        await scene.StepAsync("esc-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.nav-link").Filter(new() { HasTextString = "Workflow" }).First, pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator("#IsEnabled"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("button.ocd-form-apply").Last, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Publish" }).First, pauseAfter: 2000);

            // A new ticket misses its first response (2 minutes) while the workflow is on; the clip waits for the escalation.
            await scene.OffCameraAsync(async () =>
            {
                await CreateTicketAsync(scene, "Badge reader at the side door is down", "Network", "Marcus Hill", "marcus.hill@example.com", "Nobody can open the side door with a badge since this morning.");
                await Task.Delay(TimeSpan.FromMinutes(3.8));
                await scene.Page.GotoAsync(BaseUrl + "/Admin/tickets");
            });

            await OpenTicketAsync(scene, "Badge reader at the side door is down");
            var level = scene.Page.Locator("dl").Filter(new() { Has = scene.Page.Locator("dt", new() { HasTextString = "Escalation level" }) }).First;
            await ScrollToAsync(level, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, level, "Escalation level", 2600);
            var note = scene.Page.Locator("div[style*='pre-line']").Filter(new() { HasTextString = "Escalated:" }).First;
            await ScrollToAsync(note, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, note, "The note", 2800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Warn the team lead");
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search activities").First, "service level", delay: 70);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Ticket Service Level Warning" }).First, pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator("button.ocd-form-apply").Last, pauseAfter: 900);
            await scene.ClickIfVisibleAsync(PanelClose(scene), pauseAfter: 900);
        });

        await scene.StepAsync("chk-2", async () =>
        {
            // The Done port of the event offers the next activity, and the new one comes connected.
            await scene.ClickAsync(scene.Page.Locator(".wfd-node.is-event .wfd-port[data-outcome='Done']").First, pauseAfter: 1000);
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search activities").Last, "check ticket service", delay: 60);
            await scene.PauseAsync(900);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button.ocd-form-apply").Last, pauseAfter: 900);
            await scene.ClickIfVisibleAsync(PanelClose(scene), pauseAfter: 900);
            await ShowAsync(scene, Node(scene, "Check Ticket Service Level"), "The outcomes", 3200);
        });

        await scene.StepAsync("chk-3", async () =>
        {
            foreach (var outcome in new[] { "Warning", "Breached" })
            {
                await ShowAsync(scene, scene.Page.Locator($".wfd-node.is-task .wfd-port[data-outcome='{outcome}']").First, outcome, 1800);
            }

            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Publish" }).First, pauseAfter: 2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rp-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Reports"), pauseAfter: 700);
            await scene.ClickAsync(NavButton(scene, "Operations"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Reports/view/tickets-service-levels']").First);
            await scene.Page.WaitForSelectorAsync("text=Summary");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("h2, h3").Filter(new() { HasTextString = "Summary" }).First.Locator("xpath=.."), "Summary", 3200);
        });

        await scene.StepAsync("rp-2", async () =>
        {
            var heading = scene.Page.Locator("h2, h3").Filter(new() { HasTextString = "By target" }).First;
            await ScrollToAsync(heading, "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("table").First, "By target", 3200);
        });

        await scene.StepAsync("rp-3", async () =>
        {
            var heading = scene.Page.Locator("h2, h3").Filter(new() { HasTextString = "By account" }).First;
            await ScrollToAsync(heading, "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("table").Nth(1), "By account", 3200);
        });

        await scene.StepAsync("rp-4", async () =>
        {
            await GoMenuAsync(scene, "Reports", "/Admin/reports/designs");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 1600);

            var modal = scene.Page.Locator(".modal.show").First;
            await scene.ClickAsync(modal.Locator("a, button").Filter(new() { HasTextString = "Service levels" }).First, pauseAfter: 1200);
            var card = modal.Locator("div").Filter(new() { Has = scene.Page.Locator("h3, h4, h5, h6", new() { HasTextString = "Service-level timers" }) }).Last;
            await ShowAsync(scene, card, "Service-level timers", 3000);
            await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 2800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await GoMenuAsync(scene, "Artificial Intelligence", "/Admin/ai/profiles");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Service desk assistant").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextString = "Capabilities" }).First, pauseAfter: 1000);
            var search = scene.Page.GetByPlaceholder("Search tools...").First;
            await ScrollToAsync(search, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, search, "service level", 70);
            await scene.PauseAsync(1200);

            foreach (var tool in new[] { "List service level risks", "Get service level timers" })
            {
                var row = scene.Page.Locator("label.form-check-label").Filter(new() { HasTextString = tool }).First.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");
                await ShowAsync(scene, row, tool, 2300);
            }
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await GoMenuAsync(scene, "Artificial Intelligence", "/Admin/ai/profiles");
            var row = Item(scene, "Service desk assistant");
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1100);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "New Chat" }).First);
            await scene.PauseAsync(1200);

            var prompt = scene.Page.Locator("#AIChatSession_UserPrompt");
            await TypeInAsync(scene, prompt, "Which tickets are past a service-level target or close to one?", 45);
            await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 600);

            // The model calls the tool and writes the answer; the clip waits until the text stops changing.
            await scene.OffCameraAsync(async () =>
            {
                var bodies = scene.Page.Locator(".ai-chat-message-body");
                var previous = string.Empty;
                var stable = 0;

                for (var i = 0; i < 90 && stable < 3; i++)
                {
                    await Task.Delay(2000);
                    var current = await bodies.CountAsync() > 0 ? await bodies.Last.InnerTextAsync() : string.Empty;
                    stable = current.Length > 20 && current == previous ? stable + 1 : 0;
                    previous = current;
                }
            });

            await scene.PauseAsync(1500);
            await ScrollToAsync(scene.Page.Locator(".ai-chat-message-body").Last, "start");
            await scene.PauseAsync(3500);
        });

        await scene.HoldAsync(2);
    }
}
