using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Payroll for Multiple Employers video, one method per "clip" of storyboard.json. The site is
/// the batch site with Multiple Employers on, the bank account Contoso Logistics Operating and the role Logistics Payroll Clerk (see README.md).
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
        ("03-employers", EmployersAsync),
        ("04-runs", RunsAsync),
        ("05-filters", FiltersAsync),
        ("06-permissions", PermissionsAsync),
        ("07-inactive", InactiveAsync),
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

    // Saves a page that comes back to the same address, without showing it.
    private static async Task SaveSamePageOffAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last.ClickAsync();
        await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 });
    }

    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        await scene.ClickAsync(Field(scene, id), pauseAfter: 300);
        await Field(scene, id).FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static ILocator CancelLink(Scene scene) => scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).Last;

    private static ILocator ButtonOrLink(Scene scene, string text) => Exactly(Main(scene), "button, a", text);

    private static ILocator LineRow(Scene scene, string text) => scene.Page.Locator("main table tr").Filter(new() { HasTextString = text }).First;

    private static ILocator ItemRowOf(Scene scene, string code) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = code }).First;

    private const string PayCodeId = "EmployeePayItem_PayCodeId";

    // Off camera: the page Pay Items of Jamie Chen.
    private static async Task OpenJamieItemsAsync(Scene scene)
    {
        await OpenJamieProfileAsync(scene);
        await ButtonOrLink(scene, "Pay Items").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/items"), new() { Timeout = 60000 });
    }

    // On camera: from the staff list to the pay profile of Jamie Chen.
    private static async Task GoToProfileAsync(Scene scene)
    {
        await ClickMenuAsync(scene, ["Staff"], "All Staff");
        await SubmitAsync(scene, LinkNamed(scene, "Jamie Chen"));
        await scene.ClickAsync(Tab(scene, "Pay"), pauseAfter: 700);
        await SubmitAsync(scene, PayCard(scene, "Payroll").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First);
    }

    // ----- helpers of this video -----

    private static ILocator Pick(Scene scene, string id) => scene.Page.Locator("button.dropdown-toggle[data-id='" + id + "']");

    private static ILocator EmployerList(Scene scene) => scene.Page.Locator("select#employerId, select[name=employerId]").First;

    private static ILocator EmployerRow(Scene scene, string text) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Badge(Scene scene, string text) => scene.Page.Locator("main .badge").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator PermissionRow(Scene scene, string text) => scene.Page.Locator("tr[data-text='" + text + "']").First;

    private static ILocator PermissionGroup(Scene scene, string heading) => scene.Page.Locator(".permissions-list legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(heading) + "(\\s|$)") }).First;

    private static async Task PermissionAsync(Scene scene, string text, int ms, string? caption = null)
    {
        await ScrollToAsync(scene, PermissionRow(scene, text), 330);
        await HighlightForAsync(scene, PermissionRow(scene, text), ms, caption);
    }

    // A list or a card that sends its filter by itself: the page reloads, which the flag set before the change shows.
    private static async Task ChooseAndWaitAsync(Scene scene, ILocator select, string label, int pause = 800)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.SelectAsync(select, label, pause);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(500);
    }

    // ----- 03-employers -----

    private static async Task EmployersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/employers", "/Admin/payroll/employers/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("emp-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Employers");
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, EmployerRow(scene, "Contoso Ltd"), 3200);
            await scene.MoveToAsync(Badge(scene, "Your company"));
            await scene.PauseAsync(3200);
        });

        await scene.StepAsync("emp-2", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Add Employer"));
            await scene.PauseAsync(500);
            await TypeInAsync(scene, "Employer_Name", "Contoso Logistics", 50);
            await TypeInAsync(scene, "Employer_LegalName", "Contoso Logistics LLC", 40);
            await TypeInAsync(scene, "Employer_TaxId", "98-7654321", 60);
            await HighlightForAsync(scene, Field(scene, "Employer_CountryPack"), 1200);
        });

        await scene.StepAsync("emp-3", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "Employer_CountryPack"), 1800);
            await HighlightForAsync(scene, Pick(scene, "Employer_Currency"), 1800);
            await HighlightForAsync(scene, Field(scene, "Employer_LogoPath"), 1400);
            await HighlightForAsync(scene, CheckBox(scene, "Employer_Active"), 2200);
            await HighlightForAsync(scene, HintText(scene, "Clear it for an employer that no longer pays anyone"), 2600);
        });

        await scene.StepAsync("emp-4", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "Employer_SignatoryName"), 220);
            await TypeInAsync(scene, "Employer_SignatoryName", "Priya Patel", 30);
            await TypeInAsync(scene, "Employer_SignatoryTitle", "Payroll Manager", 30);
            await TypeInAsync(scene, "Employer_ContactName", "Priya Patel", 30);
            await TypeInAsync(scene, "Employer_ContactEmail", "priya.patel@example.com", 20);
            await TypeInAsync(scene, "Employer_ContactPhone", "253-555-0188", 30);
            await scene.OffCameraAsync(async () =>
            {
                await AddButton(scene, "Add Registration").ClickAsync();
                await AddButton(scene, "Add Registration").ClickAsync();
                await RegSelect(scene, 0, "Jurisdiction").SelectOptionAsync("US");
                await RegInput(scene, 0, "Agency").FillAsync("IRS");
                await RegInput(scene, 0, "Account id").FillAsync("98-7654321");
                await RegSelect(scene, 0, "Deposits").SelectOptionAsync("Monthly");
                await RegSelect(scene, 1, "Jurisdiction").SelectOptionAsync("US-WA");
                await RegInput(scene, 1, "Agency").FillAsync("Employment Security Department");
                await RegInput(scene, 1, "Account id").FillAsync("000-654321-00-2");
                await RegSelect(scene, 1, "Deposits").SelectOptionAsync("Quarterly");
                await RegSelect(scene, 1, "Taxes").SelectOptionAsync("Unemployment");
                await Pick(scene, "Employer_WorkJurisdictions").ClickAsync();
                await scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = "US-WA" }).First.ClickAsync();
                await scene.Page.Keyboard.PressAsync("Escape");
                await Field(scene, "EmployerAddress_Address_Country").SelectOptionAsync("US");
                await scene.Page.WaitForTimeoutAsync(700);
                await Field(scene, "EmployerAddress_Address_AddressLine1").FillAsync("500 Harbor Way");
                await Field(scene, "EmployerAddress_Address_City").FillAsync("Tacoma");
                await Field(scene, "EmployerAddress_Address_Region").SelectOptionAsync(new SelectOptionValue { Label = "Washington" });
                await Field(scene, "EmployerAddress_Address_PostalCode").FillAsync("98402");
                await Field(scene, "Employer_FundingBankAccountId").SelectOptionAsync(new SelectOptionValue { Label = "Contoso Logistics Operating" });
            }, 300);
            await ScrollToAsync(scene, RegRow(scene, 0), 220);
            await scene.PauseAsync(1800);
            await ScrollToAsync(scene, Field(scene, "EmployerAddress_Address_Country"), 220);
            await scene.PauseAsync(1500);
            await ScrollToAsync(scene, Field(scene, "Employer_FundingBankAccountId"), 300);
            await scene.PauseAsync(1500);
            await SaveAsync(scene);
            await HighlightForAsync(scene, Text(scene, "The employer has been added"), 1800);
            await HighlightForAsync(scene, EmployerRow(scene, "Contoso Logistics LLC"), 2200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator RegRow(Scene scene, int index) => scene.Page.Locator("tr[data-repeater-row]").Nth(index);

    private static ILocator RegSelect(Scene scene, int index, string label) => RegRow(scene, index).Locator("select[aria-label='" + label + "']");

    private static ILocator RegInput(Scene scene, int index, string label) => RegRow(scene, index).Locator("input[aria-label='" + label + "']");

    private static ILocator AddButton(Scene scene, string text) => scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // ----- 04-runs -----

    private static async Task RunsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/payroll/pay-runs", "/Admin/payroll/pay-runs/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await SubmitAsync(scene, ButtonOrLink(scene, "Add Pay Run"));
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, Field(scene, "PayRun_EmployerId"), 2200, "Contoso · Contoso Logistics");
            await HighlightForAsync(scene, HintText(scene, "The legal entity that pays the people of the run"), 2200);
            await scene.SelectAsync(Field(scene, "PayRun_EmployerId"), "Contoso Logistics", 700);
            await scene.SelectAsync(Field(scene, "PayRun_PayScheduleId"), "Every two weeks", 600);
            await HighlightForAsync(scene, Field(scene, "PayRun_Paid-schedule"), 1000);
            await SubmitAsync(scene, Exactly(Main(scene), "button", "Add"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await HighlightForAsync(scene, Badge(scene, "Contoso"), 1400);
            await HighlightForAsync(scene, Badge(scene, "Contoso Logistics"), 1400);
            await HighlightForAsync(scene, EmployerList(scene), 1600, "Every employer · Contoso · Contoso Logistics");
            await ChooseAndWaitAsync(scene, EmployerList(scene), "Contoso Logistics", 800);
            await scene.PauseAsync(1200);
            await ChooseAndWaitAsync(scene, EmployerList(scene), "Every employer", 800);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await GoToProfileAsync(scene);
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, scene.Page.Locator("main select[id$='EmployerId']").First, 2600);
            await HighlightForAsync(scene, HintText(scene, "The legal entity that employs and pays the person"), 3600);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GoBackAsync();
                await scene.Page.WaitForTimeoutAsync(800);
            }, 300);
            await scene.ClickAsync(Tab(scene, "Pay"), pauseAfter: 700);
            await ScrollToAsync(scene, PayCard(scene, "Payroll"), 200);
            await HighlightForAsync(scene, PayCard(scene, "Payroll"), 3000);
            await HighlightForAsync(scene, LinkNamed(scene, "Add Pay Profile"), 3200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-filters -----

    private static async Task FiltersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/payroll/liabilities", "/Admin/payroll/filings", "/Admin/payroll/year-end");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fil-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Liabilities");
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, EmployerList(scene), 2400, "Choose… · Contoso · Contoso Logistics");
            await HighlightForAsync(scene, Text(scene, "Choose the employer whose payroll taxes you want to see"), 3200);
            await scene.SelectAsync(EmployerList(scene), "Contoso", 700);
            await SubmitAsync(scene, Exactly(Main(scene), "button", "Show"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fil-2", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Filings");
            await HighlightForAsync(scene, scene.Page.Locator("main form.card").First, 2200);
            await scene.SelectAsync(EmployerList(scene), "Contoso Logistics", 700);
            await SubmitAsync(scene, Exactly(Main(scene), "button", "Show"));
            await scene.PauseAsync(1200);
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Year End");
            await HighlightForAsync(scene, EmployerList(scene), 3000, "Choose… · Contoso · Contoso Logistics");
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-permissions -----

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Roles/Index", "/Admin/Roles/Edit/Logistics%20Payroll%20Clerk");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("per-1", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Logistics Payroll Clerk")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll"), 120);
            await HighlightForAsync(scene, PermissionRow(scene, "Manage pay profiles"), 2200);
            await HighlightForAsync(scene, PermissionRow(scene, "Prepare pay runs"), 2200);
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll: Contoso"), 120);
            await HighlightForAsync(scene, PermissionGroup(scene, "Payroll: Contoso"), 1800);
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll: Contoso Logistics"), 120);
            await HighlightForAsync(scene, PermissionGroup(scene, "Payroll: Contoso Logistics"), 2400);
        });

        await scene.StepAsync("per-2", async () =>
        {
            await PermissionTickAsync(scene, "Prepare pay runs for Contoso Logistics");
            await PermissionTickAsync(scene, "Manage pay profiles for Contoso Logistics");
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("per-3", async () =>
        {
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Logistics Payroll Clerk")));
            await scene.PauseAsync(500);
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll"), 120);
            await PermissionAsync(scene, "View own pay", 2000);
            await PermissionAsync(scene, "Manage own pay details", 2000);
            await PermissionAsync(scene, "View the pay of managed staff", 2400);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PermissionTickAsync(Scene scene, string text)
    {
        await ScrollToAsync(scene, PermissionRow(scene, text), 330);
        await scene.ClickAsync(PermissionRow(scene, text).Locator("input[type=checkbox]").First, pauseAfter: 700);
        await HighlightForAsync(scene, PermissionRow(scene, text), 1500);
    }

    // ----- 07-inactive -----

    private static async Task InactiveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/employers");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("del-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Employers");
            var row = EmployerRow(scene, "Contoso Logistics LLC");
            await OpenRowMenuAsync(scene, row);
            await HighlightForAsync(scene, MenuItem(row, "Delete"), 1400);
            await scene.ClickAsync(MenuItem(row, "Delete"), pauseAfter: 900);
            var before = scene.Page.Url;
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 300);
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, Text(scene, "It is in use and can't be removed"), 4200);
        });

        await scene.StepAsync("del-2", async () =>
        {
            await SubmitAsync(scene, EditLink(EmployerRow(scene, "Contoso Logistics LLC")));
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, CheckBox(scene, "Employer_Active"), 1800);
            await scene.ClickAsync(Field(scene, "Employer_Active"), pauseAfter: 900);
            await SaveAsync(scene);
            await HighlightForAsync(scene, Badge(scene, "Inactive"), 3200);
        });

        await scene.ClearHighlightsAsync();
    }
}
