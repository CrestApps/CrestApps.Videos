using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning enrollments" video. The site is the Learning batch site at its "seeded" snapshot
/// (see README.md): six learners and staff, four courses and six enrollments. The Staff feature and a staff member for
/// Jamie Chen are added off camera before 06-record.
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
        ("03-enroll", EnrollAsync),
        ("04-find", FindAsync),
        ("05-follow", FollowAsync),
        ("06-record", RecordAsync),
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

    // ----- 03-enroll -----

    private static async Task EnrollAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("enr-1", async () =>
        {
            await ClickMenuAsync(scene, ["Learning"], "Enrollments");
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Enroll a Learner" }).First);
        });

        await scene.StepAsync("enr-2", async () =>
        {
            await PickAsync(scene, "Choose a learner", "marcus", "Marcus Hill");
            await scene.SelectAsync(scene.Page.Locator("#CourseId"), "First Aid Refresher");
        });

        var today = DateTime.Today;
        var nextMonth = new DateTime(today.Year, today.Month, 1).AddMonths(2).AddDays(-1);

        await scene.StepAsync("enr-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AccessEnds"), pauseAfter: 200);
            await scene.Page.Locator("#AccessEnds").FillAsync(Local(nextMonth.AddHours(17)));
            await scene.ClickAsync(scene.Page.Locator("#Due"), pauseAfter: 200);
            await scene.Page.Locator("#Due").FillAsync(Local(today.AddDays(14).AddHours(17)));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("In your time zone. Leave empty for no end.").First, 1200);
            await ShowAsync(scene, scene.Page.GetByText("In your time zone. Leave empty when the course has no due date.").First, 1200);
        });

        await scene.StepAsync("enr-4", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#IgnorePrerequisites"));
            await ShowAsync(scene, scene.Page.Locator("#IgnorePrerequisites"), 2500);
            await SubmitAsync(scene, scene.Page.Locator("button:has-text('Enroll')").Last);
        });
    }

    // ----- 04-find -----

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("find-1", async () =>
        {
            var row = Row(scene, "E000005");
            await scene.MoveToAsync(row.Locator("a, span").First);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(row);
        });

        await scene.StepAsync("find-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Row(scene, "E000005").Locator(".badge").Nth(1), 1200);
            await ShowAsync(scene, Row(scene, "E000002").Locator(".badge").Nth(1), 1200);
            await ShowAsync(scene, Row(scene, "E000003").Locator(".badge").Nth(1), 1200);
        });

        await scene.StepAsync("find-3", async () =>
        {
            await FilterAsync(scene, "All courses", "Workplace Safety Basics");
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Any status" }).First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Active" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url.Contains("status=Active"), new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("find-4", async () =>
        {
            await scene.NavigateAsync("/Admin/learning/enrollments");
            var search = scene.Page.Locator("input[name=search]");
            await scene.TypeAsync(search, "E000001");
            await scene.WaitForNavigationAsync(async () => await search.PressAsync("Enter"));
            await scene.PauseAsync(800);
            await scene.HighlightAsync(Row(scene, "E000001"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("find-5", async () =>
        {
            await scene.NavigateAsync("/Admin/learning/enrollments");
            var row = Row(scene, "E000001");
            await scene.MoveToAsync(row.GetByRole(AriaRole.Link, new() { Name = "Open" }));
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await SubmitAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Open" }));
        });
    }

    // ----- 05-follow -----

    private static async Task FollowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        var jamie = await Row(scene, "E000001").GetByRole(AriaRole.Link, new() { Name = "Open" }).GetAttributeAsync("href");
        var sofia = await Row(scene, "E000002").GetByRole(AriaRole.Link, new() { Name = "Open" }).GetAttributeAsync("href");
        var marcus = await Row(scene, "E000007").GetByRole(AriaRole.Link, new() { Name = "Open" }).GetAttributeAsync("href");
        await scene.OpenAsync(jamie);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fol-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".card").Filter(new() { HasTextString = "Access ends" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fol-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            var table = scene.Page.Locator("table").Filter(new() { HasTextString = "Section" }).First;
            await CenterAsync(scene, table);
            await ShowAsync(scene, table, 2500);
        });

        await scene.StepAsync("fol-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a:has-text('Back to Enrollments'), button:has-text('Back to Enrollments')").First);
            await SubmitAsync(scene, Row(scene, "E000002").GetByRole(AriaRole.Link, new() { Name = "Open" }));
            var table = scene.Page.Locator("table").Filter(new() { HasTextString = "Section" }).First;
            await CenterAsync(scene, table);
            await ShowAsync(scene, scene.Page.GetByText("Marked complete by admin: Watched in the classroom session.").First, 1800);
            await ShowAsync(scene, scene.Page.GetByText("Confirmed:").First, 1800);
        });

        await scene.StepAsync("fol-4", async () =>
        {
            var grants = scene.Page.Locator(".card").Filter(new() { HasTextString = "Access grants" }).Last;
            await CenterAsync(scene, grants);
            await ShowAsync(scene, grants, 1800);
            await scene.NavigateAsync(marcus);
            grants = scene.Page.Locator(".card").Filter(new() { HasTextString = "Access grants" }).Last;
            await CenterAsync(scene, grants);
            await ShowAsync(scene, grants, 2200);
        });

        await scene.StepAsync("fol-5", async () =>
        {
            await scene.NavigateAsync(sofia);
            var history = scene.Page.Locator(".card").Filter(new() { HasTextString = "History" }).Last;
            await CenterAsync(scene, history);
            await ShowAsync(scene, history, 2500);
        });
    }

    // ----- 06-record -----

    private static async Task RecordAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Users");
            await SubmitAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "sofia.reyes" }).First.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "in progress" }).First;
            await CenterAsync(scene, card);
            await ShowAsync(scene, card, 2500);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "in progress" }).First.GetByRole(AriaRole.Link, new() { Name = "Workplace Safety Basics" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Jamie Chen" }).First);
            await scene.ClickAsync(scene.Page.Locator("main button, main [role=tab], main .nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Learning\\s*$") }).First, pauseAfter: 1200);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "in progress" }).First;
            await ShowAsync(scene, card, 2500);
        });
    }
}
