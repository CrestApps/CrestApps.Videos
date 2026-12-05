using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Teams video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (the team tree, the staff members and the features by recipe: see README.md).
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
        ("03-tree", TreeAsync),
        ("04-fields", FieldsAsync),
        ("05-members", MembersAsync),
        ("06-manage", ManageAsync),
        ("07-features", FeaturesAsync),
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

    // ----- Helpers -----

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Menu(Scene scene, string text) => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h2, h3, h4, h5, legend").Filter(new() { HasTextString = title }) }).First;

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160)
    {
        var top = await locator.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await scene.ScrollAsync(0, top - offset);
    }

    // A bootstrap-select box: open it, type to search, and choose.
    private static async Task PickAsync(Scene scene, string selectId, string search, string choose)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 500);

        var box = scene.Page.Locator(".dropdown-menu.show input[type=search]").First;

        if (await box.CountAsync() > 0 && search.Length > 0)
        {
            await box.PressSequentiallyAsync(search, new() { Delay = 70 });
            await scene.PauseAsync(600);
        }

        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = choose }).First, pauseAfter: 500);
    }

    private static async Task FillAsync(Scene scene, string id, string text, int delay = 55)
    {
        var field = scene.Page.Locator("#" + id);
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.PressSequentiallyAsync(text, new() { Delay = delay });
        await scene.PauseAsync(250);
    }

    private static async Task SaveAsync(Scene scene)
    {
        var save = scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;
        await scene.ClickAndWaitForNavigationAsync(save);
        await scene.PauseAsync(600);
    }

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    // ----- Clips -----

    private static ILocator TeamRow(Scene scene, string name) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator($"a:text-is('{name}')") }).First;

    // Chooses the option whose text holds the words (the tree indents the option texts), and shows the move.
    private static async Task ChooseAsync(Scene scene, ILocator select, string text, int pauseAfter = 800)
    {
        var value = await select.EvaluateAsync<string>("(e, t) => { const o = [...e.options].find(x => x.textContent.replace(/\u00a0/g, ' ').trim().includes(t)); return o ? o.value : null; }", text);
        await scene.SelectAsync(select, value, pauseAfter);
    }

    private static async Task AddUnderAsync(Scene scene, string team)
    {
        await scene.ClickAsync(TeamRow(scene, team).Locator("button.actions"), pauseAfter: 1000);
        await scene.ClickAndWaitForNavigationAsync(TeamRow(scene, team).Locator("a.dropdown-item").Filter(new() { HasTextString = "Add a Team Under It" }).First);
        await scene.PauseAsync(800);
    }

    private static async Task TreeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tree-1", async () =>
        {
            await scene.NavigateAsync("/Admin/teams");
            await scene.PauseAsync(1000);
            await scene.HighlightAsync(scene.Page.Locator(".list-group").First, "Each team under the team it is part of");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tree-2", async () =>
        {
            await FillAsync(scene, "Team_Name", "East Region");
            await ChooseAsync(scene, scene.Page.Locator("#Team_Kind"), "Region", 1000);
            await scene.HighlightAsync(scene.Page.Locator("#Team_Kind"), "Kind");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await ChooseAsync(scene, scene.Page.Locator("#Team_ParentId"), "Contoso", 1000);
            await scene.HighlightAsync(scene.Page.Locator("#Team_ParentId"), "Part of");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tree-3", async () =>
        {
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(TeamRow(scene, "East Region"), "East Region");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("tree-4", async () =>
        {
            await AddUnderAsync(scene, "East Region");
            await scene.HighlightAsync(scene.Page.Locator("#Team_ParentId"), "Part of: East Region");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task FieldsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // Off camera: the editor 03-tree leaves open, under East Region, with the name and kind filled.
        await scene.OpenAsync("/Admin/teams");
        var east = await TeamRow(scene, "East Region").Locator("a.dropdown-item").Filter(new() { HasTextString = "Add a Team Under It" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(east);
        await scene.Page.Locator("#Team_Name").FillAsync("Boston Depot");
        await scene.Page.Locator("#Team_Kind").SelectOptionAsync(new SelectOptionValue { Label = "Site" });
        await scene.StartCaptureAsync();

        await scene.StepAsync("field-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#Team_Description"), pauseAfter: 200);
            await scene.Page.Locator("#Team_Description").PressSequentiallyAsync("Installs and service for New England.", new() { Delay = 55 });
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("field-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#Team_TimeZoneId"), "America/New_York", 1200);
            await scene.HighlightAsync(Hint(scene, "Where the team works. Its days start and end"), "Time zone");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("field-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#Team_LinkedRoleName"), "Linked role");
            await scene.PauseAsync(4000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("field-4", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#Team_Enabled"), "In use");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("field-4b", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#Team_Address_Country"), 200);
            await scene.PauseAsync(400);
            await ChooseAsync(scene, scene.Page.Locator("#Team_Address_Country"), "United States", 500);
            await FillAsync(scene, "Team_Address_AddressLine1", "200 Harbor Street", 30);
            await FillAsync(scene, "Team_Address_City", "Boston", 40);
            await ChooseAsync(scene, scene.Page.Locator("#Team_Address_Region"), "Massachusetts", 400);
            await FillAsync(scene, "Team_Address_PostalCode", "02110", 40);
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(TeamRow(scene, "Boston Depot"), "Boston Depot");
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("field-5", async () =>
        {
            await AddUnderAsync(scene, "Boston Depot");
            await FillAsync(scene, "Team_Name", "Install Crew B", 35);
            await ChooseAsync(scene, scene.Page.Locator("#Team_Kind"), "Crew", 500);
            await scene.HighlightAsync(Hint(scene, "A crew is sent out as one unit"), "Crew");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task MembersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mem-1", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Marcus Hill").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, scene.Page.Locator("select[name='StaffTeams.Memberships[0].TeamId']"), 330);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mem-2", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("select[name='StaffTeams.Memberships[0].TeamId']") }).First;
            await scene.HighlightAsync(card.Locator(".fw-semibold, label, .small").First, "Team, Role, From, Until");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await ChooseAsync(scene, scene.Page.Locator("select[name='StaffTeams.Memberships[1].TeamId']"), "Boston Depot", 1200);
            await ChooseAsync(scene, scene.Page.Locator("select[name='StaffTeams.Memberships[1].Role']"), "Manager", 1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("mem-3", async () =>
        {
            await scene.Page.Locator("input[name='StaffTeams.Memberships[1].EffectiveFrom']").FillAsync("2027-01-01");
            await scene.HighlightAsync(Hint(scene, "The first team is the main team"), "Save to get more empty rows");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Teams" }).First, pauseAfter: 3000);
        });

        await scene.StepAsync("mem-4", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.PauseAsync(800);
            await ChooseAsync(scene, scene.Page.Locator("select[name=teamId]"), "Seattle Depot", 3500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            await scene.NavigateAsync("/Admin/teams");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(TeamRow(scene, "Boston Depot").Locator(".tags"), "Kind, part of, time zone");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(TeamRow(scene, "Spokane Depot").Locator(".tags"), "Not in use");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(scene.Page.Locator("input[type=search], input[name=search]").First, "crew", delay: 90);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin/teams");
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("man-2", async () =>
        {
            await scene.ClickAsync(TeamRow(scene, "West Region").Locator("button.actions"), pauseAfter: 1000);
            await scene.ClickAsync(TeamRow(scene, "West Region").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 3500);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Ok" }).First, pauseAfter: 300));
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator(".message-error, .alert-danger, .alert").First, "The team can't be deleted");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/teams");
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(TeamRow(scene, "Service Desk").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(1000);
            var site = scene.Page.Locator(".card").Filter(new() { HasTextString = "Work Site" }).First;
            await ScrollToAsync(scene, site, 200);
            await scene.HighlightAsync(site, "Work Site");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            var members = scene.Page.Locator(".card").Filter(new() { HasTextString = "Members" }).Last;
            await ScrollToAsync(scene, members, 200);
            await scene.HighlightAsync(members, "Members");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("feat-2", async () =>
        {
            await scene.NavigateAsync("/Admin/teams");
            await scene.PauseAsync(800);
            await scene.ClickAsync(TeamRow(scene, "Service Desk").Locator("button.actions"), pauseAfter: 2500);
            await scene.ClickAndWaitForNavigationAsync(TeamRow(scene, "Service Desk").Locator("a.dropdown-item").Filter(new() { HasTextString = "Add a Staff Member" }).First);
            await scene.PauseAsync(800);
            var team = scene.Page.Locator("select[name='StaffTeams.Memberships[0].TeamId']");
            await ScrollToAsync(scene, team, 330);
            await scene.HighlightAsync(team, "Service Desk is chosen");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("feat-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Team manager").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(1000);
            var manage = scene.Page.GetByText("Manage teams", new() { Exact = true }).First;
            await ScrollToAsync(scene, manage, 240);
            await scene.HighlightAsync(manage, "Manage teams");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }
}
