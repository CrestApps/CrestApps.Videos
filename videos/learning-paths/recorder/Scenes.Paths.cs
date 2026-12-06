using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator SetRow(Scene scene, int index) => scene.Page.Locator("[data-path-set]").Nth(index);

    // Picks a course in the course picker of a set's row: opens it, searches and clicks the result.
    private static async Task PickCourseAsync(Scene scene, int row, string search, string option)
    {
        var host = SetRow(scene, row).Locator(".bootstrap-select").First;
        if (await host.Locator("button.dropdown-toggle[aria-expanded='true']").CountAsync() == 0)
        {
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        }

        await host.Locator(".bs-searchbox input").First.FillAsync("");
        await scene.TypeAsync(host.Locator(".bs-searchbox input").First, search, delay: 80);
        var result = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await result.WaitForAsync(new() { Timeout = 15000 });
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    private static ILocator Publish(Scene scene) => scene.Page.Locator("button[name='submit.Publish']").First;

    // Opens a content item of the content list for editing, from the admin menu.
    private static async Task OpenItemAsync(Scene scene, string title)
    {
        await MenuAsync(scene, "Content", "Content Items");
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Contents/ContentItems/'][href*='/Edit']").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }).First);
        await scene.PauseAsync(900);
    }

    private static async Task BuildAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("build-1", async () =>
        {
            await MenuAsync(scene, "Content", "Content Items");
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextRegex = new Regex("^\\s*New\\s*$") }).First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a.dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*Learning Path\\s*$") }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Safety Essentials", delay: 45);
            await scene.PauseAsync(300);
            await ToLocatorAsync(scene, scene.Page.Locator("#LearningPathPart_Sets-editor"));
            await ShowAsync(scene, scene.Page.Locator("#LearningPathPart_Sets-editor .hint").First, 2200);
        });

        await scene.StepAsync("build-2", async () =>
        {
            var row = SetRow(scene, 0);
            await scene.TypeAsync(row.Locator("input[name$='.Title']"), "Core", delay: 70);
            await ShowAsync(scene, row.Locator("select[data-path-join]"), 1400);
            await PickCourseAsync(scene, 0, "Workplace", "Workplace Safety Basics");
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("build-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-path-add-set]").First, pauseAfter: 900);
            var row = SetRow(scene, 1);
            await ToLocatorAsync(scene, row);
            await scene.ClickAsync(row.Locator("[data-path-connector] select"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("build-4", async () =>
        {
            var row = SetRow(scene, 1);
            await scene.TypeAsync(row.Locator("input[name$='.Title']"), "Electives", delay: 70);
            await PickCourseAsync(scene, 1, "Fire", "Fire Safety Basics");
            await PickCourseAsync(scene, 1, "First", "First Aid Basics");
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            var join = row.Locator("select[data-path-join]");
            await scene.ClickAsync(join, pauseAfter: 700);
            await scene.Page.Keyboard.PressAsync("Escape");
            await join.SelectOptionAsync("AtLeast");
            await scene.PauseAsync(1700);
            await join.SelectOptionAsync("Any");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("build-5", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-path-add-set]").First, pauseAfter: 900);
            var row = SetRow(scene, 2);
            await ToLocatorAsync(scene, row);
            var connector = row.Locator("[data-path-connector] select");
            await connector.SelectOptionAsync("And");
            await ShowAsync(scene, connector, 1700);
            await connector.SelectOptionAsync("Or");
            await ShowAsync(scene, connector, 1700);
            await scene.ClickAsync(row.Locator("[data-path-remove]"), pauseAfter: 1200);
        });

        await scene.StepAsync("build-6", async () =>
        {
            await ToAsync(scene, "LearningPathPart_AllowSelfStart");
            await scene.ClickAsync(Id(scene, "LearningPathPart_AllowSelfStart"), pauseAfter: 600);
            await ShowAsync(scene, Row(scene, "LearningPathPart_AllowSelfStart"), 2200);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1800);
        });
    }

    private static async Task CohortAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cohort-1", async () =>
        {
            await OpenItemAsync(scene, "Warehouse Onboarding");
            await ToLocatorAsync(scene, scene.Page.Locator("#learning-cohorts-card"));
            var host = scene.Page.Locator("#learning-cohorts-card .bootstrap-select").First;
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 700);
            await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Warehouse Team" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, scene.Page.Locator("#learning-cohorts-card .hint").First, 2400);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("cohort-2", async () =>
        {
            await OpenItemAsync(scene, "Warehouse Onboarding");
            await ToLocatorAsync(scene, scene.Page.Locator("#learning-cohorts-card"));
            await ShowAsync(scene, scene.Page.Locator("#learning-cohorts-card li[data-cohort-id]").First, 3000);
        });
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var pathId = await ItemIdAsync(scene.Page, "Warehouse Onboarding");
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("people-1", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + $"/Admin/learning/paths/{pathId}/people", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("ul.list-group, .list-group").First, 3500);
        });

        await scene.StepAsync("people-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[name='userName']"), "marcus.hill", delay: 70);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Start on the Path"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "marcus.hill" }).First, 2200);
        });

        await scene.StepAsync("people-3", async () =>
        {
            var state = scene.Page.Locator("select[name='state']");
            await scene.ClickAsync(state, pauseAfter: 800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.WaitForNavigationAsync(async () => await state.SelectOptionAsync("InProgress"));
            await scene.PauseAsync(2200);
        });
    }

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var essentials = await ItemIdAsync(scene.Page, "Safety Essentials");
        var onboarding = await ItemIdAsync(scene.Page, "Warehouse Onboarding");
        await SignInAsAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(BaseUrl + $"/Contents/ContentItems/{essentials}", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("learn-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("section.learning-path ol").First, 3200);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Start This Path"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("learn-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("section.learning-path > p").First, 2200);
            await ShowAsync(scene, scene.Page.Locator("section.learning-path .badge").First, 2200);
        });

        await scene.StepAsync("learn-3", async () =>
        {
            await scene.NavigateAsync("/learning");
            await scene.PauseAsync(1800);
            await scene.NavigateAsync("/learning/required");
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("learn-4", async () =>
        {
            await scene.NavigateAsync($"/Contents/ContentItems/{onboarding}");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("section.learning-path ol").First, 3500);
        });
    }
}
