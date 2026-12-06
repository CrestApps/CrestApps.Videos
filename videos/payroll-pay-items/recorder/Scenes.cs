using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Pay Items and the Pay Preview video, one method per "clip" of storyboard.json. The site is
/// the batch site as the tax elections video left it: Jamie Chen ready to pay (see README.md).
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
        ("04-loan", LoanAsync),
        ("05-preview", PreviewAsync),
        ("06-least", LeastAsync),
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

    // ----- 03-add -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Pay Items"));
            await HighlightForAsync(scene, scene.Page.GetByText("No recurring earning or deduction yet").First, 2600);
            await SubmitAsync(scene, ButtonOrLink(scene, "Add Pay Item"));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await HighlightForAsync(scene, Field(scene, PayCodeId), 3600, "Each code reads CODE, name and class: BONUS · Bonus (Earning), 401K · 401(k) retirement plan (Deduction)");
            await scene.SelectAsync(Field(scene, PayCodeId), "401K · 401(k) retirement plan (Deduction)", 900);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "EmployeePayItem_Amount"), 1800);
            await HighlightForAsync(scene, Field(scene, "EmployeePayItem_Percent"), 1800);
            await HighlightForAsync(scene, HintText(scene, "An amount each pay period"), 2200);
            await TypeInAsync(scene, "EmployeePayItem_Percent", "5", 200);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await SetDateAsync(scene, "EmployeePayItem_StartDate", "2026-01-01");
            await HighlightForAsync(scene, Field(scene, "EmployeePayItem_EndDate"), 2200);
            await HighlightForAsync(scene, HintText(scene, "Leave the last day empty"), 2600);
        });

        await scene.StepAsync("add-5", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Limits and Match"), 200);
            await TypeInAsync(scene, "EmployeePayItem_EmployerMatchPercent", "50", 160);
            await TypeInAsync(scene, "EmployeePayItem_EmployerMatchLimitPercent", "6", 160);
            await HighlightForAsync(scene, HintText(scene, "The employer adds this share"), 2800);
            await TypeInAsync(scene, "EmployeePayItem_Note", "Enrolled at hire", 70);
            await scene.PauseAsync(800);
            await SaveAsync(scene);
            await HighlightForAsync(scene, ItemRowOf(scene, "401K"), 2600);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-loan -----

    private static async Task LoanAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieItemsAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("loan-1", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Add Pay Item"));
            await scene.PauseAsync(500);
            await scene.SelectAsync(Field(scene, PayCodeId), "LOAN · Loan repayment (Deduction)", 900);
            await TypeInAsync(scene, "EmployeePayItem_Amount", "150", 160);
            await SetDateAsync(scene, "EmployeePayItem_StartDate", "2026-11-01");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("loan-2", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Limits and Match"), 200);
            await TypeInAsync(scene, "EmployeePayItem_Goal", "3000", 160);
            await HighlightForAsync(scene, HintText(scene, "A total to reach"), 3200);
        });

        await scene.StepAsync("loan-3", async () =>
        {
            await TypeInAsync(scene, "EmployeePayItem_PeriodMaximum", "300", 160);
            await TypeInAsync(scene, "EmployeePayItem_YearMaximum", "3900", 160);
            await scene.PauseAsync(900);
            await SaveAsync(scene);
        });

        await scene.StepAsync("loan-4", async () =>
        {
            await HighlightForAsync(scene, ItemRowOf(scene, "401K"), 3400);
            await HighlightForAsync(scene, ItemRowOf(scene, "LOAN"), 4200);
        });

        await scene.StepAsync("loan-5", async () =>
        {
            var row = ItemRowOf(scene, "LOAN");
            await SubmitAsync(scene, EditLink(row));
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, Field(scene, "EmployeePayItem_EndDate"), 2800);
            await SubmitAsync(scene, CancelLink(scene));
            row = ItemRowOf(scene, "LOAN");
            await OpenRowMenuAsync(scene, row);
            await HighlightForAsync(scene, MenuItem(row, "Delete"), 2800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-preview -----

    private static async Task PreviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenJamieProfileAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pre-1", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Preview the Next Pay"));
            await HighlightForAsync(scene, scene.Page.GetByText("A preview of the period").First, 4800);
        });

        await scene.StepAsync("pre-2", async () =>
        {
            foreach (var text in new[] { "SAL", "401K", "LOAN", "employer match" })
            {
                await ScrollToAsync(scene, LineRow(scene, text), 300);
                await HighlightForAsync(scene, LineRow(scene, text), 2200);
            }
        });

        await scene.StepAsync("pre-3", async () =>
        {
            foreach (var text in new[] { "US-FIT", "US-SS-EE", "US-MED-EE", "US-SS-ER" })
            {
                await ScrollToAsync(scene, LineRow(scene, text), 300);
                await HighlightForAsync(scene, LineRow(scene, text), 2200);
            }
        });

        await scene.StepAsync("pre-4", async () =>
        {
            await ScrollToAsync(scene, LineRow(scene, "Gross"), 200);
            await HighlightForAsync(scene, LineRow(scene, "Gross"), 2200);
            await HighlightForAsync(scene, scene.Page.Locator("main table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Net pay\\s+[0-9]") }).First, 2200);
            await HighlightForAsync(scene, scene.Page.GetByText("Net pay is paid").First, 3200);
        });

        await scene.StepAsync("pre-5", async () =>
        {
            await ScrollToAsync(scene, scene.Page.GetByText("A preview of the period").First, 200);
            await HighlightForAsync(scene, scene.Page.GetByText("A preview of the period").First, 4000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-least -----

    private static async Task LeastAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/Settings/payroll");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("min-1", async () =>
        {
            await ClickMenuAsync(scene, ["Settings"], "Payroll");
            await ScrollToAsync(scene, Fieldset(scene, "Calculation"), 160);
            await HighlightForAsync(scene, LabelOf(scene, "ISite_PayrollSettings_MinimumNetPay"), 1800);
            await TypeInAsync(scene, "ISite_PayrollSettings_MinimumNetPay", "2050", 160);
            await scene.PauseAsync(600);
            await SaveSamePageAsync(scene);
        });

        await scene.StepAsync("min-2", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Calculation"), 160);
            await HighlightForAsync(scene, HintText(scene, "Deductions taken after tax are cut"), 3200);
            await GoToProfileAsync(scene);
            await SubmitAsync(scene, ButtonOrLink(scene, "Preview the Next Pay"));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("min-3", async () =>
        {
            await ScrollToAsync(scene, LineRow(scene, "LOAN"), 300);
            await HighlightForAsync(scene, LineRow(scene, "LOAN"), 3600);
            var warning = scene.Page.Locator("main .alert").Filter(new() { HasTextString = "was cut by" }).First;
            await ScrollToAsync(scene, warning, 200);
            await HighlightForAsync(scene, warning, 4800);
        });

        await scene.StepAsync("min-4", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Back to the Pay Profile"));
            await SubmitAsync(scene, ButtonOrLink(scene, "Pay Items"));
            await SubmitAsync(scene, EditLink(ItemRowOf(scene, "LOAN")));
            await ScrollToAsync(scene, Fieldset(scene, "Limits and Match"), 200);
            await HighlightForAsync(scene, Fieldset(scene, "Limits and Match"), 4200);
        });

        // Off camera: the setting is cleared again, so the next video's pay is not cut.
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Settings/payroll");
            await Field(scene, "ISite_PayrollSettings_MinimumNetPay").FillAsync(string.Empty);
            await SaveSamePageOffAsync(scene);
        }, 300);

        await scene.ClearHighlightsAsync();
    }
}
