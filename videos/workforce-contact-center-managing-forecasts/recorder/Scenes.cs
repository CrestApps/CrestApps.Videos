using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Managing Forecasts, Events and Plans": one method per clip of storyboard.json. The clips build on each other, so record them in order, from the seeded snapshot.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-forecasts", ForecastsAsync),
        ("04-groups", GroupsAsync),
        ("05-events", EventsAsync),
        ("06-plans", PlansAsync),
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

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Workforce, Forecasting, then the item: each menu is opened when it is closed.
    private static async Task GoToAsync(Scene scene, string item)
    {
        var link = scene.Page.Locator("#left-nav a.oc-navigation-admin-workforce-forecasting-" + item).First;

        if (!await link.IsVisibleAsync())
        {
            var forecasting = scene.Page.Locator("#left-nav button.oc-navigation-admin-workforce-forecasting").First;

            if (!await forecasting.IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-workforce").First, pauseAfter: 700);
            }

            await scene.ClickAsync(forecasting, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1200);
    }

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Row(Scene scene, string text)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = text }).First;

    private static ILocator RowBadge(ILocator row, string text)
        => row.Locator(".badge").Filter(new() { HasTextString = text }).First;

    private static ILocator ButtonNamed(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Message(Scene scene)
        => scene.Page.Locator(".toast.show").First;

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // Clicks a row's Delete, holds on the question, and then confirms (Ok) or cancels it.
    private static async Task DeleteAsync(Scene scene, ILocator row, bool confirm)
    {
        await scene.ClickAsync(row.Locator("a:has-text('Delete')").First, pauseAfter: 500);
        await Modal(scene).WaitForAsync();
        await scene.PauseAsync(600);
        await ShowAsync(scene, Modal(scene).Locator(".modal-body, .modal-content").First, null, 3200);

        if (confirm)
        {
            await scene.ClickAndWaitForNavigationAsync(Modal(scene).Locator("button.btn-danger").First);
            await scene.PauseAsync(1200);
        }
        else
        {
            await scene.ClickAsync(Modal(scene).GetByText("Cancel", new() { Exact = true }).First, pauseAfter: 900);
            await Modal(scene).WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        }
    }

    private static async Task ForecastsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoToAsync(scene, "forecasts");
            await ShowAsync(scene, Row(scene, "Holt-Winters").Locator("a").First, null, 1200);
            await ShowAsync(scene, Row(scene, "Holt-Winters").Locator(".tags"), null, 2400);
            await ShowAsync(scene, Row(scene, "Weighted history").Locator(".tags"), null, 1600);

            var filter = scene.Page.Locator(".bootstrap-select").First;
            await scene.ClickAsync(filter.Locator("button").First, pauseAfter: 900);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(filter.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Support voice" }).First, pauseAfter: 300));
            await scene.PauseAsync(1400);
            filter = scene.Page.Locator(".bootstrap-select").First;
            await scene.ClickAsync(filter.Locator("button").First, pauseAfter: 900);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(filter.Locator(".dropdown-menu a").Filter(new() { HasTextString = "Every planning group" }).First, pauseAfter: 300));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowAsync(scene, RowBadge(Row(scene, "Draft"), "Draft"), null, 1800);
            await ShowAsync(scene, RowBadge(Row(scene, "Holt-Winters"), "Active"), null, 1800);
            await ShowAsync(scene, RowBadge(Row(scene, "Superseded"), "Superseded"), null, 1800);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Superseded").Locator("a:has-text('Open')").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Superseded" }).First, null, 1800);
            await ShowAsync(scene, ButtonNamed(scene, "Make It the Team's Coverage"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "Make It the Team's Coverage"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, Message(scene), null, 3200);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Active" }).First, null, 1800);
        });

        await scene.StepAsync("del-1", async () =>
        {
            await GoToAsync(scene, "forecasts");
            await ShowAsync(scene, Row(scene, "Holt-Winters").Locator(".tags"), null, 2200);
            await DeleteAsync(scene, Row(scene, "Draft"), true);
            await ShowAsync(scene, Message(scene), null, 2400);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task GroupsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("grp-1", async () =>
        {
            await GoToAsync(scene, "planning_groups");
            await ShowAsync(scene, Row(scene, "Support voice").Locator(".tags"), null, 3000);
            await ShowAsync(scene, Row(scene, "Billing voice").Locator(".tags"), null, 3200);
        });

        await scene.StepAsync("grp-2", async () =>
        {
            await ShowAsync(scene, Row(scene, "Pilot chat").Locator(".admin-list-actions"), null, 2600);
            await DeleteAsync(scene, Row(scene, "Pilot chat"), true);
            await ShowAsync(scene, Message(scene), null, 2400);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await GoToAsync(scene, "forecast_events");
            await ShowAsync(scene, Row(scene, "New Year's Day").Locator(".tags"), null, 2400);
            await ShowAsync(scene, Row(scene, "Spring promotion").Locator(".tags"), null, 2400);
            await ShowAsync(scene, Row(scene, "Office move").Locator(".tags"), null, 2400);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Office move").Locator("a").First);
            await scene.PauseAsync(1000);
            var kind = scene.Page.Locator("#Kind");
            await ShowAsync(scene, kind, null, 1400);
            await kind.EvaluateAsync("s => { s.size = s.options.length; }");
            await scene.PauseAsync(3400);
            await kind.EvaluateAsync("s => { s.size = 0; s.removeAttribute('size'); }");
            await scene.SelectAsync(kind, "Outage", 1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, Message(scene), null, 3000);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await DeleteAsync(scene, Row(scene, "Office move"), false);
            await scene.PauseAsync(1800);
        });
    }

    private static async Task PlansAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("plan-1", async () =>
        {
            await GoToAsync(scene, "capacity_plans");
            await ShowAsync(scene, Row(scene, "Support voice 2027").Locator(".tags"), null, 3200);
            await ShowAsync(scene, Row(scene, "Support voice 2027").Locator(".admin-list-actions"), null, 2400);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Support voice 2027").Locator("a").First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("plan-2", async () =>
        {
            await ShowAsync(scene, ButtonNamed(scene, "Edit"), null, 1800);
            await ShowAsync(scene, ButtonNamed(scene, "All Plans"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "All Plans"));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Billing voice 2027").Locator("a").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".alert-warning, .alert").First, null, 3600);
        });

        await scene.StepAsync("plan-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "All Plans"));
            await scene.PauseAsync(900);
            var pilot = Row(scene, "Pilot chat plan");
            await ShowAsync(scene, RowBadge(pilot, "Planning group removed"), null, 2400);
            await scene.ClickAndWaitForNavigationAsync(pilot.Locator("a").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".alert-warning, .alert").First, null, 3200);
            await scene.ClickAndWaitForNavigationAsync(ButtonNamed(scene, "All Plans"));
            await scene.PauseAsync(900);
            await DeleteAsync(scene, Row(scene, "Pilot chat plan"), true);
            await ShowAsync(scene, Message(scene), null, 2400);
            await scene.PauseAsync(1200);
        });
    }
}
