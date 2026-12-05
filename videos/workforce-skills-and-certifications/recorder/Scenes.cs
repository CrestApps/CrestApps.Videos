using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Skills and Certifications video, one method per "clip" of storyboard.json. The site is seeded outside the capture
/// (teams, staff, skills, certificates and a shift template by recipe: see README.md).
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
        ("03-skill", SkillAsync),
        ("04-certification", CertificationAsync),
        ("05-assign", AssignAsync),
        ("06-certificate", CertificateAsync),
        ("07-check", CheckAsync),
        ("08-used", UsedAsync),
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

    private static async Task ChooseAsync(Scene scene, ILocator select, string text, int pauseAfter = 800)
    {
        var value = await select.EvaluateAsync<string>("(e, t) => { const o = [...e.options].find(x => x.textContent.replace(/\u00a0/g, ' ').trim().includes(t)); return o ? o.value : null; }", text);
        await scene.SelectAsync(select, value, pauseAfter);
    }

    private static ILocator ItemRow(Scene scene, string name) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator($"a:text-is('{name}')") }).First;

    private static async Task ConfirmAsync(Scene scene, string button)
        => await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = button }).First, pauseAfter: 600);

    private static async Task SkillAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("skill-1", async () =>
        {
            await scene.NavigateAsync("/Admin/skills");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await FillAsync(scene, "Name", "Heat pump installation");
        });

        await scene.StepAsync("skill-2", async () =>
        {
            await FillAsync(scene, "Category", "Heating");
            await scene.ClickAsync(scene.Page.Locator("#Description"), pauseAfter: 200);
            await scene.Page.Locator("#Description").PressSequentiallyAsync("Installs and commissions air source heat pumps.", new() { Delay = 40 });
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("skill-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#RequiredCertificationId"), "Required certification");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("#Enabled"), "Enabled");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("skill-4", async () =>
        {
            await scene.ClickAsync(ItemRow(scene, "Heat pump installation").Locator("button.actions"), pauseAfter: 1200);
            await scene.ClickAsync(ItemRow(scene, "Heat pump installation").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 4000);
            await ConfirmAsync(scene, "Cancel");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task CertificationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cert-1", async () =>
        {
            await scene.NavigateAsync("/Admin/certifications");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await FillAsync(scene, "Certification_Name", "Gas safety");
            await FillAsync(scene, "Certification_Issuer", "Northwest Trades Board");
        });

        await scene.StepAsync("cert-2", async () =>
        {
            await FillAsync(scene, "Certification_ValidityMonths", "12");
            await scene.HighlightAsync(scene.Page.Locator("#Certification_ValidityMonths"), "Valid for (months)");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("cert-3", async () =>
        {
            await scene.Page.Locator("#Certification_ReminderDays").FillAsync("");
            await FillAsync(scene, "Certification_ReminderDays", "60, 30, 7");
            await scene.HighlightAsync(scene.Page.Locator("#Certification_RequiresDocument"), "Needs a copy of the certificate");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("cert-4", async () =>
        {
            await scene.NavigateAsync("/Admin/skills");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(ItemRow(scene, "Boiler servicing").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await ChooseAsync(scene, scene.Page.Locator("#RequiredCertificationId"), "Gas safety", 1200);
            await scene.HighlightAsync(scene.Page.Locator("#RequiredCertificationId"), "Required certification");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(ItemRow(scene, "Boiler servicing"), "Certified");
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("cert-5", async () =>
        {
            await scene.NavigateAsync("/Admin/certifications");
            await scene.PauseAsync(800);
            await scene.ClickAsync(ItemRow(scene, "First aid").Locator("button.actions"), pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(ItemRow(scene, "First aid").Locator("a.dropdown-item").Filter(new() { HasTextString = "Certificates" }).First);
            await scene.PauseAsync(2200);
            await scene.NavigateAsync("/Admin/certifications");
            await scene.PauseAsync(600);
            await scene.ClickAsync(ItemRow(scene, "First aid").Locator("button.actions"), pauseAfter: 1000);
            await scene.ClickAsync(ItemRow(scene, "First aid").Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 3500);
            await ConfirmAsync(scene, "Cancel");
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task AssignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("assign-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Marcus Hill").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, scene.Page.Locator("select[name='StaffMember.Skills[0].Proficiency']"), 330);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("assign-2", async () =>
        {
            await ChooseAsync(scene, scene.Page.Locator("select[name='StaffMember.Skills[0].Proficiency']"), "4", 1500);
            await ChooseAsync(scene, scene.Page.Locator("select[name='StaffMember.Skills[1].Proficiency']"), "2", 1500);
            await SaveAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("assign-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Skills" }).First, pauseAfter: 3500);
            await scene.NavigateAsync("/Admin/Users/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "sofia").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            var skills = scene.Page.Locator("legend, .card-header, h2, h3, h4, h5").Filter(new() { HasTextString = "Skills" }).First;
            await ScrollToAsync(scene, skills, 200);
            await scene.HighlightAsync(skills, "Skills");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task CertificateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Marcus Hill" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button[data-page-sections-tab]").Filter(new() { HasTextString = "Skills" }).First, pauseAfter: 1000);
            await ScrollToAsync(scene, scene.Page.Locator("#NewCertificationId"), 300);
            await ChooseAsync(scene, scene.Page.Locator("#NewCertificationId"), "Gas safety", 1000);
            await FillAsync(scene, "NewNumber", "GS-20418");
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await scene.Page.Locator("#NewIssuedOn").FillAsync("2026-11-01");
            await scene.HighlightAsync(scene.Page.Locator("#NewIssuedOn"), "Issued on");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("#NewChecked"), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, input[type=submit]").Filter(new() { HasTextString = "Add" }).Last);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            var line = scene.Page.GetByText("GS-20418").First;
            await ScrollToAsync(scene, line, 300);
            await scene.HighlightAsync(line, "Gas safety GS-20418");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.NavigateAsync("/Admin/certificates");
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(ItemRow(scene, "Marcus Hill"), "Staff member");
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("rec-4", async () =>
        {
            await PickAsync(scene, "user-picker-UserId", "sofia", "sofia");
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, scene.Page.Locator("#DocumentPath"), 320);
            await scene.HighlightAsync(scene.Page.Locator("#DocumentPath"), "Copy of the certificate");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("#Status"), "Status");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("#Notes"), "Notes");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            await scene.NavigateAsync("/Admin/certificates");
            await scene.PauseAsync(1500);
            await scene.HighlightAsync(ItemRow(scene, "Sofia Reyes"), "First aid, Valid, Valid until");
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(ItemRow(scene, "jamie"), "Pending check");
            await scene.PauseAsync(3000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("chk-2", async () =>
        {
            await scene.ClickAsync(ItemRow(scene, "jamie").Locator("button.actions"), pauseAfter: 2500);
            await scene.WaitForNavigationAsync(async () =>
            {
                await scene.ClickAsync(ItemRow(scene, "jamie").Locator("a.dropdown-item").Filter(new() { HasTextString = "Mark as Checked" }).First, pauseAfter: 2500);
                await ConfirmAsync(scene, "Ok");
            });
            await scene.PauseAsync(2000);
            await scene.ClickAsync(ItemRow(scene, "Sofia Reyes").Locator("button.actions"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("chk-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select > button").Nth(0), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select > button").Nth(1), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.WaitForNavigationAsync(async () =>
            {
                await ChooseAsync(scene, scene.Page.Locator("select[name=expiring]"), "Expiring in 60 days", 1500);
            });
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("chk-4", async () =>
        {
            await scene.HighlightAsync(ItemRow(scene, "Sofia Reyes").Locator(".badge").Filter(new() { Has = scene.Page.Locator("i.fa-calendar-day") }).First, "Valid until");
            await scene.PauseAsync(5000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task UsedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("used-1", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/shift-templates");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(ItemRow(scene, "Install day").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, scene.Page.Locator("button[data-id=RequiredSkillIds]"), 300);
            await scene.ClickAsync(scene.Page.Locator("button[data-id=RequiredSkillIds]"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Boiler servicing" }).First, pauseAfter: 800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.HighlightAsync(Hint(scene, "The skills a worker needs to work this shift."), "Skills needed");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await SaveAsync(scene);
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("used-2", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/coverage");
            await scene.PauseAsync(800);
            await ChooseAsync(scene, scene.Page.Locator("select[name=teamId]"), "Install Crew A", 2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(800);
            await ChooseAsync(scene, scene.Page.Locator("#SkillId"), "Boiler servicing", 1200);
            await scene.HighlightAsync(scene.Page.Locator("#SkillId"), "Skill");
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("used-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Team manager").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(1000);
            var manage = scene.Page.GetByText("Manage skills and certifications", new() { Exact = true }).First;
            await ScrollToAsync(scene, manage, 260);
            await scene.HighlightAsync(manage, "Manage");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.GetByText("Assign skills and record certifications", new() { Exact = true }).First, "Assign");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.GetByText("View skills and certifications", new() { Exact = true }).First, "View");
            await scene.PauseAsync(2500);
        });

        await scene.ClearHighlightsAsync();
    }
}
