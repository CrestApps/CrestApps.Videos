using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Field(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static ILocator Status(Scene scene) => scene.Page.Locator(".rd-header-tools > span.text-muted").First;

    private static ILocator Bar(Scene scene) => scene.Page.Locator(".rd-history-bar").First;

    private static ILocator Badge(ILocator row, string text) => row.Locator(".badge").Filter(new() { HasTextString = text }).First;

    private static ILocator Source(Scene scene, string name)
        => Modal(scene).Locator("nav .nav-link").Filter(new() { HasTextString = name }).First;

    private static ILocator DataSetCard(Scene scene, string title)
        => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;

    private static ILocator Visual(Scene scene, string title)
        => scene.Page.Locator(".report-designer-visuals .list-group-item button").Filter(new() { HasTextString = title }).First;

    private static ILocator VisualTitle(Scene scene)
        => scene.Page.Locator(".report-designer-visuals").Locator("xpath=.//label[normalize-space()='Title']/following::input[1]").First;

    // Answers the question of a confirmation window of the list or the builder.
    private static async Task ConfirmAsync(Scene scene, string text = "Yes")
    {
        var yes = Modal(scene).Locator("button").Filter(new() { HasTextString = text }).Last;
        await scene.ClickAsync(yes, pauseAfter: 600);
    }

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator Row(Scene scene, string title)
        => scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = title }).First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static async Task OpenDesignAsync(Scene scene, string title)
    {
        await scene.OpenAsync("/Admin/reports/designs");
        var href = await Row(scene, title).Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
    }

    // Publishes "Activity outcomes by agent" twice (the import is the first version) with a small change each time (export off, then on again), so Versions lists three.
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();

        for (var i = 1; i <= 2; i++)
        {
            await page.GotoAsync(BaseUrl + "/Admin/reports/designs");
            var row = page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Activity outcomes by agent" }).First;
            await page.GotoAsync(BaseUrl + await row.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href"));
            await page.WaitForSelectorAsync("[data-report-designer] .nav-link");
            await Task.Delay(1500);
            await page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = "Settings" }).ClickAsync();
            var export = page.Locator("#report-designer-settings .form-check").Filter(new() { HasTextString = "Let people the report is shared with export it" }).Locator("input").First;
            await export.SetCheckedAsync(i == 2);
            await Task.Delay(1500);
            await page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First.ClickAsync();
            await Task.Delay(2500);
        }

        await context.CloseAsync();
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            var row = Row(scene, "Activity outcomes by agent");

            foreach (var badge in new[] { "Operations", "Menu", "Shared", "Yours" })
            {
                await scene.HighlightAsync(Badge(row, badge));
                await scene.PauseAsync(1200);
                await scene.ClearHighlightsAsync();
            }

            await scene.HighlightAsync(Badge(Row(scene, "Dispositions by channel"), "By maria.lopez"));
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("list-2", async () =>
        {
            var row = Row(scene, "Activities by channel");
            await scene.HighlightAsync(Badge(row, "Not published"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(row.Locator(".actions a, .actions button").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("list-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Search reports']"), "campaign", delay: 70);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(800);
            await scene.NavigateAsync("/Admin/reports/designs");
            var status = scene.Page.Locator(".dropdown-toggle").Filter(new() { HasTextString = "Status:" }).First;
            await scene.ClickAsync(status, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Not Published" }).First);
            await scene.PauseAsync(500);
        });
    }

    private static async Task DraftsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("draft-1", async () =>
        {
            await scene.DragToAsync(Field(scene, "A.Status"), Shelf(scene, "columns"));
            await scene.HighlightAsync(Status(scene));
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("draft-2", async () =>
        {
            await scene.PauseAsync(800);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Delete draft" }));
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("draft-3", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/designs");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Activity outcomes by agent").Locator(".actions a").Filter(new() { HasTextString = "Edit" }).First);
            await CompactMenuAsync(scene);
            await scene.ClickAsync(Tab(scene, "Design"), pauseAfter: 500);
            await scene.ClickAsync(Visual(scene, "Activities by agent"), pauseAfter: 600);
            await VisualTitle(scene).FillAsync(string.Empty);
            await scene.TypeAsync(VisualTitle(scene), "Activities per agent", delay: 45);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(2200);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Discard changes" }), pauseAfter: 800);
            await scene.PauseAsync(2000);
        });
    }

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activities by channel");

        // Before the capture: a data set joined to the others by nothing, the problem the second step shows.
        await Tab(scene, "Design").ClickAsync();
        await Button(scene, "Add data set").ClickAsync();
        await Source(scene, "Related").ClickAsync();
        await DataSetCard(scene, "Users").Locator(".card-footer button").First.ClickAsync();
        await Task.Delay(1200);
        await scene.Page.Locator(".rd-join-pill").Filter(new() { HasTextString = "Users" }).First.ClickAsync();
        await scene.Page.Locator(".report-designer-properties .rd-join-pair").First.Locator("button[aria-label='Remove']").ClickAsync();
        await Task.Delay(1800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.HighlightAsync(Button(scene, "Publish"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 600);
            var title = scene.Page.Locator("#report-designer-settings input[type=text]").First;
            var description = scene.Page.Locator("#report-designer-settings textarea").First;
            await scene.HighlightAsync(title);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(description, "Activities by channel and status.", delay: 30);
            await scene.Page.Keyboard.PressAsync("Tab");
            await title.FillAsync(string.Empty);
            await scene.PauseAsync(300);
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1300);
            await scene.TypeAsync(title, "Activities by channel", delay: 35);
            await scene.Page.Keyboard.PressAsync("Tab");
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1500);
            await scene.HighlightAsync(scene.Page.Locator(".alert, .toast").Filter(new() { HasTextString = "Published as version" }).First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Run report" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.OffCameraAsync(async () =>
        {
            await scene.NavigateAsync("/Admin/reports/designs");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Activities by channel").Locator(".actions a").Filter(new() { HasTextString = "Edit" }).First);
            await CompactMenuAsync(scene);
            await Tab(scene, "Design").ClickAsync();
            await scene.Page.Locator("button[aria-label='Remove data set: Users']").ClickAsync();
            await Task.Delay(1500);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1700);
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 800);
            await scene.HighlightAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Run report" }).First);
            await scene.PauseAsync(1800);
        });
    }

    private static ILocator ActionsOf(ILocator row) => row.Locator("button.actions");

    private static ILocator VersionRow(Scene scene, int number)
        => Modal(scene).Locator(".list-group-item").Filter(new() { HasTextString = "Version " + number }).First;

    private static async Task VersionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activity outcomes by agent");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await scene.ClickAsync(Button(scene, "Versions"), pauseAfter: 900);
            await scene.HighlightAsync(Modal(scene).Locator(".list-group").First);
            await scene.PauseAsync(1300);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(VersionRow(scene, 1).Locator("button").Filter(new() { HasTextString = "Preview" }), pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .btn-close").Last, pauseAfter: 700);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await scene.ClickAsync(VersionRow(scene, 2).Locator("button").Filter(new() { HasTextString = "Restore" }), pauseAfter: 700);
            await scene.PauseAsync(1800);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Button(scene, "Publish"), pauseAfter: 1500);
            await scene.ClickAsync(Button(scene, "Versions"), pauseAfter: 1000);
            await scene.HighlightAsync(VersionRow(scene, 4));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task CloneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/designs");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("clone-1", async () =>
        {
            var row = Row(scene, "Campaign activity summary");
            await scene.ClickAsync(ActionsOf(row), pauseAfter: 700);
            await scene.HighlightAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Clone" }));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();

            // The copy is named "{0} (copy)" by the code of the build recorded (the placeholder is never filled in): the
            // title is set to what the page is meant to say, off camera, before the copy is shown.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.RunAndWaitForNavigationAsync(() => row.Locator(".dropdown-item").Filter(new() { HasTextString = "Clone" }).ClickAsync());
                await Tab(scene, "Settings").ClickAsync();
                var title = scene.Page.Locator("#report-designer-settings input[type=text]").First;
                await title.FillAsync("Campaign activity summary (copy)");
                await title.PressAsync("Tab");
                await Task.Delay(1500);
                await Button(scene, "Publish").ClickAsync();
                await Task.Delay(2000);
                await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
                await CompactMenuAsync(scene);
                await Task.Delay(800);
            });

            await scene.PauseAsync(1500);
            await scene.NavigateAsync("/Admin/reports/designs");
            await scene.HighlightAsync(Row(scene, "Campaign activity summary (copy)"));
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("clone-2", async () =>
        {
            var row = Row(scene, "Campaign activity summary (copy)");
            await scene.ClickAsync(ActionsOf(row), pauseAfter: 150);
            await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }), pauseAfter: 500);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Yes", Exact = true }).First));
            await scene.PauseAsync(800);
        });
    }

    private static async Task<IPage> MariaAsync(IBrowser browser, string title)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = Path.Combine(Root, "state-maria.lopez.json"), ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/reports/designs");
        var href = await page.Locator(".list-group-item.item").Filter(new() { HasTextString = title }).First.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href");
        await page.GotoAsync(BaseUrl + href);
        await page.WaitForSelectorAsync("[data-report-designer] .nav-link");
        await Task.Delay(2500);
        return page;
    }

    private static async Task TogetherAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activity outcomes by agent");
        await Tab(scene, "Design").ClickAsync();
        var maria = await MariaAsync(browser, "Activity outcomes by agent");
        await maria.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = "Settings" }).ClickAsync();
        var description = maria.Locator("#report-designer-settings textarea").First;
        await description.FillAsync((await description.InputValueAsync()) + " Checked by Maria.");
        await description.PressAsync("Tab");
        await Task.Delay(3000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tog-1", async () =>
        {
            await scene.ClickAsync(Visual(scene, "Activities by agent"), pauseAfter: 300);
            await VisualTitle(scene).FillAsync(string.Empty);
            await scene.TypeAsync(VisualTitle(scene), "Activities per agent", delay: 25);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1800);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tog-2", async () =>
        {
            await scene.HighlightAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Reload their changes" }));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Keep mine" }));
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Keep mine" }), pauseAfter: 1500);
        });

        await maria.Context.CloseAsync();
    }

    private static async Task LiveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDesignAsync(scene, "Activity outcomes by agent");
        var maria = await MariaAsync(browser, "Activity outcomes by agent");
        await Task.Delay(3000);

        await scene.StartCaptureAsync();

        await scene.StepAsync("tog-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".rd-avatar").First);
            await scene.MoveToAsync(scene.Page.Locator(".rd-avatar").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();

            // Off the capture, maria.lopez changes the description: her draft saves, then she publishes.
            await maria.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = "Settings" }).ClickAsync();
            var description = maria.Locator("#report-designer-settings textarea").First;
            await description.FillAsync((await description.InputValueAsync()) + " Checked by Maria.");
            await description.PressAsync("Tab");
            await scene.PauseAsync(2200);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await maria.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First.ClickAsync();
            await scene.PauseAsync(1800);
            await scene.HighlightAsync(Bar(scene));
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(Bar(scene).Locator("button").Filter(new() { HasTextString = "Reload" }).First, pauseAfter: 600));
            await scene.PauseAsync(1200);
        });

        await maria.Context.CloseAsync();
    }

    private static async Task GroupsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/groups");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("grp-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item.item").First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item.item").Nth(1));
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Search groups']"), "oper", delay: 70);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(600);
            await scene.NavigateAsync("/Admin/reports/groups");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Operations").Locator(".actions a").Filter(new() { HasTextString = "Edit" }).First);

            foreach (var label in new[] { "Name", "Parent group", "Display order" })
            {
                await scene.HighlightAsync(scene.Page.GetByLabel(label).First);
                await scene.PauseAsync(900);
                await scene.ClearHighlightsAsync();
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Cancel" }).First);
        });

        await scene.StepAsync("grp-2", async () =>
        {
            var archive = Row(scene, "Archive");
            await scene.ClickAsync(ActionsOf(archive), pauseAfter: 500);
            await scene.ClickAsync(archive.Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }), pauseAfter: 800);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Yes", Exact = true }).First));
            await scene.PauseAsync(1200);
            var operations = Row(scene, "Operations");
            await scene.ClickAsync(ActionsOf(operations), pauseAfter: 500);
            await scene.ClickAsync(operations.Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }), pauseAfter: 1500);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Yes", Exact = true }).First));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/DeploymentPlan/Index");
        var href = await scene.Page.GetByRole(AriaRole.Link, new() { Name = "Reports to production" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add Step"), pauseAfter: 700);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Designed Reports and Views" }).First;
            await scene.MoveToAsync(card);
            await scene.HighlightAsync(card);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(card.GetByRole(AriaRole.Link, new() { Name = "Add" }).First);
            await scene.HighlightAsync(scene.Page.GetByLabel("Include all reports and views").First);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByLabel("Include all reports and views").First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.GetByLabel("Activity outcomes by agent").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).First);
            await scene.PauseAsync(900);
        });
    }
}
