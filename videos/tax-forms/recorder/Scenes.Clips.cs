using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await OpenListAsync(scene);
            await ShowAsync(scene, FormRow(scene, "US-941").Locator(".summary .me-2").First, 3200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            foreach (var tag in new[] { "US", "Payroll", "Every quarter", "19 fields" })
            {
                await ShowAsync(scene, Tag(scene, "US-941", tag), 1500);
            }

            await ShowAsync(scene, Tag(scene, "US-940", "Every year"), 1600);
            await ShowAsync(scene, Tag(scene, "GENERIC", "Sales tax returns"), 2400);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await ShowAsync(scene, Tag(scene, "US-W2", "A statement per recipient"), 2200);
            var box = scene.Page.Locator("#search-box");
            await scene.ClickAsync(box, pauseAfter: 200);
            await scene.TypeAsync(box, "w-2", 120);
            await scene.PauseAsync(1800);
            await box.FillAsync(string.Empty);
            await scene.PauseAsync(800);
            await ShowAsync(scene, FormRow(scene, "US-941").Locator("a.btn").First, 1500);
            await ShowAsync(scene, FormRow(scene, "US-941").Locator("button.actions").First, 1800);
        });
    }

    private static ILocator Recipe(Scene scene, string title)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    private static async Task ReadyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ready-1", async () =>
        {
            await OpenListAsync(scene);
            var names = new[] { "US-940", "US-941", "US-945", "US-1099NEC", "US-W2" };

            foreach (var name in names)
            {
                await scene.HighlightAsync(FormRow(scene, name));
            }

            await scene.PauseAsync(3600);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, FormRow(scene, "GENERIC"), 2600);
        });

        await scene.StepAsync("ready-2", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            var box = scene.Page.Locator("#search-box");
            await scene.ClickAsync(box, pauseAfter: 200);
            await scene.TypeAsync(box, "tax forms", 90);
            await scene.PauseAsync(1200);

            foreach (var title in new[] { "United States Payroll: federal tax forms", "Canada Payroll: T4 and RL-1 tax forms" })
            {
                await ShowAsync(scene, Recipe(scene, title), 2600);
            }

            // The third recipe's list entry does not contain the words "tax forms": find it by its own name.
            await box.FillAsync(string.Empty);
            await scene.TypeAsync(box, "generic return", 90);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Recipe(scene, "Tax Returns: generic return form"), 2600);
            await box.FillAsync(string.Empty);
            await scene.TypeAsync(box, "tax forms", 60);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("ready-3", async () =>
        {
            var row = Recipe(scene, "United States Payroll: federal tax forms");
            await ShowAsync(scene, row.Locator("a.btn, a:has-text('Run')").Filter(new() { HasTextString = "Run" }).First, 2000);
            await ShowAsync(scene, row, 3000);
        });
    }

    private static async Task CancelAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = Exact("Cancel") }).First);

    private static async Task FormAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("form-1", async () =>
        {
            await OpenListAsync(scene);
            await EditFormAsync(scene, "US-941");
            await ShowAsync(scene, FormField(scene, "DisplayName"), 2600);
            await ShowAsync(scene, FormField(scene, "Name"), 3200);
        });

        await scene.StepAsync("form-2", async () =>
        {
            await ShowAsync(scene, FormField(scene, "Description"), 2400);
            await ShowAsync(scene, FormField(scene, "Jurisdiction"), 3200);
        });

        await scene.StepAsync("form-3", async () =>
        {
            await ShowAsync(scene, FormField(scene, "Source"), 3200);
            await scene.SelectAsync(scene.Page.Locator("#TaxForm_Period"), "A quarter", 1800);
        });

        await scene.StepAsync("form-4", async () =>
        {
            await ShowAsync(scene, FormField(scene, "Enabled"), 3200);
            await CancelAsync(scene);
        });
    }

    private static async Task PayrollAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await OpenListAsync(scene);
            await EditFormAsync(scene, "US-W2");
            await Heading(scene, "Payroll").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, FormField(scene, "Workers"), 2200);
            await scene.SelectAsync(scene.Page.Locator("#TaxForm_Workers"), "Employees", 1500);
        });

        await scene.StepAsync("pay-2", async () => await ShowAsync(scene, FormField(scene, "PeopleJurisdiction"), 3400));
        await scene.StepAsync("pay-3", async () => await ShowAsync(scene, FormField(scene, "ListJurisdictionAmounts"), 3400));

        await scene.StepAsync("pay-4", async () =>
        {
            await ShowAsync(scene, FormField(scene, "PayCodeFieldPrefix"), 3400);
            await CancelAsync(scene);
        });
    }

    private static async Task SalesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sales-1", async () =>
        {
            await OpenListAsync(scene);
            await EditFormAsync(scene, "GENERIC");
            await ShowAsync(scene, FormField(scene, "Source"), 2200);
            await ShowAsync(scene, FormField(scene, "Jurisdiction"), 2800);
            await Heading(scene, "Fields").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("sales-2", async () =>
        {
            var card = Card(scene, "Sales Tax Return");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, card.Locator("p, .hint").First, 2200);
            var amount = scene.Page.Locator("input[id*='AmountDue'], input[name*='AmountDue']").First;
            await ShowAsync(scene, amount.Locator("xpath=ancestor::div[contains(@class,'-wrapper')][1]"), 2400);
            await scene.ClickAsync(amount, pauseAfter: 600);
            await scene.TypeAsync(amount, "A", 150);
            await scene.PauseAsync(1600);
            await amount.FillAsync("AmountDue");
            await CancelAsync(scene);
        });

        await scene.StepAsync("sales-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Tax Form" }).First, pauseAfter: 1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextString = "Prepared From Payroll" }).First);
            await scene.PauseAsync(1400);
            await scene.ScrollAsync(0, 900);
            await scene.PauseAsync(1800);
            await CancelAsync(scene);
        });
    }

    private static async Task OffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("off-1", async () =>
        {
            await OpenListAsync(scene);
            await EditFormAsync(scene, "US-945");
            await TickAsync(scene, "TaxForm_Enabled", false);
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Tag(scene, "US-945", "Off"), 2800);
        });

        await scene.StepAsync("off-2", async () =>
        {
            await scene.ClickAsync(FormRow(scene, "US-945").Locator("button.actions").First, pauseAfter: 900);
            await scene.ClickAsync(FormRow(scene, "US-945").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 2600);
            var dialog = scene.Page.Locator(".modal.show").First;
            await ShowAsync(scene, dialog, 3000);
            await scene.ClickAsync(dialog.Locator("button, a").Filter(new() { HasTextRegex = Exact("Cancel") }).First, pauseAfter: 900);
        });
    }

    private static async Task AdminAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adm-1", async () =>
        {
            await GoToAsync(scene, "Plans", "Tools", "Deployments");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Contoso finance setup" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = Exact("Add Step") }).First, pauseAfter: 1600);
            await scene.PauseAsync(900);
            var category = scene.Page.Locator(".modal.show a").Filter(new() { HasTextRegex = Exact("Taxation") }).First;
            await scene.ClickAsync(category, pauseAfter: 900);
            var step = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Export every tax form", Visible = true }).Last;
            await ShowAsync(scene, step, 2800);
            await scene.ClickAndWaitForNavigationAsync(step.Locator("a, button").Filter(new() { HasTextRegex = Exact("Add") }).First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create, button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("adm-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("li, .list-group-item, .card").Filter(new() { HasTextString = "Tax forms", Visible = true }).Last, 3600);
        });

        await scene.StepAsync("adm-3", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Roles/Edit/Editor']").First);
            await scene.PauseAsync(800);
            var box = scene.Page.Locator("#search-box");
            await box.FillAsync(string.Empty);
            await scene.TypeAsync(box, "tax forms", 80);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("tr, li").Filter(new() { HasTextString = "Manage tax forms", Visible = true }).Last, 4000);
        });
    }
}
