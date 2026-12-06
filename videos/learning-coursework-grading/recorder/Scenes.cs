using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Coursework: Grading and Returning Work" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 in the state README.md describes: the hand-ins of Jamie, Sofia and Marcus
/// are in, the sign-off coursework, the workflow and the deployment plan exist. Each clip signs in as the person its
/// shots.md names, before the capture starts.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-submissions", SubmissionsAsync),
        ("04-grade", GradeAsync),
        ("05-return", ReturnAsync),
        ("06-signoff", SignOffAsync),
        ("07-automation", AutomationAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Walk = "Hazard Walk Report";

    private static ILocator Learner(Scene scene, string name) => RowOf(scene, name);

    private static ILocator RowButton(Scene scene, string learner, string text)
        => RowOf(scene, learner).Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    // The radio of one level of one criterion, found by the criterion's title and the level's name.
    private static ILocator Level(Scene scene, string criterion, string level)
        => scene.Page.Locator("fieldset.ocat-wrapper").Filter(new() { HasTextString = criterion }).Last
            .Locator("label").Filter(new() { HasTextString = level }).First;

    private static ILocator CourseworkRow(Scene scene, string title) => RowOf(scene, title);

    // Admin menu to the course, then the edit page of one of its coursework items.
    private static async Task OpenCourseworkAsync(Scene scene, string title)
    {
        var page = scene.Page;
        await OpenAsync(scene, "Learning");
        await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
        await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
        await SubmitAsync(scene, CourseworkRow(scene, title).Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
    }

    private static async Task<string> CourseworkIdAsync(IBrowser browser, string title)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            return await ItemIdAsync(page, "CourseworkLesson", title);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    private static async Task SubmissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sub-1", async () =>
        {
            await OpenCourseworkAsync(scene, Walk);
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a", "Submissions"));
            await HoldAsync(scene, page.Locator("li.list-group-item").Filter(new() { HasTextString = "Jamie Chen" }).First, 600);
            await ShowManyAsync(scene, 4500, RowOf(scene, "Jamie Chen"), RowOf(scene, "Marcus Hill"), RowOf(scene, "Sofia Reyes"));
        });

        await scene.StepAsync("sub-2", async () =>
        {
            foreach (var name in new[] { "Jamie Chen", "Marcus Hill", "Sofia Reyes" })
            {
                await scene.MoveToAsync(RowButton(scene, name, "Grade"));
                await scene.HighlightAsync(RowButton(scene, name, "Grade"), padding: 3);
                await scene.PauseAsync(1200);
                await scene.ClearHighlightsAsync();
            }
        });
    }

    private static async Task GradeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await CourseworkIdAsync(browser, Walk);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "priya.patel", $"/Admin/learning/coursework/{id}/submissions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("g-1", async () =>
        {
            await scene.PauseAsync(800);
            await SubmitAsync(scene, RowButton(scene, "Jamie Chen", "Grade"));
            await HoldAsync(scene, CardOf(scene, "Handed in"), 4500);
        });

        await scene.StepAsync("g-2", async () =>
        {
            await GoToAsync(scene, CardOf(scene, "Grade"));
            await scene.ClickAsync(Level(scene, "Hazards Found", "Excellent"), pauseAfter: 600);
            await scene.ClickAsync(Level(scene, "Actions Proposed", "Good"), pauseAfter: 600);
            await HoldAsync(scene, CardOf(scene, "Grade"), 2500);
        });

        await scene.StepAsync("g-3", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#Feedback"), "All three hazards are clear. Say who should fix the cable and the spill kit.");
            await HoldAsync(scene, page.Locator("#Feedback").Locator("xpath=following-sibling::span[contains(@class,'hint')]"), 1800);
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$"), Visible = true }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("g-4", async () =>
        {
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Back\s*$"), Visible = true }).First);
            await SubmitAsync(scene, RowButton(scene, "Marcus Hill", "Grade"));
            await HoldAsync(scene, CardOf(scene, "Handed in"), 2500);
            await HoldAsync(scene, page.Locator("fieldset.card, .card").Filter(new() { HasTextString = "Handed in late" }).Last, 3000);
            await scene.ClickAsync(Level(scene, "Hazards Found", "Excellent"), pauseAfter: 600);
            await scene.ClickAsync(Level(scene, "Actions Proposed", "Excellent"), pauseAfter: 600);
            await FillTypeAsync(scene, page.Locator("#Feedback"), "Thorough. Hand it in on time next time.");
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$"), Visible = true }).First);
            await HoldAsync(scene, page.GetByText("Raw score").First, 3500);
        });

        await scene.StepAsync("g-5", async () =>
        {
            await scene.OffCameraAsync(async () => await SwitchUserAsync(scene, "jamie.chen", "/learning"), 300);
            await scene.PauseAsync(800);
            await scene.ClickAsync(page.Locator("a:has(.fa-bell), button:has(.fa-bell)").First, pauseAfter: 1800);
            await SubmitAsync(scene, page.Locator("a.notification-link").Filter(new() { HasTextString = "graded" }).First);
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.GetByText("Your work is graded").First, 2200);
            await HoldAsync(scene, page.GetByText("Hazards Found").First, 2500);
            await HoldAsync(scene, page.Locator("h2, h3, h4, strong").Filter(new() { HasTextString = "What You Handed In" }).First, 2000);
        });
    }

    private static async Task ReturnAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await CourseworkIdAsync(browser, Walk);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/learning/coursework/{id}/submissions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ret-1", async () =>
        {
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2500, RowOf(scene, "Jamie Chen"), RowOf(scene, "Marcus Hill"));
            await SubmitAsync(scene, RowButton(scene, "Sofia Reyes", "Grade"));
            await FillTypeAsync(scene, page.Locator("#Feedback"), "Good start. Add what should be done about each hazard, then hand it in again.");
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextString = "Return for Resubmission" }).First);
            await scene.PauseAsync(2200);

            if (!page.Url.EndsWith("/submissions", StringComparison.OrdinalIgnoreCase))
            {
                await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Back\s*$"), Visible = true }).First);
            }

            await HoldAsync(scene, RowOf(scene, "Sofia Reyes"), 2500);
        });

        await scene.StepAsync("ret-2", async () =>
        {
            if (!page.Url.EndsWith("/submissions", StringComparison.OrdinalIgnoreCase))
            {
                await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Back\s*$"), Visible = true }).First);
            }

            await SubmitAsync(scene, RowButton(scene, "Jamie Chen", "View"));
            await HoldAsync(scene, CardOf(scene, "Grade Again"), 2000);
            await scene.ClickAsync(Level(scene, "Actions Proposed", "Excellent"), pauseAfter: 600);
            var why = page.Locator("fieldset, .ocat-wrapper").Filter(new() { HasTextString = "Why grade again" }).Last.Locator("textarea, input[type=text]").First;
            await GoToAsync(scene, why);
            await FillTypeAsync(scene, why, "The actions were on the second page of the file.");
            await HoldAsync(scene, page.GetByText("Needed to change a grade").First, 2000);
        });

        await scene.StepAsync("ret-3", async () =>
        {
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade Again\s*$"), Visible = true }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, CardOf(scene, "Earlier grades"), 5000);
        });
    }

    private static async Task SignOffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("so-1", async () =>
        {
            await OpenCourseworkAsync(scene, "Extinguisher Practical");
            await HoldAsync(scene, GroupOf(page.Locator("#CourseworkPart_SubmissionType")), 2200);
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a", "Submissions"));
            await HoldAsync(scene, page.Locator(".card, fieldset").Filter(new() { HasTextString = "Sign off a learner" }).Last, 3000);
            var holder = page.Locator("#sign-off-enrollment").Locator("xpath=..");
            await scene.ClickAsync(holder.Locator("button.dropdown-toggle"), pauseAfter: 500);
            await scene.ClickAsync(holder.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Daniel Okafor" }).First, pauseAfter: 600);
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextString = "Sign Off" }).First);
        });

        await scene.StepAsync("so-2", async () =>
        {
            await HoldAsync(scene, page.GetByText("A sign-off: the learner hands nothing in").First, 2500);
            var points = CardOf(scene, "Grade").Locator("input[type=number], input[type=text]").First;
            await GoToAsync(scene, points);
            await FillTypeAsync(scene, points, "9");
            await FillTypeAsync(scene, page.Locator("#Feedback"), "Right extinguisher, good stance. Aim lower at the base of the fire.");
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Grade\s*$"), Visible = true }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task AutomationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("wf-1", async () =>
        {
            await OpenAsync(scene, "Design");
            await SubmitAsync(scene, Link(scene, "/Admin/Workflows/Types"));
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextString = "Coursework Follow-Up" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(page.Locator("[data-cy='toolbox-category-Learning']"), pauseAfter: 800);
            await HoldAsync(scene, page.Locator("h4.card-title").Filter(new() { HasTextString = "Coursework Submitted" }).First, 1800);
            await HoldAsync(scene, page.Locator("h4.card-title").Filter(new() { HasTextString = "Coursework Graded" }).First, 1800);
            await scene.ClickAsync(page.Locator("h4.card-title").Filter(new() { HasTextString = "Coursework Graded" }).First, pauseAfter: 1500);
            var field = page.Locator("select").Filter(new() { HasText = Walk }).First;
            await GoToAsync(scene, field);
            await scene.ClickAsync(field.Locator("xpath=..").Locator("button.dropdown-toggle"), pauseAfter: 1500);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Exactly(page.Locator("body"), "button", "Apply"), pauseAfter: 800);
            await scene.ClickAsync(page.Locator("h4.card-title").Filter(new() { HasTextString = "Return Coursework For Resubmission" }).First, pauseAfter: 1500);
            var feedback = page.Locator("textarea").Last;
            await GoToAsync(scene, feedback);
            await FillTypeAsync(scene, feedback, "Please add the missing section and hand it in again.");
            await HoldAsync(scene, page.Locator("label").Filter(new() { HasTextString = "Feedback" }).First, 2500);
        });

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.OffCameraAsync(async () => await page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await OpenAsync(scene, "Tools", "Deployments");
            await SubmitAsync(scene, Link(scene, "/Admin/DeploymentPlan/Index"));
            await SubmitAsync(scene, page.Locator("a").Filter(new() { HasTextString = "Learner Records" }).First);
            await scene.ClickAsync(Exactly(page.Locator("body"), "a, button", "Add Step"), pauseAfter: 600);
            await FillTypeAsync(scene, page.GetByPlaceholder("Filter"), "coursework");
            var step = page.Locator(".card").Filter(new() { HasTextString = "Learning coursework submissions" }).Last;
            await HoldAsync(scene, step, 2200);
            await SubmitAsync(scene, step.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            var select = page.Locator("select").Filter(new() { HasTextString = "Every coursework item" }).First;
            await GoToAsync(scene, select);
            await HoldAsync(scene, GroupOf(select), 2200);
            await scene.SelectAsync(select, "Every coursework item");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rep-1", async () =>
        {
            await page.Keyboard.PressAsync("Escape");
            await scene.OffCameraAsync(async () => await page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await OpenAsync(scene, "Reports");
            await SubmitAsync(scene, Link(scene, "/Admin/reports/designs"));
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a", "New Report"));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Exactly(page.Locator("body"), "button, a", "Add data set"), pauseAfter: 1500);
            var source = page.GetByText("Learning coursework").First;
            await HoldAsync(scene, source, 2500);
            await scene.ClickAsync(source, pauseAfter: 2200);
            await scene.ClickAsync(page.Locator(".modal.show").Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$"), Visible = true }).First, pauseAfter: 3500);
            await HoldAsync(scene, page.Locator("text=Late penalty").First, 1500);
            await scene.PauseAsync(2500);
        });
    }
}
