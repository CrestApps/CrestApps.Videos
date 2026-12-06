using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Enrollment by Cohort and Self Enrollment" video. The site is the Learning batch site at its
/// "seeded" snapshot (see README.md) with Enrollment by Cohort turned on: six learners and staff, four courses and six
/// enrollments, and no cohort.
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
        ("03-cohort", CohortAsync),
        ("04-link", LinkAsync),
        ("05-change", ChangeAsync),
        ("06-self", SelfAsync),
        ("07-key", KeyAsync),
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

    // Picks people in the "Choose people" box of a cohort, from the list it opens.
    private static async Task ChoosePeopleAsync(Scene scene, params string[] names)
    {
        await scene.ClickAsync(scene.Page.Locator("button:has-text('Choose people')").First, pauseAfter: 250);

        foreach (var name in names)
        {
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li, .dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = name }).First, pauseAfter: 150);
        }

        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(100);
    }

    // Clicks "Add to Cohort"; the page reloads with the list, which is cut out of the video.
    private static async Task AddToCohortAsync(Scene scene, string lastName)
    {
        await scene.ClickAsync(scene.Page.Locator("button:has-text('Add to Cohort')").First, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = lastName }).First.WaitForAsync(new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
        await scene.NudgeAsync();
    }

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task OpenRowAsync(Scene scene, string number) => await SubmitAsync(scene, Row(scene, number).GetByRole(AriaRole.Link, new() { Name = "Open" }));

    // ----- 03-cohort -----

    private static async Task CohortAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("coh-1", async () =>
        {
            await ClickMenuAsync(scene, ["Content"], "Cohorts");
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Cohort" }).First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Warehouse Team", 10);
        });

        await scene.StepAsync("coh-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Description"), "Everyone who works on the warehouse floor.", 8);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).First);
            await ChoosePeopleAsync(scene, "Marcus Hill", "Daniel Okafor");
        });

        await scene.StepAsync("coh-3", async () =>
        {
            await AddToCohortAsync(scene, "Daniel");
            var many = scene.Page.GetByText("Many at once").First;
            await CenterAsync(scene, many);
            await ShowAsync(scene, many, 1500);
            await ShowAsync(scene, scene.Page.GetByText("Paste user names or e-mail addresses").First, 1800);
        });
    }

    // ----- 04-link -----

    private static async Task LinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Contents/ContentItems/Course");
        await scene.StartCaptureAsync();
        string edit = null;

        await scene.StepAsync("lnk-1", async () =>
        {
            var row = Row(scene, "First Aid Refresher");
            edit = new Uri(BaseUrl + await row.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.GetAttributeAsync("href")).PathAndQuery;
            await SubmitAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await CenterAsync(scene, Card(scene, "Enroll the people in"));
            await scene.HighlightAsync(Card(scene, "Enroll the people in"));
        });

        await scene.StepAsync("lnk-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "No cohort" }).First, pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li, .dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Warehouse Team" }).First, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, scene.Page.GetByText("Everyone in these cohorts is enrolled").First, 1500);
        });

        await scene.StepAsync("lnk-3", async () =>
        {
            var publish = scene.Page.Locator("button[name='submit.Publish']:visible").First;
            await publish.ScrollIntoViewIfNeededAsync();
            await SubmitAsync(scene, publish);
            await scene.NavigateAsync(edit);
            await CenterAsync(scene, Card(scene, "Enroll the people in"));
            await ShowAsync(scene, Card(scene, "Enroll the people in"), 1500);
        });

        await scene.StepAsync("lnk-4", async () =>
        {
            await ClickMenuAsync(scene, ["Learning"], "Enrollments");
            await FilterAsync(scene, "All courses", "First Aid Refresher");
            await SubmitAsync(scene, Row(scene, "Marcus Hill").GetByRole(AriaRole.Link, new() { Name = "Open" }).First);
            await CenterAsync(scene, Card(scene, "Access grants"));
            await ShowAsync(scene, Card(scene, "Access grants"), 1200);
        });
    }

    // ----- 05-change -----

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/cohorts");
        var members = new Uri(BaseUrl + await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Warehouse Team" }).First.GetAttributeAsync("href")).PathAndQuery;
        await scene.OpenAsync("/Admin/Contents/ContentItems/Course");
        var edit = await Row(scene, "First Aid Refresher").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.GetAttributeAsync("href");
        var courseId = Regex.Match(edit, "ContentItems/([^/]+)/Edit").Groups[1].Value;
        var list = "/Admin/learning/enrollments?courseId=" + courseId;
        await scene.OpenAsync(members);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chg-1", async () =>
        {
            await ChoosePeopleAsync(scene, "Sofia Reyes");
            await AddToCohortAsync(scene, "Sofia");
            await scene.NavigateAsync(list);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await scene.NavigateAsync(members);
            await scene.ClickAsync(Row(scene, "Daniel").GetByRole(AriaRole.Link, new() { Name = "Remove" }).First, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Daniel" }).First.WaitForAsync(new() { State = WaitForSelectorState.Detached, Timeout = 30000 }), 200);
            await scene.NavigateAsync(list);
            await ShowAsync(scene, Row(scene, "Daniel").Locator(".badge").Nth(1), 1500);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            await SubmitAsync(scene, Row(scene, "Daniel").GetByRole(AriaRole.Link, new() { Name = "Open" }).First);
            await CenterAsync(scene, Card(scene, "History"));
            await ShowAsync(scene, Card(scene, "History"), 2000);
            await ShowAsync(scene, Card(scene, "Access grants"), 2000);
        });
    }

    // ----- 06-self -----

    private static async Task SelfAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene.Page, "marcus.hill", "/");
        await scene.Page.Context.ClearCookiesAsync();
        await scene.OpenAsync("/courses/workplace-safety-basics");
        await scene.StartCaptureAsync();

        await scene.StepAsync("self-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Sign In to Enroll" }).First, 1800);
        });

        await scene.StepAsync("self-2", async () =>
        {
            await SignInAsync(scene, "marcus.hill", "/courses/workplace-safety-basics");
            await scene.NavigateAsync("/courses/workplace-safety-basics");
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Enroll" }).First, 2000);
        });

        await scene.StepAsync("self-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Enroll" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("self-4", async () =>
        {
            await SignInAsync(scene, "jamie.chen", "/courses/first-aid-refresher");
            await scene.NavigateAsync("/courses/first-aid-refresher");
            await ShowAsync(scene, scene.Page.GetByText("Enrollment in this course is arranged by your organization.").First, 2500);
        });
    }

    // ----- 07-key -----

    private static async Task KeyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene.Page, "jamie.chen", "/courses/data-privacy-essentials");
        await scene.OpenAsync("/courses/data-privacy-essentials");
        await scene.StartCaptureAsync();
        var key = scene.Page.Locator("input[name=enrollmentKey]");

        await scene.StepAsync("key-1", async () =>
        {
            await scene.HighlightAsync(key);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(key, "privacy", 70);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Enroll" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("The enrollment key is not right.").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("The enrollment key is not right.").First, 1500);
        });

        await scene.StepAsync("key-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[name=enrollmentKey]"), "PRIVACY-2027", 55);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Enroll" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("key-3", async () =>
        {
            await scene.NavigateAsync("/courses/forklift-operation");
            await ShowAsync(scene, scene.Page.GetByText("A training manager approves your request before you start.").First, 1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Ask to Enroll" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Complete the prerequisite courses first.").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("Complete the prerequisite courses first.").First, 1500);
        });

        await scene.StepAsync("key-4", async () =>
        {
            await SignInAsync(scene, "sofia.reyes", "/courses/forklift-operation");
            await scene.NavigateAsync("/courses/forklift-operation");
            await ShowAsync(scene, scene.Page.GetByText("Your request to enroll waits for approval.").First, 1800);
            await scene.NavigateAsync("/learning");
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Waiting for approval" }).First, 2000);
        });
    }
}
