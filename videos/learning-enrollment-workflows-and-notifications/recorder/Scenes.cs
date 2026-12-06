using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Notifications, reminders and workflows" video. The site is the Learning batch site at its
/// "seeded" snapshot (see README.md) with Workflows, Background Tasks and Webhooks turned on: six learners and staff,
/// four courses and six enrollments. The workflow of 05-events and 06-tasks is built on camera.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-notifications", NotificationsAsync),
        ("04-upkeep", UpkeepAsync),
        ("05-events", EventsAsync),
        ("06-tasks", TasksAsync),
        ("07-webhooks", WebhooksAsync),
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

    // Clicks a link or button that loads another page; the wait is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        var link = Exactly(nav, "a", linkText);
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await SubmitAsync(scene, link);
    }

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static string Local(DateTime date) => date.ToString("yyyy-MM-dd'T'HH:mm");

    // Clicks a button that posts back; the wait for the message is cut out.
    private static async Task PostAsync(Scene scene, ILocator button, string message)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.GetByText(message).First.WaitForAsync(new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(500);
        await scene.NudgeAsync();
    }

    // Signs in as another user while the cameras are off, and opens the page; the next NavigateAsync starts the picture again.
    private static async Task SignInAsync(Scene scene, string user, string path)
    {
        await scene.OffCameraAsync(async () => await LoginAsync(scene.Page, user, path), 200);
    }

    private static async Task LoginAsync(IPage page, string user, string path)
    {
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await page.GotoAsync(BaseUrl + path);
    }

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task OpenRowAsync(Scene scene, string number) => await SubmitAsync(scene, Row(scene, number).GetByRole(AriaRole.Link, new() { Name = "Open" }));

    // Signs in before the capture starts and opens the page.
    private static async Task<Scene> StartAsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene.Page, user, path);
        await scene.OpenAsync(path);
        return scene;
    }

    private static ILocator Bell(Scene scene) => scene.Page.Locator("a:has(.fa-bell):visible, button:has(.fa-bell):visible").First;

    // ----- The workflow designer -----

    private static ILocator Activity(Scene scene, string type) => scene.Page.Locator($"[data-cy=toolbox-activity-{type}]");

    private static async Task OpenLearningAsync(Scene scene)
    {
        var category = scene.Page.Locator("[data-cy=toolbox-category-Learning]");

        if (await category.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(category, pauseAfter: 500);
        }
    }

    // Drags the edge of the activity panel up so the whole form shows; cut out of the video.
    private static async Task GrowPanelAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            var edge = scene.Page.Locator(".wfd-activity-panel-resizer");
            await edge.WaitForAsync();
            var box = await edge.BoundingBoxAsync();
            var x = (float)(box.X + (box.Width / 2));
            await scene.Page.Mouse.MoveAsync(x, (float)box.Y + 3);
            await scene.Page.Mouse.DownAsync();
            await scene.Page.Mouse.MoveAsync(x, 230, new() { Steps = 8 });
            await scene.Page.Mouse.UpAsync();
            await Task.Delay(500);
        }, 100);
    }

    private static async Task ScrollPanelAsync(Scene scene, double delta)
    {
        await scene.MoveToAsync(scene.Page.Locator(".wfd-activity-panel").First, 0, 40);
        await scene.ScrollAsync(0, delta);
    }

    private static ILocator PanelField(Scene scene, string text) => scene.Page.Locator(".wfd-activity-panel label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // ----- 03-notifications -----

    private static async Task NotificationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAsAsync(browser, directory, durations, "priya.patel", "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("not-1", async () =>
        {
            await scene.ClickAsync(Bell(scene), pauseAfter: 900);
            var entry = scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "waits for approval" }).First;
            await ShowAsync(scene, entry, 2500);
            await SubmitAsync(scene, entry);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("not-2", async () =>
        {
            await CenterAsync(scene, Card(scene, "Change the enrollment"));
            await PostAsync(scene, scene.Page.Locator("form[action$='/approve'] button"), "The enrollment is approved.");
            await SignInAsync(scene, "sofia.reyes", "/notifications");
            await scene.NavigateAsync("/notifications");
            await scene.HighlightAsync(scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextString = "You are enrolled in Forklift Operation" }).First);
        });

        await scene.StepAsync("not-3", async () =>
        {
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(scene.Page.Locator("a.notification-link:visible").Filter(new() { HasTextString = "You are enrolled in Data Privacy Essentials" }).First);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("not-4", async () =>
        {
            await SignInAsync(scene, "priya.patel", "/Admin");
            await scene.NavigateAsync("/Admin");
            await scene.ClickAsync(Bell(scene), pauseAfter: 600);
            await SubmitAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Notification Center" }).First);
            await scene.HighlightAsync(scene.Page.Locator("main").GetByText("waits for approval").First);
        });
    }

    // ----- 04-upkeep -----

    private static async Task UpkeepAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var row = Row(scene, "Learning upkeep");

        await scene.StepAsync("up-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Background Tasks");
            await CenterAsync(scene, row);
            await scene.HighlightAsync(row);
        });

        await scene.StepAsync("up-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, row.GetByText("Next run in").First, 2200);
            await ShowAsync(scene, row.GetByText("Expires enrollments").First, 3500);
            await scene.HighlightAsync(row);
        });
    }

    // ----- 05-events -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a:has-text('Create Workflow')").First);
            await scene.ClickAsync(scene.Page.Locator("#Name"), pauseAfter: 100);
            await scene.Page.Locator("#Name").FillAsync("Enroll in First Aid after Forklift");
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]:visible").First);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("[data-cy=toolbox-category-Learning]").WaitForAsync(), 100);
            await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-events]"), pauseAfter: 150);
            await scene.ClickAsync(scene.Page.Locator("[data-cy=toolbox-category-Learning]"), pauseAfter: 300);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            foreach (var type in new[] { "LearnerEnrolledEvent", "EnrollmentRequestedEvent", "EnrollmentStatusChangedEvent", "CourseStartedEvent", "CourseItemCompletedEvent", "CourseCompletedEvent" })
            {
                await ShowAsync(scene, Activity(scene, type), 1450);
            }
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await ShowAsync(scene, Activity(scene, "AccessExpiringEvent"), 3500);
            await ShowAsync(scene, Activity(scene, "LearnerInactiveEvent"), 3500);
        });

        await scene.StepAsync("ev-4", async () =>
        {
            await scene.ClickAsync(Activity(scene, "CourseCompletedEvent"), pauseAfter: 600);
            await GrowPanelAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle:visible").Filter(new() { HasTextString = "Every course" }).First, pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show input[type=search]").First, "Fork", 40);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li").Filter(new() { HasTextString = "Forklift Operation" }).First, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            await ShowAsync(scene, scene.Page.GetByText("The courses that start the workflow").First, 1800);
        });

        await scene.StepAsync("ev-5", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Also start for changes a workflow made").First, 2000);
            await ShowAsync(scene, scene.Page.GetByText("Off by default").First, 2000);
            await scene.ClickAsync(scene.Page.Locator("button.ocd-form-apply:visible").First, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("[aria-label='Fit to content']"), pauseAfter: 800);
        });
    }

    // ----- 06-tasks -----

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentItems?Options.SelectedContentType=Course");
        var courseHref = await scene.Page.Locator("a").Filter(new() { HasTextString = "First Aid Refresher" }).First.GetAttributeAsync("href");
        var firstAid = Regex.Match(courseHref, "ContentItems/([a-z0-9]{20,})/").Groups[1].Value;
        await scene.Page.GotoAsync(BaseUrl + "/Admin/Workflows/Types");
        var editHref = await scene.Page.Locator("a[href*='/Admin/Workflows/Types/Edit/']").First.GetAttributeAsync("href");
        await scene.OpenAsync(new Uri(new Uri(BaseUrl), editHref).AbsolutePath);
        await scene.Page.Locator("[data-cy=toolbox-category-Learning]").WaitForAsync();
        // The editor opens with the event in the middle of the canvas, where a new activity would land on top of it:
        // pan the canvas up a little first.
        await scene.Page.Mouse.MoveAsync(900, 700);
        await scene.Page.Mouse.DownAsync();
        await scene.Page.Mouse.MoveAsync(900, 520, new() { Steps = 10 });
        await scene.Page.Mouse.UpAsync();
        await Task.Delay(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tk-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for=wfd-kind-tasks]"), pauseAfter: 500);
            await OpenLearningAsync(scene);

            foreach (var type in new[] { "EnrollUserTask", "ApproveEnrollmentTask", "RejectEnrollmentTask", "ChangeEnrollmentStatusTask", "ExtendEnrollmentTask", "MarkCourseItemCompleteTask" })
            {
                await ShowAsync(scene, Activity(scene, type), 1700);
            }
        });

        await scene.StepAsync("tk-2", async () =>
        {
            await scene.ClickAsync(Activity(scene, "EnrollUserTask"), pauseAfter: 300);
            await GrowPanelAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("#EnrollUserTask_UserId"), pauseAfter: 100);
            await scene.Page.Locator("#EnrollUserTask_UserId").FillAsync("{{ Workflow.Input.UserId }}");
            await scene.ClickAsync(scene.Page.Locator("#EnrollUserTask_CourseId"), pauseAfter: 100);
            await scene.Page.Locator("#EnrollUserTask_CourseId").FillAsync(firstAid);
            await ScrollPanelAsync(scene, 330);
            await ShowAsync(scene, PanelField(scene, "Access ends"), 500);
            await ShowAsync(scene, PanelField(scene, "Due"), 500);
            await ShowAsync(scene, PanelField(scene, "Output name"), 500);
            await scene.ClickAsync(scene.Page.Locator("button.ocd-form-apply:visible").First, pauseAfter: 300);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Close the activity panel']"), pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                // Fit the diagram so both activities show.
                await scene.Page.Locator("[aria-label='Fit to content']").ClickAsync();
                await Task.Delay(700);
            }, 100);
        });

        await scene.StepAsync("tk-3", async () =>
        {
            foreach (var (type, fields) in new[] { ("ChangeEnrollmentStatusTask", new[] { "Enrollment id", "Status" }), ("ExtendEnrollmentTask", new[] { "Enrollment id", "Access ends" }) })
            {
                await scene.ClickAsync(Activity(scene, type), pauseAfter: 300);
                await GrowPanelAsync(scene);

                foreach (var field in fields)
                {
                    await ShowAsync(scene, PanelField(scene, field), 600);
                }

                await scene.ClickAsync(scene.Page.Locator("button[aria-label='Delete the activity']"), pauseAfter: 300);
            }

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("[aria-label='Fit to content']").ClickAsync();
                await Task.Delay(800);
            }, 100);
        });

        await scene.StepAsync("tk-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("[aria-label='Fit to content']").ClickAsync();
                await Task.Delay(800);
            }, 100);
            var task = scene.Page.Locator(".wfd-node.is-task").First;
            await ShowAsync(scene, task.Locator(".wfd-port").Nth(0), 1100);
            await ShowAsync(scene, task.Locator(".wfd-port").Nth(1), 1100);
            await scene.DragAsync(scene.Page.Locator(".wfd-node.is-event .wfd-port-dot").First, (await task.BoundingBoxAsync()).X + 60, (await task.BoundingBoxAsync()).Y + 40);
            await scene.ClickAsync(scene.Page.Locator("button.nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Workflow\\s*$") }).First, pauseAfter: 600);
            await ShowAsync(scene, scene.Page.GetByText("Uncheck to prevent workflows of this type from being executed").First, 1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }), pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Version 2").First.WaitForAsync(), 200);
        });

        await scene.StepAsync("tk-5", async () =>
        {
            await SignInAsync(scene, "priya.patel", "/Admin/learning/enrollments");
            await scene.NavigateAsync("/Admin/learning/enrollments");
            await OpenRowAsync(scene, "E000006");
            var approve = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve the Completion" });
            await CenterAsync(scene, approve);
            await scene.ClickAsync(approve, pauseAfter: 200);
            await scene.OffCameraAsync(async () => await approve.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 60000 }), 200);
            await scene.PauseAsync(800);
            await scene.OffCameraAsync(async () =>
            {
                await LoginAsync(scene.Page, "admin", "/Admin/learning/enrollments");

                for (var attempt = 0; attempt < 40 && await Row(scene, "E000007").CountAsync() == 0; attempt++)
                {
                    await Task.Delay(1500);
                    await scene.Page.ReloadAsync();
                }
            }, 200);
            await scene.NavigateAsync("/Admin/learning/enrollments");
            await ShowAsync(scene, Row(scene, "E000007"), 1500);
            await OpenRowAsync(scene, "E000007");
            await CenterAsync(scene, Card(scene, "Access grants"));
            await scene.HighlightAsync(Card(scene, "Access grants"));
        });
    }

    // ----- 07-webhooks -----

    private static async Task WebhooksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wh-1", async () =>
        {
            await ClickMenuAsync(scene, ["Settings"], "Webhooks");
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Webhook" }).First);
            await scene.ClickAsync(scene.Page.Locator("#Name"), pauseAfter: 100);
            await scene.Page.Locator("#Name").FillAsync("Training system");
            await scene.ClickAsync(scene.Page.Locator("#Url"), pauseAfter: 100);
            await scene.Page.Locator("#Url").FillAsync("https://example.com/hooks/learning");
            await scene.ClickAsync(scene.Page.Locator("#event-learning-course-completed"), pauseAfter: 150);
            await scene.ClickAsync(scene.Page.Locator("#event-learning-enrollment-created"), pauseAfter: 150);
            await scene.HighlightAsync(scene.Page.Locator("#event-learning-enrollment-created").Locator("xpath=ancestor::div[.//input[@id='event-learning-course-completed']][1]"));
        });
    }
}
