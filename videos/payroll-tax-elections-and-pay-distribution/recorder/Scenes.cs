using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Tax Elections and Net Pay video, one method per "clip" of storyboard.json. The site is
/// the batch site as the pay profiles video left it, plus two verified bank accounts of Jamie Chen (see README.md).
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
        ("03-election", ElectionAsync),
        ("04-change", ChangeAsync),
        ("05-net-pay", NetPayAsync),
        ("06-ready", ReadyAsync),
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

    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        await scene.ClickAsync(Field(scene, id), pauseAfter: 300);
        await Field(scene, id).FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static ILocator CancelLink(Scene scene) => scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).Last;

    private static ILocator ElectionField(Scene scene, string name) => Field(scene, "election-" + name);

    private static ILocator ElectionRows(Scene scene) => Fieldset(scene, "Tax Elections").Locator("tbody tr");

    private static string Row(int row, string field) => "EmployeePayProfileDistribution_Rows_" + row + "__" + field;

    private static async Task EnterElectionAsync(Scene scene, string day, string filing, string? dependents)
    {
        await TypeInAsync(scene, "EmployeePayProfileElections_NewJurisdiction", "US", 120);
        await SetDateAsync(scene, "EmployeePayProfileElections_NewEffectiveFrom", day);
        await scene.SelectAsync(ElectionField(scene, "FormYear"), "2020 or later", 700);
        await scene.SelectAsync(ElectionField(scene, "FilingStatus"), filing, 700);

        if (dependents is not null)
        {
            await TypeInAsync(scene, "election-Dependents", dependents, 100);
        }
    }

    // ----- 03-election -----

    private static async Task ElectionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("el-1", async () =>
        {
            await HighlightForAsync(scene, scene.Page.GetByText("Enter the tax election for US.").First, 2400);
            await ScrollToAsync(scene, Fieldset(scene, "New Tax Election"), 180);
            await HighlightForAsync(scene, HintText(scene, "An election applies from its day on"), 2400);
            await TypeInAsync(scene, "EmployeePayProfileElections_NewJurisdiction", "US", 160);
            await SetDateAsync(scene, "EmployeePayProfileElections_NewEffectiveFrom", "2026-01-01");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("el-2", async () =>
        {
            await HighlightForAsync(scene, ElectionField(scene, "FormYear"), 2400, "2020 or later, or 2019 or earlier (allowances)");
            await scene.SelectAsync(ElectionField(scene, "FormYear"), "2020 or later", 800);
            await HighlightForAsync(scene, ElectionField(scene, "FilingStatus"), 3000, "Single or married filing separately; Married filing jointly; Head of household");
            await scene.SelectAsync(ElectionField(scene, "FilingStatus"), "Single or married filing separately", 800);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("el-3", async () =>
        {
            foreach (var name in new[] { "MultipleJobs", "Dependents", "OtherIncome", "Deductions" })
            {
                await ScrollToAsync(scene, LabelOf(scene, "election-" + name), 380);
                await HighlightForAsync(scene, LabelOf(scene, "election-" + name), 2200);
            }
        });

        await scene.StepAsync("el-4", async () =>
        {
            foreach (var name in new[] { "ExtraWithholding", "Allowances", "Exempt", "NonresidentAlien" })
            {
                await ScrollToAsync(scene, LabelOf(scene, "election-" + name), 380);
                await HighlightForAsync(scene, LabelOf(scene, "election-" + name), 2000);
            }
        });

        await scene.StepAsync("el-5", async () =>
        {
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, Fieldset(scene, "Tax Elections"), 200);
            await HighlightForAsync(scene, ElectionRows(scene).First, 5200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-change -----

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await ScrollToAsync(scene, Fieldset(scene, "New Tax Election"), 180);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chg-1", async () =>
        {
            await EnterElectionAsync(scene, "2026-07-01", "Married filing jointly or qualifying surviving spouse", "2000");
            await scene.PauseAsync(1000);
            await SaveSamePageAsync(scene);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Tax Elections"), 200);
            await HighlightForAsync(scene, ElectionRows(scene).Nth(0), 2600);
            await HighlightForAsync(scene, ElectionRows(scene).Nth(1), 2600);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "New Tax Election"), 180);
            await scene.ClickAsync(Field(scene, "EmployeePayProfileElections_NewJurisdiction"), pauseAfter: 1000);
            await HighlightForAsync(scene, Field(scene, "EmployeePayProfileElections_NewJurisdiction"), 3200, "The list offers US and US-WA, the company's registrations");
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-net-pay -----

    private static async Task NetPayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/banking/accounts");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("net-1", async () =>
        {
            await ClickMenuAsync(scene, ["Banking"], "Bank Accounts");
            await HighlightForAsync(scene, ExactRow(scene, "Jamie checking"), 2200);
            await HighlightForAsync(scene, ExactRow(scene, "Jamie savings"), 2200);
            await SubmitAsync(scene, EditLink(ExactRow(scene, "Jamie checking")));
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, scene.Page.Locator("button.dropdown-toggle[data-id='BankAccount_Owner-picker']"), 3200);
            await SubmitAsync(scene, CancelLink(scene));
        });

        await scene.StepAsync("net-2", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, LinkNamed(scene, "Jamie Chen"));
            await scene.ClickAsync(Tab(scene, "Pay"), pauseAfter: 700);
            await SubmitAsync(scene, PayCard(scene, "Payroll").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First);
            await ScrollToAsync(scene, Fieldset(scene, "Net Pay"), 160);
            await HighlightForAsync(scene, HintText(scene, "How net pay is paid, in order"), 2600);
            await scene.SelectAsync(Field(scene, Row(0, "Method")), "Deposit", 800);
            await HighlightForAsync(scene, Field(scene, Row(0, "BankAccountId")), 2400, "Jamie checking (Verified), Jamie savings (Verified)");
            await scene.SelectAsync(Field(scene, Row(0, "BankAccountId")), "Jamie savings (Verified)", 800);
        });

        await scene.StepAsync("net-3", async () =>
        {
            await HighlightForAsync(scene, Field(scene, Row(0, "Split")), 2400, "An amount, A percent, or What is left");
            await scene.SelectAsync(Field(scene, Row(0, "Split")), "An amount", 800);
            await TypeInAsync(scene, Row(0, "Value"), "200", 140);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("net-4", async () =>
        {
            await scene.SelectAsync(Field(scene, Row(1, "Method")), "Deposit", 800);
            await scene.SelectAsync(Field(scene, Row(1, "BankAccountId")), "Jamie checking (Verified)", 800);
            await HighlightForAsync(scene, Field(scene, Row(1, "Split")), 2800, "What is left");
        });

        await scene.StepAsync("net-5", async () =>
        {
            await HighlightForAsync(scene, Field(scene, Row(1, "Method")), 3200, "(none), Deposit, or Check");
            await SaveSamePageAsync(scene);
            await ScrollToAsync(scene, Fieldset(scene, "Net Pay"), 160);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("net-6", async () =>
        {
            await scene.SelectAsync(Field(scene, Row(0, "Split")), "What is left", 900);
            await SaveSamePageAsync(scene);
            var message = scene.Page.GetByText("and only the last row does").First;
            await ScrollToAsync(scene, message, 260);
            await HighlightForAsync(scene, message, 4200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-ready -----

    private static async Task ReadyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rdy-1", async () =>
        {
            var ready = scene.Page.Locator("main .alert").Filter(new() { HasTextString = "Ready to pay" }).First;
            await HighlightForAsync(scene, ready, 4800);
        });

        await scene.StepAsync("rdy-2", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Tax Elections"), 180);
            await HighlightForAsync(scene, Fieldset(scene, "Tax Elections"), 3600);
            await ScrollToAsync(scene, Fieldset(scene, "Net Pay"), 180);
            await HighlightForAsync(scene, Fieldset(scene, "Net Pay"), 3600);
        });

        await scene.StepAsync("rdy-3", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, LinkNamed(scene, "Jamie Chen"));
            await scene.ClickAsync(Tab(scene, "Pay"), pauseAfter: 700);
            await ScrollToAsync(scene, PayCard(scene, "Payroll"), 200);
            await HighlightForAsync(scene, PayCard(scene, "Payroll"), 4200);
        });

        await scene.ClearHighlightsAsync();
    }
}
