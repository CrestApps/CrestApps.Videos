using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Pay Schedules and Pay Codes video, one method per "clip" of storyboard.json. The site is
/// seeded outside the capture (Payroll and its features on, no pay schedule: see README.md).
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
        ("03-schedule", ScheduleAsync),
        ("04-paydate", PaydateAsync),
        ("05-codes", CodesAsync),
        ("06-calculation", CalculationAsync),
        ("07-limits", LimitsAsync),
        ("08-inuse", InuseAsync),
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

    private static async Task SaveAsync(Scene scene)
    {
        await SubmitAsync(scene, scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
        await scene.PauseAsync(900);
    }

    // ----- 03-panel -----

    // ----- helpers for the payroll forms -----

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static async Task SetAsync(Scene scene, string id, string value)
    {
        await Field(scene, id).FillAsync(value);
    }

    private static async Task PickAsync(Scene scene, string id, string value, string? caption = null, int hold = 1400)
    {
        await HighlightForAsync(scene, Field(scene, id), hold, caption);
        await scene.SelectAsync(Field(scene, id), value, 700);
    }

    private static async Task ScrollFieldAsync(Scene scene, string id, double offset = 220) => await ScrollToAsync(scene, Field(scene, id), offset);

    private const string SchedulePath = "/Admin/payroll/setup/pay-schedules/create";

    private const string CodePath = "/Admin/payroll/setup/pay-codes/create";

    // Fills the schedule that 03-schedule typed, off camera, before a clip that starts further down the form.
    private static async Task PrefillScheduleAsync(Scene scene)
    {
        await scene.OpenAsync(SchedulePath);
        await SetAsync(scene, "PaySchedule_Name", "Every two weeks");
        await Field(scene, "PaySchedule_Frequency").SelectOptionAsync("Biweekly");
        await SetAsync(scene, "PaySchedule_AnchorDate", "2026-01-05");
        await Field(scene, "PaySchedule_WeekStart").SelectOptionAsync("Monday");
    }

    // Fills the pay code the earlier clips typed, off camera, up to the card the clip starts on.
    private static async Task PrefillCodeAsync(Scene scene, bool calculation, bool taxes, bool limits)
    {
        await scene.OpenAsync(CodePath);
        await SetAsync(scene, "PayCode_Code", "401K");
        await SetAsync(scene, "PayCode_Name", "401(k) retirement plan");
        await Field(scene, "PayCode_Class").SelectOptionAsync("Deduction");
        await Field(scene, "PayCode_Kind").SelectOptionAsync("Contribution");

        if (calculation)
        {
            await Field(scene, "PayCode_Calculation").SelectOptionAsync("PercentOfEarnings");
            await Field(scene, "PayCode_BaseCodeIds").SelectOptionAsync(await BaseCodesAsync(scene));
        }

        if (taxes)
        {
            await scene.Page.Locator("select[name='PayCode.Treatments[IncomeTax]']").SelectOptionAsync("Exempt");
        }

        if (limits)
        {
            await Field(scene, "PayCode_Priority").FillAsync("20");
        }
    }

    private static async Task<string[]> BaseCodesAsync(Scene scene)
        => await Field(scene, "PayCode_BaseCodeIds").EvaluateAsync<string[]>("e => [...e.options].filter(o => o.text.startsWith('REG ') || o.text.startsWith('SAL ')).map(o => o.value)");

    // ----- 03-schedule -----

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/setup/pay-schedules", SchedulePath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sch-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Pay Schedules");
            await scene.PauseAsync(1500);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Pay Schedule" }).First);
            await FillAsync(scene, "PaySchedule_Name", "Every two weeks");
            await PickAsync(scene, "PaySchedule_Frequency", "Biweekly", "Every week · Every two weeks · Every four weeks · Twice a month · Every month · Every quarter · Every year", 3200);
        });

        await scene.StepAsync("sch-2", async () =>
        {
            await scene.ClickAsync(Field(scene, "PaySchedule_AnchorDate"), pauseAfter: 300);
            await SetAsync(scene, "PaySchedule_AnchorDate", "2026-01-05");
            await HighlightForAsync(scene, Field(scene, "PaySchedule_AnchorDate"), 1500);
            await HighlightForAsync(scene, Text(scene, "For weekly, every two weeks and every four weeks"), 3500);
        });

        await scene.StepAsync("sch-3", async () =>
        {
            await ScrollFieldAsync(scene, "PaySchedule_SecondPeriodStartDay", 240);
            await HighlightForAsync(scene, Field(scene, "PaySchedule_SecondPeriodStartDay"), 1500);
            await HighlightForAsync(scene, Text(scene, "Twice a month: the first period runs"), 3200);
            await PickAsync(scene, "PaySchedule_WeekStart", "Monday", "Sunday · Monday · Tuesday · ... · Saturday", 2200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-paydate -----

    private static async Task PaydateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/setup/pay-schedules");
        await PrefillScheduleAsync(scene);
        await ScrollFieldAsync(scene, "PaySchedule_PayDateRule", 200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pd-1", async () =>
        {
            await PickAsync(scene, "PaySchedule_PayDateRule", "DaysAfterPeriodEnd", "A number of days after the period ends · On fixed days of the month", 2400);
            await scene.ClickAsync(Field(scene, "PaySchedule_PayDateOffsetDays"), pauseAfter: 300);
            await SetAsync(scene, "PaySchedule_PayDateOffsetDays", "5");
            await HighlightForAsync(scene, Field(scene, "PaySchedule_PayDateOffsetDays"), 1500);
        });

        await scene.StepAsync("pd-2", async () =>
        {
            await HighlightForAsync(scene, Text(scene, "Fixed days apply to monthly"), 3000);
            await HighlightForAsync(scene, Field(scene, "PaySchedule_FirstPayDay"), 1800);
            await HighlightForAsync(scene, Text(scene, "The day of the month each period is paid"), 3000);
        });

        await scene.StepAsync("pd-3", async () =>
        {
            await ScrollFieldAsync(scene, "PaySchedule_NonBusinessDayShift", 240);
            await PickAsync(scene, "PaySchedule_NonBusinessDayShift", "Before", "Pay the business day before · Pay the business day after · Keep the day", 3200);
        });

        await scene.StepAsync("pd-4", async () =>
        {
            await scene.ClickAsync(Field(scene, "PaySchedule_ApprovalLeadDays"), pauseAfter: 300);
            await SetAsync(scene, "PaySchedule_ApprovalLeadDays", "2");
            await HighlightForAsync(scene, Field(scene, "PaySchedule_ApprovalLeadDays"), 1500);
            await HighlightForAsync(scene, Text(scene, "Days before the pay date a pay run must be approved"), 3000);
        });

        await scene.StepAsync("pd-5", async () =>
        {
            await ScrollFieldAsync(scene, "PaySchedule_ExtraPayPeriod", 240);
            await PickAsync(scene, "PaySchedule_ExtraPayPeriod", "Standard", "Pay the usual salary each time · Divide the year's salary by that year's pay dates", 3200);
            await HighlightForAsync(scene, Text(scene, "Some years have 27 pay dates every two weeks"), 3000);
        });

        await scene.StepAsync("pd-6", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "PaySchedule_Enabled"), 1500);
            await SaveAsync(scene);
            await scene.PauseAsync(1800);
            await SubmitAsync(scene, EditLink(ItemRow(scene, "Every two weeks")));
            await ScrollToAsync(scene, Text(scene, "Next periods"), 200);
            await HighlightForAsync(scene, Text(scene, "Next periods"), 3500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-codes -----

    private static async Task CodesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/setup/pay-codes", CodePath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("code-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Pay Codes");
            await scene.PauseAsync(800);

            foreach (var row in (await scene.Page.Locator(".list-group-item").AllAsync()).Skip(1).Take(3))
            {
                await HighlightForAsync(scene, row, 1400);
            }

            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Pay Code" }).First);
        });

        await scene.StepAsync("code-2", async () =>
        {
            await FillAsync(scene, "PayCode_Code", "401K");
            await HighlightForAsync(scene, Text(scene, "Short and unique, such as REG or NIGHT"), 1600);
            await FillAsync(scene, "PayCode_Name", "401(k) retirement plan");
            await PickAsync(scene, "PayCode_Class", "Deduction", "Earning · Deduction · Employer contribution · Imputed income · Reimbursement · Memo", 3000);
        });

        await scene.StepAsync("code-3", async () =>
        {
            await PickAsync(scene, "PayCode_Kind", "Contribution", "Regular hours · Overtime · ... · Salary · Bonus · Tips · Loan repayment · Plan contribution", 4500);
        });

        await scene.StepAsync("code-4", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_Multiplier", 240);
            await HighlightForAsync(scene, Field(scene, "PayCode_Multiplier"), 1800);
            await HighlightForAsync(scene, Field(scene, "PayCode_PremiumPerHour"), 1800);
            await HighlightForAsync(scene, Text(scene, "Paid on top of the hours"), 3200);
        });

        await scene.StepAsync("code-5", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_ExportCode", 240);
            await HighlightForAsync(scene, Field(scene, "PayCode_ExportCode"), 1500);
            await HighlightForAsync(scene, Text(scene, "The code an outside payroll system knows it by"), 2600);
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_Enabled"), 1800);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-calculation -----

    private static async Task CalculationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CodePath);
        await PrefillCodeAsync(scene, calculation: false, taxes: false, limits: false);
        await ScrollFieldAsync(scene, "PayCode_Calculation", 220);
        await scene.StartCaptureAsync();

        await scene.StepAsync("calc-1", async () =>
        {
            await PickAsync(scene, "PayCode_Calculation", "PercentOfEarnings", "Hours times the rate · An amount · A percent of earnings · A percent of disposable earnings", 3600);
        });

        await scene.StepAsync("calc-2", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_BaseCodeIds", 200);
            await scene.ClickAsync(Field(scene, "PayCode_BaseCodeIds"), pauseAfter: 400);
            await Field(scene, "PayCode_BaseCodeIds").SelectOptionAsync(await BaseCodesAsync(scene));
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, Field(scene, "PayCode_BaseCodeIds"), 1800);
            await HighlightForAsync(scene, Text(scene, "For a percent of earnings"), 3200);
        });

        await scene.StepAsync("calc-3", async () =>
        {
            var income = scene.Page.Locator("select[name='PayCode.Treatments[IncomeTax]']");
            await ScrollToAsync(scene, income, 300);
            await HighlightForAsync(scene, scene.Page.Locator("table").Filter(new() { HasTextString = "Social insurance" }).First, 3800);
            await HighlightForAsync(scene, income, 1500, "Default (Taxed) · Taxed · Not taxed");
            await scene.SelectAsync(income, "Exempt", 1200);
        });

        await scene.StepAsync("calc-4", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_Supplemental", 260);
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_Supplemental"), 2400);
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_CountsInRegularRate"), 2400);
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_CountsAsHoursWorked"), 2400);
        });

        await scene.StepAsync("calc-5", async () =>
        {
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_InRetroPay"), 3200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 07-limits -----

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CodePath, "/Admin/payroll/setup/pay-codes");
        await PrefillCodeAsync(scene, calculation: true, taxes: true, limits: false);
        await ScrollFieldAsync(scene, "PayCode_PeriodLimit", 220);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lim-1", async () =>
        {
            await HighlightForAsync(scene, Field(scene, "PayCode_PeriodLimit"), 1800);
            await scene.ClickAsync(Field(scene, "PayCode_YearLimits_0__EffectiveFrom"), pauseAfter: 300);
            await SetAsync(scene, "PayCode_YearLimits_0__EffectiveFrom", "2026-01-01");
            await FillAsync(scene, "PayCode_YearLimits_0__Amount", "24500");
            await HighlightForAsync(scene, Text(scene, "The most taken or paid in a calendar year"), 3600);
            await HighlightForAsync(scene, Field(scene, "PayCode_LifetimeLimit"), 1800);
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_Priority", 240);
            await scene.ClickAsync(Field(scene, "PayCode_Priority"), pauseAfter: 300);
            await Field(scene, "PayCode_Priority").FillAsync(string.Empty);
            await FillAsync(scene, "PayCode_Priority", "20");
            await HighlightForAsync(scene, Text(scene, "Deductions are taken smallest number first"), 3600);
        });

        await scene.StepAsync("lim-3", async () =>
        {
            await PickAsync(scene, "PayCode_Arrears", "None", "Drop what could not be taken · Owe it and take it on the next pay", 3000);
            await PickAsync(scene, "PayCode_Proration", "None", "Pay or take the whole amount · By working days employed · By calendar days employed", 3000);
        });

        await scene.StepAsync("lim-4", async () =>
        {
            await ScrollFieldAsync(scene, "PayCode_FormBoxes", 200);
            await scene.ClickAsync(Field(scene, "PayCode_FormBoxes"), pauseAfter: 400);
            await Field(scene, "PayCode_FormBoxes").SelectOptionAsync("W2:12D");
            await scene.PauseAsync(1200);
            await HighlightForAsync(scene, Field(scene, "PayCode_FormBoxes"), 1800);
            await SaveAsync(scene);
            await HighlightForAsync(scene, ItemRow(scene, "401K"), 3000);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-inuse -----

    private static async Task InuseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/setup/pay-codes");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Pay Codes");
            var row = ExactRow(scene, "SAL");
            await OpenRowMenuAsync(scene, row);
            await scene.ClickAsync(MenuItem(row, "Delete"), pauseAfter: 900);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !document.querySelector('#confirmRemoveModal')", null, new() { Timeout = 60000 }), 200);
            await scene.PauseAsync(1200);
            await HighlightForAsync(scene, Text(scene, "It is in use and can't be removed"), 4500);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await SubmitAsync(scene, EditLink(ExactRow(scene, "PP")));
            await scene.ClickAsync(Field(scene, "PayCode_Enabled"), pauseAfter: 700);
            await HighlightForAsync(scene, LabelOf(scene, "PayCode_Enabled"), 1500);
            await SaveAsync(scene);
            await ScrollToAsync(scene, ExactRow(scene, "PP"), 320);
            await HighlightForAsync(scene, ExactRow(scene, "PP"), 3000);
        });

        await scene.ClearHighlightsAsync();

        // The later videos need every seeded code in use: turn PP back on, off camera.
        await scene.OffCameraAsync(async () =>
        {
            await scene.OpenAsync("/Admin/payroll/setup/pay-codes");
            await SubmitAsync(scene, EditLink(ExactRow(scene, "PP")));
            await scene.Page.Locator("#PayCode_Enabled").CheckAsync();
            await SaveAsync(scene);
        });
    }
}
