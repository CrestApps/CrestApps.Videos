using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Classes: Sessions Learners Attend" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 (README.md); the class and its sessions are made on camera.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-class", ClassAsync),
        ("04-session", SessionAsync),
        ("05-list", ListAsync),
        ("06-cancel", CancelAsync),
    ];

    // Everything else is seeded through the pages before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Fire = "Hands-On Fire Drill";

    private static string s_classId;

    private static async Task<string> ClassIdAsync(IPage page)
    {
        if (s_classId is null)
        {
            await GoAsync(page, $"/Admin/Contents/ContentItems/{await CourseIdAsync(page)}/Display");
            var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = Fire }).First.Locator("a[href*='/Edit']").First.GetAttributeAsync("href");
            s_classId = Regex.Match(href, "ContentItems/([^/?]+)/Edit").Groups[1].Value;
        }

        return s_classId;
    }

    // Opens the course Workplace Safety Basics from the menu: Learning, Courses.
    private static async Task OpenCourseAsync(Scene scene)
    {
        await OpenAsync(scene, "Learning");
        await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
        await SubmitAsync(scene, scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
    }

    private static async Task ClassAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("class-1", async () =>
        {
            await OpenCourseAsync(scene);
            await scene.ClickAsync(page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*New\s*$"), Visible = true }).First, pauseAfter: 500);
            await SubmitAsync(scene, page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Class\s*$") }).First);
            await FillTypeAsync(scene, page.Locator("#TitlePart_Title"), Fire);
        });

        await scene.StepAsync("class-2", async () =>
        {
            await scene.SelectAsync(page.Locator("#ClassPart_AppointmentTypeId"), "Classroom Training");
            await HoldAsync(scene, GroupOf(page.Locator("#ClassPart_AppointmentTypeId")), 1200);
        });

        await scene.StepAsync("class-3", async () =>
        {
            await PickManyAsync(scene, "ClassPart_ResourceIds", "Priya Patel", "Training Room A (room)");
            await HoldAsync(scene, GroupOf(page.Locator("#ClassPart_ResourceIds")), 1200);
        });

        await scene.StepAsync("class-4", async () =>
        {
            await GoToAsync(scene, page.Locator("#ClassPart_Capacity"));
            await FillTypeAsync(scene, page.Locator("#ClassPart_Capacity"), "2");
            await FillTypeAsync(scene, page.Locator("#ClassPart_Location"), "Training Room A, Building 2");
            await FillTypeAsync(scene, page.Locator("#ClassPart_MeetingUrl"), "https://meet.example.com/fire-drill");
            await HoldAsync(scene, GroupOf(page.Locator("#ClassPart_MeetingUrl")), 1200);
        });

        await scene.StepAsync("class-5", async () =>
        {
            await GoToAsync(scene, page.Locator("#ClassPart_WaitlistMode"));
            await scene.HighlightAsync(page.Locator("#ClassPart_WaitlistMode"), "Offer the place, tell the next person, or no waitlist");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("class-6", async () =>
        {
            await GoToAsync(scene, page.Locator("#ClassPart_MinimumMinutes"));
            await FillTypeAsync(scene, page.Locator("#ClassPart_MinimumMinutes"), "60");
            await HoldAsync(scene, GroupOf(page.Locator("#ClassPart_MinimumMinutes")), 1500);
        });

        await scene.StepAsync("class-7", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseItemPart_CompletionMode"));
            await HoldAsync(scene, GroupOf(page.Locator("#CourseItemPart_CompletionMode")), 1500);
            await SubmitAsync(scene, PublishButton(scene));
        });

        await scene.HoldAsync(2);

        // Off camera: the course outline holds the class, so the learners see it.
        await PlaceInOutlineAsync(browser, Fire, "On the Floor");
    }

    private static async Task SessionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var classId = await ClassIdAsync(scene.Page);
        await scene.OpenAsync($"/Admin/Contents/ContentItems/{await CourseIdAsync(scene.Page)}/Display");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sess-1", async () =>
        {
            await SubmitAsync(scene, RowOf(scene, Fire).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await HoldAsync(scene, page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Sessions\s*$"), Visible = true }).First, 1200);
            await SubmitAsync(scene, page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Sessions\s*$"), Visible = true }).First);
            await scene.PauseAsync(1500);
            await SubmitAsync(scene, Btn(scene, "Add Session"));
        });

        await scene.StepAsync("sess-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#Title"), "Fire Drill, Morning Group");
            await HoldAsync(scene, GroupOf(page.Locator("#Title")), 1200);
        });

        await scene.StepAsync("sess-3", async () =>
        {
            await SetValueAsync(scene, page.Locator("[name='Meetings[0].Date']"), DateOf(DayOfWeek.Tuesday));
            await SetValueAsync(scene, page.Locator("[name='Meetings[0].Start']"), "09:00");
            await SetValueAsync(scene, page.Locator("[name='Meetings[0].End']"), "11:00");
            await SubmitSameAsync(scene, Btn(scene, "Add a Meeting"));
            await SetValueAsync(scene, page.Locator("[name='Meetings[1].Date']"), DateOf(DayOfWeek.Wednesday));
            await SetValueAsync(scene, page.Locator("[name='Meetings[1].Start']"), "09:00");
            await SetValueAsync(scene, page.Locator("[name='Meetings[1].End']"), "10:00");
            await scene.PauseAsync(1200);
            await SetValueAsync(scene, page.Locator("[name='Meetings[1].Date']"), string.Empty);
            await HoldAsync(scene, page.Locator("[name='Meetings[0].Date']").Locator("xpath=ancestor::*[self::fieldset or contains(@class,'card') or self::div[contains(@class,'mb-3')]][1]"), 1500);
        });

        await scene.StepAsync("sess-4", async () =>
        {
            await GoToAsync(scene, page.Locator("#Capacity"));
            await ShowManyAsync(scene, 2500, GroupOf(page.Locator("#Capacity")), GroupOf(page.Locator("#Location")), GroupOf(page.Locator("#MeetingUrl")));
        });

        await scene.StepAsync("sess-5", async () =>
        {
            await GoToAsync(scene, page.Locator("#RegistrationOpens"));
            await ShowManyAsync(scene, 2500, GroupOf(page.Locator("#RegistrationOpens")), GroupOf(page.Locator("#RegistrationCloses")));
        });

        await scene.StepAsync("sess-6", async () =>
        {
            await GoToAsync(scene, page.Locator("#WaitlistMode"));
            await HoldAsync(scene, GroupOf(page.Locator("#OfferHours")), 1500);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);

        // Off camera: the second session, then the learners register for the sessions.
        var admin = await AdminPageAsync(browser);
        await GoAsync(admin, $"/Admin/learning/classes/{classId}/sessions/new");
        await admin.FillAsync("#Title", "Fire Drill, Afternoon Group");
        await admin.FillAsync("[name='Meetings[0].Date']", DateOf(DayOfWeek.Thursday));
        await admin.FillAsync("[name='Meetings[0].Start']", "14:00");
        await admin.FillAsync("[name='Meetings[0].End']", "16:00");
        await admin.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First.ClickAsync();
        await admin.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await admin.Context.CloseAsync();

        await RegisterAsync(browser, "sofia.reyes", "Fire Drill, Morning Group", "Register");
        await RegisterAsync(browser, "daniel.okafor", "Fire Drill, Morning Group", "Register");
        await RegisterAsync(browser, "marcus.hill", "Fire Drill, Morning Group", "Join the Waitlist");
        await RegisterAsync(browser, "jamie.chen", "Fire Drill, Afternoon Group", "Register");
    }

    // A learner opens the class from the course page and presses the button of a session.
    private static async Task RegisterAsync(IBrowser browser, string user, string session, string button)
    {
        var page = await SignedInPageAsync(browser, user);

        try
        {
            await GoAsync(page, "/courses/workplace-safety-basics");
            await page.Locator("a").Filter(new() { HasTextString = Fire }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var row = page.Locator("li, div, tr").Filter(new() { HasTextString = session }).Filter(new() { Has = page.Locator("button").Filter(new() { HasTextString = button }) }).Last;
            await row.Locator("button").Filter(new() { HasTextString = button }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.WaitForTimeoutAsync(800);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/learning/classes/{await ClassIdAsync(scene.Page)}/sessions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("list-1", async () =>
        {
            await ShowManyAsync(scene, 1500, RowOf(scene, "Fire Drill, Morning Group"));
            await ShowManyAsync(scene, 3000, RowOf(scene, "Fire Drill, Afternoon Group"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var morning = RowOf(scene, "Fire Drill, Morning Group");
            var afternoon = RowOf(scene, "Fire Drill, Afternoon Group");
            await ShowManyAsync(scene, 2200, morning.Locator(".badge").Filter(new() { HasTextString = "Full" }), afternoon.Locator(".badge").Filter(new() { HasTextString = "Scheduled" }));
            await ShowManyAsync(scene, 2500, afternoon.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }), afternoon.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Roster\s*$") }));
        });

        await scene.StepAsync("list-3", async () =>
        {
            await SubmitAsync(scene, RowOf(scene, "Fire Drill, Afternoon Group").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await SetValueAsync(scene, page.Locator("[name='Meetings[0].Start']"), "15:00");
            await SetValueAsync(scene, page.Locator("[name='Meetings[0].End']"), "17:00");
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task CancelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/learning/classes/{await ClassIdAsync(scene.Page)}/sessions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("cancel-1", async () =>
        {
            var row = RowOf(scene, "Fire Drill, Afternoon Group");
            await scene.ClickAsync(row.Locator("button.actions, .dropdown-toggle").First, pauseAfter: 500);
            await SubmitAsync(scene, row.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Cancel the Session" }).First);
            await HoldAsync(scene, page.Locator(".alert").First, 2500);
        });

        await scene.StepAsync("cancel-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("[name$='Reason'], textarea").First, "The training room is closed for repairs that day.");
            await SubmitAsync(scene, page.Locator("button, input[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel the Session\s*$"), Visible = true }).First);
            await scene.PauseAsync(2500);
        });
    }
}
