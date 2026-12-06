using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Income Tax Rules video, one method per "clip" of storyboard.json. The site is
/// the batch site as the settings video left it, with the federal rules of the recipe and the rule Washington unemployment (see README.md).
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
        ("03-recipe", RecipeAsync),
        ("04-flat-rate", FlatRateAsync),
        ("05-local", LocalAsync),
        ("06-kinds", KindsAsync),
        ("07-verify", VerifyAsync),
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

    private const string RulesPath = "/Admin/taxation/income-tax-rules";

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator Fieldset(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(legend) + "\\s*$") }) }).First;

    private static ILocator Rule(Scene scene, string code) => ExactRow(scene, code);

    private static ILocator CancelLink(Scene scene) => scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).Last;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    // A click whose answer is a page at the same address (a confirmed action, a refused save): the flag set before is gone after the reload.
    private static async Task ClickAndReloadAsync(Scene scene, ILocator target, Func<Task>? afterClick = null)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(target, pauseAfter: 400);

        if (afterClick is not null)
        {
            await afterClick();
        }

        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 120000 }), 300);
        await scene.PauseAsync(900);
    }

    private static async Task ConfirmAsync(Scene scene)
    {
        await scene.PauseAsync(1500);
        var ok = scene.Page.Locator("#modalOkButton");
        await scene.MoveToAsync(ok);
        await scene.PauseAsync(400);
        await ok.ClickAsync(new() { NoWaitAfter = true });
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
        await scene.ClickAsync(Field(scene, id), pauseAfter: 250);
        await scene.TypeAsync(Field(scene, id), value, delay);
        await scene.PauseAsync(250);
    }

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

    private static async Task CancelAsync(Scene scene)
    {
        await SubmitAsync(scene, CancelLink(scene));
        await scene.PauseAsync(600);
    }

    private static async Task FillFlatRuleAsync(Scene scene, string rate, int delay)
    {
        await TypeInAsync(scene, "IncomeTaxRule_Name", "Washington paid family and medical leave", delay);
        await TypeInAsync(scene, "IncomeTaxRule_TaxCode", "US-WA-PFML", delay);
        await TypeInAsync(scene, "IncomeTaxRule_Jurisdiction", "US-WA", delay);
        await scene.SelectAsync(Field(scene, "IncomeTaxRule_Category"), "Social insurance (pensionable earnings)", 500);
        await ScrollToAsync(scene, Fieldset(scene, "Rate"), 140);
        await TypeInAsync(scene, "IncomeTaxRule_Rate", rate, delay);
        await TypeInAsync(scene, "IncomeTaxRule_WageBase", "184500", delay);
        await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
    }

    // ----- 03-recipe -----

    private static async Task RecipeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Recipes", RulesPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Recipes");
            var search = scene.Page.Locator("main input[type=search]").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "federal", 80);
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "United States Income Tax: federal rules for 2026" }).First;
            await HighlightForAsync(scene, row, 3800);
            await ClickAndReloadAsync(scene, row.Locator("a").Filter(new() { HasTextString = "Run" }).First, () => ConfirmAsync(scene));
            await HighlightForAsync(scene, Text(scene, "has been run successfully"), 1800);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await ClickMenuAsync(scene, ["Commerce", "Taxation"], "Income Tax Rules");
            await scene.PauseAsync(500);

            foreach (var code in new[] { "US-FIT", "US-SS-EE", "US-MED-EE", "US-FUTA", "US-BWH" })
            {
                await ScrollToAsync(scene, Rule(scene, code), 300);
                await HighlightForAsync(scene, Rule(scene, code), 1700);
            }
        });

        await scene.StepAsync("rec-3", async () =>
        {
            var row = Rule(scene, "US-SS-EE");
            await ScrollToAsync(scene, row, 300);

            foreach (var badge in new[] { "Flat rate", "US", "Employee", "6.2 %", "1/1/2026" })
            {
                await scene.MoveToAsync(row.Locator("span.badge").Filter(new() { HasTextString = badge }).First);
                await scene.PauseAsync(900);
            }

            var search = scene.Page.Locator("main input[type=search]").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "medicare", 80);
            await scene.PauseAsync(1800);
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rec-4", async () =>
        {
            var row = Rule(scene, "US-FIT");
            await ScrollToAsync(scene, row, 300);
            await scene.MoveToAsync(row.Locator("span.badge").Filter(new() { HasTextString = "Not verified" }).First);
            await scene.PauseAsync(5200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-flat-rate -----

    private static async Task FlatRateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath, RulesPath + "/create?source=FlatRate");
        await scene.OpenAsync(RulesPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("flat-1", async () =>
        {
            await OpenAddDialogAsync(scene);

            for (var card = 0; card < 6; card++)
            {
                await HighlightForAsync(scene, scene.Page.Locator("#modalAddIncomeTaxRule .card").Nth(card), 1100);
            }

            await AddKindAsync(scene, 0);
            await HighlightForAsync(scene, Text(scene, "Kind of rule"), 2000);
        });

        await scene.StepAsync("flat-2", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_Name", "Washington paid family and medical leave", 45);
            await TypeInAsync(scene, "IncomeTaxRule_TaxCode", "US-WA-PFML", 70);
            await HighlightForAsync(scene, Text(scene, "The same for every dated version of the tax"), 3600);
        });

        await scene.StepAsync("flat-3", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_Jurisdiction", "US-WA", 90);
            await HighlightForAsync(scene, Text(scene, "The tax applies to payers registered there"), 5200);
        });

        await scene.StepAsync("flat-4", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_Category"), 220);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Category"), 2600, "Income tax · Social insurance · Unemployment insurance · Backup withholding");
            await scene.SelectAsync(Field(scene, "IncomeTaxRule_Category"), "Social insurance (pensionable earnings)", 900);
            await HighlightForAsync(scene, Text(scene, "None chosen means employment income"), 2200);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Payer"), 2800, "The earner (withheld from pay) · The payer (on top of pay)");
        });

        await scene.StepAsync("flat-5", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Rate"), 140);
            await TypeInAsync(scene, "IncomeTaxRule_Rate", "0.74", 100);
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_PayerRate"), 2400);
            await HighlightForAsync(scene, Text(scene, "The agency gives each payer a rate for this tax"), 4600);
        });

        await scene.StepAsync("flat-6", async () =>
        {
            await TypeInAsync(scene, "IncomeTaxRule_WageBase", "184500", 80);
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_WageThreshold"), 200);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_WageThreshold"), 1800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_YearlyExemption"), 1500);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_YearlyMaximum"), 1800);
        });

        await scene.StepAsync("flat-7", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-01-01");
            await EnsureCheckedAsync(scene, "IncomeTaxRule_Enabled", true);
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_Enabled"), 1500);
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, Text(scene, "has been added"), 2000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-local -----

    private static async Task LocalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath);
        await scene.OpenAsync(RulesPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("loc-1", async () =>
        {
            await SubmitAsync(scene, EditLink(Rule(scene, "US-WA-PFML")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_CollectedBy"), 220);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_CollectedBy"), 1500);
            await HighlightForAsync(scene, Text(scene, "The jurisdiction whose registration covers the tax"), 3800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_ExceptJurisdictions"), 1500);
            await HighlightForAsync(scene, Text(scene, "Jurisdictions, separated by commas, whose people"), 3400);
        });

        await scene.StepAsync("loc-2", async () =>
        {
            await ScrollToAsync(scene, LabelOf(scene, "IncomeTaxRule_ByPlaceOfWork"), 200);
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_ByPlaceOfWork"), 2000);
            await HighlightForAsync(scene, Text(scene, "The jurisdiction is matched by where the person works"), 3800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Residency"), 3200, "Anyone who lives or works there · Residents only (home there) · Nonresidents who work there");
        });

        await scene.StepAsync("loc-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_ExclusiveGroup"), 220);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_ExclusiveGroup"), 1500);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_GroupPriority"), 1500);
            await HighlightForAsync(scene, Text(scene, "Of the rules with the same group"), 3600);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_ElectionsFrom"), 1500);
            await HighlightForAsync(scene, Text(scene, "The jurisdiction whose withholding election the rule reads"), 3200);
            await CancelAsync(scene);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-kinds -----

    private static async Task KindsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath, RulesPath + "/create?source=ShareOfTax", RulesPath + "/create?source=TaxTable", RulesPath + "/create?source=FixedAmount", "/Admin/taxation/tables");
        await scene.OpenAsync(RulesPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("kind-1", async () =>
        {
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 1);
            await ScrollToAsync(scene, Fieldset(scene, "Share of Another Tax"), 140);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_ShareMultiplier"), 1800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_ShareOfTaxCode"), 1800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_YearlyMaximum"), 1800);
            await CancelAsync(scene);
        });

        await scene.StepAsync("kind-2", async () =>
        {
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 2);
            await ScrollToAsync(scene, Fieldset(scene, "Table"), 140);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Method"), 2600, "Progressive · Threshold · Tax table lookup");
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_TaxTableId"), 2800, "The six federal withholding tables");
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_Annualize"), 1800);
            await HighlightForAsync(scene, Text(scene, "The period's income is turned into a year's"), 3000);
        });

        await scene.StepAsync("kind-3", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "IncomeTaxRule_UsesElections"), 2200);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_AllowanceAmount"), 1800);
            await ScrollToAsync(scene, Fieldset(scene, "Bonuses and Commissions"), 140);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_SupplementalRate"), 1500);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_SupplementalExcessRate"), 1500);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_SupplementalExcessThreshold"), 1500);
            await CancelAsync(scene);
        });

        await scene.StepAsync("kind-4", async () =>
        {
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 3);
            await ScrollToAsync(scene, Fieldset(scene, "Amount"), 140);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_FixedAmount"), 1800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_YearlyMaximum"), 1800);
            await CancelAsync(scene);
        });

        await scene.StepAsync("kind-5", async () =>
        {
            await SubmitAsync(scene, EditLink(Rule(scene, "US-FIT")));
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, Text(scene, "Federal income tax (Form W-4)"), 2200);
            await ScrollToAsync(scene, Fieldset(scene, "United States Form W-4 (percentage method)"), 120);

            foreach (var id in new[] { "Single", "MarriedFilingJointly", "HeadOfHousehold", "Single_Step2", "MarriedFilingJointly_Step2", "HeadOfHousehold_Step2" })
            {
                await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Tables_" + id), 700);
            }

            await ScrollToAsync(scene, Field(scene, "IncomeTaxRule_Parameters_AdjustmentMarriedFilingJointly"), 260);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_AdjustmentMarriedFilingJointly"), 1800);
            await HighlightForAsync(scene, Field(scene, "IncomeTaxRule_Parameters_Adjustment"), 1800);
            await CancelAsync(scene);
        });

        await scene.StepAsync("kind-6", async () =>
        {
            await ClickMenuAsync(scene, ["Commerce", "Taxation"], "Tables");
            await SubmitAsync(scene, EditLink(ExactRow(scene, "US federal withholding 2026: single or married filing separately")));
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, Field(scene, "TaxTable_EffectiveFromUtc"), 1800);
            await HighlightForAsync(scene, Field(scene, "TaxTable_EffectiveToUtc"), 1800);
            await ScrollToAsync(scene, Fieldset(scene, "Rows"), 120);
            await HighlightForAsync(scene, scene.Page.Locator("main form table thead").First, 1800);
            await HighlightForAsync(scene, scene.Page.Locator("main form table tbody tr").Nth(1), 3800);
            await CancelAsync(scene);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-verify -----

    private static async Task VerifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, RulesPath, RulesPath + "/create?source=FlatRate");
        await scene.OpenAsync(RulesPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await SubmitAsync(scene, EditLink(Rule(scene, "US-WA-PFML")));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveTo", "2026-06-30");
            await SubmitAsync(scene, SaveButton(scene));
            await OpenAddDialogAsync(scene);
            await AddKindAsync(scene, 0);
            await FillFlatRuleAsync(scene, "0.80", 25);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-06-01");
            await EnsureCheckedAsync(scene, "IncomeTaxRule_Enabled", true);
            await ClickAndReloadAsync(scene, SaveButton(scene));
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await HighlightForAsync(scene, Text(scene, "Another version of US-WA-PFML is in effect"), 3600);
            await SetDateAsync(scene, "IncomeTaxRule_EffectiveFrom", "2026-07-01");
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, Rule(scene, "US-WA-PFML"), 1500);
        });

        await scene.StepAsync("ver-3", async () =>
        {
            var row = Rule(scene, "US-FIT");
            await ScrollToAsync(scene, row, 300);
            await OpenRowMenuAsync(scene, row);
            await ClickAndReloadAsync(scene, MenuItem(row, "Verify"));
            row = Rule(scene, "US-FIT");
            await ScrollToAsync(scene, row, 300);
            await scene.MoveToAsync(row.Locator("span.badge").Filter(new() { HasTextString = "Verified" }).First);
            await scene.PauseAsync(4500);
        });

        await scene.StepAsync("ver-4", async () =>
        {
            var second = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "US-WA-PFML" }).Filter(new() { HasTextString = "0.8 %" }).First;
            await ScrollToAsync(scene, second, 300);
            await SubmitAsync(scene, EditLink(second));
            await scene.PauseAsync(600);
            await ScrollToAsync(scene, Fieldset(scene, "When"), 160);
            await EnsureCheckedAsync(scene, "IncomeTaxRule_Enabled", false);
            await scene.PauseAsync(900);
            await SubmitAsync(scene, SaveButton(scene));
            second = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "US-WA-PFML" }).Filter(new() { HasTextString = "0.8 %" }).First;
            await ScrollToAsync(scene, second, 300);
            await HighlightForAsync(scene, second.Locator("span.badge").Filter(new() { HasTextString = "Not verified" }).First, 1800);
            await HighlightForAsync(scene, second.Locator("span.badge").Filter(new() { HasTextString = "Off" }).First, 2600);
        });

        await scene.StepAsync("ver-5", async () =>
        {
            var second = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "US-WA-PFML" }).Filter(new() { HasTextString = "0.8 %" }).First;
            await OpenRowMenuAsync(scene, second);
            await ClickAndReloadAsync(scene, MenuItem(second, "Delete"), () => ConfirmAsync(scene));
            await HighlightForAsync(scene, Rule(scene, "US-WA-PFML"), 3800);
        });

        // Off camera: the first version goes too, so the rules are as the recipe left them.
        await scene.OffCameraAsync(async () =>
        {
            var first = Rule(scene, "US-WA-PFML");
            await first.Locator("button.dropdown-toggle").First.ClickAsync();
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await MenuItem(first, "Delete").ClickAsync();
            await scene.Page.Locator("#modalOkButton").ClickAsync(new() { NoWaitAfter = true });
            await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 120000 });
        }, 300);

        await scene.ClearHighlightsAsync();
    }
}
