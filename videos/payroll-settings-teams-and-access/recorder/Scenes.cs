using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Payroll Settings, Teams and Access video, one method per "clip" of storyboard.json. The site is
/// the one the company video left, plus the team Seattle Office and the role Payroll Reviewer made off camera (see README.md).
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
        ("03-duties", DutiesAsync),
        ("04-calculation", CalculationAsync),
        ("05-journal", JournalAsync),
        ("06-team", TeamAsync),
        ("07-taxform", TaxFormAsync),
        ("08-access", AccessAsync),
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

    private const string SettingsPath = "/Admin/Settings/payroll";

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator Fieldset(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(legend) + "\\b") }) }).First;

    // A save or a click whose answer is a page at the same address: the flag set before the click is gone after the reload.
    private static async Task ClickAndReloadAsync(Scene scene, ILocator button)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(500);
    }

    // Types a value into a field of the settings and shows the hint under it for a moment.
    private static async Task TypeAccountAsync(Scene scene, string id, string value, string hint, int ms)
    {
        await scene.ClickAsync(Field(scene, id), pauseAfter: 250);
        await scene.TypeAsync(Field(scene, id), value, 70);
        await HighlightForAsync(scene, Text(scene, hint), ms);
    }

    // ----- 03-duties -----

    private static async Task DutiesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, SettingsPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dut-1", async () =>
        {
            await ClickMenuAsync(scene, ["Settings"], "Payroll");
            await scene.PauseAsync(700);
            await HighlightForAsync(scene, LabelOf(scene, "ISite_PayrollSettings_AllowPreparerToApprove"), 3200);
            await HighlightForAsync(scene, Text(scene, "Off by default. Turn it on only for a business where one person runs payroll."), 4200);
        });

        await scene.StepAsync("dut-2", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "ISite_PayrollSettings_AllowChangingOwnPay"), 2600);
            await HighlightForAsync(scene, Text(scene, "Off by default: nobody changes their own pay rate"), 3600);
        });

        await scene.StepAsync("dut-3", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "ISite_PayrollSettings_EmployeeReview"), 3600);
            await HighlightForAsync(scene, Text(scene, "Once a run is calculated, each employee with a user"), 9000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-calculation -----

    private static async Task CalculationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, SettingsPath);
        await scene.OpenAsync(SettingsPath);
        await ScrollToAsync(scene, Fieldset(scene, "Calculation"), 120);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cal-1", async () =>
        {
            await scene.ClickAsync(Field(scene, "ISite_PayrollSettings_TaxProvider"), pauseAfter: 600);
            await HighlightForAsync(scene, Field(scene, "ISite_PayrollSettings_TaxProvider"), 3200, "The only one there is · Income tax rules");
            await HighlightForAsync(scene, Text(scene, "What works out taxes"), 4600);
        });

        await scene.StepAsync("cal-2", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "ISite_PayrollSettings_MinimumNetPay"), 2400);
            await HighlightForAsync(scene, Text(scene, "Deductions taken after tax are cut"), 6000);
        });

        await scene.StepAsync("cal-3", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "ISite_PayrollSettings_MinimumHourlyWage"), 2200);
            await HighlightForAsync(scene, Text(scene, "The least an hour a person paid a tipped wage"), 4200);
            await HighlightForAsync(scene, Field(scene, "ISite_PayrollSettings_MaximumTipCredit"), 2200);
            await HighlightForAsync(scene, Text(scene, "The most an hour of tips counts"), 4200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-journal -----

    private static async Task JournalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, SettingsPath);
        await scene.OpenAsync(SettingsPath);
        await ScrollToAsync(scene, Fieldset(scene, "Journal Accounts"), 120);
        await scene.StartCaptureAsync();

        await scene.StepAsync("jou-1", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "Each line of a final pay statement becomes a debit"), 9000);
        });

        await scene.StepAsync("jou-2", async () =>
        {
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_NetPayAccount", "2100", "Credited by pay and reimbursements", 3400);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_WageExpenseAccount", "6000", "Debited by earnings.", 2200);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_DeductionLiabilityAccount", "2200", "Credited by deductions withheld.", 2200);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_TaxLiabilityAccount", "2300", "Credited by taxes withheld", 2200);
        });

        await scene.StepAsync("jou-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "ISite_PayrollJournalSettings_EmployerTaxExpenseAccount"), 220);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_EmployerTaxExpenseAccount", "6100", "Debited by the employer's taxes.", 1800);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_ContributionExpenseAccount", "6200", "Debited by employer contributions.", 1800);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_ContributionLiabilityAccount", "2400", "Credited by employer contributions.", 1800);
            await TypeAccountAsync(scene, "ISite_PayrollJournalSettings_ReimbursementExpenseAccount", "6300", "Debited by reimbursements.", 1800);
        });

        await scene.StepAsync("jou-4", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Pay Code and Tax Accounts"), 110);
            await HighlightForAsync(scene, Text(scene, "The code of a pay code (such as REG)"), 3600);
            await HighlightForAsync(scene, scene.Page.Locator("table").Last, 2400);
            await scene.ClickAsync(Field(scene, "ISite_PayrollJournalSettings_Mappings_0__Key"), pauseAfter: 250);
            await scene.TypeAsync(Field(scene, "ISite_PayrollJournalSettings_Mappings_0__Key"), "REG", 90);
            await scene.ClickAsync(Field(scene, "ISite_PayrollJournalSettings_Mappings_0__DebitAccount"), pauseAfter: 250);
            await scene.TypeAsync(Field(scene, "ISite_PayrollJournalSettings_Mappings_0__DebitAccount"), "6010", 90);
            await scene.PauseAsync(900);
            await ClickAndReloadAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await ScrollToAsync(scene, Fieldset(scene, "Pay Code and Tax Accounts"), 110);
            await HighlightForAsync(scene, Field(scene, "ISite_PayrollJournalSettings_Mappings_0__Key"), 2600);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-team -----

    private static async Task TeamAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/teams");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("team-1", async () =>
        {
            await ClickMenuAsync(scene, ["Content"], "Teams");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Seattle Office")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, Fieldset(scene, "Payroll"), 140);
            await scene.ClickAsync(Field(scene, "Team_LedgerCode"), pauseAfter: 250);
            await scene.TypeAsync(Field(scene, "Team_LedgerCode"), "SEA-100", 80);
            await HighlightForAsync(scene, Text(scene, "The cost center the team's pay costs go to"), 4600);
        });

        await scene.StepAsync("team-2", async () =>
        {
            await scene.ClickAsync(Field(scene, "Team_Jurisdictions"), pauseAfter: 250);
            await scene.TypeAsync(Field(scene, "Team_Jurisdictions"), "US-WA", 90);
            await HighlightForAsync(scene, Text(scene, "For a work site: where the people who work there are taxed"), 6000);
            await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-taxform -----

    private static async Task TaxFormAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/taxation/tax-forms");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tf-1", async () =>
        {
            await ClickMenuAsync(scene, ["Commerce", "Taxation"], "Tax Forms");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Forms W-2 and W-3")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, Fieldset(scene, "Payroll"), 120);
            await scene.ClickAsync(Field(scene, "TaxForm_Workers"), pauseAfter: 600);
            await HighlightForAsync(scene, Field(scene, "TaxForm_Workers"), 3600, "Employees · Contractors · Employees and contractors");
        });

        await scene.StepAsync("tf-2", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "TaxForm_PeopleJurisdiction"), 1800);
            await HighlightForAsync(scene, Text(scene, "Leave it empty to report everyone"), 4200);
            await HighlightForAsync(scene, LabelOf(scene, "TaxForm_ListJurisdictionAmounts"), 2200);
            await HighlightForAsync(scene, Text(scene, "Such as a W-2's boxes 15 to 20"), 4400);
            await HighlightForAsync(scene, Field(scene, "TaxForm_PayCodeFieldPrefix"), 1800);
            await HighlightForAsync(scene, Text(scene, "The start of the name a pay code keeps"), 4400);
            await SubmitAsync(scene, scene.Page.Locator("main form a").Filter(new() { HasTextString = "Cancel" }).Last);
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-access -----

    private static ILocator PermissionRow(Scene scene, string text) => scene.Page.Locator("tr[data-text='" + text + "']").First;

    private static ILocator PermissionGroup(Scene scene, string heading) => scene.Page.Locator(".permissions-list legend").Filter(new() { HasTextString = heading }).First;

    // Scrolls to a permission row and marks it for a moment.
    private static async Task PermissionAsync(Scene scene, string text, int ms, string? caption = null)
    {
        await ScrollToAsync(scene, PermissionRow(scene, text), 330);
        await HighlightForAsync(scene, PermissionRow(scene, text), ms, caption);
    }

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Roles/Index", "/Admin/Roles/Edit/Payroll%20Reviewer", "/Admin/Recipes");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Payroll Reviewer")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, PermissionGroup(scene, "Pay Setup"), 120);
            await HighlightForAsync(scene, PermissionRow(scene, "Export payroll data"), 2800);
            await HighlightForAsync(scene, PermissionRow(scene, "Manage pay setup"), 2800);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll ("), 120);
            await PermissionAsync(scene, "Manage payroll settings and employers", 3200);
            await PermissionAsync(scene, "Manage pay profiles", 2400);
            await PermissionAsync(scene, "View pay profiles", 2400);
            await PermissionAsync(scene, "View full tax ids", 2800);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await PermissionAsync(scene, "Prepare pay runs", 2200);
            await PermissionAsync(scene, "Approve pay runs", 2200);
            await PermissionAsync(scene, "Process pay runs", 2400);
            await PermissionAsync(scene, "Void pay statements", 2200);
            await PermissionAsync(scene, "View pay runs", 2200);
        });

        await scene.StepAsync("acc-4", async () =>
        {
            await PermissionAsync(scene, "Manage garnishments", 2000);
            await PermissionAsync(scene, "Manage payroll filings", 2000);
            await PermissionAsync(scene, "View payroll reports", 2000);
            await PermissionAsync(scene, "View the pay of managed staff", 2600);
            await PermissionAsync(scene, "View own pay", 2000);
            await PermissionAsync(scene, "Manage own pay details", 2400);
        });

        await scene.StepAsync("acc-5", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Recipes");
            var search = scene.Page.Locator("main input[type=search]").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "sample roles", 70);
            await scene.PauseAsync(900);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Payroll: sample roles" }).First;
            await HighlightForAsync(scene, row, 4800);
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await scene.ClickAsync(Field(scene, "btn-run-PayrollSampleRoles"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 120000 }), 300);
            await scene.PauseAsync(1200);
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await HighlightForAsync(scene, ItemRow(scene, "Payroll administrator"), 1800);
            await HighlightForAsync(scene, ItemRow(scene, "Payroll clerk"), 1800);
            await HighlightForAsync(scene, ItemRow(scene, "Payroll approver"), 1800);
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Payroll clerk")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, PermissionGroup(scene, "Payroll ("), 120);
            await PermissionAsync(scene, "Prepare pay runs", 3000);
            await PermissionAsync(scene, "Approve pay runs", 3000);
        });

        await scene.ClearHighlightsAsync();
    }
}
