using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator RuleRow(Scene scene, string name)
        => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task OpenRulesAsync(Scene scene)
    {
        await MenuAsync(scene, "Learning", "Required Learning");
        await scene.PauseAsync(900);
    }

    // Opens the Actions menu of a rule row and clicks one entry.
    private static async Task RuleActionAsync(Scene scene, string rule, string action, bool navigates = true)
    {
        var row = RuleRow(scene, rule);
        await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextRegex = new Regex("Actions") }).First, pauseAfter: 900);
        var entry = row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(action) + "\\s*$") }).First;

        if (navigates)
        {
            await scene.ClickAndWaitForNavigationAsync(entry);
        }
        else
        {
            await scene.ClickAsync(entry, pauseAfter: 900);
        }
    }

    private static async Task RuleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rule-1", async () =>
        {
            await OpenRulesAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Required Learning" }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "Name"), "Safety Basics for Warehouse Staff", delay: 40);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rule-2", async () =>
        {
            var kind = scene.Page.Locator("select[data-target-kind]");
            await scene.ClickAsync(kind, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            var course = scene.Page.Locator("select[data-target-for='Course']");
            await scene.ClickAsync(course, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await course.SelectOptionAsync(new SelectOptionValue { Label = "Workplace Safety Basics" });
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("rule-3", async () =>
        {
            await ToAsync(scene, "AudienceName");
            var audience = Id(scene, "AudienceName");
            await scene.ClickAsync(audience, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await audience.SelectOptionAsync(new SelectOptionValue { Label = "Warehouse Staff" });
            await ShowAsync(scene, RowOf2(scene, "AudienceName").Locator(".hint").First, 2600);
        });

        await scene.StepAsync("rule-4", async () =>
        {
            await ToAsync(scene, "UserNames");
            await ShowAsync(scene, RowOf2(scene, "UserNames"), 3200);
        });

        await scene.StepAsync("rule-5", async () =>
        {
            await ToAsync(scene, "DueRule");
            var due = Id(scene, "DueRule");
            await scene.ClickAsync(due, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await due.SelectOptionAsync("DaysAfterRequired");
            await scene.PauseAsync(600);
            await Id(scene, "DueDays").FillAsync("");
            await scene.TypeAsync(Id(scene, "DueDays"), "30", delay: 120);
            await ShowAsync(scene, RowOf2(scene, "DueRule").Locator(".hint").First, 2200);
        });

        await scene.StepAsync("rule-6", async () =>
        {
            await Id(scene, "ReminderDays").FillAsync("");
            await scene.TypeAsync(Id(scene, "ReminderDays"), "14, 7, 1", delay: 90);
            await scene.PauseAsync(600);
            await scene.TypeAsync(Id(scene, "EscalateAfterDays"), "3", delay: 120);
            await ShowAsync(scene, RowOf2(scene, "EscalateAfterDays").Locator(".hint").First, 2400);
        });

        await scene.StepAsync("rule-7", async () =>
        {
            await ToAsync(scene, "Enabled");
            await ShowAsync(scene, RowOf2(scene, "Enabled"), 2200);
            await scene.MoveToAsync(Btn(scene, "Save"));
            await scene.PauseAsync(700);
            await scene.ClickAsync(Btn(scene, "Save and Run Now"), pauseAfter: 400);
            await scene.Page.WaitForURLAsync(new Regex("/people"), new() { Timeout = 30000 });
        });
    }

    // The label and field row of a field of the rule editor, found by the field's id.
    private static ILocator RowOf2(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper, .ocat-limited-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/required");
        await scene.PauseAsync(800);

        // Opens the People page of the rule made in the last clip, off camera.
        await scene.ClickAndWaitForNavigationAsync(RuleRow(scene, "Safety Basics for Warehouse Staff").Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*People\\s*$") }).First);
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 3500);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Required Learning" }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, RuleRow(scene, "Safety Basics for Warehouse Staff"), 2600);
            await ShowAsync(scene, RuleRow(scene, "Warehouse Onboarding Path"), 2200);
            await ShowAsync(scene, RuleRow(scene, "Safety Basics for Warehouse Staff").Locator("a.btn").First, 1500);
        });
    }

    private static async Task PreviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/required");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prev-1", async () =>
        {
            await RuleActionAsync(scene, "Warehouse Onboarding Path", "Who It Covers");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".action-bar, .card").First, 2600);
        });

        await scene.StepAsync("prev-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Required Learning" }).First);
            await scene.PauseAsync(700);
            await RuleActionAsync(scene, "Safety Basics for Warehouse Staff", "Who It Covers");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 2600);
        });

        await scene.StepAsync("prev-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Required Learning" }).First);
            await scene.PauseAsync(700);
            await RuleActionAsync(scene, "Warehouse Onboarding Path", "Who It Covers");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Run Now"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 2400);
        });
    }

    private static async Task UpkeepAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/required");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("keep-1", async () =>
        {
            await ShowAsync(scene, RuleRow(scene, "Safety Basics for Warehouse Staff"), 1800);
            await ShowAsync(scene, RuleRow(scene, "Warehouse Onboarding Path"), 1500);
            await ShowAsync(scene, RuleRow(scene, "Privacy Refresher"), 1500);
            await scene.ClickAndWaitForNavigationAsync(RuleRow(scene, "Safety Basics for Warehouse Staff").Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*People\\s*$") }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".action-bar, .card").First, 2600);
        });

        await scene.StepAsync("keep-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Required Learning" }).First);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(RuleRow(scene, "Privacy Refresher").Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
            await scene.PauseAsync(800);
            await ToAsync(scene, "Enabled");
            await scene.ClickAsync(Id(scene, "Enabled"), pauseAfter: 500);
            await ShowAsync(scene, RowOf2(scene, "Enabled"), 2200);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("keep-3", async () =>
        {
            await RuleActionAsync(scene, "Privacy Refresher", "Delete", navigates: false);
            await scene.Page.Locator(".modal.show").First.WaitForAsync(new() { Timeout = 10000 });
            await scene.PauseAsync(2200);
            await scene.ClickAsync(ModalButton(scene, "^\\s*(Ok|OK|Yes|Delete)\\s*$"), pauseAfter: 400);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2500);
        });
    }
}
