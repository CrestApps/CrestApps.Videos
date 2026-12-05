using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // Collapses the admin menu, so the builder has the whole width.
    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private const string Team = "/Admin/reports/builder/edit/rb-visuals-team-activity";

    private static ILocator Visuals(Scene scene) => scene.Page.Locator(".report-designer-visuals");

    private static ILocator PreviewPane(Scene scene) => scene.Page.Locator(".report-designer-preview").First;

    // A setting of the Visuals card: the label, then the select that follows it.
    private static ILocator VSelect(Scene scene, string label)
        => Visuals(scene).Locator($"xpath=.//*[normalize-space(text())='{label}']/following::select[1]").First;

    // The block of a setting (its label and control), for a highlight.
    private static ILocator VBlock(Scene scene, string label)
        => Visuals(scene).Locator($"xpath=.//*[normalize-space(text())='{label}']/..").First;

    // A tick box of the Visuals card by its exact label.
    private static ILocator VTick(Scene scene, string label)
        => Visuals(scene).Locator(".form-check").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(label)}\s*$") }).First.Locator("input");

    // A tick box whose label carries a hint.
    private static ILocator VTickHint(Scene scene, string label)
        => Visuals(scene).Locator(".form-check").Filter(new() { HasTextString = label }).First.Locator("input");

    private static ILocator AddVisual(Scene scene, string kind)
        => Visuals(scene).Locator(".card-body button").Filter(new() { HasTextString = kind }).First;

    private static ILocator VisualRow(Scene scene, string text)
        => Visuals(scene).Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    // Opens Team activity in the builder with the room the preview needs, before the capture.
    private static async Task OpenTeamAsync(Scene scene, bool collapseData = false)
    {
        await scene.OpenAsync(Team);
        await CompactMenuAsync(scene);
        await scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First.ClickAsync();

        if (collapseData)
        {
            await scene.Page.Locator("button[aria-label='Collapse the data pane']").First.ClickAsync();
        }

        await scene.PauseAsync(1500);
    }

    private static async Task TablesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenTeamAsync(scene);
        await scene.StartCaptureAsync();
        var preview = PreviewPane(scene);

        await scene.StepAsync("tab-1", async () =>
        {
            await scene.HighlightAsync(Visuals(scene).GetByText("Without visuals the report shows one table of the result."));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(AddVisual(scene, "Table"), pauseAfter: 700);
            await scene.TypeAsync(Visuals(scene).Locator("xpath=.//label[normalize-space()='Title']/following::input[1]").First, "By campaign and agent", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("tab-2", async () =>
        {
            await scene.HighlightAsync(VBlock(scene, "Columns shown"));
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(VTick(scene, "Campaign"), pauseAfter: 500);
            await scene.ClickAsync(VTick(scene, "Assigned to"), pauseAfter: 500);
            await scene.ClickAsync(VTick(scene, "Activities"), pauseAfter: 900);
            await scene.ClickAsync(VTick(scene, "Campaign"), pauseAfter: 300);
            await scene.ClickAsync(VTick(scene, "Assigned to"), pauseAfter: 300);
            await scene.ClickAsync(VTick(scene, "Activities"), pauseAfter: 800);
        });

        await scene.StepAsync("tab-3", async () =>
        {
            await scene.HighlightAsync(VTickHint(scene, "Show totals"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(VTickHint(scene, "Show subtotals"), pauseAfter: 900);
            await scene.ScrollPreviewAsync(preview, 99999);
            await scene.HighlightAsync(preview.Locator("tr").Filter(new() { HasTextString = "Total" }).Last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("tab-4", async () =>
        {
            await scene.ScrollPreviewAsync(preview, -99999);
            await scene.ScrollPreviewAsync(preview, 220);
            await scene.HighlightAsync(preview.Locator("tr.table-info").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(preview.Locator("tr.table-info").Filter(new() { HasTextString = "Autumn renewals" }).Last);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tab-5", async () =>
        {
            await scene.ClickAsync(VTickHint(scene, "Let viewers sort by clicking a column header"), pauseAfter: 800);
            await scene.ScrollPreviewAsync(preview, -99999);
            await scene.HighlightAsync(preview.Locator("thead").First);
        });

        await scene.ClearHighlightsAsync();
    }

    // Ticks or unticks a box, only when it is not in that state yet.
    private static async Task EnsureAsync(Scene scene, ILocator box, bool wanted)
    {
        if (await box.IsCheckedAsync() != wanted)
        {
            await scene.ClickAsync(box, pauseAfter: 500);
        }
    }

    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    // Scrolls the preview to one of its visuals (0 is the first in the list), so the viewer sees it.
    private static async Task RevealAsync(Scene scene, int index)
    {
        await scene.PauseAsync(500);
        var section = scene.Page.Locator(".report-designer-preview .report-section").Nth(index);
        await section.EvaluateAsync("e => e.scrollIntoView({ behavior: 'smooth', block: 'center' })");
        await scene.PauseAsync(700);
    }

    private static ILocator Well(Scene scene, int index) => Visuals(scene).Locator(".rd-well").Nth(index);

    private static async Task ChartsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenTeamAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chart-1", async () =>
        {
            await scene.ClickAsync(AddVisual(scene, "Chart"), pauseAfter: 700);
            await RevealAsync(scene, 1);
            await scene.HighlightAsync(VBlock(scene, "Chart type"));
            await scene.SelectAsync(VSelect(scene, "Chart type"), "Horizontal bar", pauseAfter: 600);
            await RevealAsync(scene, 1);
            await scene.PauseAsync(500);
            await scene.SelectAsync(VSelect(scene, "Chart type"), "Pie", pauseAfter: 600);
            await RevealAsync(scene, 1);
            await scene.PauseAsync(500);
            await scene.SelectAsync(VSelect(scene, "Chart type"), "Bar", pauseAfter: 600);
            await RevealAsync(scene, 1);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("chart-2", async () =>
        {
            await scene.HighlightAsync(VBlock(scene, "Categories"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(VSelect(scene, "Categories"), "Assigned to", pauseAfter: 600);
            await RevealAsync(scene, 1);
            await scene.ClickAsync(VTick(scene, "Avg. attempts"), pauseAfter: 600);
            await RevealAsync(scene, 1);
        });

        await scene.StepAsync("chart-3", async () =>
        {
            await scene.SelectAsync(VSelect(scene, "Split into series by"), "Status", pauseAfter: 600);
            await RevealAsync(scene, 1);
            await scene.HighlightAsync(VBlock(scene, "Split into series by"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await EnsureAsync(scene, VTick(scene, "Stack series"), true);
            await RevealAsync(scene, 1);
            await scene.ClickAsync(VTick(scene, "Show legend"), pauseAfter: 800);
            await scene.ClickAsync(VTick(scene, "Show legend"), pauseAfter: 400);
            await RevealAsync(scene, 1);
        });

        await scene.StepAsync("chart-4", async () =>
        {
            await scene.SelectAsync(VSelect(scene, "Split into series by"), "None", pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, "channel", delay: 80);
            await scene.PauseAsync(500);
            await scene.DragToAsync(Field(scene, "Activities.Channel"), Well(scene, 2));
            await RevealAsync(scene, 1);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First, pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First, pauseAfter: 500);
        });
    }

    private static async Task MetricsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenTeamAsync(scene);
        await scene.StartCaptureAsync();
        var preview = PreviewPane(scene);

        await scene.StepAsync("met-1", async () =>
        {
            await scene.ClickAsync(AddVisual(scene, "Metrics"), pauseAfter: 700);
            await RevealAsync(scene, 2);
            await scene.HighlightAsync(VBlock(scene, "Values"));
            await scene.ClickAsync(VTick(scene, "Avg. attempts"), pauseAfter: 900);
            await scene.ClickAsync(VTick(scene, "Avg. attempts"), pauseAfter: 900);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("piv-1", async () =>
        {
            await scene.ClickAsync(AddVisual(scene, "Pivot table"), pauseAfter: 1000);
            await scene.HighlightAsync(VBlock(scene, "Rows"));
            await scene.PauseAsync(600);
            await EnsureAsync(scene, VTick(scene, "Campaign"), false);
            await EnsureAsync(scene, VTick(scene, "Assigned to"), true);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(VBlock(scene, "Columns across"));
            await scene.SelectAsync(VSelect(scene, "Columns across"), "Status", pauseAfter: 900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(VBlock(scene, "Values"));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await RevealAsync(scene, 3);
        });

        await scene.StepAsync("piv-2", async () =>
        {
            await scene.HighlightAsync(VTickHint(scene, "Show totals"));
            await scene.ClickAsync(VTickHint(scene, "Show totals"), pauseAfter: 700);
            await scene.ClickAsync(VTickHint(scene, "Show totals"), pauseAfter: 700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(preview.Locator("table").Last);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ArrangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenTeamAsync(scene);
        await scene.PauseAsync(0);
        var section = scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First;
        var preview = PreviewPane(scene);
        await scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First.ClickAsync();
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        async Task MoveUpAsync(string name, int times)
        {
            for (var i = 0; i < times; i++)
            {
                await scene.ClickAsync(VisualRow(scene, name).Locator("button[aria-label='Move up']"), pauseAfter: 600);
            }
        }

        await scene.StepAsync("room-1", async () =>
        {
            await scene.ClickAsync(section, pauseAfter: 1200);
            await scene.ClickAsync(section, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Collapse the data pane']").First, pauseAfter: 1200);
            await scene.MoveToAsync(scene.Page.Locator("button[aria-label='Collapse the properties pane']").First);
            await scene.HighlightAsync(scene.Page.Locator("button[aria-label='Collapse the properties pane']").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Refresh" }).First, pauseAfter: 1000);
        });

        await scene.StepAsync("arr-1", async () =>
        {
            await scene.ClickAsync(VisualRow(scene, "Chart"), pauseAfter: 900);
            await scene.HighlightAsync(VBlock(scene, "Width"));
            await scene.SelectAsync(VSelect(scene, "Width"), "Half", pauseAfter: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("arr-2", async () =>
        {
            await MoveUpAsync("Metrics", 2);
            await MoveUpAsync("Chart", 1);
            await MoveUpAsync("Pivot table", 1);
            await scene.MoveToAsync(VisualRow(scene, "Pivot table").Locator("button[aria-label='Remove']"));
            await scene.HighlightAsync(VisualRow(scene, "Pivot table").Locator("button[aria-label='Remove']"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("arr-3", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Run report" }).First);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 250);
            await scene.MoveToAsync(scene.Page.Locator(".report-document table thead th").Nth(4));
            await scene.PauseAsync(600);
        });
    }
}
