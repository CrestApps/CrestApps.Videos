using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Report Builder table calculations and reference lines" video, one method per "clip" of storyboard.json.
/// Each clip opens the report and continues from the draft the clip before left, so record them in this order.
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
        ("03-show-as", ShowAsAsync),
        ("04-change", ChangeAsync),
        ("05-compute-along", ComputeAlongAsync),
        ("06-lines", LinesAsync),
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

    private static ILocator Pill(Scene scene, string text)
        => scene.Page.Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator PillButton(Scene scene, string text)
        => Pill(scene, text).Locator("button").First;

    private static ILocator PillMenu(Scene scene, string text)
        => scene.Page.Locator($"button[aria-label=\"Column options: {text}\"]").First;

    private static ILocator FieldMenu(Scene scene, string label)
        => scene.Page.Locator($"button[aria-label=\"More options: {label}\"]").First;

    private static ILocator MenuItem(Scene scene, string text)
        => scene.Page.Locator(".dropdown-menu.rd-menu:visible button.dropdown-item, .rd-submenu:visible button.dropdown-item")
            .Filter(new() { HasTextString = text }).First;

    private static ILocator Properties(Scene scene) => scene.Page.Locator(".report-designer-properties");

    private static ILocator Property(Scene scene, string label)
        => Properties(scene).Locator(".mb-2").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).First;

    private static ILocator Search(Scene scene)
        => scene.Page.Locator(".report-designer-data input[type=search], .report-designer-data input").First;

    private static ILocator ResultRows(Scene scene)
        => scene.Page.GetByText(new Regex(@"^\d+ result rows?$")).First;

    // Scrolls the middle column so the rows of the preview show, and back to the shelves.
    private static async Task ShowRowsAsync(Scene scene)
    {
        await scene.MoveToAsync(ResultRows(scene));
        await scene.ScrollAsync(0, 320, steps: 6);
    }

    private static async Task ShowShelvesAsync(Scene scene)
    {
        await scene.MoveToAsync(ResultRows(scene));
        await scene.ScrollAsync(0, -600, steps: 6);
    }

    // Opens the builder on the report, before the capture starts.
    private static async Task OpenReportAsync(Scene scene, string id)
    {
        await scene.OpenAsync("/Admin/reports/builder/edit/" + id);
        await scene.Page.EvaluateAsync("() => { localStorage.removeItem('crestapps-report-designer-layout'); if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await scene.PauseAsync(1800);
    }

    private static ILocator Visuals(Scene scene) => scene.Page.Locator(".report-designer-visuals");

    private static ILocator PreviewTable(Scene scene) => scene.Page.Locator("table").First;

    private static ILocator Cell(Scene scene, int column, string position)
        => scene.Page.Locator($"table tbody tr:{position}-child td:nth-child({column})").First;


    private static async Task ShowAsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "activities-by-status");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sa-1", async () =>
        {
            await scene.HighlightAsync(PreviewTable(scene));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PillMenu(scene, "Number of rows"), pauseAfter: 700);
            await scene.MoveToAsync(MenuItem(scene, "Show as"));
            await scene.HighlightAsync(MenuItem(scene, "Show as"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(MenuItem(scene, "Percent of total"), pauseAfter: 1000);
        });

        await scene.StepAsync("sa-2", async () =>
        {
            var header = scene.Page.Locator("table th").Filter(new() { HasTextString = "% of total" }).First;
            await scene.HighlightAsync(header);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Cell(scene, 2, "first"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sa-3", async () =>
        {
            var calculated = scene.Page.Locator(".report-designer-field").Filter(new() { HasTextString = "Number of rows" }).Last;
            await calculated.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.DragToAsync(calculated, Shelf(scene, "columns"), 300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sa-4", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "% of total"), pauseAfter: 600);
            var showAs = Property(scene, "Show as");
            await scene.HighlightAsync(showAs);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(showAs.Locator("select"), "Rank", pauseAfter: 1500);
        });

        await scene.StepAsync("sa-5", async () =>
        {
            var showAs = Property(scene, "Show as");
            await scene.SelectAsync(showAs.Locator("select"), "Running total", pauseAfter: 1200);
            var sort = scene.Page.Locator("select[aria-label='Add sort']").First.Locator("xpath=..");
            await scene.HighlightAsync(sort);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var last = Cell(scene, 2, "last");
            await last.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sa-6", async () =>
        {
            var total = scene.Page.Locator("table tr").Filter(new() { HasTextString = "Total" }).Last;
            await total.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(total);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "activities-per-week");
        await scene.Page.Locator("button[aria-label='Collapse the data pane']").First.ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ch-1", async () =>
        {
            await scene.HighlightAsync(PreviewTable(scene));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PillButton(scene, "Number of rows"), pauseAfter: 600);
            await scene.SelectAsync(Property(scene, "Show as").Locator("select"), "Difference from previous", pauseAfter: 1500);
        });

        await scene.StepAsync("ch-2", async () =>
        {
            await scene.SelectAsync(Property(scene, "Show as").Locator("select"), "Percent difference from previous", pauseAfter: 1500);
        });

        await scene.StepAsync("ch-3", async () =>
        {
            var header = Property(scene, "Header").Locator("input").First;
            await scene.ClickAsync(header, pauseAfter: 300);
            await scene.TypeAsync(header, "Change", delay: 70);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ch-4", async () =>
        {
            await scene.ClickAsync(Property(scene, "Format").Locator("button[aria-label='Common formats']"), pauseAfter: 600);
            await scene.HighlightAsync(scene.Page.Locator(".rd-format-option").First.Locator("xpath=.."));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            var format = Property(scene, "Format").Locator("input").First;
            await scene.ClickAsync(format, pauseAfter: 300);
            await scene.TypeAsync(format, "P0", delay: 90);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ComputeAlongAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "statuses-by-channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ca-1", async () =>
        {
            await scene.HighlightAsync(Shelf(scene, "rows"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Shelf(scene, "columns"));
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(PreviewTable(scene));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ca-2", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "Number of rows"), pauseAfter: 600);
            await scene.HighlightAsync(Property(scene, "Show as"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Compute along"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            var rows = scene.Page.Locator("table tbody tr");
            var count = Math.Min(await rows.CountAsync(), 7);
            for (var i = 0; i < count; i++)
            {
                await scene.HighlightAsync(rows.Nth(i).Locator("td:nth-child(2)").First);
                await scene.PauseAsync(350);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("ca-3", async () =>
        {
            var along = Property(scene, "Compute along");
            await scene.SelectAsync(along.Locator("select"), "Across the columns", pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator("table tbody tr").First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(along.Locator("select"), "Over the whole table", pauseAfter: 1500);
        });
    }

    private static async Task LinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "activities-per-week");
        await scene.Page.Locator("button[aria-label='Collapse the data pane']").First.ClickAsync();
        await scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First.ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();
        var visuals = Visuals(scene);
        var lines = visuals.Locator(".rd-reference-line");

        await scene.StepAsync("rl-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-preview canvas").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(visuals.Locator(".list-group-item").Filter(new() { HasTextString = "Activities per week" }).First, pauseAfter: 800);
            var heading = visuals.GetByText("Reference lines").First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(visuals.Locator("button").Filter(new() { HasTextString = "Add reference line" }).First, pauseAfter: 1200);
        });

        await scene.StepAsync("rl-2", async () =>
        {
            await scene.HighlightAsync(lines.First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(lines.First.Locator("select[aria-label='Line at']"), "Median", pauseAfter: 1300);
            await scene.SelectAsync(lines.First.Locator("select[aria-label='Line at']"), "Average", pauseAfter: 800);
        });

        await scene.StepAsync("rl-3", async () =>
        {
            await scene.ClickAsync(visuals.Locator("button").Filter(new() { HasTextString = "Add reference line" }).First, pauseAfter: 800);
            var second = lines.Nth(1);
            await scene.SelectAsync(second.Locator("select[aria-label='Line at']"), "Constant", pauseAfter: 800);
            var value = second.Locator("input[aria-label='Value']");
            await scene.ClickAsync(value, pauseAfter: 300);
            await scene.TypeAsync(value, "40", delay: 90);
            var label = second.Locator("input[aria-label='Label']");
            await scene.ClickAsync(label, pauseAfter: 300);
            await scene.TypeAsync(label, "Target", delay: 90);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rl-4", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-preview canvas").First);
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rl-5", async () =>
        {
            ILocator Select(string label)
                => visuals.Locator($"xpath=.//*[normalize-space(text())='{label}']/following::select[1]").First;

            await scene.SelectAsync(Select("Chart type"), "Pie", pauseAfter: 2500);
            await scene.SelectAsync(Select("Chart type"), "Bar", pauseAfter: 2000);
        });
    }
}
