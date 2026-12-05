using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Shift Templates, Rotations and Coverage" video, one method per "clip" of storyboard.json.
/// The clips build on each other (the template Late, then the rotation, then the coverage requirement, then the board),
/// so record them in this order, from the snapshot made after the seed.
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
        ("03-templates", TemplatesAsync),
        ("04-rotations", RotationsAsync),
        ("05-coverage", CoverageAsync),
        ("06-board", BoardAsync),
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

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // Opens the dashboard, before the capture starts: the menu is closed there.
    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks Calendars (when its list is closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item)
    {
        var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.GetByText("Calendars", new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAsync(link, pauseAfter: 200);
        await scene.PauseAsync(1200);
    }

    private static ILocator Hint(Scene scene, string text)
        => scene.Page.Locator(".hint, .form-text, span.text-muted, small").Filter(new() { HasTextString = text }).First;

    // Highlights something for a moment.
    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // Types into a time box, the way a person does: click, then the value.
    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // The list of a bootstrap-select, picked by the id of its select.
    private static async Task OpenPickerAsync(Scene scene, string selectId)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 700);
    }

    private static async Task TickAsync(Scene scene, string selectId, string text)
    {
        await scene.ClickAsync(scene.Page.Locator($"div.bootstrap-select:has(button[data-id='{selectId}']) .dropdown-item").Filter(new() { HasTextString = text }).First, pauseAfter: 500);
    }

    private static async Task ClosePickerAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    // The team filter of the rotations and coverage lists; picking a team reloads the list.
    private static async Task FilterTeamAsync(Scene scene, string team)
    {
        var picker = scene.Page.Locator("div.bootstrap-select:has(select[name='teamId']) button.dropdown-toggle").First;
        await scene.ClickAsync(picker, pauseAfter: 700);
        var item = scene.Page.Locator("div.bootstrap-select:has(select[name='teamId']) .dropdown-item").Filter(new() { HasTextString = team }).First;
        await scene.MoveToAsync(item);
        await scene.WaitForNavigationAsync(async () => await item.ClickAsync());
        await scene.PauseAsync(1000);
    }

    private static ILocator Row(Scene scene, string name)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;

    private static async Task ActionsAsync(Scene scene, string name, string action)
    {
        var row = Row(scene, name);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = action }).First, pauseAfter: 1500);
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(1200);
    }

    private static async Task TemplatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tpl-1", async () =>
        {
            await GoToAsync(scene, "Shift Templates");
            await ShowAsync(scene, Row(scene, "Day"), 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Late");
            await SetAsync(scene, scene.Page.Locator("#Start"), "12:00");
            await SetAsync(scene, scene.Page.Locator("#End"), "20:00");
            await ShowAsync(scene, Hint(scene, "next day"), 1800);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Segments"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("#Segments"), "15:00-15:15 Break\n16:30-17:00 Meal");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "The codes are"), 2200);
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Color"), pauseAfter: 300);
            await scene.Page.Locator("#Color").FillAsync("#1c7ed6");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("#Enabled").Locator("xpath=.."), 1800);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            var teams = scene.Page.Locator("#TeamIds");
            await teams.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await OpenPickerAsync(scene, "TeamIds");
            await scene.PauseAsync(900);
            await ClosePickerAsync(scene);
            await ShowAsync(scene, Hint(scene, "Leave empty for every team"), 1500);
            await OpenPickerAsync(scene, "RequiredSkillIds");
            await scene.PauseAsync(900);
            await ClosePickerAsync(scene);
            await ShowAsync(scene, Hint(scene, "The skills a worker needs"), 1500);
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Late"), 1500);
        });
    }

    private static string DayLabel => "Day (09:00-17:00)";

    private static async Task ChooseDayAsync(Scene scene, string slotLabel)
    {
        var select = scene.Page.Locator($"select[aria-label='{slotLabel}']").First;
        var label = await select.EvaluateAsync<string>("s => [...s.options].find(o => o.text.startsWith('Day')).text");
        await scene.SelectAsync(select, label, pauseAfter: 350);
    }

    private static async Task RotationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rot-1", async () =>
        {
            await GoToAsync(scene, "Rotations");
            await FilterTeamAsync(scene, "Service Desk");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Service Desk days");
            await ShowAsync(scene, scene.Page.Locator("#TeamId").Locator("xpath=.."), 1500);
            await ShowAsync(scene, scene.Page.Locator("#Enabled").Locator("xpath=.."), 1800);
        });

        await scene.StepAsync("rot-2", async () =>
        {
            var weeks = scene.Page.Locator("#WeekCount");
            await weeks.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(weeks, pauseAfter: 300);
            await weeks.FillAsync("2");
            await weeks.DispatchEventAsync("change");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Hint(scene, "The pattern repeats after"), 1500);

            foreach (var day in new[] { "Mon", "Tue", "Wed", "Thu", "Fri" })
            {
                await ChooseDayAsync(scene, $"Week 1, {day}");
            }

            foreach (var day in new[] { "Mon", "Tue", "Wed", "Thu" })
            {
                await ChooseDayAsync(scene, $"Week 2, {day}");
            }

            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rot-3", async () =>
        {
            var workers = scene.Page.Locator("#WorkerIds");
            await workers.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await OpenPickerAsync(scene, "WorkerIds");
            await TickAsync(scene, "WorkerIds", "Jamie Chen");
            await TickAsync(scene, "WorkerIds", "Sofia Reyes");
            await ClosePickerAsync(scene);
            await SetAsync(scene, scene.Page.Locator("#StartDate"), "2026-12-07");
            await ShowAsync(scene, Hint(scene, "The day workers you add now start week 1"), 1800);
        });

        await scene.StepAsync("rot-4", async () =>
        {
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Service Desk days"), 2000);
        });
    }

    private static async Task CoverageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cov-1", async () =>
        {
            await GoToAsync(scene, "Coverage");
            await FilterTeamAsync(scene, "Service Desk");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Phones");
            await ShowAsync(scene, scene.Page.Locator("#TeamId").Locator("xpath=.."), 1800);
        });

        await scene.StepAsync("cov-2", async () =>
        {
            var skill = scene.Page.Locator("#SkillId");
            await scene.HighlightAsync(skill.Locator("xpath=.."));
            await scene.PauseAsync(1200);
            await scene.SelectAsync(skill, "Spanish", pauseAfter: 1200);
            await scene.SelectAsync(skill, "Anyone on the team", pauseAfter: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cov-3", async () =>
        {
            var rows = scene.Page.Locator("#Rows");
            await rows.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(rows, pauseAfter: 300);
            await scene.TypeAsync(rows, string.Join('\n', new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" }.Select(day => $"{day} 09:00-17:00 1 2")), delay: 25);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Hint(scene, "One per line"), 2200);
        });

        await scene.StepAsync("cov-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#EffectiveFrom").Locator("xpath=ancestor::*[contains(@class,'mb-')][1]"), 2000);
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Phones"), 2000);
        });
    }

    private static async Task BoardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("board-1", async () =>
        {
            await GoToAsync(scene, "Shift Schedules");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Preview").Locator("a:has-text('Plan')").First);
            await scene.PauseAsync(1000);
            var apply = scene.Page.Locator("button:has-text('Apply Rotations')").First;
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Auto-Schedule')").First, 1200);
            await ShowAsync(scene, apply, 1200);
            await scene.ClickAsync(apply, pauseAfter: 200);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("board-2", async () =>
        {
            var coverage = scene.Page.Locator("tr").Filter(new() { HasTextString = "Coverage" }).Last;
            await ShowAsync(scene, coverage, 2500);
        });

        await scene.StepAsync("board-3", async () =>
        {
            await GoToAsync(scene, "Shift Templates");
            await ActionsAsync(scene, "Late", "Delete");
            await scene.ClickAsync(scene.Page.Locator(".modal.show button:has-text('Cancel')").First, pauseAfter: 900);
            await GoToAsync(scene, "Rotations");
            await ActionsAsync(scene, "Service Desk days", "Delete");
            await scene.ClickAsync(scene.Page.Locator(".modal.show button:has-text('Cancel')").First, pauseAfter: 900);
            await GoToAsync(scene, "Coverage");
            await FilterTeamAsync(scene, "Service Desk");
            await ActionsAsync(scene, "Phones", "Delete");
            await scene.ClickAsync(scene.Page.Locator(".modal.show button:has-text('Cancel')").First, pauseAfter: 900);
        });
    }
}
