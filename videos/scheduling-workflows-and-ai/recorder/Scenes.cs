using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Scheduling "workflows, AI and moving it" video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("02-workflows", WorkflowsAsync),
        ("03-ai", AiAsync),
        ("03-ai-chat", AiChatAsync),
        ("04-deploy", DeployAsync),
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

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static ILocator Add(Scene scene, string text) => scene.Page.Locator("a.btn").Filter(new() { HasTextString = text }).First;

    private static ILocator StepCard(Scene scene, string title)
        => scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4.card-title", new() { HasTextRegex = new System.Text.RegularExpressions.Regex($@"^\s*{title}\s*$") }) }).First;

    private static ILocator ToolCard(Scene scene, string name)
        => scene.Page.Locator("button.wfd-toolbox-card").Filter(new() { Has = scene.Page.Locator("h4.card-title", new() { HasTextRegex = new System.Text.RegularExpressions.Regex($@"^\s*{System.Text.RegularExpressions.Regex.Escape(name)}\s*$") }) }).First;

    private static async Task WorkflowsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Add(scene, "Create Workflow"));
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Confirmed appointments", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("Save|Create") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button, a, div, span, summary, h3, h4, h5").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(@"^\s*Scheduling\s*\d+\s*$") }).Last, pauseAfter: 1200);

            foreach (var name in new[] { "Appointment Requested", "Appointment Confirmed", "Appointment Rescheduled", "Appointment Cancelled", "Appointment Completed", "Appointment Marked No-Show", "Reservation Hold Expired", "Waitlist Slot Available" })
            {
                var card = ToolCard(scene, name);
                await card.ScrollIntoViewIfNeededAsync();

                if (await card.CountAsync() > 0)
                {
                    await scene.HighlightAsync(card, padding: 3);
                    await scene.PauseAsync(650);
                    await scene.ClearHighlightsAsync();
                }
            }
        });

        await scene.StepAsync("wf-soon", async () =>
        {
            var soon = ToolCard(scene, "Appointment Starting Soon");
            await soon.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(soon, padding: 3);
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(soon, pauseAfter: 1800);
            var minutes = scene.Page.Locator("#AppointmentStartingSoonEvent_MinutesBefore");
            await scene.HighlightAsync(scene.Page.Locator("label[for=AppointmentStartingSoonEvent_MinutesBefore]"));
            await scene.ClickAsync(minutes, pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Delete");
            await scene.PauseAsync(500);
            await scene.TypeAsync(minutes, "60", delay: 90);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button[title='Delete the activity']").First, pauseAfter: 900);
            var confirm = scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*(Ok|OK|Delete|Yes)\\s*$") }).First;

            if (await confirm.CountAsync() > 0)
            {
                await scene.ClickAsync(confirm, pauseAfter: 900);
            }
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await scene.ClickAsync(ToolCard(scene, "Appointment Confirmed"), pauseAfter: 1800);
            await scene.HighlightAsync(scene.Page.Locator("text=Appointment types").Last);
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("wf-4", async () =>
        {
            await scene.MoveToAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Find Appointment Slots" }).First);
            await scene.ScrollAsync(0, 600);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 600);
        });

        await scene.StepAsync("wf-5", async () =>
        {
            await scene.PauseAsync(4000);
        });
    }

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Add Profile" }).First, pauseAfter: 1800);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Blank profile" }).First;
            await scene.MoveToAsync(card);
            await scene.ClickAndWaitForNavigationAsync(card.Locator("a").First);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".nav-link").Filter(new() { HasTextString = "Capabilities" }).First, pauseAfter: 1200);
            var heading = scene.Page.Locator("h5, h4, h3, legend, strong, .fw-bold").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*Scheduling\\s*$") }).First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.HighlightAsync(heading);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();

            foreach (var name in new[] { "List appointment types", "Find appointment slots", "Book appointment", "Change appointment" })
            {
                var box = scene.Page.Locator("label").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*" + name + "\\s*$") }).First;
                await box.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(box, pauseAfter: 900);
            }
        });

        await scene.StepAsync("ai-4", async () =>
        {
            foreach (var name in new[] { "List appointments", "Get appointment", "Set appointment status", "Get appointment type", "Save appointment type", "Delete appointment type", "List appointment waitlist", "Add to appointment waitlist", "Remove from appointment waitlist" })
            {
                var item = scene.Page.Locator("label").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*" + name + "\\s*$") }).First;

                if (await item.CountAsync() > 0)
                {
                    await item.ScrollIntoViewIfNeededAsync();
                    await scene.HighlightAsync(item, padding: 3);
                    await scene.PauseAsync(700);
                    await scene.ClearHighlightsAsync();
                }
            }

            await scene.PauseAsync(800);
        });
    }

    // Asks in the full-page chat of the profile and waits (off camera) until the answer is complete.
    private static async Task AskAsync(Scene scene, string step, string text)
    {
        var prompt = scene.Page.Locator("#AIChatSession_UserPrompt");
        await scene.ClickAsync(prompt, pauseAfter: 200);
        await scene.TypeAsync(prompt, text, delay: 30);
        await scene.PauseAsync(300);
        await scene.Page.Keyboard.PressAsync("Enter");

        await scene.OffCameraAsync(async () =>
        {
            await Task.Delay(4000);
            var last = "";
            var still = 0;

            for (var i = 0; i < 120; i++)
            {
                var body = await scene.Page.Locator("main, body").First.InnerTextAsync();
                still = body == last ? still + 1 : 0;
                last = body;
                var reply = body[(body.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..];

                if (still >= 5 && body.Contains("ASSISTANT", StringComparison.OrdinalIgnoreCase) && !reply.Contains("Running", StringComparison.Ordinal))
                {
                    break;
                }

                await Task.Delay(1000);
            }

            Console.WriteLine($"  ANSWER {step}: {last[(last.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..].Replace("\r", " ").Replace("\n", " ")}");
        });
    }

    private static async Task AiChatAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chat-1", async () =>
        {
            await scene.PauseAsync(800);
            var menu = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*Artificial Intelligence\\s*$") }).First;

            if (await menu.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(menu, pauseAfter: 700);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*Booking assistant\\s*$") }).First);
            await scene.PauseAsync(1000);
            await AskAsync(scene, "chat-1a", "What can I book?");
            await scene.PauseAsync(2200);
            await AskAsync(scene, "chat-1b", "A consultation next Tuesday morning, please.");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("chat-2", async () =>
        {
            await AskAsync(scene, "chat-2", "The first one. My name is Jamie Chen, jamie.chen@example.com.");
            await scene.PauseAsync(2600);
            var appointments = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*Appointments\\s*$") }).First;

            if (!await appointments.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*Calendars\\s*$") }).First, pauseAfter: 700);
            }

            await scene.ClickAndWaitForNavigationAsync(appointments);
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = "Jamie Chen" }).First;

            if (await row.CountAsync() > 0)
            {
                await scene.HighlightAsync(row, padding: 3);
                await scene.PauseAsync(3200);
                await scene.ClearHighlightsAsync();
            }
        });
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/DeploymentPlan/Index");
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Add(scene, "Add Deployment Plan"));
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Copy scheduling", delay: 55);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 1500);
            var row = StepCard(scene, "Calendars");
            await row.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })"); await scene.PauseAsync(600);
            await scene.HighlightAsync(row);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextString = "Add" }).First);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Include events" }).First, pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 1500);
            var row = StepCard(scene, "Scheduling");
            await row.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })"); await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextString = "Add" }).First);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Include appointments" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextString = "Include the waitlist" }).First, pauseAfter: 900);
            await scene.HighlightAsync(scene.Page.Locator("#SchedulingDeploymentStep_IncludeAppointments"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await scene.PauseAsync(4000);
        });
    }
}
