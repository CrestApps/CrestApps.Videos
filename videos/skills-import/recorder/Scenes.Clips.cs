using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The CSV files are kept outside the package: the browser's file dialog is never shown.
    private const string Files = "C:/cavideo/r4/L4/files/";

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Requirement(Scene scene, string text)
        => scene.Page.Locator("main li").Filter(new() { HasTextString = text }).First;

    private static ILocator ColumnRow(Scene scene, string name)
        => scene.Page.Locator("main tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + name + "\\s") }).First;

    private static async Task ChooseFileAsync(Scene scene, string file)
    {
        var input = scene.Page.Locator("#ImportContent_File");
        await input.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(input);
        await scene.PauseAsync(300);
        var chooser = await scene.Page.RunAndWaitForFileChooserAsync(() => input.ClickAsync());
        await chooser.SetFilesAsync(Files + file);
        await scene.PauseAsync(900);
        await scene.HighlightAsync(scene.Page.Locator("main form").Filter(new() { Has = input }).First, padding: 4);
        await scene.PauseAsync(2200);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator UploadButton(Scene scene) => scene.Page.Locator("main button").Filter(new() { HasTextRegex = Exact("Upload") }).First;

    // After Upload the site goes to the Bulk Import list; the import runs in the background, so the wait is cut out.
    private static async Task UploadAndWaitAsync(Scene scene, string expected)
    {
        await scene.ClickAsync(UploadButton(scene), pauseAfter: 600);
        await scene.Page.WaitForURLAsync("**/content-transfer-entries*", new() { Timeout = 60000 });
        await scene.PauseAsync(2500);

        await scene.OffCameraAsync(async () =>
        {
            for (var i = 0; i < 40; i++)
            {
                await scene.Page.ReloadAsync();
                var text = await scene.Page.Locator("main").InnerTextAsync();

                if (text.Contains(expected))
                {
                    break;
                }

                await Task.Delay(5000);
            }
        });
    }

    private static async Task OpenImportFromSkillsAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Skills", "Content");
        await scene.PauseAsync(1500);
        await ClickCutAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = Exact("Import") }).First);
        await scene.PauseAsync(1200);
    }

    // ---- 03-page ----------------------------------------------------------------------------------------------

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4500, ListRow(scene, "Spanish"), ListRow(scene, "Boiler servicing"), ListRow(scene, "Forklift driving"));
            await ClickCutAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = Exact("Import") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await ScrollByAsync(scene, 380);
            await ShowManyAsync(scene, 3500, Requirement(scene, "enabled formats"), Requirement(scene, "very first row"), Requirement(scene, "order of the columns"));
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await ShowManyAsync(scene, 3500, scene.Page.GetByText("Download template (CSV)").First);
        });

        await scene.StepAsync("imp-4", async () =>
        {
            await ScrollByAsync(scene, 420);
            await ShowManyAsync(scene, 4500, ColumnRow(scene, "Name"));
            await ShowManyAsync(scene, 3000, ColumnRow(scene, "Category"));
        });

        await scene.StepAsync("imp-5", async () =>
        {
            await ScrollByAsync(scene, 300);
            await ShowManyAsync(scene, 3500, ColumnRow(scene, "Description"));
            await ShowManyAsync(scene, 4000, ColumnRow(scene, "Enabled"));
        });
    }

    // ---- 04-plain ---------------------------------------------------------------------------------------------

    private static async Task PlainAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("plain-1", async () =>
        {
            await OpenImportFromSkillsAsync(scene);
            await ChooseFileAsync(scene, "contoso-skills.csv");
        });

        await scene.StepAsync("plain-2", async () =>
        {
            await UploadAndWaitAsync(scene, "Completed");
            await ShowManyAsync(scene, 4500, ListRow(scene, "contoso-skills.csv"));
        });

        await scene.StepAsync("plain-3", async () =>
        {
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3000, ListRow(scene, "French"), ListRow(scene, "Manual handling"));
            await ShowManyAsync(scene, 4000, ListRow(scene, "Ladder safety"));
        });
    }

    // ---- 05-moodle --------------------------------------------------------------------------------------------

    private static async Task MoodleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("moodle-1", async () =>
        {
            await OpenImportFromSkillsAsync(scene);
            await ScrollByAsync(scene, 800);
            await ShowManyAsync(scene, 6000, scene.Page.GetByText("A Moodle competency framework export is read as it is").First);
        });

        await scene.StepAsync("moodle-2", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(700);
            await ChooseFileAsync(scene, "customer-service-framework.csv");
            await UploadAndWaitAsync(scene, "Completed");
            await ShowManyAsync(scene, 3500, ListRow(scene, "customer-service-framework.csv"));
        });

        await scene.StepAsync("moodle-3", async () =>
        {
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, ListRow(scene, "Active listening"), ListRow(scene, "Handling complaints"), ListRow(scene, "Phone etiquette"));
            await ClickCutAsync(scene, ListRow(scene, "Active listening").Locator("a").First);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4500, scene.Page.Locator("textarea").Filter(new() { HasTextString = "Lets the customer finish" }).First);
        });
    }

    // ---- 06-again ---------------------------------------------------------------------------------------------

    private static async Task AgainAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("again-1", async () =>
        {
            await OpenImportFromSkillsAsync(scene);
            await ChooseFileAsync(scene, "skills-update.csv");
            await UploadAndWaitAsync(scene, "Completed with errors");
        });

        await scene.StepAsync("again-2", async () =>
        {
            await ShowManyAsync(scene, 4000, ListRow(scene, "skills-update.csv"));
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ListRow(scene, "Manual handling").Locator("a").First);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("textarea").Filter(new() { HasTextString = "Lifts, carries and pushes" }).First);
            await GoToCutAsync(scene, "Skills", "Content");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Spanish"));
            await GoToCutAsync(scene, "Import", "Content");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("again-3", async () =>
        {
            var row = ListRow(scene, "skills-update.csv");
            await ShowManyAsync(scene, 3500, row.GetByText("Not imported").First);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 700);
            await ShowManyAsync(scene, 4500, row.Locator(".dropdown-menu:visible a, .dropdown-menu:visible button").Filter(new() { HasTextString = "Download Errors" }).First);
        });
    }

    // ---- 07-who -----------------------------------------------------------------------------------------------

    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await GoToCutAsync(scene, "Import", "Content");
            await scene.PauseAsync(1500);
            var import = scene.Page.Locator("main button.dropdown-toggle").Filter(new() { HasTextRegex = Exact("Import") }).First;
            await scene.ClickAsync(import, pauseAfter: 900);
            var target = scene.Page.Locator("main .dropdown-menu:visible a").Filter(new() { HasTextString = "Skills and competency frameworks" }).First;
            await ShowManyAsync(scene, 3000, target);
            await ClickCutAsync(scene, target);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await ShowManyAsync(scene, 3500, scene.Page.Locator("main .card, main .ta-card, main form > div").Filter(new() { HasTextString = "Click browser to select file" }).First);
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(1500);
            await ClickCutAsync(scene, ListRow(scene, "HR assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(1500);
            var permission = scene.Page.Locator("#Checkbox\\.ManageSkills").Locator("xpath=ancestor::tr[1]");
            await permission.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 5000, permission);
        });
    }
}
