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
        => scene.Page.Locator(".report-designer-properties .mb-2, .report-designer-properties .mb-3").Filter(new() { Has = scene.Page.Locator("label", new() { HasTextString = label }) }).First;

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

    // Opens the Add data set window, picks a source on the left and adds a data set.
    private static async Task AddFromAsync(Scene scene, string source, string title, bool openWindow = true)
    {
        if (openWindow)
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 800);
        }

        await scene.ClickAsync(Source(scene, source), pauseAfter: 600);
        var card = DataSetCard(scene, title);
        await scene.MoveToAsync(card);
        await scene.PauseAsync(300);
        await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 1500);
    }

    // Picks an option quickly: the cursor goes to the list, the value changes, nothing waits.
    private static async Task QuickSelectAsync(Scene scene, ILocator select, string value, int pauseAfter = 300)
    {
        await scene.MoveToAsync(select);
        await select.Locator($"option[value='{value}']").WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 15000 });
        await select.SelectOptionAsync(value);
        await Task.Delay(pauseAfter);
    }

    private static ILocator JoinPair(Scene scene, int index) => scene.Page.Locator(".report-designer-properties .rd-join-pair").Nth(index);

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/builder/create");
        await CompactMenuAsync(scene);
        await Tab(scene, "Settings").ClickAsync();
        await scene.Page.Locator(".report-designer-settings input[type=text]").First.FillAsync("Activities with contacts");
        await scene.PauseAsync(600);
        await Tab(scene, "Design").ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 900);
            await scene.HighlightAsync(Modal(scene).Locator("nav").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Modal(scene).Locator("input[aria-label='Filter data sets']"), "activ", delay: 120);
            await scene.PauseAsync(2200);
            await Modal(scene).Locator("input[aria-label='Filter data sets']").FillAsync(string.Empty);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await AddFromAsync(scene, "Omnichannel", "Activities", openWindow: false);
            var card = DataSetInPane(scene, "Activities");
            await scene.HighlightAsync(card.Locator(".badge").Filter(new() { HasTextString = "Base" }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(card.Locator(".report-designer-field-group").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(card.Locator(".report-designer-type").Filter(new() { HasTextString = "Abc" }).First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(card.Locator(".report-designer-type").Filter(new() { HasTextString = "#" }).First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(card.Locator(".report-designer-type").Filter(new() { HasTextString = "T/F" }).First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-3", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 900);
            await scene.HighlightAsync(Source(scene, "Related"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var users = DataSetCard(scene, "Users");
            await scene.HighlightAsync(users.Locator(".badge").Filter(new() { HasTextString = "Related" }).First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(users);
            await scene.ClickAsync(users.Locator(".card-footer button").First, pauseAfter: 1500);
            await scene.HighlightAsync(scene.Page.Locator(".rd-joins-zone").First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-4", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 600);
            await scene.ClickAsync(Source(scene, "Users"), pauseAfter: 600);
            await scene.HighlightAsync(DataSetCard(scene, "Users"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Modal(scene).Locator("button.btn-close, .modal-footer button").First, pauseAfter: 500);
            await DataSetInPane(scene, "Users").ScrollIntoViewIfNeededAsync();
            var remove = scene.Page.Locator("button[aria-label='Remove data set: Users']");
            await scene.MoveToAsync(remove);
            await scene.HighlightAsync(remove);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("add-5", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, "email", delay: 100);
            await scene.PauseAsync(1800);
            await scene.Page.Locator(".report-designer-data input").First.FillAsync(string.Empty);
            await scene.PauseAsync(500);
            var fold = DataSetInPane(scene, "Activities").Locator("button[aria-label='Collapse']").First;
            await scene.ClickAsync(fold, pauseAfter: 1200);
            await scene.ClickAsync(DataSetInPane(scene, "Activities").Locator("button[aria-label='Expand'], button[aria-label='Collapse']").First, pauseAfter: 900);
        });
    }

    private static async Task JoinAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities with contacts");
        await scene.StartCaptureAsync();

        await scene.StepAsync("join-1", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 900);
            await AddFromAsync(scene, "Content items", "Contact", openWindow: false);
            await scene.HighlightAsync(scene.Page.Locator(".report-designer-properties .card").First);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("join-2", async () =>
        {
            var before = scene.Page.Locator("select[aria-label='Column of the data sets before']").First;
            var joined = scene.Page.Locator("select[aria-label='Column of the joined data set']").First;
            await scene.HighlightAsync(before);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await QuickSelectAsync(scene, before, "Activities.ContactContentItemId", 500);
            await scene.HighlightAsync(joined);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await QuickSelectAsync(scene, joined, "Contact.ContentItemId", 600);
            await scene.DragToAsync(Field(scene, "Contact.DisplayText"), Shelf(scene, "columns"));
            await scene.Page.Locator(".report-designer-data input").First.FillAsync("number of");
            await scene.DragToAsync(Field(scene, "$count"), Shelf(scene, "columns"), 200);
            await scene.Page.Locator(".report-designer-data input").First.FillAsync(string.Empty);
        });

        await scene.StepAsync("join-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".rd-joins-zone").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".rd-join-pill").Filter(new() { HasTextString = "Users" }).First, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Edit join: Contact']"), pauseAfter: 1200);
            await scene.ClickAsync(JoinPair(scene, 0).Locator("button[aria-label='Remove']"), pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".rd-join-pill").Filter(new() { HasTextString = "Contact" }).First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("join-4", async () =>
        {
            var add = scene.Page.Locator(".report-designer-properties button").Filter(new() { HasTextString = "Add matching columns" }).First;
            await scene.ClickAsync(add, pauseAfter: 400);
            await QuickSelectAsync(scene, JoinPair(scene, 0).Locator("select").First, "Activities.ContactContentItemId", 300);
            await QuickSelectAsync(scene, JoinPair(scene, 0).Locator("select").Nth(1), "Contact.ContentItemId", 900);
            await scene.ClickAsync(add, pauseAfter: 900);
            await scene.ClickAsync(JoinPair(scene, 1).Locator("button[aria-label='Remove']"), pauseAfter: 400);
        });
    }

    private static async Task ModelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities with contacts");
        await Tab(scene, "Data model").ClickAsync();
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();
        var model = scene.Page.Locator(".rd-model").First;

        await scene.StepAsync("model-1", async () =>
        {
            await scene.HighlightAsync(model.Locator(".rd-model-card").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(model.Locator(".fa-key").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            var header = model.Locator(".rd-model-card").Filter(new() { HasTextString = "Contact" }).Last.Locator(".rd-model-card-header");
            var (x, y) = await scene.CenterOfAsync(header);
            await scene.DragAsync(header, x, y + 120);
        });

        await scene.StepAsync("model-2", async () =>
        {
            await scene.HighlightAsync(model.Locator(".rd-model-line").Last);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.DragToAsync(model.Locator(".rd-model-field[data-field-key='Activities.ContactContentItemId']"), model.Locator(".rd-model-field[data-field-key='Contact.ContentItemId']"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("model-3", async () =>
        {
            await scene.ClickAsync(model.Locator(".rd-model-badge").First, pauseAfter: 1200);
            await scene.HighlightAsync(model.Locator(".rd-model-side").First);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task TypesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities per agent");
        await scene.Page.EvaluateAsync("() => [...document.querySelectorAll('.rd-join-pill')].find(p => p.textContent.includes('Users'))?.click()");
        await scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First.ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();
        var joinType = scene.Page.Locator("select[aria-label='Join type']").First;

        await scene.StepAsync("type-1", async () =>
        {
            await scene.HighlightAsync(joinType);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(PreviewTable(scene));
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("type-2", async () =>
        {
            await scene.SelectAsync(joinType, "Left", pauseAfter: 2000);
            await scene.SelectAsync(joinType, "Right", pauseAfter: 2000);
            await scene.SelectAsync(joinType, "Full", pauseAfter: 1500);
        });

        await scene.StepAsync("type-3", async () =>
        {
            await scene.HighlightAsync(DataSetInPane(scene, "Activities").Locator(".badge").Filter(new() { HasTextString = "Base" }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(DataSetInPane(scene, "Users").Locator(".badge").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.Page.EvaluateAsync("() => { const r=[...document.querySelectorAll('.report-designer-preview tbody tr')].find(r => r.cells.length && !r.cells[0].innerText.trim()); r?.setAttribute('data-demo-row','1'); }");
            await scene.HighlightAsync(scene.Page.Locator("[data-demo-row]").First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("type-4", async () =>
        {
            if (!await Shelf(scene, "columns").IsVisibleAsync())
                await scene.ClickAsync(scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First, pauseAfter: 100);
            await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, "activity", delay: 50);
            await scene.DragToAsync(Field(scene, "Activities.ItemId"), Shelf(scene, "columns"), 200);
            await scene.PauseAsync(200);
            await scene.SelectAsync(scene.Page.Locator(".report-designer-properties select").Filter(new() { Has = scene.Page.Locator("option[value='CountDistinct']") }).First, "CountDistinct", pauseAfter: 300);
        });

        await scene.ClearHighlightsAsync();
    }
}
