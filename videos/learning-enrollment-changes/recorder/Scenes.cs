using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning, changing enrollments" video. The site is the Learning batch site at its "seeded"
/// snapshot (see README.md) with Audit Trail turned on: six learners and staff, four courses and six enrollments.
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
        ("03-approve", ApproveAsync),
        ("04-status", StatusAsync),
        ("05-dates", DatesAsync),
        ("06-complete", CompleteAsync),
        ("07-review", ReviewAsync),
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

    // Signs in as another user while the cameras are off; the next NavigateAsync starts the picture again.
    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.Page.GotoAsync(BaseUrl + "/Login");
            await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
            await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
            await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
            await scene.Page.GotoAsync(BaseUrl + "/Admin/learning/enrollments");
        }, 200);
    }

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task OpenRowAsync(Scene scene, string number) => await SubmitAsync(scene, Row(scene, number).GetByRole(AriaRole.Link, new() { Name = "Open" }));

    // ----- 03-approve -----

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("app-1", async () =>
        {
            await ClickMenuAsync(scene, ["Learning"], "Enrollments");
            await FilterAsync(scene, "Any status", "Waiting for approval");
            await scene.HighlightAsync(Row(scene, "E000003"));
        });

        await scene.StepAsync("app-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Row(scene, "E000003").Locator("button.actions"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Approve" }).First, pauseAfter: 1800);
            await scene.ClickAsync(scene.Page.Locator("#modalCancelButton"), pauseAfter: 500);
        });

        await scene.StepAsync("app-3", async () =>
        {
            await OpenRowAsync(scene, "E000003");
            var change = Card(scene, "Change the enrollment");
            await CenterAsync(scene, change);
            await scene.HighlightAsync(scene.Page.Locator("form[action$='/approve'] button"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(scene.Page.Locator("form[action$='/reject'] input[name=reason]"), "The next practical session is full.", 40);
            await scene.HighlightAsync(scene.Page.Locator("form[action$='/reject'] input[name=reason]"));
        });

        await scene.StepAsync("app-4", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.Page.Locator("form[action$='/reject'] input[name=reason]").FillAsync(string.Empty);
            await PostAsync(scene, scene.Page.Locator("form[action$='/approve'] button"), "The enrollment is approved.");
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(2500);
            await CenterAsync(scene, Card(scene, "History"));
        });
    }

    // ----- 04-status -----

    private static async Task StatusAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        await scene.StartCaptureAsync();
        var status = scene.Page.Locator("select[name=status]").Last;

        await scene.StepAsync("sta-1", async () =>
        {
            await OpenRowAsync(scene, "E000001");
            await CenterAsync(scene, Card(scene, "Change the enrollment"));
            await scene.ClickAsync(scene.Page.Locator("form[action$='/status'] select"), pauseAfter: 400);
            await scene.HighlightAsync(scene.Page.Locator("form[action$='/status'] select"));
        });

        await scene.StepAsync("sta-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("form[action$='/status'] select"), "Suspend", 300);
            await scene.TypeAsync(scene.Page.Locator("#status-reason"), "On leave until March.", 40);
            await PostAsync(scene, scene.Page.Locator("form[action$='/status'] button[type=submit]"), "The enrollment is changed.");
        });

        await scene.StepAsync("sta-3", async () =>
        {
            await CenterAsync(scene, Card(scene, "Change the enrollment"));
            await scene.ClickAsync(scene.Page.Locator("form[action$='/status'] select"), pauseAfter: 600);
            await scene.SelectAsync(scene.Page.Locator("form[action$='/status'] select"), "Make active again", 300);
            await scene.TypeAsync(scene.Page.Locator("#status-reason"), "Back from leave.", 40);
            await PostAsync(scene, scene.Page.Locator("form[action$='/status'] button[type=submit]"), "The enrollment is changed.");
            await scene.Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sta-4", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Audit Trail");
            await scene.PauseAsync(1500);
        });
    }

    // ----- 05-dates -----

    private static async Task DatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        await scene.StartCaptureAsync();
        var today = DateTime.Today;
        var nextMonthEnd = new DateTime(today.Year, today.Month, 1).AddMonths(2).AddDays(-1);

        await scene.StepAsync("dat-1", async () =>
        {
            await OpenRowAsync(scene, "E000005");
            await scene.PauseAsync(800);
            var change = Card(scene, "Change the enrollment");
            await CenterAsync(scene, change);
            await scene.ClickAsync(scene.Page.Locator("input[name=accessEnds]").Last, pauseAfter: 200);
            await scene.Page.Locator("input[name=accessEnds]").Last.FillAsync(Local(nextMonthEnd.AddHours(17)));
            await scene.ClickAsync(scene.Page.Locator("input[name=due]").Last, pauseAfter: 200);
            await scene.Page.Locator("input[name=due]").Last.FillAsync(Local(today.AddDays(21).AddHours(17)));
        });

        await scene.StepAsync("dat-2", async () =>
        {
            var reason = scene.Page.Locator("form[action$='/extend'] input[name=reason]");
            await scene.TypeAsync(reason, "Extended after leave.", 40);
            await PostAsync(scene, scene.Page.Locator("form[action$='/extend'] button[type=submit]"), "The dates are changed.");
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Card(scene, "Enrollment E000005"), 2500);
        });

        await scene.StepAsync("dat-3", async () =>
        {
            await CenterAsync(scene, Card(scene, "Access grants"));
            await ShowAsync(scene, Card(scene, "Access grants"), 1500);
            await scene.NavigateAsync("/Admin/learning/enrollments");
            await ShowAsync(scene, Row(scene, "E000005").Locator(".badge").Last, 1800);
        });
    }

    // ----- 06-complete -----

    private static async Task CompleteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        await scene.StartCaptureAsync();

        string jamie = null;

        await scene.StepAsync("cmp-1", async () =>
        {
            await OpenRowAsync(scene, "E000001");
            jamie = new Uri(scene.Page.Url).AbsolutePath;
            var table = scene.Page.Locator("table").Filter(new() { HasTextString = "Section" }).First;
            await CenterAsync(scene, table);
            var row = table.Locator("tr").Filter(new() { HasTextString = "Lifting Safely" }).First;
            await scene.TypeAsync(row.Locator("input[name=reason]"), "Watched in the classroom session.", 35);
            await PostAsync(scene, row.GetByRole(AriaRole.Button, new() { Name = "Mark Complete" }), "The item is marked complete.");
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("cmp-2", async () =>
        {
            await SignInAsync(scene, "priya.patel");
            await scene.NavigateAsync("/Admin/learning/enrollments");
            await OpenRowAsync(scene, "E000006");
            var change = Card(scene, "Change the enrollment");
            await CenterAsync(scene, change);
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Approve the Completion')"), 1800);
            await ShowAsync(scene, scene.Page.GetByText("The course needs a member of its staff to approve each completion.").First, 1500);
        });

        await scene.StepAsync("cmp-3", async () =>
        {
            await PostAsync(scene, scene.Page.Locator("button:has-text('Approve the Completion')"), "The completion is approved and the course is completed.");
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("cmp-4", async () =>
        {
            await scene.NavigateAsync(jamie);
            await CenterAsync(scene, Card(scene, "Change the enrollment"));
            await scene.SelectAsync(scene.Page.Locator("form[action$='/status'] select"), "Mark completed", 300);
            await scene.TypeAsync(scene.Page.Locator("#status-reason"), "Completed on paper before the system.", 22);
            await scene.HighlightAsync(scene.Page.Locator("#status-reason"));
            await scene.PauseAsync(800);
        });
    }

    // ----- 07-review -----

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/enrollments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await FilterAsync(scene, "Any status", "Needs review");
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("main").GetByText("No enrollment matches").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await scene.ClearHighlightsAsync();
            await FilterAsync(scene, "Needs review", "Any status");
        });
    }
}
