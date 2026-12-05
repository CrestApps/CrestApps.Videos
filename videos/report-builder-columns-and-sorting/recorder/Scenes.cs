using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Report Builder columns and sorting" video, one method per "clip" of storyboard.json.
/// Each clip opens the report and continues from the draft the clip before left, so record them in this order.
/// </summary>
public static class Scenes
{
    private const string ReportTitle = "Activities by campaign and agent";

    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-measures", MeasuresAsync),
        ("04-transforms", TransformsAsync),
        ("05-format", FormatAsync),
        ("06-sort", SortAsync),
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

    private static ILocator Properties(Scene scene) => scene.Page.Locator(".report-designer-properties");

    private static ILocator Property(Scene scene, string label)
        => Properties(scene).Locator(".mb-2").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).First;

    private static ILocator Check(Scene scene, string label)
        => Properties(scene).Locator(".form-check").Filter(new() { HasTextString = label }).First.Locator("input");

    private static ILocator Search(Scene scene)
        => scene.Page.Locator(".report-designer-data input[type=search], .report-designer-data input").First;

    private static ILocator AddSort(Scene scene)
        => scene.Page.Locator("select[aria-label='Add sort']").First;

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
    private static async Task OpenReportAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var item = scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = ReportTitle }).First;
        var href = await item.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.Page.EvaluateAsync("() => { localStorage.removeItem('crestapps-report-designer-layout'); if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await scene.PauseAsync(1800);
    }

    private static async Task MeasuresAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("m-1", async () =>
        {
            await scene.HighlightAsync(Shelf(scene, "columns"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(ResultRows(scene));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("m-2", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.Attempts"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("m-3", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Aggregate"));
            await scene.PauseAsync(1500);
            await scene.SelectAsync(Property(scene, "Aggregate").Locator("select"), "Average", pauseAfter: 1000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("m-4", async () =>
        {
            await scene.TypeAsync(Search(scene), "contact", delay: 40);
            await scene.PauseAsync(300);
            await scene.DragToAsync(Field(scene, "Activities.ContactContentItemId"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(1200);
            await scene.SelectAsync(Property(scene, "Aggregate").Locator("select"), "Count distinct", pauseAfter: 600);
            await Search(scene).FillAsync(string.Empty);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("m-5", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Aggregate"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.DragToAsync(Field(scene, "$count"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task TransformsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("t-1", async () =>
        {
            await scene.TypeAsync(Search(scene), "created", delay: 40);
            await scene.PauseAsync(300);
            await scene.DragToAsync(Field(scene, "Activities.CreatedUtc"), Shelf(scene, "columns"), -300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("t-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Transform"));
            await scene.SelectAsync(Property(scene, "Transform").Locator("select"), "Month", pauseAfter: 1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("t-3", async () =>
        {
            await scene.SelectAsync(Property(scene, "Transform").Locator("select"), "Day of week", pauseAfter: 1800);
            await scene.SelectAsync(Property(scene, "Transform").Locator("select"), "Hour of day", pauseAfter: 1800);
            await scene.SelectAsync(Property(scene, "Transform").Locator("select"), "Month", pauseAfter: 600);
        });

        await scene.StepAsync("t-4", async () =>
        {
            await Search(scene).FillAsync(string.Empty);
            await scene.ClickAsync(PillButton(scene, "Campaign"), pauseAfter: 400);
            await scene.HighlightAsync(Property(scene, "Transform"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PillButton(scene, "Attempts"), pauseAfter: 400);
            await scene.HighlightAsync(Property(scene, "Transform"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task FormatAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("f-1", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "Attempts"), pauseAfter: 500);
            await scene.HighlightAsync(Property(scene, "Header"));
            await scene.PauseAsync(1000);
            await scene.TypeAsync(Property(scene, "Header").Locator("input"), "Avg. attempts", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("f-2", async () =>
        {
            await scene.ClickAsync(Property(scene, "Format").Locator("button[aria-label='Common formats']"), pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator(".rd-format-option").Filter(new() { HasTextString = "One decimal" }).First, pauseAfter: 900);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("f-3", async () =>
        {
            await ShowShelvesAsync(scene);
            await scene.ClickAsync(PillButton(scene, "Created"), pauseAfter: 300);
            await scene.ClickAsync(Property(scene, "Format").Locator("button[aria-label='Common formats']"), pauseAfter: 1000);
            await scene.ClickAsync(scene.Page.Locator(".rd-format-option").Filter(new() { HasTextString = "Month and year" }).First, pauseAfter: 500);
            await scene.HighlightAsync(Property(scene, "Format").Locator("input").First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await ShowRowsAsync(scene);
        });

        await scene.StepAsync("f-4", async () =>
        {
            await ShowShelvesAsync(scene);
            await scene.ClickAsync(PillButton(scene, "Contact ID"), pauseAfter: 400);
            await Check(scene, "Hide from tables").ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(Check(scene, "Hide from tables"), pauseAfter: 1500);
            await Properties(scene).GetByText("Field:").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await scene.HighlightAsync(Properties(scene).GetByText("Field:").First);
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Check(scene, "Hide from tables"), pauseAfter: 400);
        });
    }

    private static async Task SortAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("s-1", async () =>
        {
            await scene.DragToAsync(Pill(scene, "Assigned to"), Pill(scene, "Campaign"), -30);
            await scene.PauseAsync(500);
            await scene.DragToAsync(Pill(scene, "Assigned to"), Pill(scene, "Campaign"), 30);
            await scene.PauseAsync(300);
            await scene.ClickAsync(Pill(scene, "Contact ID").Locator("button[aria-label^='Remove']"), pauseAfter: 500);
        });

        await scene.StepAsync("s-2", async () =>
        {
            await scene.SelectAsync(AddSort(scene), "Number of rows", pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".report-designer-shelves button[title='Change direction']").First, pauseAfter: 900);
            await scene.SelectAsync(AddSort(scene), "Campaign", pauseAfter: 700);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("s-3", async () =>
        {
            var limit = scene.Page.Locator("#report-designer-limit");
            await ShowShelvesAsync(scene);
            await scene.TypeAsync(limit, "5", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1200);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(2000);
            await ShowShelvesAsync(scene);
            await limit.FillAsync(string.Empty);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(800);
        });
    }
}
