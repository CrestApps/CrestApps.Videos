using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator Row(Scene scene, string title)
        => scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = title }).First;

    private static ILocator ActionsOf(ILocator row) => row.Locator("button.actions");

    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static ILocator Source(Scene scene, string name)
        => Modal(scene).Locator("nav .nav-link").Filter(new() { HasTextString = name }).First;

    private static ILocator DataSetCard(Scene scene, string title)
        => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;

    private static ILocator CalcCard(Scene scene)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextString = "Calculated fields" }) }).First;

    private static ILocator Message(Scene scene) => scene.Page.Locator(".alert, .toast").First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static async Task OpenViewAsync(Scene scene, string title)
    {
        await scene.OpenAsync("/Admin/reports/views");
        var href = await Row(scene, title).Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
    }

    // Opens the Add data set window, picks a source on the left and adds a data set.
    private static async Task AddFromAsync(Scene scene, string source, string title, bool openWindow = true)
    {
        if (openWindow)
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 700);
        }

        await scene.ClickAsync(Source(scene, source), pauseAfter: 300);
        var card = DataSetCard(scene, title);
        await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 900);
    }

    private static ILocator NameBox(Scene scene) => scene.Page.Locator("#report-designer-settings input[type=text]").First;

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/views");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("p, .text-muted").Filter(new() { HasTextString = "A view is a reusable data set" }).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn.create, a.btn").Filter(new() { HasTextString = "Add View" }).First);
            await CompactMenuAsync(scene);
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 500);
            await scene.TypeAsync(NameBox(scene), "Activities with agents", delay: 35);
            await scene.TypeAsync(scene.Page.Locator("#report-designer-settings textarea").First, "Each activity with the agent it is assigned to, or Unassigned.", delay: 18);
            await scene.Page.Keyboard.PressAsync("Tab");
        });

        await scene.StepAsync("new-2", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Design"), pauseAfter: 400);
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 500);
            await AddFromAsync(scene, "Omnichannel", "Activities", openWindow: false);
            await scene.OffCameraAsync(async () =>
            {
                await Button(scene, "Add data set").ClickAsync();
                await DataSetCard(scene, "Users").Locator(".card-footer button").First.ClickAsync();
                await Task.Delay(800);
            });

            await scene.Page.Locator(".rd-join-pill").Filter(new() { HasTextString = "Users" }).First.ClickAsync();
            await scene.SelectAsync(scene.Page.Locator("select[aria-label='Join type']").First, "Left", pauseAfter: 500);

            // The calculated field is typed off camera: its formula is the long part.
            await scene.OffCameraAsync(async () =>
            {
                await CalcCard(scene).Locator(".card-header button").Filter(new() { HasTextString = "New" }).First.ClickAsync();
                await Modal(scene).Locator("input[placeholder^='Label']").FillAsync("Agent");
                await Modal(scene).Locator("textarea").FillAsync("IFNULL([Users.UserName], 'Unassigned')");
                await Modal(scene).GetByRole(AriaRole.Button, new() { Name = "Check" }).ClickAsync();
                await Task.Delay(900);
                await Modal(scene).GetByRole(AriaRole.Button, new() { Name = "Apply" }).ClickAsync();
                await Task.Delay(700);
            });

            await scene.OffCameraAsync(async () =>
            {
                await Field(scene, "Activities.ItemId").DragToAsync(Shelf(scene, "columns"));
                await Task.Delay(700);
            });

            var agent = CalcCard(scene).Locator(".list-group-item, li, .rd-field").Filter(new() { HasTextString = "Agent" }).First;
            await scene.DragToAsync(agent, Shelf(scene, "columns"), 30, 10);

            await scene.OffCameraAsync(async () =>
            {
                await Field(scene, "Activities.Channel").DragToAsync(Shelf(scene, "columns"));
                await Task.Delay(500);
                await Field(scene, "Activities.Status").DragToAsync(Shelf(scene, "columns"));
                await Task.Delay(900);
            });

            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("new-3", async () =>
        {
            await scene.ClickAsync(Button(scene, "Save"), pauseAfter: 1100);
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 300);
            await NameBox(scene).FillAsync(string.Empty);
            await scene.ClickAsync(Button(scene, "Save"), pauseAfter: 1400);

            // Types the name again and saves it, off camera.
            await scene.OffCameraAsync(async () =>
            {
                await NameBox(scene).FillAsync("Activities with agents");
                await NameBox(scene).PressAsync("Tab");
                await Button(scene, "Save").ClickAsync();
                await Task.Delay(1500);
            });
        });
    }

    private static async Task RefreshAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenViewAsync(scene, "Activities with agents");
        await Tab(scene, "Settings").ClickAsync();
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        var refresh = scene.Page.Locator("#rd-view-refresh");

        await scene.StepAsync("ref-1", async () =>
        {
            await scene.HighlightAsync(refresh);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(refresh, "Every hour", pauseAfter: 1500);
        });

        await scene.StepAsync("ref-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Save"), pauseAfter: 1500);
            await scene.HighlightAsync(refresh.Locator("xpath=following::*[contains(., 'refreshed')][1]"));
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ref-3", async () =>
        {
            await scene.ClickAsync(Button(scene, "Refresh now"), pauseAfter: 2000);
            await scene.HighlightAsync(refresh.Locator("xpath=following::*[contains(., 'refreshed')][1]"));
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ref-4", async () =>
        {
            await scene.HighlightAsync(refresh);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/builder/create");
        await CompactMenuAsync(scene);
        await Tab(scene, "Settings").ClickAsync();
        await NameBox(scene).FillAsync("Workload by agent");
        await NameBox(scene).PressAsync("Tab");
        await scene.PauseAsync(600);
        await Tab(scene, "Design").ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 700);
            await scene.ClickAsync(Source(scene, "Report views"), pauseAfter: 1500);
            var card = DataSetCard(scene, "Activities with agents");
            await scene.MoveToAsync(card);
            await scene.HighlightAsync(card);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 1500);
            await scene.DragToAsync(Field(scene, "Activitieswithagents.c2"), Shelf(scene, "columns"));
            await scene.DragToAsync(Field(scene, "$count"), Shelf(scene, "columns"), 200);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 900);
            await scene.ClickAsync(Modal(scene).Locator("button.btn-close, .modal-footer button").First, pauseAfter: 500);
            await scene.DragToAsync(Field(scene, "Activitieswithagents.c4"), Shelf(scene, "filters"));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator(".report-designer-shelf-zone[data-shelf=filters] button[aria-label^='Remove']").First, pauseAfter: 600);
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1500);
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/views");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            var view = Row(scene, "Activities with agents");
            await scene.HighlightAsync(view.Locator(".admin-list-secondary").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(view.Locator(".badge").Filter(new() { HasTextString = "columns" }).First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(view.Locator(".badge").Filter(new() { HasTextString = "admin" }).First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(view.Locator(".badge").Filter(new() { HasTextString = "Every hour" }).First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Row(scene, "Completed activities").Locator(".badge").Filter(new() { HasTextString = "Live" }).First);
            await scene.PauseAsync(1000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("lst-2", async () =>
        {
            var view = Row(scene, "Activities with agents");
            await scene.HighlightAsync(view.Locator(".actions a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(ActionsOf(view), pauseAfter: 300);
            await scene.ClickAsync(view.Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }), pauseAfter: 700);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Yes", Exact = true }).First));
            await scene.HighlightAsync(Message(scene));
            await scene.PauseAsync(1500);
        });
    }
}
