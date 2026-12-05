using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Report Builder cross-tabs and colors" video, one method per "clip" of storyboard.json.
/// Each clip opens the report and continues from the draft the clip before left, so record them in this order.
/// </summary>
public static class Scenes
{
    private const string ReportTitle = "Outcomes by agent";

    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-crosstab", CrosstabAsync),
        ("04-menus", MenusAsync),
        ("05-formulas", FormulasAsync),
        ("06-colors", ColorsAsync),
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
    private static async Task OpenReportAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var item = scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(ReportTitle) + @"\b") }).First;
        var href = await item.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.Page.EvaluateAsync("() => { localStorage.removeItem('crestapps-report-designer-layout'); if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await scene.PauseAsync(1800);
    }

    private static async Task CrosstabAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ct-1", async () =>
        {
            await scene.HighlightAsync(Shelf(scene, "columns"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Shelf(scene, "rows"));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(ResultRows(scene));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ct-2", async () =>
        {
            await scene.DragToAsync(Pill(scene, "Assigned to"), Shelf(scene, "rows"));
            await scene.PauseAsync(1000);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ct-3", async () =>
        {
            var total = scene.Page.Locator("table th").Filter(new() { HasTextString = "Total" }).Last;
            await scene.HighlightAsync(total);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            var row = scene.Page.Locator("table tr").Filter(new() { HasTextString = "Total" }).Last;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(row);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ct-4", async () =>
        {
            await ShowShelvesAsync(scene);
            await scene.DragToAsync(Field(scene, "Activities.Channel"), Shelf(scene, "rows"), 150);
            await scene.PauseAsync(1800);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1500);
            await ShowShelvesAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Remove: Channel']").First, pauseAfter: 800);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(800);
        });
    }

    private static async Task MenusAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("menu-1", async () =>
        {
            await scene.ClickAsync(PillMenu(scene, "Disposition"), pauseAfter: 600);
            await scene.HighlightAsync(MenuItem(scene, "Dimension"));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(MenuItem(scene, "Measure"));
            await scene.HighlightAsync(MenuItem(scene, "Measure"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(MenuItem(scene, "Transform"));
            await scene.HighlightAsync(MenuItem(scene, "Transform"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(MenuItem(scene, "Sort ascending"));
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(MenuItem(scene, "Sort descending"));
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(MenuItem(scene, "Filter on this field"));
            await scene.HighlightAsync(MenuItem(scene, "Filter on this field"));
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("menu-2", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            await scene.ClickAsync(PillButton(scene, "Disposition"), pauseAfter: 500);
            await scene.ClickAsync(PillMenu(scene, "Disposition"), pauseAfter: 500);
            await scene.HighlightAsync(MenuItem(scene, "Move to Rows"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Shelf"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            foreach (var item in new[] { "Format and colors", "Link", "Hide from tables", "Remove" })
            {
                await scene.HighlightAsync(MenuItem(scene, item));
                await scene.PauseAsync(1200);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("menu-3", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            await scene.ClickAsync(FieldMenu(scene, "Channel"), pauseAfter: 700);
            foreach (var item in new[] { "Add to Columns", "Add to Rows", "Add to filters" })
            {
                await scene.HighlightAsync(MenuItem(scene, item));
                await scene.PauseAsync(1300);
                await scene.ClearHighlightsAsync();
            }
        });
    }

    private static async Task FormulasAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);
        await scene.StartCaptureAsync();
        var modal = scene.Page.Locator(".modal.show");

        await scene.StepAsync("qf-1", async () =>
        {
            await scene.TypeAsync(Search(scene), "minutes", delay: 40);
            await scene.PauseAsync(500);
            await scene.ClickAsync(FieldMenu(scene, "Minutes to complete"), pauseAfter: 600);
            await scene.ClickAsync(MenuItem(scene, "New calculated field"), pauseAfter: 600);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator(".rd-submenu:visible button.dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*Average\\s*$") }).First, pauseAfter: 800);
        });

        await scene.StepAsync("qf-2", async () =>
        {
            await scene.HighlightAsync(modal.Locator("input").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(modal.Locator("textarea").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            var quick = modal.Locator("button.rd-quick-formula, button[title='Insert a common formula']").First;
            await scene.HighlightAsync(quick);
            await scene.ClickAsync(quick, pauseAfter: 1200);
            await scene.ClickAsync(modal.Locator(".modal-title").First, pauseAfter: 400);
            await scene.ClearHighlightsAsync();
            var functions = modal.Locator("input[placeholder*='Search functions'], input[aria-label*='Search functions']").First;
            await scene.TypeAsync(functions, "round", delay: 60);
            await scene.PauseAsync(800);
            await functions.FillAsync(string.Empty);
            await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Check" }).First, pauseAfter: 1200);
            await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Apply" }).First, pauseAfter: 800);
        });

        await scene.StepAsync("qf-3", async () =>
        {
            await Search(scene).FillAsync(string.Empty);
            await scene.PauseAsync(400);
            var calculated = scene.Page.Locator(".report-designer-field").Filter(new() { HasTextString = "Average of Minutes to complete" }).First;
            await calculated.ScrollIntoViewIfNeededAsync();
            await scene.DragToAsync(calculated, Shelf(scene, "columns"), 300);
            await scene.PauseAsync(1200);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("qf-4", async () =>
        {
            await ShowShelvesAsync(scene);
            await scene.ClickAsync(PillMenu(scene, "Number of rows"), pauseAfter: 500);
            await scene.ClickAsync(MenuItem(scene, "Move to Rows"), pauseAfter: 500);
            await scene.ClickAsync(PillMenu(scene, "Average of Minutes to complete"), pauseAfter: 500);
            await scene.ClickAsync(MenuItem(scene, "Move to Rows"), pauseAfter: 800);
        });

        await scene.StepAsync("qf-5", async () =>
        {
            var calculated = scene.Page.Locator(".report-designer-field").Filter(new() { HasTextString = "Average of Minutes to complete" }).First;
            await calculated.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(calculated.Locator("button[aria-label^='Edit formula'], button[title='Edit formula']").First, pauseAfter: 900);
            var delete = modal.Locator("button").Filter(new() { HasTextString = "Delete" }).First;
            await scene.HighlightAsync(delete);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task ColorsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene);

        // Before the capture: the cross-tab of ct-2 with one measure.
        await PillMenu(scene, "Assigned to").ClickAsync();
        await MenuItem(scene, "Move to Rows").ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("color-1", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "Number of rows"), pauseAfter: 600);
            var fill = Properties(scene).Locator("button[aria-label^='Header fill']").First;
            await fill.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            foreach (var box in new[] { "Header text", "Header fill", "Cell text", "Cell fill" })
            {
                var button = Properties(scene).Locator($"button[aria-label^='{box}']").First;
                await scene.HighlightAsync(button);
                await scene.PauseAsync(800);
                await scene.ClearHighlightsAsync();
            }

            await scene.ClickAsync(fill, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".rd-palette .rd-swatch[title='#CFE2FF']").First, pauseAfter: 900);
        });

        await scene.StepAsync("color-2", async () =>
        {
            var scale = Property(scene, "Color scale");
            await scale.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(scale.Locator("select"), "White to blue", pauseAfter: 1200);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("color-3", async () =>
        {
            await ShowShelvesAsync(scene);
            var add = Properties(scene).Locator("button").Filter(new() { HasTextString = "Add red, orange, green" }).First;
            await add.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(add, pauseAfter: 1500);
            await scene.HighlightAsync(Properties(scene).Locator(".rd-color-rule").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("color-4", async () =>
        {
            var rules = Properties(scene).Locator(".rd-color-rule");
            await scene.TypeAsync(rules.Nth(0).Locator("input[aria-label='Value']"), "3", delay: 80);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.TypeAsync(rules.Nth(1).Locator("input[aria-label='From']"), "3", delay: 80);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.TypeAsync(rules.Nth(1).Locator("input[aria-label='To']"), "8", delay: 80);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.TypeAsync(rules.Nth(2).Locator("input[aria-label='Value']"), "8", delay: 80);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(800);
            await ShowRowsAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("color-5", async () =>
        {
            await ShowShelvesAsync(scene);
            var add = Properties(scene).Locator("button").Filter(new() { HasTextString = "Add rule" }).First;
            await add.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(add, pauseAfter: 800);
            var rule = Properties(scene).Locator(".rd-color-rule").Nth(3);
            await rule.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(rule.Locator("select[aria-label='Condition']"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(rule.Locator("button[aria-label='Move up']"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(rule.Locator("select[aria-label='Paint']"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(rule.Locator("button[aria-label^='Remove']").First, pauseAfter: 800);
        });

        await scene.StepAsync("color-6", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Publish" }).First.ClickAsync();
                await scene.PauseAsync(1800);
                var run = scene.Page.Locator("[data-report-designer] a").Filter(new() { HasTextString = "Run report" }).First;
                await scene.WaitForNavigationAsync(() => run.ClickAsync());
                await scene.PauseAsync(1200);
            });
            var totalColumn = scene.Page.Locator("table th").Filter(new() { HasTextString = "Total" }).Last;
            await scene.HighlightAsync(totalColumn);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            var totalRow = scene.Page.Locator("table tr").Filter(new() { HasTextString = "Total" }).Last;
            await scene.HighlightAsync(totalRow);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button:visible, a:visible").Filter(new() { HasTextString = "Export" }).First, pauseAfter: 2500);
        });
    }
}
