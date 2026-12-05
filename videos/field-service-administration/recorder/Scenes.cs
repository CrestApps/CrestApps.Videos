using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Field Service: Features, Sample Data, Permissions, Reports and Deployment" video. The site is a
/// fresh tenant of its own (see the README): the clip 04-sample runs the sample recipe on camera and is recorded
/// first, the other clips show the admin as the sample and the seed left it.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("04-sample", SampleAsync),
        ("03-features", FeaturesAsync),
        ("05-permissions", PermissionsAsync),
        ("06-reports", ReportsAsync),
        ("07-deployment", DeploymentAsync),
        ("08-or-tools", OrToolsAsync),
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

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int pause = 1200)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
    }

    // Clicks a link or button that opens another page; the wait for the page to load is cut from the clip.
    private static async Task ClickLoadAsync(Scene scene, ILocator locator)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(locator, pauseAfter: 100);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 60_000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 150);
    }

    // Opens a menu group, then one of its links, as a person does.
    private static async Task MenuAsync(Scene scene, string group, string item, bool navigates = true)
    {
        var label = scene.Page.Locator("button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(group) + "\\s*$") }).First;
        var link = scene.Page.Locator("a.item-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(label, pauseAfter: 600);
        }

        if (navigates)
        {
            await ClickLoadAsync(scene, link);
        }
        else
        {
            await scene.ClickAsync(link, pauseAfter: 600);
        }

        await scene.PauseAsync(500);
    }

    // The row of the Get Started checklist with this title.
    private static ILocator Step(Scene scene, string title)
        => scene.Page.Locator("ol.list-group > li").Filter(new() { HasText = title }).First;

    // 04-sample: the recipe, then the checklist. Recorded first, on the fresh tenant.
    private static async Task SampleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("smp-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Recipes");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Field service");
            await scene.PauseAsync(800);

            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasText = "Field service sample" }).First;
            await ShowAsync(scene, row, pause: 2600);
            await scene.ClearHighlightsAsync();

            await scene.ClickAsync(scene.Page.Locator("#btn-run-FieldServiceSample"), pauseAfter: 900);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator(".modal-footer .btn-primary, .modal-footer button").Filter(new() { HasTextRegex = new Regex("^\\s*Yes\\s*$") }).First, pauseAfter: 300);

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GetByText("has been run successfully").First.WaitForAsync(new() { Timeout = 120_000 });
                await scene.Page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });

            await scene.ClickAsync(scene.Page.Locator("button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*Field Service\\s*$") }).First, pauseAfter: 1600);
        });

        await scene.StepAsync("smp-2", async () =>
        {
            await ClickLoadAsync(scene, scene.Page.Locator("a.item-label").Filter(new() { HasTextRegex = new Regex("^\\s*Dispatch Board\\s*$") }).First);
            await scene.PauseAsync(900);
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Get Started" }).First);
            await scene.PauseAsync(1000);

            var list = scene.Page.Locator("ol.list-group").First;
            await ShowAsync(scene, Step(scene, "Choose maps and geocoding"), pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 260);
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(Step(scene, "Draw service territories").Locator(".badge").First);
            await scene.PauseAsync(1400);
            await scene.ScrollAsync(0, 360);
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(Step(scene, "Describe the jobs").Locator("a.btn").First);
            await scene.PauseAsync(1400);
            await scene.ScrollAsync(0, 420);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, -1400, 20);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("smp-3", async () =>
        {
            await ShowAsync(scene, Step(scene, "Add the technicians"), pause: 1800);
            await scene.ClearHighlightsAsync();
            await ClickLoadAsync(scene, Step(scene, "Add the technicians").Locator("a.btn").First);
            await scene.PauseAsync(2200);
            await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Step(scene, "Add the technicians"), pause: 1200);
            await ShowAsync(scene, Step(scene, "Publish their shifts"), pause: 1500);
        });
    }

    // Scrolls the page with the wheel until the element is near the top of the screen.
    private static async Task ScrollToAsync(Scene scene, ILocator locator, double top = 120)
    {
        for (var attempt = 0; attempt < 8; attempt++)
        {
            var box = await locator.BoundingBoxAsync();

            if (box is null)
            {
                return;
            }

            var delta = box.Y - top;

            if (Math.Abs(delta) < 10)
            {
                break;
            }

            var step = Math.Clamp(delta, -1400, 1400);
            await scene.ScrollAsync(0, step, Math.Max(8, (int)(Math.Abs(step) / 60)));
        }

        await scene.PauseAsync(400);
    }

    // The group of the features page with this category title.
    private static ILocator FeatureGroup(Scene scene, string category)
        => scene.Page.Locator("div.feature-group").Filter(new() { Has = scene.Page.Locator("h3", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(category) + "\\s*$") }) }).First;

    // A feature's row, by the name in bold.
    private static ILocator Feature(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator("span.fw-semibold", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }) }).First;

    private static ILocator FeatureChips(Scene scene, string name) => Feature(scene, name).Locator(".direct-dependencies").First;

    // 03-features: the features of the category Field Service, then Geo.
    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Features");
            await scene.PauseAsync(900);
            await scene.OffCameraAsync(() => ScrollToAsync(scene, scene.Page.Locator("div.feature-group h3", new() { HasTextRegex = new Regex("^\\s*Field Service\\s*$") }).First, 90));
            await ShowAsync(scene, scene.Page.Locator("div.feature-group h3", new() { HasTextRegex = new Regex("^\\s*Field Service\\s*$") }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Feature(scene, "Work Orders"), pause: 1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, FeatureChips(scene, "Work Orders"), pause: 600);
            await scene.MoveToAsync(FeatureChips(scene, "Work Orders").Locator(".badge").First);
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("feat-1b", async () =>
        {
            await ScrollToAsync(scene, Feature(scene, "Service Agreements"), 200);
            await ShowAsync(scene, Feature(scene, "Service Agreements"), pause: 1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, FeatureChips(scene, "Service Agreements"), pause: 1600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("feat-2", async () =>
        {
            await ScrollToAsync(scene, Feature(scene, "Dispatch"), 200);
            await ShowAsync(scene, Feature(scene, "Dispatch"), pause: 2200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Feature(scene, "Technician Mobile"), pause: 2200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Feature(scene, "Field Service API"), pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("feat-3", async () =>
        {
            await ScrollToAsync(scene, Feature(scene, "Assets"), 200);
            await ShowAsync(scene, Feature(scene, "Assets"), pause: 2000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Feature(scene, "Fleet"), pause: 2000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("feat-4", async () =>
        {
            await ScrollToAsync(scene, FeatureGroup(scene, "Geo"), 90);
            await ShowAsync(scene, FeatureGroup(scene, "Geo"), pause: 2000);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Feature(scene, "Azure Maps"), pause: 1200);
            await ShowAsync(scene, Feature(scene, "Google Maps"), pause: 1200);
            await ShowAsync(scene, Feature(scene, "OSRM"), pause: 1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // The group of permissions of the role editor with this title.
    private static ILocator PermissionGroup(Scene scene, string title)
        => scene.Page.Locator("fieldset.permissions-list").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*\\(") }).First;

    private static ILocator PermissionRow(Scene scene, string text)
        => scene.Page.Locator("tr[data-text]").Filter(new() { Has = scene.Page.Locator("td", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }) }).First;

    // Types in the search box of the role editor, which leaves only the groups with a matching permission.
    private static async Task SearchPermissionsAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box").First;
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.PressAsync("Control+a");
        await box.PressAsync("Backspace");

        if (text.Length > 0)
        {
            await box.PressSequentiallyAsync(text, new() { Delay = 55 });
        }

        await scene.PauseAsync(700);
    }

    // 05-permissions: the role editor of Dispatcher.
    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Dispatcher", Exact = true }).First, pauseAfter: 200);
            await scene.OffCameraAsync(() => scene.Page.Locator("#search-box").First.WaitForAsync(new() { Timeout = 60_000 }));
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "work order");
            await ShowAsync(scene, PermissionGroup(scene, "Work Orders"), pause: 2600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PermissionRow(scene, "Manage work orders").Locator("input[type=checkbox]").First, pauseAfter: 1500);
            await ShowAsync(scene, PermissionGroup(scene, "Work Orders"), pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("perm-1b", async () =>
        {
            await SearchPermissionsAsync(scene, "service level");
            await ShowAsync(scene, PermissionGroup(scene, "Service Levels"), pause: 3200);
            await scene.ClearHighlightsAsync();
            await SearchPermissionsAsync(scene, "agreement");
            await ShowAsync(scene, PermissionGroup(scene, "Agreements"), pause: 3200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchPermissionsAsync(scene, "dispatch");
            await ShowAsync(scene, PermissionGroup(scene, "Dispatch"), pause: 3500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PermissionRow(scene, "Dispatch visits").Locator("input[type=checkbox]").First, pauseAfter: 1500);
            await ShowAsync(scene, PermissionGroup(scene, "Dispatch"), pause: 3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await SearchPermissionsAsync(scene, "asset");
            await ShowAsync(scene, PermissionGroup(scene, "Assets"), pause: 2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PermissionRow(scene, "View assets").Locator("input[type=checkbox]").First, pauseAfter: 900);
            await SearchPermissionsAsync(scene, "");
            await scene.OffCameraAsync(() => ScrollToAsync(scene, PermissionGroup(scene, "Geo, Maps and Territories"), 130));
            await ShowAsync(scene, PermissionGroup(scene, "Geo, Maps and Territories"), pause: 2600);
            await scene.ClearHighlightsAsync();
            var save = scene.Page.Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First;
            await ClickLoadAsync(scene, save);
            await scene.PauseAsync(1500);
        });
    }

    private static ILocator Designer(Scene scene, string role, string name)
        => scene.Page.GetByRole(Enum.Parse<AriaRole>(role), new() { Name = name });

    // Opens the Add Data Set dialog and the source Field Service in it.
    private static async Task OpenFieldServiceSourcesAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set", Exact = true }).First, pauseAfter: 1000);
        var dialog = scene.Page.Locator(".modal.show").Last;
        await scene.ClickAsync(dialog.Locator("button.nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*Field Service\\s*\\d*\\s*$") }).First, pauseAfter: 900);
    }

    private static ILocator DataSetCard(Scene scene, string name)
        => scene.Page.Locator(".modal.show").Last.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title, h5, h4, h3, .fw-semibold", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }) }).First;

    // 06-reports: the Field Service data sets of the Report Builder.
    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await MenuAsync(scene, "Reports", "Report Builder");
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit", Exact = true }).First, pauseAfter: 200);
            await scene.OffCameraAsync(() => scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Design", Exact = true }).First.WaitForAsync(new() { Timeout = 60_000 }));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Design", Exact = true }).First, pauseAfter: 900);
            await OpenFieldServiceSourcesAsync(scene);
            await ShowAsync(scene, scene.Page.Locator(".modal.show").Last.Locator(".modal-body").First, pause: 1200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, DataSetCard(scene, "Work orders"), pause: 1000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(DataSetCard(scene, "Work orders").GetByRole(AriaRole.Button, new() { Name = "Add" }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Complementary, new() { Name = "Data" }).First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await OpenFieldServiceSourcesAsync(scene);
            await ShowAsync(scene, DataSetCard(scene, "Visits"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(DataSetCard(scene, "Visits").GetByRole(AriaRole.Button, new() { Name = "Add" }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Complementary, new() { Name = "Data" }).First, pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await OpenFieldServiceSourcesAsync(scene);
            await ShowAsync(scene, DataSetCard(scene, "Assets"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, DataSetCard(scene, "Meter readings"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, DataSetCard(scene, "Service history"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator(".modal.show").Last.Locator(".btn-close").First, pauseAfter: 1000);
        });
    }

    // Opens Tools, Deployments, Plans.
    private static async Task OpenPlansAsync(Scene scene)
    {
        var nav = scene.Page.Locator("nav[aria-label='Admin menu']");
        var plans = scene.Page.Locator("a.item-label").Filter(new() { HasTextRegex = new Regex("^\\s*Plans\\s*$") }).First;

        if (!await plans.IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*Tools\\s*$") }).First, pauseAfter: 250);
            await scene.ClickAsync(nav.GetByText("Deployments", new() { Exact = true }).First, pauseAfter: 250);
        }

        await ClickLoadAsync(scene, plans);
        await scene.PauseAsync(200);
    }

    // Adds a step to the plan: Add Step, filter by the title, Add, then the form of the step.
    private static async Task AddStepAsync(Scene scene, string title, string tick = null, int pause = 800)
    {
        await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 600);
        var dialog = scene.Page.Locator("#modalSteps");
        await scene.TypeAsync(dialog.Locator("#search-box"), title, 25);
        await scene.PauseAsync(400);
        var card = dialog.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;
        await ShowAsync(scene, card, pause: pause);
        await scene.ClearHighlightsAsync();
        await ClickLoadAsync(scene, card.GetByRole(AriaRole.Link, new() { Name = "Add" }).First);
        await scene.PauseAsync(500);

        if (tick is not null)
        {
            await ShowAsync(scene, scene.Page.Locator("main form .card, main form").First, pause: 600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByLabel(tick).First, pauseAfter: 500);
        }

        await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).First);
        await scene.PauseAsync(500);
    }

    // 07-deployment: a plan with the steps of the field service setup.
    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await OpenPlansAsync(scene);
            await ClickLoadAsync(scene, scene.Page.GetByText("Add Deployment Plan", new() { Exact = true }).First);
            await scene.TypeAsync(scene.Page.Locator("input[name='Name']").First, "Copy field service setup", 18);
            await ClickLoadAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).First);
            await scene.PauseAsync(800);
            await AddStepAsync(scene, "Work order settings", tick: "Include the agreements");
        });

        await scene.StepAsync("dep-1b", async () =>
        {
            await AddStepAsync(scene, "Service level policies");
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await AddStepAsync(scene, "Asset types and assets", tick: "Include the assets");
            await AddStepAsync(scene, "Service territories");
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await AddStepAsync(scene, "Dispatch settings");
            await AddStepAsync(scene, "Maps and geocoding settings");
            await scene.PauseAsync(800);
        });
    }

    // 08-or-tools: the two OR-Tools features at work.
    private static async Task OrToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ort-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Features");
            await scene.PauseAsync(300);
            await scene.OffCameraAsync(() => ScrollToAsync(scene, Feature(scene, "OR-Tools Dispatch"), 200));
            await ShowAsync(scene, Feature(scene, "OR-Tools Dispatch"), pause: 1300);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*Field Service\\s*$") }).First, pauseAfter: 400);
            await ClickLoadAsync(scene, scene.Page.Locator("a.item-label").Filter(new() { HasTextRegex = new Regex("^\\s*Dispatch Board\\s*$") }).First);
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Optimize the Day" }).First, pauseAfter: 600);

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GetByText("A better day").First.WaitForAsync(new() { Timeout = 90_000 });
            });

            var card = scene.Page.Locator(".card").Filter(new() { HasText = "A better day" }).Last;
            await ShowAsync(scene, card, pause: 2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ort-2", async () =>
        {
            await scene.OffCameraAsync(async () => { await scene.Page.GotoAsync(BaseUrl + "/Admin/Features", new() { WaitUntil = WaitUntilState.NetworkIdle }); await ScrollToAsync(scene, Feature(scene, "OR-Tools Shift Scheduling"), 200); });


            await ShowAsync(scene, Feature(scene, "OR-Tools Shift Scheduling"), pause: 1300);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*Calendars\\s*$") }).First, pauseAfter: 400);
            await ClickLoadAsync(scene, scene.Page.Locator("a.item-label").Filter(new() { HasTextRegex = new Regex("^\\s*Shift Schedules\\s*$") }).First);
            await scene.PauseAsync(500);
            var row = scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasText = "next week" }).First;
            await ClickLoadAsync(scene, row.GetByRole(AriaRole.Link).First);
            await scene.PauseAsync(600);

            var auto = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Auto-Schedule" }).First;
            await scene.ClickAsync(auto, pauseAfter: 400);

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GetByText("solver made this schedule").First.WaitForAsync(new() { Timeout = 90_000 });
            });

            await ShowAsync(scene, scene.Page.GetByText("solver made this schedule").First, pause: 2500);
            await scene.ClearHighlightsAsync();
        });
    }
}
