using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task DepartmentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("d-1", async () =>
        {
            await GoToAsync(scene, "Departments", "Commerce", "Point of Sale");
            await ShowAsync(scene, scene.Page.Locator("main p").Filter(new() { HasTextString = "A department is what" }).First, 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Add Department\\s*$") }).First);
            await SetAsync(scene, scene.Page.Locator("#Name"), "Newspapers");
        });

        await scene.StepAsync("d-2", async () => await SetAsync(scene, scene.Page.Locator("#Number"), "7"));

        await scene.StepAsync("d-3", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#TaxCategoryCode"), "GROCERY", 1500);
        });

        await scene.StepAsync("d-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#Position"), "50");
            await ShowAsync(scene, scene.Page.Locator("#IsEnabled").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 2200);
        });

        await scene.StepAsync("d-5", async () =>
        {
            await scene.Page.Locator("#Color").ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(scene.Page.Locator("input[type=color]"));
            await scene.Page.Locator("input[type=color]").FillAsync("#0d6efd");
            await scene.PauseAsync(1200);
            await SetAsync(scene, scene.Page.Locator("#MinimumAmount"), "0.50");
            await SetAsync(scene, scene.Page.Locator("#MaximumAmount"), "20.00");
            await SaveAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("d-6", async () =>
        {
            await ShowAsync(scene, ListRow(scene, "Newspapers"), 2600);
            foreach (var badge in new[] { "Grocery", "Tobacco" })
            {
                await ShowAsync(scene, ListRow(scene, badge).Locator(".badge").First, 1500);
            }

            await ShowAsync(scene, ListRow(scene, "Newspapers").Locator("a, button").Filter(new() { HasTextRegex = new Regex("Edit|Delete") }).First.Locator("xpath=.."), 2200);
        });
    }

    private static async Task KeysAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("k-1", async () =>
        {
            await GoToAsync(scene, "Registers", "Commerce", "Point of Sale");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Downtown till 2").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
            await scene.PauseAsync(1200);
            await Heading(scene, "Department Keys").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Heading(scene, "Department Keys").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 3200);
        });

        await scene.StepAsync("k-2", async () =>
        {
            await AddKeyAsync(scene, 0, "Grocery");
            await AddKeyAsync(scene, 1, "Newspapers");
            await SetAsync(scene, scene.Page.Locator("[name='Keys[1].Label']"), "Papers");
        });

        await scene.StepAsync("k-3", async () =>
        {
            await AddKeyAsync(scene, 2, "Coffee");
            await SetAsync(scene, scene.Page.Locator("[name='Keys[2].PresetAmount']"), "1.50");
            await ShowAsync(scene, scene.Page.Locator("span.hint.d-block").Filter(new() { HasTextString = "A preset amount" }).First, 2600);
        });

        await scene.StepAsync("k-4", async () =>
        {
            var rows = scene.Page.Locator("tr[data-key-row]");
            await scene.ClickAsync(rows.Nth(2).Locator("[data-key-up]"), pauseAfter: 1500);
            await scene.MoveToAsync(rows.Nth(2).Locator("[data-key-remove]"));
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.save").First);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AddKeyAsync(Scene scene, int index, string department)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Key" }).First, pauseAfter: 500);
        await scene.SelectAsync(scene.Page.Locator($"[name='Keys[{index}].DepartmentId']"), department, 700);
    }

    private static ILocator Permission(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { HasTextString = name, Visible = true }).First;

    private static async Task SearchPermissionsAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, text, 70);
        await scene.PauseAsync(900);
    }

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("a-1", async () =>
        {
            await SearchFeaturesAsync(scene, "Point of Sale");
            await ShowAsync(scene, Feature(scene, "Point of Sale"), 2600);
            await ShowAsync(scene, Feature(scene, "Point of Sale Web Register"), 2600);
        });

        await scene.StepAsync("a-2", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Roles/Edit/Store']").First);
            await scene.PauseAsync(800);
            await SearchPermissionsAsync(scene, "register");
            await ShowAsync(scene, Permission(scene, "Sell at a register"), 2600);
            await ShowAsync(scene, Permission(scene, "Manage registers and shifts"), 2600);
        });

        await scene.StepAsync("a-3", async () =>
        {
            await SearchPermissionsAsync(scene, "Access admin panel");
            await ShowAsync(scene, Permission(scene, "Access admin panel"), 2600);
            await GoToAsync(scene, "Registers", "Commerce", "Point of Sale");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Downtown till 1").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
            await scene.PauseAsync(800);
            var card = Heading(scene, "Who May Sell Here").Locator("xpath=ancestor::div[contains(@class,'card')][1]");
            await ShowAsync(scene, card, 3200);
        });

        await scene.StepAsync("a-4", async () =>
        {
            await GoToAsync(scene, "All Staff", "Staff");
            await ShowAsync(scene, ListRow(scene, "marcus.hill"), 2600);
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "marcus.hill").Locator("a").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("main").GetByText("Cashier", new() { Exact = true }).Last, 2800);
        });
    }

    private static async Task SalesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("s-1", async () =>
        {
            await GoToAsync(scene, "Shifts", "Commerce", "Point of Sale");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*View\\s*$") }).First);
            await Heading(scene, "Tips").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Heading(scene, "Departments").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 3200);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.GetByText("Tax collected").First.Locator("xpath=.."), 2400);
        });

        await scene.StepAsync("s-2", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "$37.80" }).First.Locator("a").First);
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("main .card").First.GetByText("Candy", new() { Exact = true }).First, 2000);
            await ShowAsync(scene, scene.Page.Locator("main .card").First.GetByText("Coffee", new() { Exact = true }).First, 2000);
        });
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("r-1", async () =>
        {
            await GoToAsync(scene, "Report Builder", "Reports");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*New Report\\s*$"), Visible = true }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = "Design" }), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set", Exact = true }).First, pauseAfter: 900);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.Locator("nav .nav-link").Filter(new() { HasTextString = "Point of Sale" }).First, pauseAfter: 700);
            await ShowAsync(scene, modal.Locator(".card").Filter(new() { HasTextString = "Registers" }).First, 2200);
            var shifts = modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex("^\\s*Register shifts\\s*$") }) }).First;
            await ShowAsync(scene, shifts, 2200);
            await scene.MoveToAsync(shifts);
            await scene.ClickAsync(shifts.Locator(".card-footer button").First, pauseAfter: 1800);
            await ShowAsync(scene, scene.Page.Locator(".report-designer-dataset").First, 3200);
        });

        await scene.StepAsync("r-2", async () =>
        {
            await GoToAsync(scene, "Plans", "Tools", "Deployments");
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Store setup").Locator("a").Filter(new() { HasTextString = "Manage Steps" }).First);
            await scene.PauseAsync(700);
            await AddStepAsync(scene, "Register departments", "Exports every department", highlightFirst: "Registers");
            await AddStepAsync(scene, "Registers", null, highlightFirst: null);
            await scene.PauseAsync(1500);
        });
    }

    // Opens Add Step, shows the step's card, and adds it with its Add button (the step has no options to fill in).
    private static async Task AddStepAsync(Scene scene, string step, string hint, string highlightFirst)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step", Visible = true }).First, pauseAfter: 900);
        var filter = scene.Page.Locator(".modal.show #search-box");
        await scene.ClickAsync(filter, pauseAfter: 200);
        await scene.TypeAsync(filter, "Register", 70);
        await scene.PauseAsync(700);

        if (highlightFirst is not null)
        {
            await ShowAsync(scene, scene.Page.Locator(".modal.show .card").Filter(new() { HasTextRegex = new Regex("^\\s*Registers\\b"), Visible = true }).First, 2200);
        }

        var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(step) + "\\b"), Visible = true }).First;
        await ShowAsync(scene, card, 2200);
        await scene.ClickAndWaitForNavigationAsync(card.Locator("a, button").Filter(new() { HasTextString = "Add" }).First);
        await scene.PauseAsync(600);

        if (await scene.Page.Locator("button.btn-primary[type=submit]").Filter(new() { Visible = true }).CountAsync() > 0)
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").Filter(new() { Visible = true }).First);
        }

        await scene.PauseAsync(1200);
    }
}
