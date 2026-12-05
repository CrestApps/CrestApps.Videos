using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static ILocator Property(Scene scene, string label)
        => scene.Page.Locator(".report-designer-properties .mb-2, .report-designer-properties .mb-3").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).Last;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator Source(Scene scene, string name)
        => Modal(scene).Locator("nav .nav-link").Filter(new() { HasTextString = name }).First;

    private static ILocator DataSetCard(Scene scene, string title)
        => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;

    private static ILocator DataSetInPane(Scene scene, string title)
        => scene.Page.Locator(".report-designer-dataset").Filter(new() { Has = scene.Page.Locator($"[title='{title}']") }).First;

    private static ILocator PreviewTable(Scene scene) => scene.Page.Locator(".report-designer-preview table").First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static async Task OpenDesignAsync(Scene scene, string title)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var item = scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = title }).First;
        var href = await item.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
    }


    private static ILocator Pill(Scene scene, string text)
        => scene.Page.Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator Select(Scene scene, string label) => Property(scene, label).Locator("select").First;

    private static ILocator Check(Scene scene, string label)
        => scene.Page.Locator(".report-designer-properties .form-check").Filter(new() { HasTextString = label }).Locator("input").First;

    // The lists of the Preview's form, in the order of the filters: 0 is Created, 1 the one added after it.
    private static ILocator PreviewList(Scene scene, int index)
        => scene.Page.Locator("form[data-preview-filters] .bootstrap-select > button.dropdown-toggle").Nth(index);

    private static async Task SearchFieldsAsync(Scene scene, string text)
        => await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, text, delay: 45);

    private static async Task ClearSearchAsync(Scene scene)
        => await scene.Page.Locator(".report-designer-data input").First.FillAsync(string.Empty);

    private static async Task PeriodsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by agent and channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("per-1", async () =>
        {
            await scene.ClickAsync(Pill(scene, "Created"), pauseAfter: 900);
            await scene.HighlightAsync(Property(scene, "Control"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Property(scene, "Default period"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("per-2", async () =>
        {
            await scene.MoveToAsync(Select(scene, "Default period"));
            await scene.PauseAsync(1500);
            await scene.SelectAsync(Select(scene, "Default period"), "This month", pauseAfter: 1200);
        });

        await scene.StepAsync("per-3", async () =>
        {
            await scene.PauseAsync(1500);
            await scene.SelectAsync(Select(scene, "Default period"), "Month to date", pauseAfter: 1700);
            await scene.SelectAsync(Select(scene, "Default period"), "Last month", pauseAfter: 800);
        });

        await scene.StepAsync("per-4", async () =>
        {
            await scene.SelectAsync(Select(scene, "Default period"), "Last 3 months", pauseAfter: 1500);
            await scene.HighlightAsync(Select(scene, "Default period"));
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ChoicesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by agent and channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ch-1", async () =>
        {
            await SearchFieldsAsync(scene, "assigned");
            await scene.DragToAsync(Field(scene, "Activities.AssignedToId"), Shelf(scene, "filters"), 200);
            await ClearSearchAsync(scene);
            await scene.ClickAsync(Check(scene, "Let viewers change this filter"), pauseAfter: 300);
            await Property(scene, "Filter label").Locator("input").First.FillAsync(string.Empty);
            await scene.TypeAsync(Property(scene, "Filter label").Locator("input").First, "Assigned to", delay: 40);
            await scene.SelectAsync(Select(scene, "Control"), "List with several choices", pauseAfter: 400);
        });

        await scene.StepAsync("ch-2", async () =>
        {
            await scene.ScrollPreviewAsync(scene.Page.Locator("form[data-preview-filters]").First, 320);
            var toggle = PreviewList(scene, 1);
            await scene.ClickAsync(toggle, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            await scene.HighlightAsync(Property(scene, "Choices"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ch-3", async () =>
        {
            await scene.SelectAsync(Select(scene, "Choices"), "The rows of another data set", pauseAfter: 800);
            await scene.HighlightAsync(Property(scene, "Data set"));
            await scene.SelectAsync(Select(scene, "Data set"), "Users", pauseAfter: 700);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ch-4", async () =>
        {
            await scene.SelectAsync(Select(scene, "Value field"), "User id", pauseAfter: 1200);
            await scene.SelectAsync(Select(scene, "Text field"), "User name", pauseAfter: 800);
        });

        await scene.StepAsync("ch-5", async () =>
        {
            var toggle = PreviewList(scene, 1);
            var jamie = scene.Page.Locator(".bootstrap-select.show .dropdown-menu li, .bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = "jamie.chen" }).First;
            await scene.ClickAsync(toggle, pauseAfter: 1500);
            await scene.ClickAsync(jamie, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Button(scene, "Apply"), pauseAfter: 500);
        });
    }

    private static async Task TypedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by agent and channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ty-1", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.Channel"), Shelf(scene, "filters"), 200);
            await scene.ClickAsync(Check(scene, "Let viewers change this filter"), pauseAfter: 300);
            await scene.SelectAsync(Select(scene, "Control"), "List with several choices", pauseAfter: 400);
            await scene.SelectAsync(Select(scene, "Choices"), "A list I type", pauseAfter: 600);
            await scene.HighlightAsync(Property(scene, "Choices typed"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ty-2", async () =>
        {
            await scene.TypeAsync(Property(scene, "Choices typed").Locator("textarea").First, "SMS = Text messages\nPhone = Phone calls", delay: 45);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("ty-3", async () =>
        {
            await scene.ScrollPreviewAsync(scene.Page.Locator("form[data-preview-filters]").First, 320);
            await scene.ClickAsync(PreviewList(scene, 2), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
        });
    }

    private static async Task ExcludeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by agent and channel");
        await scene.ClickAsync(Shelf(scene, "filters").Locator(".report-designer-pill").Filter(new() { HasTextString = "Channel" }).First, pauseAfter: 600);
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ex-1", async () =>
        {
            var box = Check(scene, "Let viewers exclude the picked values");
            await box.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.ClickAsync(box, pauseAfter: 500);
        });

        await scene.StepAsync("ex-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("form[data-preview-filters]").First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Run report" }).First);
        });
    }

    // The lists of the report page, in the order of the filters (Created, Assigned to, Channel).
    private static ILocator ReportList(Scene scene, int index)
        => scene.Page.Locator(".bootstrap-select > button.dropdown-toggle").Nth(index);

    private static ILocator OpenItem(Scene scene, string text)
        => scene.Page.Locator(".bootstrap-select.show .dropdown-menu li, .bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = text }).First;

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs/rb-viewer-filters");
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.ClickAsync(ReportList(scene, 0), pauseAfter: 1500);
            var inner = scene.Page.Locator(".bootstrap-select.show .dropdown-menu .inner, .bootstrap-select .dropdown-menu.show .inner").First;
            await inner.EvaluateAsync("el => el.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1400);
            await inner.EvaluateAsync("el => el.scrollTo({ top: el.scrollHeight, behavior: 'smooth' })");
            await scene.PauseAsync(1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.ClickAsync(ReportList(scene, 1), pauseAfter: 900);
            await scene.ClickAsync(OpenItem(scene, "jamie.chen"), pauseAfter: 100);
            await scene.ClickAsync(OpenItem(scene, "maria.lopez"), pauseAfter: 100);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Button(scene, "Show"), pauseAfter: 300);
        });

        await scene.StepAsync("run-3", async () =>
        {
            var exclude = scene.Page.Locator("input[role=switch]").First;
            await scene.HighlightAsync(exclude);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(ReportList(scene, 2), pauseAfter: 600);
            await scene.ClickAsync(OpenItem(scene, "Text messages"), pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(exclude, pauseAfter: 300);
            await scene.ClickAsync(Button(scene, "Show"), pauseAfter: 600);
        });

        await scene.StepAsync("run-4", async () =>
        {
            var reset = scene.Page.GetByText("Reset Filters").First;
            await scene.HighlightAsync(reset);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(reset, pauseAfter: 1000);
        });
    }
}
