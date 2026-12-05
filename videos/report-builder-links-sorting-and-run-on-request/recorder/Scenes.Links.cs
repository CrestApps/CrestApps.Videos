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

    private static async Task SearchFieldsAsync(Scene scene, string text)
        => await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, text, delay: 45);

    private static async Task ClearSearchAsync(Scene scene)
        => await scene.Page.Locator(".report-designer-data input").First.FillAsync(string.Empty);

    private static ILocator ColumnPill(Scene scene, string text)
        => Shelf(scene, "columns").Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    // The name part of a pill: the middle of the whole pill is its menu arrow.
    private static ILocator PillName(Scene scene, string text) => ColumnPill(scene, text).Locator(":scope > *").First;

    private static async Task ToLinkAsync(Scene scene)
    {
        var heading = scene.Page.Locator(".report-designer-properties [id^='rd-link-']").First;

        await heading.EvaluateAsync("el => el.scrollIntoView({ behavior: 'smooth', block: 'start' })");
        await scene.PauseAsync(800);
    }

    private static ILocator AddressButtons(Scene scene)
        => scene.Page.Locator(".report-designer-properties button[title='Add this column to the address']");

    private static ILocator ReportList(Scene scene, int index)
        => scene.Page.Locator(".bootstrap-select > button.dropdown-toggle").Nth(index);

    private static ILocator OpenItem(Scene scene, string text)
        => scene.Page.Locator(".bootstrap-select.show .dropdown-menu li, .bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = text }).First;

    private static async Task LinksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Agent activity");
        await scene.StartCaptureAsync();

        await scene.StepAsync("link-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-preview table").First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PillName(scene, "Email"), pauseAfter: 700);
            await ToLinkAsync(scene);
        });

        await scene.StepAsync("link-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Cells link to"));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(Select(scene, "Cells link to"), "An email to the address in the cell", pauseAfter: 900);
        });

        await scene.StepAsync("link-3", async () =>
        {
            var link = scene.Page.Locator(".report-designer-preview a[href^='mailto:']").First;
            await scene.HighlightAsync(link);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(ColumnPill(scene, "Email").Locator(".rd-pill-menu").First, pauseAfter: 600);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show, .rd-menu").Locator("text=Link").First);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
        await scene.Page.Keyboard.PressAsync("Escape");
    }

    private static async Task AddressAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Agent activity");
        await scene.StartCaptureAsync();

        await scene.StepAsync("addr-1", async () =>
        {
            await scene.ClickAsync(PillName(scene, "Agent"), pauseAfter: 700);
            await ToLinkAsync(scene);
            await scene.SelectAsync(Select(scene, "Cells link to"), "An address I write", pauseAfter: 600);
        });

        await scene.StepAsync("addr-2", async () =>
        {
            await scene.HighlightAsync(Property(scene, "Address"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(AddressButtons(scene).First.Locator("xpath=.."));
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("addr-3", async () =>
        {
            var address = Property(scene, "Address").Locator("input").First;
            await address.FillAsync(string.Empty);
            await scene.TypeAsync(address, "/Admin/Users/Edit/", delay: 30);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(500);
            await scene.ClickAsync(AddressButtons(scene).Filter(new() { HasTextString = "{userId}" }).First, pauseAfter: 600);
            await scene.ClickAsync(PillName(scene, "User id"), pauseAfter: 1200);
            await scene.ClickAsync(PillName(scene, "Agent"), pauseAfter: 400);
        });

        await scene.StepAsync("addr-4", async () =>
        {
            await ToLinkAsync(scene);
            var text = Property(scene, "Link text").Locator("input").First;
            await scene.TypeAsync(text, "Open {value}", delay: 40);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1200);
            await text.FillAsync(string.Empty);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.ClickAsync(Check(scene, "Open in a new tab"), pauseAfter: 500);
        });

        await scene.StepAsync("addr-5", async () =>
        {
            await scene.MoveToAsync(scene.Page.Locator(".report-designer-preview a[href*='/Admin/Users/Edit/']").First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task SortingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Agent activity");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sort-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("text=SORT").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".report-designer-visuals").GetByRole(AriaRole.Button, new() { Name = "Table" }).First, pauseAfter: 900);
            var box = scene.Page.Locator(".report-designer-visuals .form-check").Filter(new() { HasTextString = "Let viewers sort by clicking a column header" }).Locator("input").First;
            await box.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(box, pauseAfter: 400);
        });

        await scene.StepAsync("sort-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-preview thead").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Run report" }).First);
            await scene.HighlightAsync(scene.Page.Locator("thead").First);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("sort-3", async () =>
        {
            var sort = scene.Page.Locator("button[data-report-sort-key]").Filter(new() { HasTextString = "Activities" }).First;
            for (var i = 0; i < 5; i++)
            {
                await scene.ClickAsync(sort, pauseAfter: 900);
            }
        });

        await scene.StepAsync("sort-4", async () =>
        {
            await scene.ClickAsync(ReportList(scene, 1), pauseAfter: 600);
            await scene.ClickAsync(OpenItem(scene, "Phone"), pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Button(scene, "Show"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Export" }).First, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });
    }

    private static async Task WaitAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs/rb-agent-activity");
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wait-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit Design" }).First);
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 800);
            var box = scene.Page.GetByLabel("Wait for viewers to run the report");
            await scene.ClickAsync(box, pauseAfter: 1800);
            await scene.HighlightAsync(scene.Page.Locator("#report-designer-settings label").Filter(new() { HasTextString = "Wait for viewers to run the report" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("wait-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Run report" }).First);
            await scene.ClickAsync(ReportList(scene, 1), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("wait-3", async () =>
        {
            await scene.ClickAsync(ReportList(scene, 1), pauseAfter: 600);
            await scene.ClickAsync(OpenItem(scene, "SMS"), pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Button(scene, "Run Report"), pauseAfter: 600);
        });

        await scene.StepAsync("wait-4", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByText("Reset Filters").First, pauseAfter: 800);
        });

        await scene.StepAsync("wait-5", async () =>
        {
            await scene.MoveToAsync(ReportList(scene, 0));
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(Button(scene, "Run Report"));
            await scene.PauseAsync(1500);
        });
    }
}
