using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Payroll Company Setup video, one method per "clip" of storyboard.json. The site is
/// seeded outside the capture (Payroll and its features on, two tax jurisdictions, the Washington unemployment rule, the bank account Contoso Operating, no saved company: see README.md).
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
        ("03-company", CompanyAsync),
        ("04-contact", ContactAsync),
        ("05-registrations", RegistrationsAsync),
        ("06-address", AddressAsync),
        ("07-rates", RatesAsync),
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

    // ----- 03-panel -----

    // ----- helpers for the company form -----

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static async Task SetAsync(Scene scene, string id, string value) => await Field(scene, id).FillAsync(value);

    private const string CompanyPath = "/Admin/payroll/company";

    private static ILocator RegRow(Scene scene, int index) => scene.Page.Locator("tr[data-repeater-row]").Nth(index);

    private static ILocator RegSelect(Scene scene, int index, string label) => RegRow(scene, index).Locator("select[aria-label='" + label + "']");

    private static ILocator RegInput(Scene scene, int index, string label) => RegRow(scene, index).Locator("input[aria-label='" + label + "']");

    private static ILocator AddButton(Scene scene, string text) => scene.Page.Locator("main button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Picks an entry of a bootstrap-select list with real clicks (before the capture starts, so none is filmed).
    private static async Task SetPickerAsync(Scene scene, string id, string optionText)
    {
        await scene.Page.Locator("button.dropdown-toggle[data-id='" + id + "']").ClickAsync();
        await scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = optionText }).First.ClickAsync();
        await scene.Page.Keyboard.PressAsync("Escape");
    }

    private static async Task PickFromListAsync(Scene scene, string id, string search, string optionText)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle[data-id='" + id + "']"), pauseAfter: 600);
        var box = scene.Page.Locator(".bootstrap-select .dropdown-menu.show input[type=search]").First;

        if (search.Length > 0)
        {
            await scene.TypeAsync(box, search, 90);
            await scene.PauseAsync(600);
        }

        await scene.ClickAsync(scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = optionText }).First, pauseAfter: 600);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
    }

    // What the earlier clips typed, set off camera, so a clip can start on the card it is about.
    private static async Task PrefillAsync(Scene scene, bool company, bool contact, bool registrations, bool work, bool address, bool funding)
    {
        await scene.OpenAsync(CompanyPath);

        if (company)
        {
            await SetAsync(scene, "Employer_LegalName", "Contoso Ltd");
            await SetAsync(scene, "Employer_TaxId", "12-3456789");
            await SetAsync(scene, "Employer_CountryPack", "US");
            await SetPickerAsync(scene, "Employer_Currency", "USD - US Dollar");
        }

        if (contact)
        {
            await SetAsync(scene, "Employer_SignatoryName", "Marcus Hill");
            await SetAsync(scene, "Employer_SignatoryTitle", "Finance Director");
            await SetAsync(scene, "Employer_ContactName", "Priya Patel");
            await SetAsync(scene, "Employer_ContactEmail", "priya.patel@example.com");
            await SetAsync(scene, "Employer_ContactPhone", "206-555-0142");
        }

        if (registrations)
        {
            await AddButton(scene, "Add Registration").ClickAsync();
            await AddButton(scene, "Add Registration").ClickAsync();
            await RegSelect(scene, 0, "Jurisdiction").SelectOptionAsync("US");
            await RegInput(scene, 0, "Agency").FillAsync("IRS");
            await RegInput(scene, 0, "Account id").FillAsync("12-3456789");
            await RegSelect(scene, 0, "Deposits").SelectOptionAsync("SemiWeekly");
            await RegSelect(scene, 1, "Jurisdiction").SelectOptionAsync("US-WA");
            await RegInput(scene, 1, "Agency").FillAsync("Employment Security Department");
            await RegInput(scene, 1, "Account id").FillAsync("000-123456-00-1");
            await RegSelect(scene, 1, "Deposits").SelectOptionAsync("Quarterly");
            await RegSelect(scene, 1, "Taxes").SelectOptionAsync("Unemployment");
        }

        if (work)
        {
            await SetPickerAsync(scene, "Employer_WorkJurisdictions", "US-WA (Washington)");
        }

        if (address)
        {
            await Field(scene, "EmployerAddress_Address_Country").SelectOptionAsync("US");
            await scene.PauseAsync(600);
            await SetAsync(scene, "EmployerAddress_Address_AddressLine1", "100 Pine Street");
            await SetAsync(scene, "EmployerAddress_Address_City", "Seattle");
            await Field(scene, "EmployerAddress_Address_Region").SelectOptionAsync(new SelectOptionValue { Label = "Washington" });
            await SetAsync(scene, "EmployerAddress_Address_PostalCode", "98101");
        }

        if (funding)
        {
            await Field(scene, "Employer_FundingBankAccountId").SelectOptionAsync(new SelectOptionValue { Label = "Contoso Operating" });
        }
    }

    // ----- 03-company -----

    private static async Task CompanyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("co-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Company");
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, Text(scene, "The company that pays your staff"), 4200);
            await HighlightForAsync(scene, Field(scene, "Employer_Name"), 1500);
            await scene.ClickAsync(Field(scene, "Employer_LegalName"), pauseAfter: 300);
            await FillAsync(scene, "Employer_LegalName", "Contoso Ltd");
            await HighlightForAsync(scene, Text(scene, "Printed on statements, checks and forms"), 2600);
        });

        await scene.StepAsync("co-2", async () =>
        {
            await FillAsync(scene, "Employer_TaxId", "12-3456789");
            await FillAsync(scene, "Employer_CountryPack", "US");
            await HighlightForAsync(scene, Text(scene, "Where the employer's taxes and forms come from"), 2200);
            await PickFromListAsync(scene, "Employer_Currency", "usd", "USD - US Dollar");
            await HighlightForAsync(scene, Field(scene, "Employer_CountryPack"), 800);
        });

        await scene.StepAsync("co-3", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "Employer_LogoPath"), 1800);
            await HighlightForAsync(scene, Text(scene, "A path in the media library"), 3200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-contact -----

    private static async Task ContactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await PrefillAsync(scene, company: true, contact: false, registrations: false, work: false, address: false, funding: false);
        await ScrollToAsync(scene, Field(scene, "Employer_SignatoryName"), 220);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sig-1", async () =>
        {
            await scene.ClickAsync(Field(scene, "Employer_SignatoryName"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "Employer_SignatoryName"), "Marcus Hill", 70);
            await scene.TypeAsync(Field(scene, "Employer_SignatoryTitle"), "Finance Director", 60);
            await HighlightForAsync(scene, Text(scene, "Printed as the signatory of checks"), 2800);
        });

        await scene.StepAsync("sig-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "Employer_ContactName"), "Priya Patel", 70);
            await scene.TypeAsync(Field(scene, "Employer_ContactEmail"), "priya.patel@example.com", 40);
            await scene.TypeAsync(Field(scene, "Employer_ContactPhone"), "206-555-0142", 70);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-registrations -----

    private static async Task RegistrationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await PrefillAsync(scene, company: true, contact: true, registrations: false, work: false, address: false, funding: false);
        await ScrollToAsync(scene, Text(scene, "The employer's accounts with tax agencies"), 200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("reg-1", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "The employer's accounts with tax agencies"), 3400);
            await HighlightForAsync(scene, Text(scene, "No tax registrations yet"), 1800);
            await scene.ClickAsync(AddButton(scene, "Add Registration"), pauseAfter: 900);
            await HighlightForAsync(scene, scene.Page.Locator("table").Filter(new() { HasTextString = "Jurisdiction" }).First, 2400);
        });

        await scene.StepAsync("reg-2", async () =>
        {
            await scene.SelectAsync(RegSelect(scene, 0, "Jurisdiction"), "US", 600);
            await scene.TypeAsync(RegInput(scene, 0, "Agency"), "IRS", 70);
            await scene.TypeAsync(RegInput(scene, 0, "Account id"), "12-3456789", 60);
            await HighlightForAsync(scene, RegSelect(scene, 0, "Deposits"), 2800, "Monthly · Semi-weekly (US) · Quarterly · ... · Once a year");
            await scene.SelectAsync(RegSelect(scene, 0, "Deposits"), "SemiWeekly", 800);
        });

        await scene.StepAsync("reg-3", async () =>
        {
            await scene.ClickAsync(AddButton(scene, "Add Registration"), pauseAfter: 800);
            await scene.SelectAsync(RegSelect(scene, 1, "Jurisdiction"), "US-WA", 600);
            await scene.TypeAsync(RegInput(scene, 1, "Agency"), "Employment Security Department", 40);
            await scene.TypeAsync(RegInput(scene, 1, "Account id"), "000-123456-00-1", 60);
            await scene.SelectAsync(RegSelect(scene, 1, "Deposits"), "Quarterly", 700);
            await HighlightForAsync(scene, RegSelect(scene, 1, "Taxes"), 2600, "All taxes · Income tax · Social insurance · Unemployment insurance · Backup withholding");
            await scene.SelectAsync(RegSelect(scene, 1, "Taxes"), "Unemployment", 700);
            await HighlightForAsync(scene, RegSelect(scene, 0, "Taxes"), 1800);
        });

        await scene.StepAsync("reg-4", async () =>
        {
            await scene.MoveToAsync(RegRow(scene, 1).Locator("[data-repeater-remove]"));
            await scene.HighlightAsync(RegRow(scene, 1).Locator("[data-repeater-remove]"), "Remove");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await HighlightForAsync(scene, Text(scene, "The jurisdictions are Taxation"), 3000);
            await HighlightForAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Manage tax jurisdictions" }).First, 2200);
        });

        await scene.StepAsync("reg-5", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("button.dropdown-toggle[data-id='Employer_WorkJurisdictions']"), 260);
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle[data-id='Employer_WorkJurisdictions']"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select .dropdown-menu.show li a").Filter(new() { HasTextString = "US-WA" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, Text(scene, "The tax jurisdictions of the place people work"), 4200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-address -----

    private static async Task AddressAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await PrefillAsync(scene, company: true, contact: true, registrations: true, work: true, address: false, funding: false);
        await ScrollToAsync(scene, Field(scene, "EmployerAddress_Address_Country"), 240);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adr-1", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "Printed on statements and checks."), 2400);
            await scene.SelectAsync(Field(scene, "EmployerAddress_Address_Country"), "US", 800);
            await scene.ClickAsync(Field(scene, "EmployerAddress_Address_AddressLine1"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "EmployerAddress_Address_AddressLine1"), "100 Pine Street", 60);
            await scene.TypeAsync(Field(scene, "EmployerAddress_Address_City"), "Seattle", 70);
            await scene.SelectAsync(Field(scene, "EmployerAddress_Address_Region"), "Washington", 700);
            await scene.TypeAsync(Field(scene, "EmployerAddress_Address_PostalCode"), "98101", 80);
        });

        await scene.StepAsync("adr-2", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "Employer_FundingBankAccountId"), 260);
            await HighlightForAsync(scene, Field(scene, "Employer_FundingBankAccountId"), 1800, "Not chosen yet · Contoso Operating");
            await scene.SelectAsync(Field(scene, "Employer_FundingBankAccountId"), "Contoso Operating", 700);
            await HighlightForAsync(scene, Text(scene, "One of the business's own bank accounts"), 4200);
        });

        await scene.StepAsync("adr-3", async () =>
        {
            await SaveSamePageAsync(scene);
            await HighlightForAsync(scene, Text(scene, "Your company's payroll details have been saved"), 3200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-rates -----

    private static ILocator RatesCard(Scene scene) => scene.Page.Locator("main .card").Filter(new() { HasTextString = "Assigned Rates" }).Last;

    private static async Task RatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await scene.OpenAsync(CompanyPath);
        await ScrollToAsync(scene, RatesCard(scene), 160);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rate-1", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "Rates an agency gives this company for a tax"), 4200);
            await HighlightForAsync(scene, Text(scene, "Washington unemployment (SUI)"), 2200);
            await HighlightForAsync(scene, Text(scene, "Without a rate of its own, the tax is 1.2%"), 2600);
        });

        await scene.StepAsync("rate-2", async () =>
        {
            await scene.ClickAsync(RatesCard(scene).Locator("button").Filter(new() { HasTextString = "Add Rate" }).First, pauseAfter: 900);
            var row = RatesCard(scene).Locator("tr[data-repeater-row]").First;
            await scene.ClickAsync(row.Locator("input[type=date]").First, pauseAfter: 300);
            await row.Locator("input[type=date]").First.FillAsync("2026-01-01");
            await scene.TypeAsync(row.Locator("input:not([type=date]):not([type=hidden])").First, "0.95", 90);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rate-3", async () =>
        {
            await scene.ClickAsync(RatesCard(scene).Locator("button").Filter(new() { HasTextString = "Add Rate" }).First, pauseAfter: 900);
            var row = RatesCard(scene).Locator("tr[data-repeater-row]").Nth(1);
            await row.Locator("input[type=date]").First.FillAsync("2027-01-01");
            await scene.TypeAsync(row.Locator("input:not([type=date]):not([type=hidden])").First, "1.10", 90);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(row.Locator("[data-repeater-remove]"), pauseAfter: 900);
        });

        await scene.StepAsync("rate-4", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "The taxes come from the income tax rules"), 3400);
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, RatesCard(scene), 160);
            await HighlightForAsync(scene, RatesCard(scene), 3200);
        });

        await scene.ClearHighlightsAsync();
    }
}
