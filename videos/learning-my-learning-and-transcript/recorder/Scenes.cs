using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "My learning and the transcript" video. The site is the Learning batch site at its "seeded"
/// snapshot (see README.md) with a start date on First Aid Refresher, Daniel Okafor enrolled in it, and his Forklift
/// Operation enrollment suspended. The pages are the learners' own.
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
        ("03-my-learning", MyLearningAsync),
        ("04-filters", FiltersAsync),
        ("05-states", StatesAsync),
        ("06-transcript", TranscriptAsync),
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

    // Opens a bootstrap-select by its button, searches, and picks the option.
    private static async Task PickAsync(Scene scene, string buttonText, string query, string option)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle, button.btn").Filter(new() { HasTextString = buttonText }).First, pauseAfter: 300);

        if (query is not null)
        {
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show input[type=search]").First, query);
            await scene.PauseAsync(1500);
        }

        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li, .dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = option }).First, pauseAfter: 400);
    }

    // Chooses an item of a filter drop-down; the list reloads, which is cut out of the video.
    private static async Task FilterAsync(Scene scene, string buttonText, string option)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = buttonText }).First, pauseAfter: 300);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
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

    // Signs in as the learner before the capture starts and opens the page.
    private static async Task<Scene> LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene.Page, user, path);
        await scene.OpenAsync(path);
        return scene;
    }

    private static ILocator CourseCard(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { HasTextString = title }).First;

    // ----- 03-my-learning -----

    private static async Task MyLearningAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "sofia.reyes", "/learning/catalog");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ml-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("nav .dropdown-toggle").Filter(new() { HasTextString = "Sofia Reyes" }).First, pauseAfter: 600);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Data Privacy Essentials" }).First, 1500);
            await SubmitAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "My Courses" }).First);
        });

        await scene.StepAsync("ml-2", async () =>
        {
            foreach (var title in new[] { "Data Privacy Essentials", "Forklift Operation", "Workplace Safety Basics" })
            {
                var card = CourseCard(scene, title);
                await scene.MoveToAsync(card);
                await scene.HighlightAsync(card);
                await scene.PauseAsync(1500);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("ml-3", async () =>
        {
            var card = CourseCard(scene, "Data Privacy Essentials");
            await ShowAsync(scene, card.GetByText("1 of 2 complete").First, 2200);
            await ShowAsync(scene, card.GetByRole(AriaRole.Link, new() { Name = "Continue" }).First, 2200);
        });

        await scene.StepAsync("ml-4", async () =>
        {
            var done = CourseCard(scene, "Workplace Safety Basics");
            await ShowAsync(scene, done.GetByText("Completed on").First, 1100);
            await ShowAsync(scene, done.GetByRole(AriaRole.Link, new() { Name = "Review" }).First, 1000);
            var waiting = CourseCard(scene, "Forklift Operation");
            await ShowAsync(scene, waiting.GetByText("Waiting for approval").First, 1100);
            await ShowAsync(scene, waiting.GetByRole(AriaRole.Link, new() { Name = "View the Course" }).First, 1000);
            await SubmitAsync(scene, done.GetByRole(AriaRole.Link, new() { Name = "Review" }).First);
            await scene.PauseAsync(800);
            await scene.NavigateAsync("/learning");
        });
    }

    // ----- 04-filters -----

    private static async Task FiltersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "sofia.reyes", "/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fil-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "All 3" }).First.Locator("xpath=.."), 1800);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Completed" }).First);
            await scene.PauseAsync(800);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "In progress" }).First);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "All 3" }).First);
        });

        await scene.StepAsync("fil-2", async () =>
        {
            var box = scene.Page.Locator("input[name=q]");
            await scene.TypeAsync(box, "PRIV", 70);
            await scene.WaitForNavigationAsync(async () => await box.PressAsync("Enter"));
            await scene.PauseAsync(1500);
            await scene.NavigateAsync("/learning");
        });

        await scene.StepAsync("fil-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "List" }).First);
            await scene.PauseAsync(2500);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Cards" }).First);
            await scene.PauseAsync(800);
        });
    }

    // ----- 05-states -----

    private static async Task StatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "daniel.okafor", "/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            var safety = CourseCard(scene, "Workplace Safety Basics");
            await ShowAsync(scene, safety.GetByText("Due").First, 1500);
            await ShowAsync(scene, safety.GetByRole(AriaRole.Link, new() { Name = "Start" }).First, 1500);
            await ShowAsync(scene, CourseCard(scene, "First Aid Refresher").GetByText("Starts on").First, 2200);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await ShowAsync(scene, CourseCard(scene, "Forklift Operation").GetByText("Paused by the course staff").First, 9000);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await SignInAsync(scene, "marcus.hill", "/learning");
            await scene.NavigateAsync("/learning");
            await ShowAsync(scene, scene.Page.GetByText("You are not enrolled in any course yet.").First, 1500);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Course Catalog" }).First, 2500);
        });
    }

    // ----- 06-transcript -----

    private static async Task TranscriptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "sofia.reyes", "/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tr-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "My Transcript" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Every course you completed").First, 2000);
        });

        await scene.StepAsync("tr-2", async () =>
        {
            foreach (var column in new[] { "Course", "Completed", "Grade", "Time spent", "Enrollment" })
            {
                await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Columnheader, new() { Name = column }).First, 900);
            }
        });

        await scene.StepAsync("tr-3", async () =>
        {
            var row = scene.Page.Locator("tbody tr").First;
            await ShowAsync(scene, row, 2500);
            await ShowAsync(scene, row.Locator("td").First, 2000);
            await ShowAsync(scene, row.Locator("td").Last, 2000);
        });
    }
}
