using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Report Builder filters" video, one method per "clip" of storyboard.json.
/// Each clip opens the report and continues from the draft the clip before left, so record them in this order.
/// </summary>
public static class Scenes
{
    private const string ReportTitle = "Activities by agent and status";

    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-dates", DatesAsync),
        ("05-result", ResultAsync),
        ("06-viewers", ViewersAsync),
        ("07-run", RunAsync),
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

    // The builder.
    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    // A pill of the Filters shelf (a field can also be a column: Status).
    private static ILocator FilterPill(Scene scene, string text)
        => Shelf(scene, "filters").Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator ColumnPill(Scene scene, string text)
        => Shelf(scene, "columns").Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator Properties(Scene scene) => scene.Page.Locator(".report-designer-properties");

    private static ILocator Property(Scene scene, string label)
        => Properties(scene).Locator(".mb-2").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).First;

    private static ILocator Check(Scene scene, string label)
        => Properties(scene).Locator(".form-check").Filter(new() { HasTextString = label }).First.Locator("input");

    private static ILocator ResultRows(Scene scene)
        => scene.Page.GetByText(new Regex(@"^\d+ result rows?$")).First;

    // The filter icon of a field in the Data pane: one click adds the filter.
    private static async Task AddToFiltersAsync(Scene scene, string key, int pauseAfter = 500)
        => await scene.ClickAsync(Field(scene, key).Locator("[title='Add to filters'], [aria-label='Add to filters']").First, pauseAfter: pauseAfter);

    private static async Task RemoveFilterAsync(Scene scene, string text, int pauseAfter = 500)
        => await scene.ClickAsync(FilterPill(scene, text).Locator("button[aria-label^='Remove']"), pauseAfter: pauseAfter);

    // Opens the builder on the report, before the capture starts.
    private static async Task OpenReportAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var item = scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = ReportTitle }).First;
        var href = await item.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.Page.EvaluateAsync("() => { localStorage.removeItem('crestapps-report-designer-layout'); if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await scene.PauseAsync(1800);
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.Channel"), Shelf(scene, "filters"), 200);
            await scene.PauseAsync(600);
            var icon = Field(scene, "Activities.Channel").Locator("[title='Add to filters'], [aria-label='Add to filters']").First;
            await scene.MoveToAsync(icon);
            await scene.HighlightAsync(icon);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("add-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Condition"));
            await scene.PauseAsync(1500);
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is", pauseAfter: 500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Property(scene, "Value").Locator("input, select").First, "Phone", delay: 90);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is one of", pauseAfter: 700);
            await scene.HighlightAsync(Property(scene, "Values"));
            await Property(scene, "Values").Locator("textarea").FillAsync(string.Empty);
            await scene.TypeAsync(Property(scene, "Values").Locator("textarea"), "phone\nsms", delay: 70);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAsync(ColumnPill(scene, "Status").Locator("button").Nth(1), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.GetByText("Filter on this field").Filter(new() { Visible = true }).First, pauseAfter: 1500);
            await RemoveFilterAsync(scene, "Status", pauseAfter: 800);
        });
    }

    private static async Task DatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("date-1", async () =>
        {
            await scene.ClickAsync(FilterPill(scene, "Created").Locator("button").First, pauseAfter: 600);
            await scene.HighlightAsync(Property(scene, "Condition"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Default period"));
            var period = Property(scene, "Default period").Locator("select");
            await scene.SelectAsync(period, "Today", pauseAfter: 700);
            await scene.SelectAsync(period, "Last year", pauseAfter: 700);
            await scene.SelectAsync(period, "Last 90 days", pauseAfter: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("date-2", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.ScheduledUtc"), Shelf(scene, "filters"), 260);
            await scene.PauseAsync(500);
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is between", pauseAfter: 800);
            await scene.HighlightAsync(Property(scene, "Between"));
            var from = Property(scene, "Between").Locator("input").First;
            await scene.ClickAsync(from, pauseAfter: 200);
            await from.FillAsync(DateTime.Today.AddDays(-14).ToString("yyyy-MM-dd") + "T00:00");
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("date-3", async () =>
        {
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is in the last number of days", pauseAfter: 600);
            await scene.TypeAsync(Property(scene, "Days").Locator("input").First, "7", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(500);
            await AddToFiltersAsync(scene, "Activities.Attempts", pauseAfter: 400);
            await scene.HighlightAsync(Property(scene, "Condition"));
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is at least (on or after)", pauseAfter: 500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Property(scene, "Value").Locator("input").First, "2", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(600);
            await RemoveFilterAsync(scene, "Scheduled", pauseAfter: 400);
            await RemoveFilterAsync(scene, "Attempts", pauseAfter: 500);
        });
    }

    private static async Task ResultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            await Field(scene, "$count").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.DragToAsync(Field(scene, "$count"), Shelf(scene, "filters"), 330);
            await scene.PauseAsync(600);
            await scene.HighlightAsync(Property(scene, "Applies to"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Column"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("res-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Condition"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Property(scene, "Value").Locator("input").First, "10", delay: 90);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ViewersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("view-1", async () =>
        {
            await scene.ClickAsync(FilterPill(scene, "Channel").Locator("button").First, pauseAfter: 800);
            await scene.ClickAsync(Check(scene, "Let viewers change this filter"), pauseAfter: 1000);
            await scene.HighlightAsync(FilterPill(scene, "Channel"));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("view-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Filter label"));
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Control"));
            await scene.PauseAsync(1200);
            await scene.SelectAsync(Property(scene, "Control").Locator("select"), "List with several choices", pauseAfter: 1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Choices"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("view-3", async () =>
        {
            await scene.ClickAsync(FilterPill(scene, "Created").Locator("button").First, pauseAfter: 400);
            await scene.HighlightAsync(Property(scene, "Control"));
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await AddToFiltersAsync(scene, "Activities.Attempts", pauseAfter: 300);
            await scene.ClickAsync(Check(scene, "Let viewers change this filter"), pauseAfter: 300);
            await scene.SelectAsync(Property(scene, "Control").Locator("select"), "Number range", pauseAfter: 600);
            await AddToFiltersAsync(scene, "Activities.AiEscalated", pauseAfter: 300);
            await scene.ClickAsync(Check(scene, "Let viewers change this filter"), pauseAfter: 300);
            await scene.SelectAsync(Property(scene, "Control").Locator("select"), "Yes or no", pauseAfter: 600);
            await scene.OffCameraAsync(async () =>
            {
                await FilterPill(scene, "Escalated by AI").Locator("button[aria-label^='Remove']").ClickAsync();
                await FilterPill(scene, "Attempts").Locator("button[aria-label^='Remove']").ClickAsync();
                await scene.PauseAsync(800);
            });
        });

        await scene.StepAsync("view-4", async () =>
        {
            var form = scene.Page.Locator("form[data-preview-filters]");
            await form.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(form);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var picker = form.Locator(".bootstrap-select").Last;
            await scene.ClickAsync(picker.Locator(".dropdown-toggle"), pauseAfter: 800);
            await scene.ClickAsync(picker.Locator(".dropdown-menu button, .dropdown-menu .dropdown-item").Filter(new() { HasTextString = "Deselect All" }).First, pauseAfter: 400);
            await scene.ClickAsync(picker.Locator(".dropdown-menu .dropdown-item").Filter(new() { HasTextString = "Phone" }).First, pauseAfter: 500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(form.Locator("button").Filter(new() { HasTextString = "Apply" }).First, pauseAfter: 2000);
        });
    }

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Publish" }).First.ClickAsync();
                await scene.PauseAsync(1800);
                var run = scene.Page.Locator("[data-report-designer] a").Filter(new() { HasTextString = "Run report" }).First;
                await scene.WaitForNavigationAsync(() => run.ClickAsync());
                await scene.PauseAsync(1200);
            });
            await scene.HighlightAsync(scene.Page.Locator("form").Filter(new() { HasText = "Created" }).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var created = scene.Page.Locator("select").First;
            await scene.SelectAsync(created, "Last 30 days", pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextString = "Show" }).First, pauseAfter: 1800);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("table").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("select").First, "Today", pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextString = "Show" }).First, pauseAfter: 2500);
        });

        await scene.StepAsync("run-3", async () =>
        {
            var reset = scene.Page.Locator("button, a").Filter(new() { HasTextString = "Reset Filters" }).First;
            await scene.MoveToAsync(reset);
            await scene.HighlightAsync(reset);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(reset, pauseAfter: 2500);
        });
    }
}
