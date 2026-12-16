using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: permissions and deployment" video. The site has Surveys, Survey Invitations, Deployment,
/// Audit Trail and Notifications, the sample surveys, the role Survey author, the plan Surveys to production and one
/// unread notification for admin (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-permissions", PermissionsAsync),
        ("04-roles", RolesAsync),
        ("05-deployment", DeploymentAsync),
        ("06-more", MoreAsync),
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

    // Clicks a link or button that loads another page; the wait is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button, int settle = 500)
    {
        var before = scene.Page.Url;
        Console.WriteLine("    click: " + (await button.InnerTextAsync()).Trim().ReplaceLineEndings(" ") + " (" + await button.GetAttributeAsync("href") + ")");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(settle);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText, int settle = 500)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        var link = Exactly(nav, "a", linkText);
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await SubmitAsync(scene, link, settle);
    }

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    private static async Task<Scene> StartAtAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(path);
        return scene;
    }

    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First;

    private static ILocator RowLink(Scene scene, string title, string link)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b") }).First.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(link) + "\\s*$") }).First;

    // ----- Role editor -----

    // The Surveys section of the permissions of a role.
    private static ILocator Section(Scene scene)
        => scene.Page.Locator("fieldset.permissions-list").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextString = "(CrestApps.OrchardCore.Surveys)" }) }).First;

    private static ILocator Permission(Scene scene, string name)
        => Section(scene).Locator("tbody tr").Filter(new() { Has = scene.Page.Locator("td").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*(Security Critical)?\\s*$") }) }).First;

    private static async Task ShowPermissionAsync(Scene scene, string name, int hold = 800, bool tick = false)
    {
        var row = Permission(scene, name);
        await CenterAsync(scene, row);

        if (tick)
        {
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 250);
        }

        await ShowAsync(scene, row, hold);
    }

    private static async Task OpenRoleAsync(Scene scene, string role)
    {
        await SubmitAsync(scene, RowLink(scene, role, "Edit"), 500);
        await scene.Page.Locator("fieldset.permissions-list").First.WaitForAsync(new() { Timeout = 30000 });
    }

    private static async Task ShowSectionAsync(Scene scene)
    {
        var legend = Section(scene).Locator("legend").First;
        await legend.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
        await scene.PauseAsync(300);
        await scene.NudgeAsync();
    }

    // ----- 03-permissions -----

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Roles/Index");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("perm-1", async () =>
        {
            await OpenRoleAsync(scene, "Survey author");
            await ShowSectionAsync(scene);
            await ShowPermissionAsync(scene, "Manage all surveys", 900);
            await ShowPermissionAsync(scene, "Manage own surveys", 900, tick: true);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await ShowPermissionAsync(scene, "Publish, restore and close surveys", 900);
            await ShowPermissionAsync(scene, "Publish, restore and close own surveys", 900, tick: true);
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await ShowPermissionAsync(scene, "View responses of all surveys", 600);
            await ShowPermissionAsync(scene, "View responses of own surveys", 600, tick: true);
            await ShowPermissionAsync(scene, "Void and delete survey responses", 600);
            await ShowPermissionAsync(scene, "Void and delete responses of own surveys", 600);
            await ShowPermissionAsync(scene, "Export survey responses with respondent identity", 2500);
        });

        await scene.StepAsync("perm-4", async () =>
        {
            await ShowPermissionAsync(scene, "Grade survey responses", 500);
            await ShowPermissionAsync(scene, "Grade responses of own surveys", 500, tick: true);
            await ShowPermissionAsync(scene, "Manage survey accommodations", 500);
            await ShowPermissionAsync(scene, "Manage accommodations of own surveys", 500);
            await ShowPermissionAsync(scene, "Manage survey invitations", 500);
            await ShowPermissionAsync(scene, "Manage invitations of own surveys", 500);
        });

        await scene.StepAsync("perm-5", async () =>
        {
            await ShowPermissionAsync(scene, "Manage question banks", 900);
            await ShowPermissionAsync(scene, "View question banks", 900, tick: true);
            await ShowPermissionAsync(scene, "Manage survey templates", 900);
            await ShowPermissionAsync(scene, "Manage survey settings", 900);
        });

        await scene.StepAsync("perm-6", async () =>
        {
            await ShowPermissionAsync(scene, "Respond to surveys", 1800);
            var save = page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First;
            var before = page.Url;
            await scene.ClickAsync(save, pauseAfter: 200);
            await scene.OffCameraAsync(async () => await page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(1200);
        });
    }

    // ----- 04-roles -----

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Roles/Index");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("roles-1", async () =>
        {
            await OpenRoleAsync(scene, "Editor");
            await ShowSectionAsync(scene);

            foreach (var name in new[]
            {
                "Manage own surveys",
                "Publish, restore and close own surveys",
                "View responses of own surveys",
                "Void and delete responses of own surveys",
                "Grade responses of own surveys",
                "Manage accommodations of own surveys",
                "View question banks",
            })
            {
                await ShowPermissionAsync(scene, name, 1100);
            }
        });

        await scene.StepAsync("roles-2", async () =>
        {
            await ShowPermissionAsync(scene, "Manage invitations of own surveys", 3500);
        });

        await scene.StepAsync("roles-3", async () =>
        {
            await SubmitAsync(scene, page.Locator("a.cancel").First, 500);
            await OpenRoleAsync(scene, "Authenticated");
            await ShowSectionAsync(scene);
            await ShowPermissionAsync(scene, "Respond to surveys", 1200);
            await SubmitAsync(scene, page.Locator("a.cancel").First, 500);
            await CenterAsync(scene, Row(scene, "Survey author"));
            await ShowAsync(scene, Row(scene, "Survey author"), 1500);
        });
    }

    // ----- 05-deployment -----

    private static ILocator StepCard(Scene scene, string title)
        => scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator("h4.card-title").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static async Task OpenPickerAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Add Step\\s*$") }).Filter(new() { Visible = true }).First, pauseAfter: 600);
        await scene.Page.Locator(".modal.show .card").First.WaitForAsync(new() { Timeout = 15000 });
        await scene.ClickAsync(scene.Page.Locator(".modal.show a, .modal.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Surveys\\s*$") }).First, pauseAfter: 500);
    }

    private static async Task ChooseStepAsync(Scene scene, string title)
    {
        var add = StepCard(scene, title).Locator("a.btn");
        var before = scene.Page.Url;
        await scene.ClickAsync(add, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Field(Scene scene, string label)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("label.ocat-label, label.form-check-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).First;

    private static async Task CreateStepAsync(Scene scene)
    {
        var create = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create", Exact = true }).First;
        var before = scene.Page.Url;
        await scene.ClickAsync(create, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("dep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools", "Deployments"], "Plans", 400);
            await SubmitAsync(scene, RowLink(scene, "Surveys to production", "Manage Steps"), 400);
            await OpenPickerAsync(scene);

            foreach (var name in new[] { "Surveys", "Survey Templates", "Question Banks", "Survey Responses", "Survey Accommodations", "Survey Invitations" })
            {
                await ShowAsync(scene, StepCard(scene, name), 700);
            }
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await ChooseStepAsync(scene, "Surveys");
            var all = Field(scene, "Export all");
            await ShowAsync(scene, all, 1400);
            await scene.ClickAsync(all.Locator("input[type=checkbox]").First, pauseAfter: 400);
            var choose = Field(scene, "Choose");
            await ShowAsync(scene, choose, 700);
            await scene.ClickAsync(choose.Locator("button.dropdown-toggle"), pauseAfter: 400);

            foreach (var title in new[] { "Customer satisfaction", "Net Promoter Score" })
            {
                await scene.ClickAsync(page.Locator(".bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = title }).First, pauseAfter: 300);
            }

            await page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            var tokens = Field(scene, "Include link tokens and passwords");
            await CenterAsync(scene, tokens);
            await ShowAsync(scene, tokens, 3500);
            await CreateStepAsync(scene);
        });

        await scene.StepAsync("dep-4", async () =>
        {
            await OpenPickerAsync(scene);
            await ChooseStepAsync(scene, "Survey Responses");

            foreach (var label in new[] { "Started on or after", "Started on or before", "Include responses in progress", "Include test responses" })
            {
                var field = Field(scene, label);
                await CenterAsync(scene, field);
                await ShowAsync(scene, field, label == "Include test responses" ? 3200 : 900);
            }

            await CreateStepAsync(scene);
        });

        await scene.StepAsync("dep-5", async () =>
        {
            await OpenPickerAsync(scene);

            foreach (var name in new[] { "Question Banks", "Survey Templates", "Survey Accommodations", "Survey Invitations" })
            {
                await ShowAsync(scene, StepCard(scene, name), 1700);
            }

            await scene.ClickAsync(page.Locator(".modal.show button.btn-close, .modal.show [data-bs-dismiss='modal']").First, pauseAfter: 600);
            await ShowAsync(scene, page.Locator("li.list-group-item").First, 1800);
        });
    }

    // ----- 06-more -----

    private static async Task MoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("more-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Recipes", 400);
            var search = page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 100);
            await scene.TypeAsync(search, "Surveys", 60);
            await scene.PauseAsync(500);
            await ShowAsync(scene, Row(scene, "Surveys: samples"), 3500);
        });

        await scene.StepAsync("more-2", async () =>
        {
            var settings = Exactly(Nav(scene), "button", "Settings");

            if (await settings.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(settings, pauseAfter: 250);
            }

            var audit = Nav(scene).Locator("a[href='/Admin/Settings/AuditTrail']").First;
            await audit.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await SubmitAsync(scene, audit, 500);
            var band = page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*Surveys\\s+Select all") }).First;
            await band.EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
            await scene.PauseAsync(400);
            await scene.NudgeAsync();
            var rows = await page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*Survey [a-z]") }).AllAsync();

            foreach (var row in rows)
            {
                await row.ScrollIntoViewIfNeededAsync();
                await ShowAsync(scene, row, 330);
            }
        });

        await scene.StepAsync("more-3", async () =>
        {
            await scene.ClickAsync(page.Locator("button[aria-label='Notifications']"), pauseAfter: 500);
            var item = page.Locator(".dropdown-menu.show").GetByText("A response to Onboarding quiz needs grading").First;
            await ShowAsync(scene, item, 3500);
            await page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("more-4", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Features", 400);
            var box = page.Locator("#search-box");
            await scene.ClickAsync(box, pauseAfter: 100);
            await scene.TypeAsync(box, "Surveys API", 60);
            await scene.PauseAsync(500);
            var feature = page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("CrestApps\\.OrchardCore\\.Surveys\\.Api") }).Filter(new() { Visible = true }).First;
            await ShowAsync(scene, feature, 4000);
        });
    }
}
