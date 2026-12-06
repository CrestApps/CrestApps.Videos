using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning reports, bulk enrollment and export" video. The site is the Learning batch site at its
/// "seeded" snapshot (see README.md) with Reports, Report Builder, Data Pipelines and Deployment turned on, the
/// pipeline "Enroll learners in First Aid" up to its source step, and the empty deployment plan "Learner records".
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
        ("03-completion", CompletionAsync),
        ("04-inactive", InactiveAsync),
        ("05-builder", BuilderAsync),
        ("06-pipeline", PipelineAsync),
        ("07-export", ExportAsync),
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

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    // Opens the page before the capture starts, signed in as admin by the setup.
    private static async Task<Scene> StartAtAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(path);
        return scene;
    }

    // ----- The report pages -----

    private static ILocator Section(Scene scene, int index) => scene.Page.Locator("section.report-section").Nth(index);

    private static ILocator ShowButton(Scene scene) => scene.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true });

    // ----- 03-completion -----

    private static async Task CompletionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cc-1", async () =>
        {
            await ClickMenuAsync(scene, ["Reports", "Operations"], "Course completion");
            await ShowAsync(scene, scene.Page.Locator(".card-header").First, 700);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Last 30 Days')").First, pauseAfter: 200);
            await scene.ClickAsync(scene.Page.Locator("label:has-text('Last 90 Days')").First, pauseAfter: 200);
            await SubmitAsync(scene, ShowButton(scene));
        });

        await scene.StepAsync("cc-2", async () =>
        {
            var tiles = Section(scene, 0).Locator(".card");

            for (var i = 0; i < 4; i++)
            {
                await ShowAsync(scene, tiles.Nth(i), 700);
            }
        });

        await scene.StepAsync("cc-3", async () =>
        {
            var table = Section(scene, 1);
            await ShowAsync(scene, table.Locator("thead tr").First, 2800);
            await ShowAsync(scene, table.Locator("tbody tr").First, 1100);
            await ShowAsync(scene, table.Locator("tbody tr").Nth(1), 1100);
            await ShowAsync(scene, table.Locator("tbody tr").Nth(2), 1100);
            await ShowAsync(scene, table.Locator("tr.table-primary"), 2000);
        });

        await scene.StepAsync("cc-4", async () =>
        {
            var export = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Export CSV" });
            await scene.MoveToAsync(export);
            await ShowAsync(scene, export, 4000);
        });
    }

    // ----- 04-inactive -----

    private static async Task InactiveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Reports/view/learning-course-completion");
        await scene.StartCaptureAsync();

        await scene.StepAsync("in-1", async () =>
        {
            await ClickMenuAsync(scene, ["Reports", "Operations"], "Inactive learners");
            await ShowAsync(scene, Section(scene, 0), 1800);
            await ShowAsync(scene, Section(scene, 1).Locator("thead tr").First, 4500);
        });

        await scene.StepAsync("in-2", async () =>
        {
            await ClickMenuAsync(scene, ["Reports", "Compliance & Audit"], "Learner transcript");
            await SubmitAsync(scene, ShowButton(scene));
            await ShowAsync(scene, Section(scene, 0), 1200);
            await ShowAsync(scene, Section(scene, 1).Locator("tbody tr").First, 1500);
        });

        await scene.StepAsync("in-3", async () =>
        {
            var learner = scene.Page.Locator("#ReportFilter_Learner");
            await ShowAsync(scene, learner, 500);
            await scene.TypeAsync(learner, "jamie.chen", 40);
            await SubmitAsync(scene, ShowButton(scene));
            await scene.PauseAsync(700);
            await scene.ClickAsync(learner, pauseAfter: 100);
            await learner.FillAsync("sofia.reyes");
            await SubmitAsync(scene, ShowButton(scene));
            await ShowAsync(scene, Section(scene, 1).Locator("tbody tr").First, 1200);
        });
    }

    // ----- 05-builder -----

    private static ILocator Dialog(Scene scene) => scene.Page.Locator(".modal.show");

    private static async Task OpenDataSetsAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button:has-text('Add data set')").First, pauseAfter: 400);
        await Dialog(scene).Locator(".card").First.WaitForAsync();
        await scene.ClickAsync(Dialog(scene).Locator("button.nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Learning") }).First, pauseAfter: 400);
    }

    private static async Task BuilderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/reports/builder/create");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rb-1", async () =>
        {
            await OpenDataSetsAsync(scene);
            var cards = Dialog(scene).Locator(".card");

            for (var i = 0; i < 4; i++)
            {
                await ShowAsync(scene, cards.Nth(i), 1300);
            }
        });

        await scene.StepAsync("rb-2", async () =>
        {
            await scene.ClickAsync(Dialog(scene).Locator(".card").Filter(new() { HasTextString = "Enrollments" }).GetByRole(AriaRole.Button, new() { Name = "Add" }), pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.Locator(".report-designer-dataset").First.WaitForAsync(), 200);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-dataset").First, 2500);
            await scene.MoveToAsync(scene.Page.Locator(".report-designer-dataset").First, 0, 120);
            await scene.ScrollAsync(0, 260);
            await scene.PauseAsync(1500);
            await OpenDataSetsAsync(scene);
            await ShowAsync(scene, Dialog(scene).Locator(".card").Filter(new() { HasTextString = "Course item progress" }).First, 3500);
        });
    }

    // ----- 06-pipeline -----

    private static ILocator Node(Scene scene, string text) => scene.Page.Locator(".dpd-node").Filter(new() { HasTextString = text }).First;

    private static async Task PipelineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/DataPipelines");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bulk-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a:has-text('Enroll learners in First Aid')").First);
            await scene.OffCameraAsync(async () =>
            {
                // Move the diagram so the new step does not land on the source.
                await scene.Page.Locator(".dpd-node").First.WaitForAsync();
                await Task.Delay(800);
                await scene.Page.Mouse.MoveAsync(900, 700);
                await scene.Page.Mouse.DownAsync();
                await scene.Page.Mouse.MoveAsync(800, 560, new() { Steps = 10 });
                await scene.Page.Mouse.UpAsync();
                await Task.Delay(500);
            }, 100);
            var card = scene.Page.Locator("[data-cy=toolbox-step-LearningEnrollLearners]");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await ShowAsync(scene, card, 800);
            await scene.ClickAsync(card, pauseAfter: 900);
            var source = scene.Page.Locator(".dpd-node").First.Locator(".dpd-port-dot").First;
            var target = await scene.Page.Locator(".dpd-node").Nth(1).Locator(".dpd-port.is-input .dpd-port-dot").BoundingBoxAsync();
            await scene.DragAsync(source, target.X + (target.Width / 2), target.Y + (target.Height / 2));
            await scene.ClickAsync(scene.Page.Locator(".dpd-step-panel button[aria-label*='lose']").First, pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("button[title*='Fit']").First.ClickAsync();
                await Task.Delay(800);
            }, 100);
        });

        await scene.StepAsync("bulk-2", async () =>
        {
            await scene.ClickAsync(Node(scene, "Enroll learners").Locator(".dpd-node-edit"), pauseAfter: 400);
            await scene.OffCameraAsync(async () =>
            {
                var edge = scene.Page.Locator(".dpd-step-panel-resizer");
                await edge.WaitForAsync();
                var box = await edge.BoundingBoxAsync();
                var x = (float)(box.X + (box.Width / 2));
                await scene.Page.Mouse.MoveAsync(x, (float)box.Y + 3);
                await scene.Page.Mouse.DownAsync();
                await scene.Page.Mouse.MoveAsync(x, 200, new() { Steps = 8 });
                await scene.Page.Mouse.UpAsync();
                await Task.Delay(500);
            }, 100);
            var userField = scene.Page.Locator("#DataPipelineStep_UserIdField");
            await scene.ClickAsync(userField, pauseAfter: 100);
            await userField.FillAsync("UserId");
            await scene.PauseAsync(900);
            await scene.SelectAsync(scene.Page.Locator("#DataPipelineStep_CourseId"), "First Aid Refresher", 900);
            await ShowAsync(scene, scene.Page.Locator("label[for=DataPipelineStep_CourseIdField]"), 1200);
        });

        await scene.StepAsync("bulk-3", async () =>
        {
            await scene.MoveToAsync(scene.Page.Locator(".dpd-step-panel").First, 0, 60);
            await scene.ScrollAsync(0, 330);
            await ShowAsync(scene, scene.Page.Locator("label[for=DataPipelineStep_DueField]"), 900);
            await ShowAsync(scene, scene.Page.Locator("label[for=DataPipelineStep_AccessEndsField]"), 900);
            await ShowAsync(scene, scene.Page.Locator("label[for=DataPipelineStep_IgnorePrerequisites]"), 1500);
            await ShowAsync(scene, scene.Page.GetByText("Rows that cannot be enrolled go to the Rejected output").First, 1800);
            await scene.ClickAsync(scene.Page.Locator(".dpd-step-panel button:has-text('Apply')").Last, pauseAfter: 400);
        });

        await scene.StepAsync("bulk-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First, pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Version 2").First.WaitForAsync(), 200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Run", Exact = true }).First, pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Enrolled 4 learners; rejected 0 rows.").First.WaitForAsync(new() { Timeout = 90000 }), 200);
            await ShowAsync(scene, scene.Page.GetByText("Enrolled 4 learners; rejected 0 rows.").First, 2200);
            await scene.ClickAsync(scene.Page.Locator(".dpd-step-panel button[aria-label*='lose']").First, pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("button[title*='Fit']").First.ClickAsync();
                await Task.Delay(800);
            }, 100);
            await ShowAsync(scene, Node(scene, "Enroll learners").Locator(".dpd-node-ports.is-outputs"), 1800);
        });

        await scene.StepAsync("bulk-5", async () =>
        {
            await ClickMenuAsync(scene, ["Learning"], "Enrollments");
            await ShowAsync(scene, Row(scene, "E000008"), 900);
            await scene.ClickAsync(Row(scene, "E000008").GetByRole(AriaRole.Link, new() { Name = "Open" }), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Access grants").First.WaitForAsync(), 200);
            await CenterAsync(scene, Card(scene, "Access grants"));
            await ShowAsync(scene, Card(scene, "Access grants"), 900);
        });
    }

    // ----- 07-export -----

    private static async Task ExportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // The plan's page is found before the capture starts.
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index");
        var planPath = await scene.Page.Locator("a:has-text('Learner records')").First.GetAttributeAsync("href");
        await scene.OpenAsync(planPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("exp-1", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }), pauseAfter: 400);
            var filter = scene.Page.Locator(".modal.show input[placeholder=Filter]");
            await scene.TypeAsync(filter, "Learning", 45);
            await scene.PauseAsync(300);
            await SubmitAsync(scene, scene.Page.Locator(".modal.show a:visible").Filter(new() { HasTextString = "Add" }).First);
            await scene.SelectAsync(scene.Page.Locator("#LearningEnrollmentsDeploymentStep_CourseId"), "Workplace Safety Basics", 500);
            await ShowAsync(scene, scene.Page.Locator("#LearningEnrollmentsDeploymentStep_From"), 600);
            await ShowAsync(scene, scene.Page.Locator("#LearningEnrollmentsDeploymentStep_To"), 600);
            await ShowAsync(scene, scene.Page.GetByText("In your time zone. Leave both empty for every enrollment.").First, 1200);
        });

        await scene.StepAsync("exp-2", async () =>
        {
            // The box is ticked when the form opens.
            await ShowAsync(scene, scene.Page.Locator("label[for=LearningEnrollmentsDeploymentStep_IncludeProgress]"), 1500);
            await ShowAsync(scene, scene.Page.GetByText("Exports enrollments with their progress, naming people by user name.").First, 3500);
            await SubmitAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }));
        });

        await scene.StepAsync("exp-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Learning enrollments (learner records)").First, 1800);
            var execute = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Execute" });
            await scene.MoveToAsync(execute);
            await ShowAsync(scene, execute, 2500);
        });
    }
}
