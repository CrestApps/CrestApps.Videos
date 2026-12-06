using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, Liabilities and Deposits" video. The site is the one payroll-garnishments left: the
/// processed runs of the batch with pay dates in December 2026 (see README.md). Signed in as admin.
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
        ("03-schedules", SchedulesAsync),
        ("04-liabilities", LiabilitiesAsync),
        ("05-record", RecordAsync2),
        ("06-deposits", DepositsAsync),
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

    // ----- helpers of the liabilities -----

    private const string CompanyPath = "/Admin/payroll/company";

    private const string LiabilitiesPath = "/Admin/payroll/liabilities";

    private static ILocator RegSelect(Scene scene, int index, string label) => scene.Page.Locator("tr[data-repeater-row]").Nth(index).Locator("select[aria-label='" + label + "']");

    private static ILocator LiaRow(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static async Task ClickAndReloadAsync(Scene scene, ILocator target)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(target, pauseAfter: 400);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 120000 }), 300);
        await scene.PauseAsync(700);
    }

    private static ILocator RecordButton(Scene scene) => scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Record\\s*$") }).First;

    // ----- 03-schedules -----

    private static async Task SchedulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, CompanyPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sch-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Management"], "Company");
            await ScrollToAsync(scene, Fieldset(scene, "Tax Registrations"), 120);
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, scene.Page.Locator("fieldset.card th").Filter(new() { HasTextString = "Deposits" }).First, 1500);
            await HighlightForAsync(scene, RegSelect(scene, 0, "Deposits"), 3500, "Monthly (default) · Monthly · Semi-weekly (US) · Quarterly · Quarterly, by the 15th (Canada) · Twice a month (Canada) · Four times a month (Canada) · Once a year");
        });

        await scene.StepAsync("sch-2", async () =>
        {
            await scene.SelectAsync(RegSelect(scene, 0, "Deposits"), "Semi-weekly (US)", 700);
            await HighlightForAsync(scene, RegSelect(scene, 1, "Deposits"), 1200);
            await SaveSamePageAsync(scene);
        });

        await scene.StepAsync("sch-3", async () =>
        {
            await ScrollToAsync(scene, Fieldset(scene, "Tax Registrations"), 120);
            await HighlightForAsync(scene, RegSelect(scene, 0, "Deposits"), 6500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-liabilities -----

    private static async Task LiabilitiesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, LiabilitiesPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lia-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Liabilities");
            await HighlightForAsync(scene, Text(scene, "The payroll taxes the final statements owe"), 2500);
            await TypeInAsync(scene, "year", "2026", 80);
            await ClickAndReloadAsync(scene, scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextString = "Show" }).First);
        });

        await scene.StepAsync("lia-2", async () =>
        {
            await HighlightForAsync(scene, LiaRow(scene, "US Withholding"), 2000);
            await HighlightForAsync(scene, LiaRow(scene, "US-MI-DETROIT Withholding"), 1800);
            await HighlightForAsync(scene, LiaRow(scene, "US-TX Unemployment"), 2500);
        });

        await scene.StepAsync("lia-3", async () =>
        {
            var badges = LiaRow(scene, "US Withholding").Locator("span.badge");
            await scene.MoveToAsync(badges.Nth(0));
            await HighlightForAsync(scene, badges.Nth(0), 2500);
            await HighlightForAsync(scene, badges.Nth(1), 2500);
            await HighlightForAsync(scene, badges.Nth(2), 3500);
        });

        await scene.StepAsync("lia-4", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "NewDeposit_Group"), 300);
            await scene.SelectAsync(Field(scene, "NewDeposit_Group"), "Withholding from other payments", 2800);
            await scene.SelectAsync(Field(scene, "NewDeposit_Group"), "Withholding", 500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-record -----

    private static string Iso(string us)
    {
        var d = DateTime.ParseExact(us, "M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        return d.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    }

    private static async Task RecordAsync2(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync(LiabilitiesPath);

        // The row the deposits are for: the first and last day, the figure owed and the due date, read off camera.
        var text = (await LiaRow(scene, "US Withholding").InnerTextAsync()).Replace('\n', ' ');
        var dates = Regex.Matches(text, "\\d{1,2}/\\d{1,2}/\\d{4}");
        var first = Iso(dates[0].Value);
        var last = Iso(dates[1].Value);
        var due = DateTime.ParseExact(dates[^1].Value, "M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        var owed = decimal.Parse(Regex.Match(text, "([\\d,]+\\.\\d\\d)").Groups[1].Value.Replace(",", string.Empty), System.Globalization.CultureInfo.InvariantCulture);
        var half = Math.Floor(owed / 2);
        var rest = owed - half;
        var paidOn = due.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Console.WriteLine($"  row {first}..{last} owed {owed} half {half} rest {rest} paid {paidOn}");

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Liabilities");
            await ScrollToAsync(scene, Field(scene, "NewDeposit_Jurisdiction"), 300);
            await TypeInAsync(scene, "NewDeposit_Jurisdiction", "US", 80);
            await scene.SelectAsync(Field(scene, "NewDeposit_Group"), "Withholding", 800);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(400);
            await HighlightForAsync(scene, LiaRow(scene, "US Withholding"), 1500);
            await ScrollToAsync(scene, Field(scene, "NewDeposit_PeriodStart"), 300);
            await SetDateAsync(scene, "NewDeposit_PeriodStart", first);
            await SetDateAsync(scene, "NewDeposit_PeriodEnd", last);
            await HighlightForAsync(scene, Text(scene, "The period's first and last days are the ones shown in the list above."), 2500);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await TypeInAsync(scene, "NewDeposit_Amount", half.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 60);
            await SetDateAsync(scene, "NewDeposit_PaidOn", paidOn);
            await TypeInAsync(scene, "NewDeposit_Reference", "EFT-2026-12001", 30);
            await ClickAndReloadAsync(scene, RecordButton(scene));
            await HighlightForAsync(scene, Text(scene, "The deposit has been recorded."), 1200);
        });

        await scene.StepAsync("rec-3b", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "NewDeposit_Jurisdiction"), 300);
            await TypeInAsync(scene, "NewDeposit_Jurisdiction", "US", 60);
            await TypeInAsync(scene, "NewDeposit_Amount", "10", 60);
            await ClickAndReloadAsync(scene, RecordButton(scene));
            var alert = scene.Page.Locator(".alert, .notification, .message").Filter(new() { HasTextString = "Give the period" }).First;
            await HighlightForAsync(scene, alert, 3500);
        });

        await scene.StepAsync("rec-4", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(400);
            await HighlightForAsync(scene, LiaRow(scene, "US Withholding"), 2200);
            await ScrollToAsync(scene, Field(scene, "NewDeposit_Jurisdiction"), 300);
            await TypeInAsync(scene, "NewDeposit_Jurisdiction", "US", 40);
            await SetDateAsync(scene, "NewDeposit_PeriodStart", first);
            await SetDateAsync(scene, "NewDeposit_PeriodEnd", last);
            await TypeInAsync(scene, "NewDeposit_Amount", rest.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 40);
            await SetDateAsync(scene, "NewDeposit_PaidOn", paidOn);
            await TypeInAsync(scene, "NewDeposit_Reference", "EFT-2026-12002", 25);
            await ClickAndReloadAsync(scene, RecordButton(scene));
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, LiaRow(scene, "US Withholding"), 2800);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-deposits -----

    private static async Task DepositsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, LiabilitiesPath, "/Admin/Workflows/Types");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll", "Liabilities and Filings"], "Liabilities");
            await ScrollToAsync(scene, scene.Page.Locator("main h2, main h3, main h4, main h5").Filter(new() { HasTextString = "Deposits" }).Last, 160);
            await HighlightForAsync(scene, LiaRow(scene, "EFT-2026-12001"), 1800);
            await HighlightForAsync(scene, LiaRow(scene, "EFT-2026-12002"), 1800);
            await HighlightForAsync(scene, LiaRow(scene, "TWC-55501"), 2500);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            var row = LiaRow(scene, "TWC-55501");
            await OpenRowMenuAsync(scene, row);
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await scene.ClickAsync(MenuItem(row, "Delete"), pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await SubmitAsync(scene, EditLink(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Garnishment notices" }).First));
            await scene.PauseAsync(1500);
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search activities"), "Tax", 60);
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, Text(scene, "Tax Deposit Recorded"), 3500);
        });

        await scene.ClearHighlightsAsync();
    }
}
