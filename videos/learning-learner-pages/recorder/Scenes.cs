using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learner pages" video. The site is the Learning batch site at its "seeded" snapshot (see README.md):
/// six learners and staff, four courses and six enrollments. The pages are the learner's own, as jamie.chen.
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
        ("03-catalog", CatalogAsync),
        ("04-page", PageAsync),
        ("05-player", PlayerAsync),
        ("06-done", DoneAsync),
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

    private const string Course = "/courses/workplace-safety-basics";

    private static ILocator Heading(Scene scene, string text) => scene.Page.GetByText(text).First;

    // Signs in as the learner before the capture starts.
    private static async Task<Scene> LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene.Page, "jamie.chen", path);
        await scene.OpenAsync(path);
        return scene;
    }

    // ----- 03-catalog -----

    private static async Task CatalogAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cat-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Course Catalog" }).First);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("cat-2", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Workplace Safety Basics" }).First;
            await scene.MoveToAsync(card);
            await scene.HighlightAsync(card);
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cat-3", async () =>
        {
            var box = scene.Page.Locator("input[name=q]");
            await scene.TypeAsync(box, "safety", 60);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Courses found: 1").First, 1500);
            await scene.NavigateAsync("/learning/catalog");
            await scene.MoveToAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Workplace Safety Basics" }).First);
        });

        await scene.StepAsync("cat-4", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Workplace Safety Basics" }).First);
        });
    }

    // ----- 04-page -----

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, Course);
        await scene.StartCaptureAsync();

        await scene.StepAsync("page-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("The rules that keep everyone on the floor safe.").First, 1500);
            await ShowAsync(scene, scene.Page.GetByText("5 required items").First.Locator("xpath=.."), 3000);
        });

        await scene.StepAsync("page-2", async () =>
        {
            var action = scene.Page.GetByText("Continue Where You Left Off").First.Locator("xpath=ancestor::div[contains(@class,'card') or contains(@class,'bg-light') or contains(@class,'border')][1]");
            await ShowAsync(scene, action, 3500);
            await ShowAsync(scene, scene.Page.GetByText("Next: Lifting Safely").First, 1500);
        });

        await scene.StepAsync("page-3", async () =>
        {
            await CenterAsync(scene, Heading(scene, "Course Outline"));
            await ShowAsync(scene, scene.Page.GetByText("Done: View it").First, 1100);
            await ShowAsync(scene, scene.Page.GetByText("To do: Watch 90% of the video").First, 1100);
            await ShowAsync(scene, scene.Page.GetByText("To do: Mark it as done").First, 1100);
            await ShowAsync(scene, scene.Page.GetByText("To do: Confirm the statement").First, 1100);
        });

        await scene.StepAsync("page-4", async () =>
        {
            var lockReason = scene.Page.GetByText("Complete \"Safety Handbook\" first").First;
            await CenterAsync(scene, lockReason);
            await ShowAsync(scene, lockReason, 2500);
        });

        await scene.StepAsync("page-5", async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.NavigateAsync(Course);
            await ShowAsync(scene, scene.Page.GetByText("Free preview").First, 1800);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Welcome to the Course" }).First);
            await scene.PauseAsync(1200);
        });
    }

    // ----- 05-player -----

    private static async Task PlayerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, Course);
        var player = new Uri(BaseUrl + await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Continue Where You Left Off" }).First.GetAttributeAsync("href")).AbsolutePath;
        await scene.OpenAsync(player);
        var locked = Regex.Replace(player, "/play/.*$", "/play/") + await scene.Page.Locator("[data-learning-locked=true]").First.GetAttributeAsync("data-learning-item");
        await scene.OpenAsync(Course);
        await scene.StartCaptureAsync();

        await scene.StepAsync("play-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Continue Where You Left Off" }).First);
            await ShowAsync(scene, scene.Page.Locator("aside .card").First, 2200);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Collapse all" }).First, 1500);
        });

        await scene.StepAsync("play-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Getting Started \u00b7 2 of 5").First.Locator("xpath=.."), 2500);
            await scene.ClickAsync(scene.Page.Locator("video").First, pauseAfter: 200);
        });

        await scene.StepAsync("play-3", async () =>
        {
            await scene.Page.GetByText("You completed this item.").First.WaitForAsync(new() { Timeout = 20000 });
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("aside .card").First, 1800);
            await ShowAsync(scene, scene.Page.GetByText("Done: Watch 90% of the video").First, 1500);
        });

        await scene.StepAsync("play-4", async () =>
        {
            await scene.NavigateAsync(locked);
            await ShowAsync(scene, scene.Page.GetByText("This item opens once you complete").First, 1800);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Go to" }).First);
        });

        await scene.StepAsync("play-5", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "safety-handbook.pdf" }).First, 1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Mark as Done" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("You completed this item.").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("play-6", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Wear your protective gear on the floor at all times.").First, 1800);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Report a Hazard" }).Last, 1500);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Previous" }).First, 1000);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).First, 1000);
        });

        await scene.StepAsync("play-7", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).First);
            await ShowAsync(scene, scene.Page.GetByText("I have read and will follow the Contoso safety policy.").First, 1500);
            await scene.ClickAsync(scene.Page.Locator("input[type=checkbox]").First, pauseAfter: 500);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Confirm" }).First);
            await scene.PauseAsync(1200);
        });
    }

    // ----- 06-done -----

    private static async Task DoneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await LearnerAsync(browser, directory, durations, "/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("done-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Completed on").First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Review" }).First);
            await ShowAsync(scene, scene.Page.GetByText("You Completed This Course").First, 2500);
            await ShowAsync(scene, scene.Page.GetByText("Completed on").Last, 2000);
        });

        await scene.StepAsync("done-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "My Transcript" }).First, 2500);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Back to My Learning" }).First, 2500);
        });

        await scene.StepAsync("done-3", async () =>
        {
            await scene.NavigateAsync(Course);
            await ShowAsync(scene, scene.Page.GetByText("You Completed This Course").First, 2000);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Review the Course" }).First);
            await ShowAsync(scene, scene.Page.GetByText("Completed on").First, 2000);
        });
    }
}
