using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task PrepareFilingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prep-1", async () =>
        {
            await GoToAsync(scene, "Filings", "Payroll", "Liabilities and Filings");
            await ShowAsync(scene, PrepareCard(scene), 1500);
            await ChooseAsync(scene, "form", "US-941", 800);
        });

        await scene.StepAsync("prep-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "prepareYear"), 1800);
            await ChooseAsync(scene, "quarter", "3", 1800);
        });

        await scene.StepAsync("prep-3", async () =>
        {
            await ShowAsync(scene, PrepareCard(scene).Locator(".hint"), 3200);
            await ClickPrepareAsync(scene);
        });
    }

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingAsync(scene, "US-941", "Q3", "Draft");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("h1, .ta-page-title, .breadcrumb").First, 2400);
            await ShowAsync(scene, scene.Page.Locator(".card").First, 4200);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await FieldsCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowLinesAsync(scene, 1400, "2", "3", "5a", "5a.tax", "5c", "5c.tax");
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await ShowLinesAsync(scene, 2000, "13", "14", "15");
        });

        await scene.StepAsync("rev-4", async () =>
        {
            var prepareAgain = await BarButtonAsync(scene, "Prepare Again");
            await ShowAsync(scene, prepareAgain, 3200);
            await scene.ClickAndWaitForNavigationAsync(prepareAgain);
            await scene.PauseAsync(2200);
        });
    }

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingAsync(scene, "US-941", "Q3", "Draft");
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await FiledCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, FiledCard(scene).Locator(".hint"), 3800);
        });

        await scene.StepAsync("file-2", async () =>
        {
            await FillFiledAsync(scene, "2026-10-30", "941-2026Q3-48213");
            await MarkFiledAsync(scene);
        });

        await scene.StepAsync("file-3", async () =>
        {
            await scene.Page.Locator(".card").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3200, scene.Page.Locator(".card-header .badge").First, scene.Page.Locator(".card-body p").Filter(new() { HasTextString = "Filed on" }).First);
            await ShowAsync(scene, scene.Page.Locator(".action-bar-bottom").First, 2600);
        });
    }

    private static async Task AmendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingAsync(scene, "US-941", "Q3", "Filed");
        await scene.StartCaptureAsync();

        await scene.StepAsync("amd-1", async () =>
        {
            var amend = await BarButtonAsync(scene, "Amend");
            await ShowAsync(scene, amend, 2000);
            await scene.ClickAndWaitForNavigationAsync(amend);
            await scene.MoveToAsync(900, 330);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("amd-2", async () =>
        {
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".card-body p").Filter(new() { HasTextString = "Corrects the filing" }).First);
            await FiledCard(scene).ScrollIntoViewIfNeededAsync();
            await FillFiledAsync(scene, "2026-11-06", "941X-2026Q3-50117");
            await MarkFiledAsync(scene);
        });

        await scene.StepAsync("amd-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href='/Admin/payroll/filings']:visible").Last);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 3200, FilingRow(scene, "Amendment"), FilingRow(scene, "Amended"));
        });
    }

    private static async Task YearlyFormsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingsAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("yr-1", async () =>
        {
            await ChooseAsync(scene, "form", "US-940", 1400);
            await ShowAsync(scene, Field(scene, "quarter"), 1800);
            await ClickPrepareAsync(scene);
        });

        await scene.StepAsync("yr-2", async () =>
        {
            await FieldsCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowLinesAsync(scene, 1300, "3", "5", "7", "8", "13");
        });

        await scene.StepAsync("yr-3", async () =>
        {
            var back = await BarButtonAsync(scene, "Back");
            await scene.ClickAndWaitForNavigationAsync(back);
            await scene.PauseAsync(700);
            await ChooseAsync(scene, "form", "US-945", 800);
            await ShowAsync(scene, Field(scene, "form"), 4800);
        });

        await scene.StepAsync("yr-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First.Locator("xpath=.."), 6500);
        });
    }
}
