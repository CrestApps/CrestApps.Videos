using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning Coursework: Work Learners Hand In" video, one method per "clip" of storyboard.json.
/// The site is the Learning site of batch 2-13 in the state the class videos leave (README.md). The rubric, the
/// coursework and Jamie's hand-in are made on camera. The editor of the coursework is one long form: each clip
/// opens it again and fills what the earlier clips filled, off camera, before it starts to record.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-rubric", RubricAsync),
        ("04-coursework", CourseworkAsync),
        ("05-rules", RulesAsync),
        ("06-grading", GradingAsync),
        ("07-handin", HandInAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string Walk = "Hazard Walk Report";

    private const string Instructions = "Walk through your work area and write up the hazards you find. Say where each one is and what should be done about it. Add photos if you have them.";

    private static string DueText(int dayOffset = 7) => DateTime.Today.AddDays(dayOffset).ToString("yyyy-MM-dd") + "T17:00";

    // The hand-in file, a one-page PDF written when the clip needs it.
    private static string PdfPath()
    {
        var path = Path.Combine(Path.GetTempPath(), "hazard-walk-photos.pdf");

        if (!File.Exists(path))
        {
            File.WriteAllText(path, "%PDF-1.4\n1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n4 0 obj\n<< /Length 53 >>\nstream\nBT /F1 24 Tf 72 700 Td (Hazard walk, Building 2) Tj ET\nendstream\nendobj\n5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n");
        }

        return path;
    }

    private static ILocator Editor(Scene scene) => scene.Page.Locator(".trumbowyg-editor, .ProseMirror, div[contenteditable='true']").First;

    private static async Task<string> CourseworkCreateUrlAsync(IPage page)
    {
        var id = await CourseIdAsync(page);
        return $"/Admin/Contents/ContentTypes/CourseworkLesson/Create?ListPart.ContainerId={id}&ListPart.ContainerContentType=Course&ListPart.ContentType=CourseworkLesson&ListPart.EnableOrdering=False&returnUrl=%2FAdmin%2FContents%2FContentItems%2F{id}%2FDisplay";
    }

    // Opens a new coursework and fills it as far as the earlier clips did (level 1 = title and instructions, 2 = due date,
    // 3 = hand-in type and resubmission, 4 = late work and files, 5 = grading).
    private static async Task PrefillCourseworkAsync(Scene scene, int level)
    {
        var page = scene.Page;
        await GoAsync(page, await CourseworkCreateUrlAsync(page));
        await page.Locator("#TitlePart_Title").FillAsync(Walk);
        await Editor(scene).ClickAsync();
        await page.Keyboard.TypeAsync(Instructions);

        if (level >= 2)
        {
            await page.Locator("#CourseworkPart_Due").FillAsync(DueText());
        }

        if (level >= 3)
        {
            await page.Locator("#CourseworkPart_AllowResubmission").CheckAsync();
        }

        if (level >= 4)
        {
            await page.Locator("#CourseworkPart_LatePenaltyPercentPerDay").FillAsync("10");
            await page.Locator("#CourseworkPart_MaxLatePenaltyPercent").FillAsync("50");
            await page.Locator("#CourseworkPart_CloseAfterDays").FillAsync("7");
            await page.Locator("#CourseworkPart_AllowedExtensions").FillAsync(".pdf, .docx, .jpg");
            await page.Locator("#CourseworkPart_MaxFileSizeMb").FillAsync("10");
            await page.Locator("#CourseworkPart_MaxFiles").FillAsync("3");
        }

        if (level >= 5)
        {
            await page.Locator("#CourseworkPart_RubricId").SelectOptionAsync(new SelectOptionValue { Label = "Report Rubric" });
        }

        await page.EvaluateAsync("() => window.scrollTo(0, 0)");
    }

    private static async Task RubricAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        ILocator Criterion(int i) => page.Locator("[data-rubric-criterion]").Nth(i);

        await scene.StepAsync("rub-1", async () =>
        {
            await OpenAsync(scene, "Content");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems"));
            await scene.ClickAsync(page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*New\s*$"), Visible = true }).First, pauseAfter: 600);
            await SubmitAsync(scene, page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Rubric\s*$") }).First);
            await FillTypeAsync(scene, page.Locator("#TitlePart_Title"), "Report Rubric");
        });

        await scene.StepAsync("rub-2", async () =>
        {
            await GoToAsync(scene, Criterion(0));
            await FillTypeAsync(scene, Criterion(0).Locator("input[name$='.Title']").First, "Hazards Found");
            await FillTypeAsync(scene, Criterion(0).Locator("textarea").First, "Names at least three hazards, with where each one is.");
            await HoldAsync(scene, page.Locator("span.hint").Filter(new() { HasTextString = "The grader picks one level" }).First, 2000);
        });

        await scene.StepAsync("rub-3", async () =>
        {
            async Task Level(int criterion, int level, string name, string points)
            {
                var row = Criterion(criterion).Locator("[data-rubric-level]").Nth(level);
                await FillTypeAsync(scene, row.Locator("input[type=text]").First, name);
                await FillTypeAsync(scene, row.Locator("input[type=number]").First, points);
            }

            await Level(0, 0, "Excellent", "4");
            await scene.ClickAsync(Criterion(0).Locator("[data-rubric-add-level]"), pauseAfter: 500);
            await Level(0, 1, "Good", "2");
            await scene.ClickAsync(Criterion(0).Locator("[data-rubric-add-level]"), pauseAfter: 500);
            await Level(0, 2, "Missing", "0");
            await scene.MoveToAsync(Criterion(0).Locator("[data-rubric-remove-level]").First);
            await HoldAsync(scene, Criterion(0).Locator("[data-rubric-remove-level]").First, 1500, "Remove the Level");
        });

        await scene.StepAsync("rub-4", async () =>
        {
            await scene.ClickAsync(page.Locator("[data-rubric-add-criterion]"), pauseAfter: 600);
            await GoToAsync(scene, Criterion(1));
            await FillTypeAsync(scene, Criterion(1).Locator("input[name$='.Title']").First, "Actions Proposed");
            await FillTypeAsync(scene, Criterion(1).Locator("textarea").First, "Says what to do about each hazard, and who should do it.");
            var levels = new[] { ("Excellent", "4"), ("Good", "2"), ("Missing", "0") };

            for (var i = 0; i < levels.Length; i++)
            {
                if (i > 0)
                {
                    await scene.ClickAsync(Criterion(1).Locator("[data-rubric-add-level]"), pauseAfter: 400);
                }

                var row = Criterion(1).Locator("[data-rubric-level]").Nth(i);
                await FillTypeAsync(scene, row.Locator("input[type=text]").First, levels[i].Item1);
                await FillTypeAsync(scene, row.Locator("input[type=number]").First, levels[i].Item2);
            }

            await HoldAsync(scene, Criterion(1).Locator("[data-rubric-remove-criterion]"), 1500, "Remove the Criterion");
            await SubmitAsync(scene, PublishButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task CourseworkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("cw-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await SubmitAsync(scene, Link(scene, "/Admin/Contents/ContentItems/Course"));
            await SubmitAsync(scene, page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First);
            await scene.ClickAsync(page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*New\s*$"), Visible = true }).First, pauseAfter: 500);
            await SubmitAsync(scene, page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Coursework\s*$") }).First);
            await FillTypeAsync(scene, page.Locator("#TitlePart_Title"), Walk);
            await scene.ClickAsync(Editor(scene), pauseAfter: 300);
            await scene.Page.Keyboard.TypeAsync(Instructions, new() { Delay = 25 });
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.Locator(".hint, p, span").Filter(new() { HasTextString = "Save the coursework first" }).First, 1800);
        });

        await scene.StepAsync("cw-2", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_Due"));
            await SetValueAsync(scene, page.Locator("#CourseworkPart_Due"), DueText());
            await HoldAsync(scene, GroupOf(page.Locator("#CourseworkPart_Due")), 2000);
        });

        await scene.StepAsync("cw-3", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_SubmissionType"));
            await scene.HighlightAsync(page.Locator("#CourseworkPart_SubmissionType"), "Text or files, Text only, Files only, Nothing");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cw-4", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_AllowResubmission"));
            await scene.ClickAsync(page.Locator("#CourseworkPart_AllowResubmission"), pauseAfter: 400);
            await HoldAsync(scene, GroupOf(page.Locator("#CourseworkPart_AllowResubmission")), 2500);
        });
    }

    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await PrefillCourseworkAsync(scene, 3);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("late-1", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_LatePenaltyPercentPerDay"));
            await HoldAsync(scene, CardOf(scene, "Late work").Locator("span.hint, .hint").First, 2200);
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_LatePenaltyPercentPerDay"), "10");
            await HoldAsync(scene, GroupOf(page.Locator("#CourseworkPart_LatePenaltyPercentPerDay")), 1500);
        });

        await scene.StepAsync("late-2", async () =>
        {
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_MaxLatePenaltyPercent"), "50");
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_CloseAfterDays"), "7");
            await HoldAsync(scene, GroupOf(page.Locator("#CourseworkPart_CloseAfterDays")), 2500);
        });

        await scene.StepAsync("file-1", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_AllowedExtensions"));
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_AllowedExtensions"), ".pdf, .docx, .jpg");
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_MaxFileSizeMb"), "10");
            await FillTypeAsync(scene, page.Locator("#CourseworkPart_MaxFiles"), "3");
            await ShowManyAsync(scene, 3000, GroupOf(page.Locator("#CourseworkPart_AllowedExtensions")), GroupOf(page.Locator("#CourseworkPart_MaxFileSizeMb")), GroupOf(page.Locator("#CourseworkPart_MaxFiles")));
        });
    }

    private static async Task GradingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await PrefillCourseworkAsync(scene, 4);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("grade-1", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseworkPart_RubricId"));
            await scene.SelectAsync(page.Locator("#CourseworkPart_RubricId"), "Report Rubric");
            await ShowManyAsync(scene, 3000, GroupOf(page.Locator("#CourseworkPart_RubricId")), GroupOf(page.Locator("#CourseworkPart_MaxPoints")));
        });

        await scene.StepAsync("grade-2", async () =>
        {
            await GoToAsync(scene, page.Locator("#CourseItemPart_CompletionMode"));
            await ShowManyAsync(scene, 2500, GroupOf(page.Locator("#CourseItemPart_CompletionMode")), GroupOf(page.Locator("#CourseItemPart_Gradable")));
            await SubmitAsync(scene, PublishButton(scene));
            await scene.PauseAsync(1500);
        });

        // Off camera: the coursework is in the course outline, so the learners see it.
        await PlaceInOutlineAsync(browser, Walk, "On the Floor");
    }

    private static async Task HandInAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SwitchUserAsync(scene, "jamie.chen", "/learning");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("hand-1", async () =>
        {
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = "Workplace Safety Basics", Visible = true }).First);
            await scene.PauseAsync(800);
            await SubmitAsync(scene, page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Walk, Visible = true }).First);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("ul").Filter(new() { HasTextString = "Due" }).First, 3500);
        });

        await scene.StepAsync("hand-2", async () =>
        {
            await GoToAsync(scene, page.Locator("textarea[name='text']"));
            await FillTypeAsync(scene, page.Locator("textarea[name='text']"), "Three hazards in Building 2: a blocked fire exit by dock 4, a frayed cable at the packing bench, and a spill kit that is empty. Facilities should clear the exit today.");
            await page.Locator("input[type=file][name='files']").SetInputFilesAsync(PdfPath());
            await scene.PauseAsync(1200);
            await SubmitSameAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Hand In\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("hand-3", async () =>
        {
            await HoldAsync(scene, page.Locator(".alert").Filter(new() { HasTextString = "handed in" }).First, 2200);
            await HoldAsync(scene, page.Locator("h2").Filter(new() { HasTextString = "What You Handed In" }).First, 2500);
            await HoldAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Hand In Again\s*$") }).First, 2200);
        });

        await scene.StepAsync("hand-4", async () =>
        {
            // Off camera: the due date moves to yesterday, and Daniel opens the item.
            var admin = await AdminPageAsync(browser);
            await GoAsync(admin, $"/Admin/Contents/ContentItems/{await CourseIdAsync(admin)}/Display");
            var href = await admin.Locator("li.list-group-item").Filter(new() { HasTextString = Walk }).First.Locator("a[href*='/Edit']").First.GetAttributeAsync("href");
            await GoAsync(admin, href);
            await admin.Locator("#CourseworkPart_Due").FillAsync(DueText(-1));
            await admin.Locator("button[name='submit.Publish']:visible").First.ClickAsync();
            await admin.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await admin.Context.CloseAsync();
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, "daniel.okafor", "/courses/workplace-safety-basics");
                await page.Locator("a:not(.notification-link)").Filter(new() { HasTextString = Walk, Visible = true }).First.ClickAsync();
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.Locator("ul").Filter(new() { HasTextString = "Due" }).First, 2500);
            await HoldAsync(scene, page.GetByText("The due date has passed").First, 3000);
        });
    }
}
