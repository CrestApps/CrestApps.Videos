using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Pay Profiles video, one method per "clip" of storyboard.json. The site is
/// the batch site as the income tax rules video left it, plus the staff members Jamie Chen and Diego Ramirez (see README.md).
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
        ("03-add", AddAsync),
        ("04-profile", ProfileAsync),
        ("05-tax-id", TaxIdAsync),
        ("06-address", AddressAsync),
        ("07-ready", ReadyAsync),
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

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a button that submits a form or a link that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Opens the groups of the admin menu on the way, then clicks the link.
    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        await SubmitAsync(scene, Exactly(nav, "a", linkText));
        await scene.PauseAsync(400);
    }

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160)
    {
        await scene.MoveToAsync(640, 420);

        for (var pass = 0; pass < 3; pass++)
        {
            var top = await locator.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
            var delta = top - offset;

            if (Math.Abs(delta) < 30)
            {
                return;
            }

            await scene.ScrollAsync(0, delta, (int)Math.Clamp(Math.Abs(delta) / 90, 8, 70));
        }
    }

    private static ILocator ItemRow(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    // A row whose title link is exactly the text (so "Contoso support assistant" is not its version copy).
    private static ILocator ExactRow(Scene scene, string title) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("a, h5, h6, span").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    private static async Task OpenRowMenuAsync(Scene scene, ILocator row)
    {
        await scene.ClickAsync(row.Locator("button.dropdown-toggle").First, pauseAfter: 500);
    }

    private static ILocator MenuItem(ILocator row, string text) => row.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator CardOf(Scene scene, string title) => scene.Page.Locator("main .card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h2, h3, h4, h5, legend").Filter(new() { HasTextString = title }) }).First;

    private static async Task FillAsync(Scene scene, string id, string text, int delay = 40)
    {
        var field = Field(scene, id);
        await scene.TypeAsync(field, text, delay);
        await scene.PauseAsync(250);
    }

    private static async Task HighlightForAsync(Scene scene, ILocator locator, int ms, string? caption = null)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    // ----- helpers for the forms -----

    private static async Task PickProfileAsync(Scene scene, string selectId, string profile)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle[data-id='" + selectId + "']"), pauseAfter: 700);
        await scene.ClickAsync(scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = profile }).First, pauseAfter: 500);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    private static ILocator LabelOf(Scene scene, string id) => scene.Page.Locator("label[for='" + id + "']").First;

    // The hint under a field: the first small text element that carries the text.
    private static ILocator HintOf(Scene scene, string text) => scene.Page.Locator("main .form-text, main .hint, main small, main .text-muted").Filter(new() { HasTextString = text }).First;

    // A save that comes back to the same address: the page reloads, which the flag set before the click shows.
    private static async Task SaveSamePageAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(400);
    }

    private static async Task SaveAsync(Scene scene)
    {
        await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
        await scene.PauseAsync(900);
    }


    // ----- helpers of this video -----

    private static async Task TypeInAsync(Scene scene, string id, string value, int delay = 70)
    {
        await scene.ClickAsync(Field(scene, id), pauseAfter: 250);
        await scene.TypeAsync(Field(scene, id), value, delay);
        await scene.PauseAsync(250);
    }

    private static ILocator Main(Scene scene) => scene.Page.Locator("main");

    private static ILocator LinkNamed(Scene scene, string text) => Exactly(Main(scene), "a", text);

    private static ILocator Tab(Scene scene, string text) => Exactly(scene.Page.Locator("main"), "[role=tab]", text);

    private static ILocator Fieldset(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(legend) + "\\s*$") }) }).First;

    // A card of the staff member's Pay section (Pay, Payroll).
    private static ILocator PayCard(Scene scene, string title) => scene.Page.Locator("main .card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s") }).Last;

    private static ILocator HintText(Scene scene, string text) => scene.Page.Locator("main span.hint, main p.hint").Filter(new() { HasTextString = text }).First;

    private static ILocator CheckBox(Scene scene, string id) => Field(scene, id).Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    private static ILocator Alert(Scene scene) => scene.Page.Locator("main .alert").Filter(new() { HasTextString = "Not ready to pay" }).First;

    // Off camera: the password is asked once, and then holds for ten minutes.
    private static async Task ConfirmPasswordAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/confirm-password?returnUrl=%2FAdmin");
        await scene.Page.Locator("input[type=password]").FillAsync(Password);
        await scene.Page.Locator("main form button[type=submit]").First.ClickAsync();
        await scene.Page.WaitForURLAsync(url => !url.Contains("confirm-password"), new() { Timeout = 60000 });
    }

    // Off camera: Jamie Chen's page, section Pay.
    private static async Task OpenJamiePayAsync(Scene scene)
    {
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/staff");
        await LinkNamed(scene, "Jamie Chen").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/profile/"), new() { Timeout = 60000 });
        await Tab(scene, "Pay").ClickAsync();
        await scene.Page.WaitForTimeoutAsync(600);
    }

    // Off camera: Jamie Chen's pay profile page.
    private static async Task OpenJamieProfileAsync(Scene scene)
    {
        await OpenJamiePayAsync(scene);
        await PayCard(scene, "Payroll").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First.ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/payroll/employees/edit/"), new() { Timeout = 60000 });
    }

    // ----- 03-add -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/staff");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, LinkNamed(scene, "Jamie Chen"));
            await scene.ClickAsync(Tab(scene, "Pay"), pauseAfter: 700);
            await HighlightForAsync(scene, scene.Page.GetByText("Pay is private").First, 1600);
            await HighlightForAsync(scene, scene.Page.GetByText("Confirm your password to see pay details").First, 1600);
            await SubmitAsync(scene, LinkNamed(scene, "Confirm Your Password"));
            var password = scene.Page.Locator("input[type=password]").First;
            await scene.ClickAsync(password, pauseAfter: 300);
            await scene.TypeAsync(password, Password, 90);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("main form button[type=submit]").Filter(new() { HasTextString = "Confirm" }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await HighlightForAsync(scene, PayCard(scene, "Pay"), 2800);
            await ScrollToAsync(scene, PayCard(scene, "Payroll"), 200);
            await HighlightForAsync(scene, scene.Page.GetByText("Not paid through payroll yet").First, 2200);
            await SubmitAsync(scene, LinkNamed(scene, "Add Pay Profile"));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await HighlightForAsync(scene, scene.Page.Locator("main form").GetByText("Jamie Chen", new() { Exact = true }).First, 2200);
            await scene.SelectAsync(Field(scene, "EmployeePayProfile_PayScheduleId"), "Every two weeks", 900);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_WorkerType"), 3400, "Employee, or Contractor (no withholding unless backup withholding applies)");
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_OvertimeStatus"), 2400, "Paid overtime, or Exempt from overtime");
            await scene.SelectAsync(Field(scene, "EmployeePayProfile_OvertimeStatus"), "Exempt from overtime", 900);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("add-5", async () =>
        {
            await SaveAsync(scene);
            await ScrollToAsync(scene, Alert(scene), 200);
            await HighlightForAsync(scene, Alert(scene), 5200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-profile -----

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prof-1", async () =>
        {
            await ScrollToAsync(scene, CheckBox(scene, "EmployeePayProfile_Tipped"), 260);
            await HighlightForAsync(scene, LabelOf(scene, "EmployeePayProfile_Tipped"), 1800);
            await HighlightForAsync(scene, HintText(scene, "A cash wage below the minimum wage"), 2800);
        });

        await scene.StepAsync("prof-2", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "EmployeePayProfile_BackupWithholding"), 1800);
            await HighlightForAsync(scene, HintText(scene, "For a contractor the tax agency told you"), 2800);
        });

        await scene.StepAsync("prof-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "EmployeePayProfile_Status"), 260);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_Status"), 2200, "Active, On leave, or Terminated");
            await TypeInAsync(scene, "EmployeePayProfile_LegalName", "Jamie L. Chen", 80);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("prof-4", async () =>
        {
            await scene.SelectAsync(Field(scene, "EmployeePayProfile_WorkSiteTeamId"), "Seattle Office", 900);
            await HighlightForAsync(scene, HintText(scene, "A site team whose tax jurisdictions"), 2600);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_RetroPayFrom"), 2600);
        });

        await scene.StepAsync("prof-5", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Pay"), 220);
            await HighlightForAsync(scene, Fieldset(scene, "Pay"), 3400);
            await scene.MoveToAsync(Fieldset(scene, "Pay").Locator("a").Filter(new() { HasTextString = "Change Pay" }).First);
            await HighlightForAsync(scene, HintText(scene, "Pay is changed on the staff member"), 3600);
        });

        // Off camera: save what was typed, so the next clips find it.
        await scene.OffCameraAsync(async () => await SaveSamePageOffAsync(scene), 300);
        await scene.ClearHighlightsAsync();
    }

    // Saves a page that comes back to the same address, without showing it.
    private static async Task SaveSamePageOffAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last.ClickAsync();
        await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 });
    }

    // ----- 05-tax-id -----

    private static async Task TaxIdAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await ScrollToAsync(scene, Fieldset(scene, "Tax ID"), 200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tax-1", async () =>
        {
            await HighlightForAsync(scene, Fieldset(scene, "Tax ID").GetByText("None yet").First, 1800);
            await TypeInAsync(scene, "EmployeePayProfile_TaxId", "987-65-4321", 100);
            await HighlightForAsync(scene, HintText(scene, "Kept protected"), 2200);
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, Fieldset(scene, "Tax ID"), 200);
        });

        await scene.StepAsync("tax-2", async () =>
        {
            await HighlightForAsync(scene, Fieldset(scene, "Tax ID").GetByText("4321").First, 2200);
            await HighlightForAsync(scene, scene.Page.GetByText("The same tax id is on file for").First, 4800);
        });

        await scene.StepAsync("tax-3", async () =>
        {
            await SubmitAsync(scene, Exactly(Main(scene), "button, a", "Show the Full Number"));
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, scene.Page.GetByText("987-65-4321").First, 2600);
            await HighlightForAsync(scene, scene.Page.GetByText("This view was recorded").First, 3600);
        });

        await scene.StepAsync("tax-4", async () =>
        {
            await SubmitAsync(scene, Exactly(Main(scene), "button, a", "Back to the Pay Profile"));
            await ScrollToAsync(scene, Fieldset(scene, "Tax ID"), 200);
            await TypeInAsync(scene, "EmployeePayProfile_TaxId", "987-65-4320", 100);
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, Fieldset(scene, "Tax ID"), 200);
            await scene.PauseAsync(1200);
            await HighlightForAsync(scene, Fieldset(scene, "Tax ID").GetByText("Remove the tax id").First, 3200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-address -----

    private static async Task AddressAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await ScrollToAsync(scene, Fieldset(scene, "Where the Cost Goes"), 200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adr-1", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_DepartmentTeamId"), 2600, "None, or one of the site's departments");
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_ActivityCode"), 1600);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_Job"), 1600);
            await HighlightForAsync(scene, HintText(scene, "Used when an input says nothing"), 3000);
        });

        await scene.StepAsync("adr-2", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Home Address"), 200);
            await HighlightForAsync(scene, HintText(scene, "For taxes and forms"), 2200);
            await scene.SelectAsync(Field(scene, "EmployeePayProfileAddress_Address_Country"), "United States", 900);
            await scene.PauseAsync(1000);
            await TypeInAsync(scene, "EmployeePayProfileAddress_Address_AddressLine1", "2200 Westlake Avenue", 70);
            await TypeInAsync(scene, "EmployeePayProfileAddress_Address_City", "Seattle", 80);
            await scene.SelectAsync(Field(scene, "EmployeePayProfileAddress_Address_Region"), "Washington", 800);
            await TypeInAsync(scene, "EmployeePayProfileAddress_Address_PostalCode", "98121", 100);
            await scene.PauseAsync(900);
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, Alert(scene), 200);
            await HighlightForAsync(scene, Alert(scene), 4200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-ready -----

    private static async Task ReadyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamiePayAsync(scene);
        await ScrollToAsync(scene, PayCard(scene, "Payroll"), 160);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rdy-1", async () =>
        {
            await HighlightForAsync(scene, PayCard(scene, "Payroll"), 3200);
            await scene.MoveToAsync(PayCard(scene, "Payroll").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("rdy-2", async () =>
        {
            await HighlightForAsync(scene, PayCard(scene, "Payroll").GetByText("tax election").First, 2600);
            await HighlightForAsync(scene, PayCard(scene, "Payroll").GetByText("net pay").First, 2600);
        });

        await scene.StepAsync("rdy-3", async () =>
        {
            await SubmitAsync(scene, PayCard(scene, "Payroll").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First);
            await ScrollToAsync(scene, Field(scene, "EmployeePayProfile_Status"), 260);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfile_Status"), 3000, "Terminated: when someone leaves");
            await ClickMenuAsync(scene, ["Settings"], "Payroll");
            await ScrollToAsync(scene, CheckBox(scene, "ISite_PayrollSettings_AllowChangingOwnPay"), 260);
            await HighlightForAsync(scene, CheckBox(scene, "ISite_PayrollSettings_AllowChangingOwnPay"), 4200);
        });

        await scene.ClearHighlightsAsync();
    }
}
