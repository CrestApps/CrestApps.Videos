using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/year-end");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await GoToAsync(scene, "Year End", "Payroll", "Liabilities and Filings");
            await ShowYearAsync(scene, "2026");
        });

        await scene.StepAsync("chk-2", async () =>
        {
            await ShowManyAsync(scene, 4200, scene.Page.Locator(".card-body p").First, scene.Page.Locator(".card-body li").First);
            await ShowAsync(scene, scene.Page.Locator(".action-bar-bottom button").First, 2600);
        });

        await scene.StepAsync("chk-3", async () =>
        {
            await GoToAsync(scene, "Pay Runs", "Payroll");
            await scene.ClickAndWaitForNavigationAsync(FilingRow(scene, "Oct 25").Locator("a").Filter(new() { HasTextString = "Oct 25" }).First);
            await scene.PauseAsync(500);
            var process = scene.Page.Locator("a.btn-success").Filter(new() { HasTextRegex = Exact("Process and Pay") }).First;
            await scene.ClickAsync(process, pauseAfter: 900);
            await scene.Page.Locator(".modal.show").WaitForAsync();
            await scene.PauseAsync(900);
            await scene.WaitForNavigationAsync(() => scene.Page.Locator(".modal.show .btn-primary").ClickAsync());
            await scene.PauseAsync(1500);
        });
    }

    private static async Task CloseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/payroll/year-end?year=2026");
        await scene.PauseAsync(700);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cls-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card-body p").First, 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".action-bar-bottom button").First);
            await scene.MoveToAsync(800, 520);
        });

        await scene.StepAsync("cls-2", async () =>
        {
            await ShowManyAsync(scene, 2600, scene.Page.Locator(".toast, .alert").First);
            await ShowManyAsync(scene, 3200, scene.Page.Locator(".card-body p").First);
            await ShowAsync(scene, scene.Page.Locator(".action-bar-bottom button").First, 2200);
        });

        await scene.StepAsync("cls-3");
    }

    private static async Task W2Async(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingsAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("w2-1", async () =>
        {
            await ShowAsync(scene, FilingRow(scene, "US-W2"), 3600);
            await OpenFilingRowAsync(scene, "US-W2");
        });

        await scene.StepAsync("w2-2", async () =>
        {
            await CardWith(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowLinesAsync(scene, 1100, "1", "2", "3", "4", "5", "6", "c");
        });

        await scene.StepAsync("w2-3", async () =>
        {
            var people = CardWith(scene, "Statements of each person");
            await people.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, people.Locator("tbody tr").Filter(new() { HasTextString = "Riley Chen" }).First, 2400);
            await ShowAsync(scene, people.Locator("thead tr").First, 2200);
            await scene.MoveToAsync(people.Locator("thead th").Nth(1));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("w2-4", async () =>
        {
            var link = CardWith(scene, "Statements of each person").Locator("tbody tr").Filter(new() { HasTextString = "Riley Chen" }).First.Locator("a").Filter(new() { HasTextRegex = Exact("PDF") }).First;
            await ShowAsync(scene, link, 1000);
            await scene.ClickAsync(link, pauseAfter: 300);
            await ShowPdfAsync(scene, link);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("w2-5", async () =>
        {
            await scene.PauseAsync(1500);
            await ScrollPdfAsync(scene, 700);
        });
    }

    private static async Task NecAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingsAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("nec-1", async () =>
        {
            await OpenFilingRowAsync(scene, "US-1099NEC");
            await CardWith(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowLinesAsync(scene, 1200, "3", "4", "5");
            await ShowAsync(scene, CardWith(scene, "Statements of each person"), 4200);
        });

        await scene.StepAsync("nec-2", async () =>
        {
            await scene.Page.Locator(".alert-warning").First.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, scene.Page.Locator(".alert-warning").First, 3000);
            await ShowAsync(scene, await BarButtonAsync(scene, "Prepare Again"), 2800);
        });
    }

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenFilingsAsync(scene);
        await OpenFilingRowAsync(scene, "US-W2");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tell-1", async () =>
        {
            await CardWith(scene, "Mark as filed").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await FillFiledAsync(scene, "2026-12-04", "W3-2026-77120");
            await MarkFiledAsync(scene);
            await scene.Page.Locator(".card").First.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, scene.Page.Locator(".card-header .badge").First, 1500);
        });

        await scene.StepAsync("tell-2", () => NotifyAsync(scene));
    }

    private static async Task NotifyAsync(Scene scene)
    {
        await SignInAsAsync(scene, State(Staff));
        await scene.NavigateAsync("/Admin");
        await scene.PauseAsync(900);
        var bell = scene.Page.Locator(".notification-navbar-container button").First;
        await scene.ClickAsync(bell, pauseAfter: 900);
        await ShowAsync(scene, scene.Page.Locator(".notification-navbar").First, 3200);
        await scene.Page.Keyboard.PressAsync("Escape");
        await GoToAsync(scene, "My Profile", "Staff");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First);
        await scene.OffCameraAsync(async () =>
        {
            var confirm = scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Confirm Your Password") }).First;

            if (await confirm.IsVisibleAsync())
            {
                await confirm.ClickAsync();
            }

            if (scene.Page.Url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase))
            {
                await scene.Page.Locator("#Password").FillAsync(Password);
                await scene.Page.Locator("#Password").PressAsync("Enter");
                await scene.Page.WaitForURLAsync(url => !url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase));
            }

            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 300);
        var pay = scene.Page.Locator("#staff-pay-nav");
        if (await pay.IsVisibleAsync() && !await scene.Page.Locator("h5").Filter(new() { HasTextRegex = Exact("Tax forms") }).First.IsVisibleAsync())
        {
            await scene.ClickAsync(pay, pauseAfter: 900);
        }

        var heading = scene.Page.Locator("h5").Filter(new() { HasTextRegex = Exact("Tax forms") }).First;
        await heading.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(700);
        await ShowAsync(scene, heading.Locator("xpath=following-sibling::form[1]"), 3200);
        await SignInAsAsync(scene, StatePath);
    }

    private static async Task Efw2Async(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("efw-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "EFW2", 60);
            await scene.PauseAsync(900);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "SSA EFW2" }).First;
            await ShowAsync(scene, row, 2800);
            await scene.ClickAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Run") }).First, pauseAfter: 700);
            await scene.Page.Locator(".modal.show").WaitForAsync();
            await scene.PauseAsync(700);
            await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => scene.Page.Locator(".modal.show .btn-primary").ClickAsync()), 300);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("efw-2", async () =>
        {
            await GoToAsync(scene, "Pipelines", "Tools", "Data Pipelines");
            var row = FilingRow(scene, "W-2 EFW2 file");
            await ShowAsync(scene, row, 2200);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(1800);
            await ShowManyAsync(scene, 2600, StepNode(scene, "W-2 wage records"), StepNode(scene, "EFW2 file"));
        });

        await scene.StepAsync("efw-3", async () =>
        {
            await GoToAsync(scene, "Company", "Payroll", "Management");
            var card = CardWith(scene, "Tax Registrations");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, card.Locator("tr").Filter(new() { Has = scene.Page.Locator("input[value='SSA']") }).First, 4200);
        });

        await scene.StepAsync("efw-4", async () =>
        {
            await GoToAsync(scene, "Pipelines", "Tools", "Data Pipelines");
            await scene.ClickAndWaitForNavigationAsync(FilingRow(scene, "W-2 EFW2 file").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(1800);
            await ShowManyAsync(scene, 3200, scene.Page.GetByPlaceholder("Search the steps").First, StepNode(scene, "EFW2 file"));
        });

        await scene.StepAsync("efw-5");
    }

    private static async Task ReopenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("reo-1", async () =>
        {
            await GoToAsync(scene, "Year End", "Payroll", "Liabilities and Filings");
            await ShowYearAsync(scene, "2026");
            var button = scene.Page.Locator(".action-bar-bottom button").First;
            await ShowAsync(scene, button, 1800);
            await scene.ClickAndWaitForNavigationAsync(button);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2400, scene.Page.Locator(".toast, .alert").First);
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".card-body p").First);
        });
    }
}

public static partial class Scenes
{
    // A step on the pipeline designer's canvas: the node that holds the step's title.
    private static ILocator StepNode(Scene scene, string title)
        => scene.Page.GetByText(Exact(title)).First;
}
