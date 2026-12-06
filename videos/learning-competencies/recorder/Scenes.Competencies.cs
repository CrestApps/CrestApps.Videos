using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The file the import clip uploads: it lives outside the workspace, next to the lane's assets.
    private const string FrameworkFile = "C:/cavideo/r4/L2/assets/customer-service-framework.csv";

    private static ILocator Publish(Scene scene) => scene.Page.Locator("button[name='submit.Publish']").First;

    // Publishing a course takes a while on this site: the click is shown, the wait is not.
    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAsync(Publish(scene), pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Edit"), new() { Timeout = 90000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        });
    }

    // The Competencies card of a course or a learning path editor.
    private static ILocator CompetenciesCard(Scene scene)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("select[id*='CompetenciesPart_SkillIds']") }).Last;

    private static ILocator LevelSelect(Scene scene) => scene.Page.Locator("select[id*='CompetenciesPart_Proficiency']").First;

    private static async Task OpenListedItemAsync(Scene scene, string title)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, title).Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
        await scene.PauseAsync(900);
    }

    private static async Task PickCompetencyAsync(Scene scene, string option, string search = null)
    {
        var host = PickerHost(scene, "CompetenciesPart_SkillIds");
        var box = host.Locator(".bs-searchbox input").First;
        if (!string.IsNullOrEmpty(search))
        {
            await scene.TypeAsync(box, search, delay: 110);
            await scene.PauseAsync(500);
        }

        var entry = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await scene.ClickAsync(entry, pauseAfter: 700);

        if (!string.IsNullOrEmpty(search))
        {
            await box.FillAsync("");
            await scene.PauseAsync(500);
        }
    }

    // ----- 03-frameworks -----

    private static async Task FrameworksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("skill-1", async () =>
        {
            await MenuAsync(scene, "Content", "Skills");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".list-group, table").First, 2600);
            var add = scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Add Skill\\s*$") }).First;
            await scene.HighlightAsync(add);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(add);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("skill-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "Name"), "Hazard Reporting", delay: 60);
            await scene.TypeAsync(Id(scene, "Category"), "Warehouse Safety", delay: 50);
            await scene.TypeAsync(Id(scene, "Description"), "Spots a hazard and reports it the same day.", delay: 35);
            await ShowAsync(scene, Id(scene, "Enabled"), 1300);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type='submit']").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("skill-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Import\\s*$") }).Filter(new() { Has = scene.Page.Locator("xpath=self::*[contains(@href,'/Admin/import/contents')]") }).First);
            await scene.PauseAsync(1200);
            var table = scene.Page.Locator("table.table").First;
            await ToLocatorAsync(scene, table);
            foreach (var column in new[] { "Name", "Category", "Description", "Enabled" })
            {
                await ShowAsync(scene, table.Locator("tbody tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + column + "\\b") }).First, 1900);
            }
        });

        await scene.StepAsync("skill-4", async () =>
        {
            await ToLocatorAsync(scene, Id(scene, "ImportContent_File"));
            await Id(scene, "ImportContent_File").SetInputFilesAsync(FrameworkFile);
            await ShowAsync(scene, Id(scene, "ImportContent_File"), 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Upload\\s*$") }).First);
            await scene.PauseAsync(1500);

            // The import runs in the background: wait for it off camera, then show the list.
            await scene.OffCameraAsync(async () =>
            {
                for (var i = 0; i < 40; i++)
                {
                    await scene.Page.GotoAsync(BaseUrl + "/Admin/skills", new() { WaitUntil = WaitUntilState.NetworkIdle });
                    if (await scene.Page.GetByText("Handling Complaints").CountAsync() > 0)
                    {
                        break;
                    }

                    await Task.Delay(3000);
                }
            });
            await ShowAsync(scene, scene.Page.Locator(".list-group, table").First, 3500);
        });
    }

    // ----- 04-course -----

    private static async Task CourseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("crs-1", async () =>
        {
            await MenuAsync(scene, "Learning", "Courses");
            await scene.PauseAsync(600);
            await OpenListedItemAsync(scene, "Workplace Safety Basics");
            await ToLocatorAsync(scene, CompetenciesCard(scene));
            var host = PickerHost(scene, "CompetenciesPart_SkillIds");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await PickCompetencyAsync(scene, "Hazard Reporting", "haz");
            await PickCompetencyAsync(scene, "Safe Lifting");
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, host, 1500);
        });

        await scene.StepAsync("crs-2", async () =>
        {
            var level = LevelSelect(scene);
            await ToLocatorAsync(scene, level);
            await scene.ClickAsync(level, pauseAfter: 2600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await level.SelectOptionAsync(new SelectOptionValue { Label = "2 - Basic" });
            await scene.PauseAsync(700);
            await ShowAsync(scene, Row(scene, (await level.GetAttributeAsync("id"))!).Locator(".hint").First, 3200);
        });

        await scene.StepAsync("crs-3", async () =>
        {
            await ShowAsync(scene, Row(scene, (await scene.Page.Locator("select[id*='CompetenciesPart_SkillIds']").First.GetAttributeAsync("id"))!).Locator(".hint").First, 4200);
            await PublishAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("crs-4", async () =>
        {
            await scene.NavigateAsync("/courses/workplace-safety-basics");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("Grants the competencies").First, 3000);
        });
    }

    // ----- 05-path -----

    private static async Task PathAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("path-1", async () =>
        {
            await MenuAsync(scene, "Content", "Content Items");
            await scene.PauseAsync(800);
            await OpenListedItemAsync(scene, "Warehouse Onboarding");
            await ToLocatorAsync(scene, CompetenciesCard(scene));
            var host = PickerHost(scene, "CompetenciesPart_SkillIds");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await PickCompetencyAsync(scene, "Forklift Driving");
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, CompetenciesCard(scene), 2400);
        });

        await scene.StepAsync("path-2", async () =>
        {
            var level = LevelSelect(scene);
            await scene.ClickAsync(level, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await level.SelectOptionAsync(new SelectOptionValue { Label = "3 - Competent" });
            await ShowAsync(scene, level, 1500);
            await PublishAsync(scene);
            await scene.PauseAsync(1200);
            await scene.NavigateAsync("/Contents/ContentItems/46z9ys7fz3vd9zz160trkn8qx7");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("Grants the competencies").First, 3000);
        });
    }

    // ----- 06-learner -----

    private static async Task LearnerCompetenciesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(BaseUrl + "/learning", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Workplace Safety Basics").First, 1800);
            await scene.NavigateAsync("/learning/competencies");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Warehouse Safety").First, 1500);
            await ShowAsync(scene, scene.Page.Locator(".list-group-item, li, tr").Filter(new() { HasTextString = "Safe Lifting" }).Last, 2200);
            await ShowAsync(scene, scene.Page.Locator(".list-group-item, li, tr").Filter(new() { HasTextString = "Hazard Reporting" }).Last, 2200);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "sofia.reyes");
                await scene.Page.GotoAsync(BaseUrl + "/learning/competencies", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });
            await ShowAsync(scene, scene.Page.Locator(".list-group-item, li, tr").Filter(new() { HasTextString = "Safe Lifting" }).Last, 3000);
        });
    }

    // ----- 07-report -----

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await MenuAsync(scene, "Reports", "Operations", "Skill holders");
            await scene.PauseAsync(1200);
            var category = scene.Page.Locator("select[name='ReportFilter.Category']");
            await scene.ClickAsync(category, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await category.SelectOptionAsync(new SelectOptionValue { Label = "Warehouse Safety" });
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Show\\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            var metrics = scene.Page.Locator(".card.h-100");
            var count = await metrics.CountAsync();
            for (var i = 0; i < count; i++)
            {
                await ShowAsync(scene, metrics.Nth(i), 1700);
            }
        });

        await scene.StepAsync("rep-3", async () =>
        {
            var table = scene.Page.Locator("table").First;
            await ToLocatorAsync(scene, table);
            await ShowAsync(scene, table, 3200);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            var table = scene.Page.Locator("table").Nth(1);
            await ToLocatorAsync(scene, table);
            await ShowAsync(scene, table.Locator("tbody tr").Filter(new() { HasTextString = "jamie.chen" }).First, 2400);
            await ShowAsync(scene, table.Locator("tbody tr").Filter(new() { HasTextString = "sofia.reyes" }).First, 2400);
            await ShowAsync(scene, table, 2200);
        });
    }
}
