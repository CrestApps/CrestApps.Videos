using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, US State and Local Taxes" video. The site is the one payroll-pay-statements left, with the
/// Teams feature, a tax table for Michigan, the Michigan unemployment rule, the team Detroit Office and the staff members
/// Jamie Chen and Marcus Hill with pay profiles (see README.md). Signed in as admin.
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
        ("03-state-rule", StateRuleAsync),
        ("04-city-rules", CityRulesAsync),
        ("05-company", CompanyAsync),
        ("06-people", PeopleAsync),
        ("07-statement", StatementAsync),
        ("08-w2", W2Async),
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

    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a button that submits a form; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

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

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160, bool instant = false)
    {
        if (instant)
        {
            // The second Detroit rule: the narration is short, so the page jumps to the field.
            await locator.EvaluateAsync("(e, o) => window.scrollBy(0, e.getBoundingClientRect().top - o)", offset);
            await scene.PauseAsync(150);
            return;
        }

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

    private static ILocator ExactRow(Scene scene, string title) => scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("a, h5, h6, span").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    private static async Task OpenRowMenuAsync(Scene scene, ILocator row)
    {
        await scene.ClickAsync(row.Locator("button.dropdown-toggle").First, pauseAfter: 500);
    }

    private static ILocator MenuItem(ILocator row, string text) => row.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static async Task HighlightForAsync(Scene scene, ILocator locator, int ms, string caption = null)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator LabelOf(Scene scene, string id) => scene.Page.Locator("label[for='" + id + "']").First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator Fieldset(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(legend) + "\\s*$") }) }).First;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    // A save that comes back to the same address: the page reloads, which the flag set before the click shows.
    private static async Task SaveSamePageAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(SaveButton(scene), pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(500);
    }

    private static async Task EnsureCheckedAsync(Scene scene, string id, bool wanted)
    {
        if (await Field(scene, id).IsCheckedAsync() != wanted)
        {
            await scene.ClickAsync(Field(scene, id), pauseAfter: 500);
        }
    }

    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        await scene.ClickAsync(Field(scene, id), pauseAfter: 300);
        await Field(scene, id).FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static async Task TypeInAsync(Scene scene, string id, string value, int delay = 70)
    {
        if (delay <= 20)
        {
            // Filled at once: the clip's narration is shorter than the typing would take.
            await Field(scene, id).FillAsync(value);
            await scene.PauseAsync(150);
            return;
        }

        await scene.ClickAsync(Field(scene, id), pauseAfter: 120);
        await Field(scene, id).FillAsync(string.Empty);
        await scene.TypeAsync(Field(scene, id), value, delay);
        await scene.PauseAsync(120);
    }

    // ----- helpers of the income tax rules -----

    private const string RulesPath = "/Admin/taxation/income-tax-rules";

    private static ILocator Rule(Scene scene, string code) => ExactRow(scene, code);

    private static async Task OpenAddDialogAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextString = "Add Income Tax Rule" }).First, pauseAfter: 1200);
    }

    // Clicks Add on the card of one kind in the dialog (0 flat rate, 1 share of another tax, 2 table, 3 fixed amount, 4 federal, 5 state).
    private static async Task AddKindAsync(Scene scene, int index)
    {
        await SubmitAsync(scene, scene.Page.Locator("#modalAddIncomeTaxRule .card").Nth(index).Locator("a").Filter(new() { HasTextString = "Add" }).First);
        await scene.PauseAsync(600);
    }

    private static async Task ClickAndReloadAsync(Scene scene, ILocator target)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(target, pauseAfter: 400);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 120000 }), 300);
        await scene.PauseAsync(900);
    }

    // The two Detroit rules differ in a few fields (the second is typed faster: the narration of its step is shorter).
    private static async Task FillCityRuleAsync(Scene scene, string name, string code, string who, string priority, string rate, int delay)
    {
        await TypeInAsync(scene, "IncomeTaxRule_Name", name, 20);
        await TypeInAsync(scene, "IncomeTaxRule_TaxCode", code, delay);
        await TypeInAsync(scene, "IncomeTaxRule_Jurisdiction", "US-MI-DETROIT", delay);
        await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_Residency"), 220, instant: true);
        await scene.SelectAsync(Field(scene, "IncomeTaxRule_Residency"), who, 250);
        await TypeInAsync(scene, "IncomeTaxRule_ExclusiveGroup", "US-MI-CITY", delay);
        await TypeInAsync(scene, "IncomeTaxRule_GroupPriority", priority, delay);
        await TypeInAsync(scene, "IncomeTaxRule_ElectionsFrom", "US-MI", delay);
        await ScrollToAsync(scene, Fieldset(scene, "Rate"), 140, instant: true);
        await TypeInAsync(scene, "IncomeTaxRule_Rate", rate, delay);
        await TypeInAsync(scene, "IncomeTaxRule_ExemptionAllowance", "600", delay);
        await ScrollToAsync(scene, Fieldset(scene, "When"), 160, instant: true);
        await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-01-01");
    }

    // ----- 03-state-rule -----

    private static async Task StateRuleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath, RulesPath + "/create?source=UnitedStatesStateCertificate");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await ClickMenuAsync(scene, ["Commerce", "Taxation"], "Income Tax Rules");
            await OpenAddDialogAsync(scene);
            await HighlightForAsync(scene, scene.Page.Locator("#modalAddIncomeTaxRule .card").Nth(3), 700);
            await HighlightForAsync(scene, scene.Page.Locator("#modalAddIncomeTaxRule .card").Nth(5), 1000);
            await AddKindAsync(scene, 5);
            await HighlightForAsync(scene, Text(scene, "Kind of rule"), 1200);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_Name", "Michigan income tax", 25);
            await TypeInAsync(scene, "IncomeTaxRule_TaxCode", "US-MI-SIT", 20);
            await TypeInAsync(scene, "IncomeTaxRule_Jurisdiction", "US-MI", 20);
            await HighlightForAsync(scene, Text(scene, "A jurisdiction below a country (with a dash)"), 1800);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "United States state withholding certificate (annualized method)"), 120);
            await scene.SelectAsync(Field(scene, "IncomeTaxRule_Tables_Brackets"), "Michigan income tax 2026", 500);
            await TypeInAsync(scene, "IncomeTaxRule_Parameters_FirstExemption", "5800", 20);
            await TypeInAsync(scene, "IncomeTaxRule_Parameters_AdditionalExemption", "5800", 20);
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("st-4", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_StandardDeduction"), 1000);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_HeadOfHouseholdDeduction"), 1000);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_NoTaxThreshold"), 1100);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_SpecialExemption"), 900);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_DeductedTaxesLimit"), 900);
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_DeductedTaxCodes"), 300);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_DeductedTaxCodes"), 1300);
            await HighlightForAsync(scene, Text(scene, "The codes, separated by commas"), 1600);
        });

        await scene.StepAsync("st-5", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_UsesElections"), 300);
            await EnsureCheckedAsync(scene, "IncomeTaxRule_UsesElections", true);
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_UsesElections"), 1000);
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-01-01");
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, Rule(scene, "US-MI-SIT"), 1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-city-rules -----

    private static async Task CityRulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath, RulesPath + "/create?source=FlatRate");
        await scene.OpenAsync(RulesPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("city-1", async () =>
        {
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 0);
            await TypeInAsync(scene, "IncomeTaxRule_Name", "Detroit income tax (resident)", 30);
            await TypeInAsync(scene, "IncomeTaxRule_TaxCode", "US-MI-DETROIT-R", 15);
            await TypeInAsync(scene, "IncomeTaxRule_Jurisdiction", "US-MI-DETROIT", 15);
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_Residency"), 220);
            await scene.SelectAsync(Field(scene, "IncomeTaxRule_Residency"), "Residents only (home there)", 500);
        });

        await scene.StepAsync("city-2", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_ExclusiveGroup", "US-MI-CITY", 15);
            await TypeInAsync(scene, "IncomeTaxRule_GroupPriority", "0", 15);
            await HighlightForAsync(scene, Text(scene, "only the one with the lowest priority is worked out"), 2200);
        });

        await scene.StepAsync("city-3", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_ElectionsFrom", "US-MI", 15);
            await ScrollToAsync(scene, Fieldset(scene, "Rate"), 140);
            await TypeInAsync(scene, "IncomeTaxRule_Rate", "2.4", 15);
            await TypeInAsync(scene, "IncomeTaxRule_ExemptionAllowance", "600", 15);
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-01-01");
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, Rule(scene, "US-MI-DETROIT-R"), 1000);
        });

        await scene.StepAsync("city-4", async () =>
        {
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 0);
            await FillCityRuleAsync(scene, "Detroit income tax (nonresident)", "US-MI-DETROIT-NR", "Nonresidents who work there", "1", "1.2", 15);
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, Rule(scene, "US-MI-DETROIT-NR"), 1100);
        });

        await scene.StepAsync("city-5", async () =>
        {
            var row = Rule(scene, "US-MI-SIT");
            await ScrollToAsync(scene, row, 300);
            await HighlightForAsync(scene, row.Locator("span.badge").Filter(new() { HasTextString = "Not verified" }).First, 1000);
            await OpenRowMenuAsync(scene, row);
            await ClickAndReloadAsync(scene, MenuItem(row, "Verify"));
            row = Rule(scene, "US-MI-SIT");
            await ScrollToAsync(scene, row, 300);
            await scene.MoveToAsync(row.Locator("span.badge").Filter(new() { HasTextString = "Verified" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-company -----

    private const string CompanyPath = "/Admin/payroll/company";

    private static ILocator RegRow(Scene scene, int index) => scene.Page.Locator("tr[data-repeater-row]").Nth(index);

    private static ILocator RegSelect(Scene scene, int index, string label) => RegRow(scene, index).Locator("select[aria-label='" + label + "']");

    private static ILocator RegInput(Scene scene, int index, string label) => RegRow(scene, index).Locator("input[aria-label='" + label + "']");

    private static ILocator AddButton(Scene scene, string text) => scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator RatesCard(Scene scene) => scene.Page.Locator("main .card").Filter(new() { HasTextString = "Assigned Rates" }).Last;

    private static async Task AddRegistrationAsync(Scene scene, int index, string jurisdiction, string agency, string account)
    {
        await scene.ClickAsync(AddButton(scene, "Add Registration"), pauseAfter: 800);
        await scene.SelectAsync(RegSelect(scene, index, "Jurisdiction"), jurisdiction, 400);
        await RegInput(scene, index, "Agency").FillAsync(agency);
        await RegInput(scene, index, "Account id").FillAsync(account);
        await scene.PauseAsync(300);
    }

    private static async Task CompanyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("co-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Company");
            await ScrollToAsync(scene, Fieldset(scene, "Tax Registrations"), 120);
            await scene.PauseAsync(600);
            await AddRegistrationAsync(scene, 2, "US-MI", "Michigan Department of Treasury", "MI-0000001");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("co-2", async () =>
        {
            await HighlightForAsync(scene, RegSelect(scene, 2, "Deposits"), 900, "Monthly (default) · Monthly · Semi-weekly · Quarterly · ... · Once a year");
            await HighlightForAsync(scene, RegSelect(scene, 2, "Taxes"), 1100, "All taxes · Income tax · Social insurance · Unemployment insurance · Backup withholding");
            await scene.SelectAsync(RegSelect(scene, 2, "Taxes"), "Income tax", 450);
            await AddRegistrationAsync(scene, 3, "US-MI", "Michigan Unemployment Insurance Agency", "UI-0000002");
            await scene.SelectAsync(RegSelect(scene, 3, "Deposits"), "Quarterly", 400);
            await scene.SelectAsync(RegSelect(scene, 3, "Taxes"), "Unemployment insurance (insurable earnings)", 450);
            await AddRegistrationAsync(scene, 4, "US-MI-DETROIT", "City of Detroit", "DET-000003");
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("co-3", async () =>
        {
            var picker = scene.Page.Locator("button.dropdown-toggle[data-id='Employer_WorkJurisdictions']");
            await ScrollToAsync(scene, picker, 260);
            await scene.ClickAsync(picker, pauseAfter: 1000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await HighlightForAsync(scene, Text(scene, "The tax jurisdictions of the place people work"), 2600);
        });

        await scene.StepAsync("co-4", async () =>
        {
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, RatesCard(scene), 160);
            await HighlightForAsync(scene, Text(scene, "Michigan unemployment (SUI)"), 700);
            await HighlightForAsync(scene, Text(scene, "Without a rate of its own, the tax is 2.7%"), 900);
            await scene.ClickAsync(RatesCard(scene).Locator("button").Filter(new() { HasTextString = "Add Rate" }).First, pauseAfter: 900);
            var row = RatesCard(scene).Locator("tr[data-repeater-row]").First;
            await scene.ClickAsync(row.Locator("input[type=date]").First, pauseAfter: 300);
            await row.Locator("input[type=date]").First.FillAsync("2026-01-01");
            await scene.TypeAsync(row.Locator("input:not([type=date]):not([type=hidden])").First, "3.1", 40);
            await scene.PauseAsync(800);
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, RatesCard(scene), 160);
            await HighlightForAsync(scene, RatesCard(scene), 1000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-people -----

    private const string JamieProfile = "/Admin/payroll/employees/edit/4r18m4y10y6jqwmss8npj0m7xy";

    // Confirms the password before the capture starts (it holds for 10 minutes).
    private static async Task ConfirmPasswordAsync(Scene scene, string path)
    {
        await scene.OpenAsync(path);

        if (scene.Page.Url.Contains("confirm-password"))
        {
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("button:has-text('Confirm')").ClickAsync();
            await scene.Page.WaitForURLAsync(url => !url.Contains("confirm-password"));
            await scene.PauseAsync(500);
        }
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/teams");
        await ConfirmPasswordAsync(scene, JamieProfile);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await ClickMenuAsync(scene, ["Content"], "Teams");
            await SubmitAsync(scene, EditLink(ExactRow(scene, "Detroit Office")));
            await ScrollToAsync(scene, Field(scene, "Team_LedgerCode"), 260);
            await HighlightForAsync(scene, Field(scene, "Team_LedgerCode"), 400);
            await TypeInAsync(scene, "Team_Jurisdictions", "US-MI, US-MI-DETROIT", 20);
            await HighlightForAsync(scene, Field(scene, "Team_Jurisdictions"), 600);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("ppl-2", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Jamie Chen" }).First);
            await scene.ClickAsync(scene.Page.Locator("#staff-pay-nav"), pauseAfter: 700);
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).Last);
            await scene.SelectAsync(Field(scene, "EmployeePayProfile_WorkSiteTeamId"), "Detroit Office", 800);
            await ScrollToAsync(scene, Field(scene, "EmployeePayProfileAddress_Address_City"), 300);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfileAddress_Address_City"), 700);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfileAddress_Address_Region"), 700);
        });

        // Off camera: the form is posted once with the jurisdiction and no day, so it comes back with the fields of the
        // state certificate (the card shows the Form W-4 fields until then, see shots.md).
        await scene.OffCameraAsync(async () =>
        {
            await Field(scene, "EmployeePayProfileElections_NewJurisdiction").FillAsync("US-MI");
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await SaveButton(scene).ClickAsync(new() { NoWaitAfter = true });
            await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 });
        }, 300);

        await scene.StepAsync("ppl-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(600);
            await scene.NudgeAsync();
            var alert = scene.Page.Locator(".alert").Filter(new() { HasTextString = "Not ready to pay" }).First;

            if (await alert.CountAsync() > 0)
            {
                await HighlightForAsync(scene, alert, 1000);
            }

            await ScrollToAsync(scene, Field(scene, "EmployeePayProfileElections_NewJurisdiction"), 260);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfileElections_NewJurisdiction"), 700);
            await SetDateAsync(scene, "EmployeePayProfileElections_NewEffectiveFrom", "2026-01-01");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("ppl-4", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "election-Exemptions"), 300);
            await TypeInAsync(scene, "election-Exemptions", "1", 20);
            await HighlightForAsync(scene, Field(scene, "election-SpecialExemptions"), 700);
            await HighlightForAsync(scene, LabelOf(scene, "election-HeadOfHousehold"), 700);
            await HighlightForAsync(scene, Field(scene, "election-Allowances"), 700);
            await HighlightForAsync(scene, Field(scene, "election-ExtraWithholding"), 700);
            await HighlightForAsync(scene, LabelOf(scene, "election-Exempt"), 700);
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await scene.ClickAsync(SaveButton(scene), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 300);
            await scene.PauseAsync(700);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(900);
            var ready = scene.Page.Locator(".alert").Filter(new() { HasTextString = "Ready to pay" }).First;

            if (await ready.CountAsync() > 0)
            {
                await HighlightForAsync(scene, ready, 1200);
            }

            var elections = scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextString = "Tax Elections" }) }).First;
            await ScrollToAsync(scene, elections, 160);
            await HighlightForAsync(scene, elections.Locator("tbody tr").Filter(new() { HasTextString = "US-MI" }).First, 1000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-statement -----

    private const string MarcusProfile = "/Admin/payroll/employees/edit/4sep1rrr4rxtqxqp48gs4esf5g";

    private static ILocator Line(Scene scene, string code) => scene.Page.Locator("#ta-main table tbody tr").Filter(new() { HasTextString = code }).First;

    private static async Task StatementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, JamieProfile);
        await WarmAsync(scene, "/Admin/payroll/pay-runs", "/Admin/payroll/employees/preview/4r18m4y10y6jqwmss8npj0m7xy");
        await scene.OpenAsync(JamieProfile);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Preview the Next Pay" }).First);
            await ScrollToAsync(scene, Line(scene, "US-FIT"), 260);
            await HighlightForAsync(scene, Line(scene, "US-MI-SIT"), 1200);
            await HighlightForAsync(scene, Line(scene, "US-MI-DETROIT-R"), 1300);
            await HighlightForAsync(scene, scene.Page.Locator("#ta-main table th").Filter(new() { HasTextString = "Taxable wages" }).First, 1200);
            await HighlightForAsync(scene, Line(scene, "US-FIT"), 1000);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await scene.NavigateAsync(MarcusProfile);
            await SubmitAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Preview the Next Pay" }).First);
            await ScrollToAsync(scene, Line(scene, "US-FIT"), 260);
            await HighlightForAsync(scene, Line(scene, "US-MI-DETROIT-NR"), 1800);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await SubmitAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Detroit office pay" }).First.Locator("a").Filter(new() { HasTextString = "Open" }).First);
            var register = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Jamie Chen" }).First;
            await ScrollToAsync(scene, register, 300);
            await SubmitAsync(scene, register.Locator("a").Filter(new() { HasTextString = "Open" }).First);
            await ScrollToAsync(scene, Line(scene, "US-FIT"), 260);
            await HighlightForAsync(scene, Line(scene, "US-MI-SIT"), 1100);
            await HighlightForAsync(scene, Line(scene, "US-MI-DETROIT-R"), 1100);
            await HighlightForAsync(scene, Line(scene, "US-MI-SUI"), 1000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-w2 -----

    private const string FilingPath = "/Admin/payroll/filings/42k327e8hg8qe6yny01trzpsdz";

    private static async Task ShowW2Async(Scene scene, IDownload download)
    {
        await scene.OffCameraAsync(async () =>
        {
            var pdf = Path.Combine(Path.GetTempPath(), "cavideo-w2.pdf");
            var png = Path.Combine(Path.GetTempPath(), "cavideo-w2.png");
            await download.SaveAsAsync(pdf);
            var info = new System.Diagnostics.ProcessStartInfo("python", $"\"{Path.Combine(Root, "recorder", "pdf2png.py")}\" \"{pdf}\" \"{png}\"") { UseShellExecute = false };
            using var process = System.Diagnostics.Process.Start(info);
            await process.WaitForExitAsync();
            var data = Convert.ToBase64String(await File.ReadAllBytesAsync(png));

            // The regions are the columns of the state and local row (percentages of the page).
            var regions = "<div id='r-b15' style='position:absolute;left:7.5%;top:46.3%;width:20%;height:4.4%'></div><div id='r-b1617' style='position:absolute;left:31.5%;top:46.3%;width:24%;height:4.4%'></div><div id='r-b1819' style='position:absolute;left:55%;top:46.3%;width:23.5%;height:4.4%'></div><div id='r-b20' style='position:absolute;left:78.5%;top:46.3%;width:14%;height:4.4%'></div>";
            var html = $"<div style='position:relative;flex:none;height:190vh;width:146.8vh'><img style='height:100%;width:100%;display:block' src='data:image/png;base64,{data}'>{regions}</div>";
            await scene.Page.EvaluateAsync("html => { document.getElementById('stub-view')?.remove(); const v = document.createElement('div'); v.id = 'stub-view'; v.style.cssText = 'position:fixed;inset:0;z-index:2147483000;background:#525659;display:flex;justify-content:center;align-items:flex-start;overflow:hidden'; v.innerHTML = html; document.body.appendChild(v); }", html);
        }, 200);

        await scene.PauseAsync(600);
    }

    private static async Task W2Async(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, JamieProfile);
        await WarmAsync(scene, "/Admin/taxation/tax-forms", FilingPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("w2-1", async () =>
        {
            await ClickMenuAsync(scene, ["Commerce", "Taxation"], "Tax Forms");
            await SubmitAsync(scene, EditLink(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Forms W-2 and W-3" }).First));
            var card = Fieldset(scene, "Payroll");
            await ScrollToAsync(scene, card, 160);
            await HighlightForAsync(scene, scene.Page.Locator("label.form-check-label").Filter(new() { HasTextString = "List the income taxes below the country" }).First, 2000);
            await HighlightForAsync(scene, Text(scene, "the wages and income tax of each state and locality"), 1800);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).Last);
        });

        await scene.StepAsync("w2-2", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Filings");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "US-W2 2026" }).First);
            await ScrollToAsync(scene, Line(scene, "State wages"), 300);
            await HighlightForAsync(scene, Line(scene, "State wages"), 1800);
            await HighlightForAsync(scene, Line(scene, "State income tax"), 1800);
            await HighlightForAsync(scene, Line(scene, "Local wages"), 1800);
            await HighlightForAsync(scene, Line(scene, "Local income tax"), 2200);
        });

        await scene.StepAsync("w2-3", async () =>
        {
            var row = scene.Page.Locator("#ta-main table tbody tr").Filter(new() { HasTextString = "Jamie Chen" }).First;
            await ScrollToAsync(scene, row, 300);
            var link = row.Locator("a").Filter(new() { HasTextString = "PDF" }).First;
            var download = await scene.Page.RunAndWaitForDownloadAsync(async () => await scene.ClickAsync(link, pauseAfter: 600));
            await ShowW2Async(scene, download);
            await HighlightForAsync(scene, scene.Page.Locator("#r-b15"), 1800);
            await HighlightForAsync(scene, scene.Page.Locator("#r-b1617"), 1400);
            await HighlightForAsync(scene, scene.Page.Locator("#r-b1819"), 1400);
            await HighlightForAsync(scene, scene.Page.Locator("#r-b20"), 1800);
        });

        await scene.ClearHighlightsAsync();
    }
}
