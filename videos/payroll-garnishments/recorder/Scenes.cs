using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, Garnishments" video. The site is the one payroll-us-state-and-local-taxes left, with the
/// Garnishments feature on (Riley Chen's sample order), Sam Rivera's student loan order, Workflows and Deployment on,
/// an empty workflow and an empty deployment plan (see README.md). Signed in as admin.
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
        ("03-order", OrderAsync),
        ("04-amount", AmountAsync),
        ("05-payee", PayeeAsync),
        ("06-withheld", WithheldAsync),
        ("06-sent", SentAsync),
        ("07-release", ReleaseAsync),
        ("08-automation", AutomationAsync),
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

    // ----- helpers of the garnishments -----

    private const string GarnPath = "/Admin/payroll/garnishments";

    private static ILocator GarnRow(Scene scene, string name) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = name }).First;

    private static ILocator AddGarnishmentLink(Scene scene) => scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Garnishment" }).First;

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

    // Fills, off camera, what the earlier clips of the order showed: 1 the Order card, 2 also the Amount card.
    private static async Task PrefillOrderAsync(Scene scene, int level)
    {
        await scene.OpenAsync(GarnPath + "/create");
        var page = scene.Page;
        await page.Locator("#GarnishmentOrder_ProfileId").SelectOptionAsync(new SelectOptionValue { Label = "Jordan Smith (Contoso)" });
        await page.Locator("#GarnishmentOrder_Type").SelectOptionAsync(new SelectOptionValue { Label = "Creditor" });
        await page.Locator("#GarnishmentOrder_CaseNumber").FillAsync("CV-2026-004512");
        await page.Locator("#GarnishmentOrder_Agency").FillAsync("Travis County Justice Court");
        await page.Locator("#GarnishmentOrder_PayCodeId").SelectOptionAsync(new SelectOptionValue { Label = "GARN Garnishment" });
        await page.Locator("#GarnishmentOrder_ReceivedDate").FillAsync("2026-11-20");
        await page.Locator("#GarnishmentOrder_StartDate").FillAsync("2026-12-01");

        // The new form starts with a limit of 60 and an order of withholding of 10 (the kind's values for support): the
        // video leaves both empty so the kind's own values are used (see shots.md, "Possible bugs").
        await page.Locator("#GarnishmentOrder_LimitPercent").FillAsync(string.Empty);
        await page.Locator("#GarnishmentOrder_Priority").FillAsync(string.Empty);

        if (level >= 2)
        {
            await page.Locator("#GarnishmentOrder_Amount").FillAsync("600");
            await page.Locator("#GarnishmentOrder_TotalOwed").FillAsync("4800");
        }
    }

    // ----- 03-order -----

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, GarnPath);
        await WarmAsync(scene, GarnPath, GarnPath + "/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Garnishments");
            await SubmitAsync(scene, AddGarnishmentLink(scene));
            await scene.SelectAsync(Field(scene, "GarnishmentOrder_ProfileId"), "Jordan Smith (Contoso)", 700);
            await scene.SelectAsync(Field(scene, "GarnishmentOrder_Type"), "Creditor", 800);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await TypeInAsync(scene, "GarnishmentOrder_CaseNumber", "CV-2026-004512", 40);
            await HighlightForAsync(scene, Text(scene, "Sent with each payment so the payee can credit it."), 1200);
            await TypeInAsync(scene, "GarnishmentOrder_Agency", "Travis County Justice Court", 20);
            await scene.SelectAsync(Field(scene, "GarnishmentOrder_PayCodeId"), "GARN Garnishment", 800);
        });

        await scene.StepAsync("ord-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_ReceivedDate"), 260);
            await SetDateAsync(scene, "GarnishmentOrder_ReceivedDate", "2026-11-20");
            await SetDateAsync(scene, "GarnishmentOrder_StartDate", "2026-12-01");
            await HighlightForAsync(scene, Text(scene, "By pay date; empty until the total owed is withheld"), 1500);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_Status"), 1200);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 04-amount -----

    private static async Task AmountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, GarnPath);
        await PrefillOrderAsync(scene, 1);
        await scene.StartCaptureAsync();

        await scene.StepAsync("amt-1", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_Amount"), 260);
            await TypeInAsync(scene, "GarnishmentOrder_Amount", "600", 60);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_Percent"), 900);
            await HighlightForAsync(scene, Text(scene, "Disposable earnings are gross pay less the employee's taxes."), 1600);
        });

        await scene.StepAsync("amt-2", async () =>
        {
            await TypeInAsync(scene, "GarnishmentOrder_TotalOwed", "4800", 60);
            await HighlightForAsync(scene, Text(scene, "The order completes once this much was withheld"), 2000);
        });

        await scene.StepAsync("amt-3", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_LimitPercent"), 260);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_LimitPercent"), 900);
            await HighlightForAsync(scene, Text(scene, "The most the law lets the order take"), 3200);
        });

        await scene.StepAsync("amt-4", async () =>
        {
            await ScrollToAsync(scene, LabelOf(scene, "GarnishmentOrder_OtherDependents"), 260);
            await HighlightForAsync(scene, LabelOf(scene, "GarnishmentOrder_OtherDependents"), 2200);
            await HighlightForAsync(scene, LabelOf(scene, "GarnishmentOrder_ArrearsOver12Weeks"), 2200);
        });

        await scene.StepAsync("amt-5", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_ProtectedWeeklyAmount"), 260);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_ProtectedWeeklyAmount"), 1700);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_ExemptAmount"), 1700);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_Priority"), 1700);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 05-payee -----

    private static async Task PayeeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, GarnPath);
        await PrefillOrderAsync(scene, 2);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pye-1", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_PayeeName"), 260);
            await TypeInAsync(scene, "GarnishmentOrder_PayeeName", "Fabrikam Collections LLC", 35);
            await scene.SelectAsync(Field(scene, "GarnishmentOrder_PaymentMethod"), "Check", 900);
            await HighlightForAsync(scene, Text(scene, "A check or a deposit is made from the employer's funding account"), 2500);
        });

        await scene.StepAsync("pye-2", async () =>
        {
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrderPayee_Address_Country"), 260);
            await scene.SelectAsync(Field(scene, "GarnishmentOrderPayee_Address_Country"), "United States", 600);
            await TypeInAsync(scene, "GarnishmentOrderPayee_Address_AddressLine1", "400 Congress Avenue", 20);
            await TypeInAsync(scene, "GarnishmentOrderPayee_Address_City", "Austin", 20);
            await scene.SelectAsync(Field(scene, "GarnishmentOrderPayee_Address_Region"), "Texas", 500);
            await TypeInAsync(scene, "GarnishmentOrderPayee_Address_PostalCode", "78701", 20);
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_PayeeBankAccountId"), 260);
            await HighlightForAsync(scene, Field(scene, "GarnishmentOrder_PayeeBankAccountId"), 800);
            await HighlightForAsync(scene, Text(scene, "For a deposit: an account under Banking"), 1600);
            await TypeInAsync(scene, "GarnishmentOrder_Notes", "Writ received by mail.", 25);
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrderPayee_Address_City"), 300);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("pye-3", async () =>
        {
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, GarnRow(scene, "Jordan Smith"), 2800);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-withheld -----

    private static ILocator Line(Scene scene, string code) => scene.Page.Locator("#ta-main table tbody tr").Filter(new() { HasTextString = code }).First;

    private static async Task WithheldAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, "/Admin/payroll/pay-runs/40h8t3aa6z045rytx6c0377xnq");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        var runUrl = string.Empty;

        await scene.StepAsync("run-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await SubmitAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Garnishment run" }).First.Locator("a").Filter(new() { HasTextString = "Open" }).First);
            runUrl = scene.Page.Url;
            var register = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Jordan Smith" }).First;
            await ScrollToAsync(scene, register, 300);
            await SubmitAsync(scene, register.Locator("a").Filter(new() { HasTextString = "Open" }).First);
            await ScrollToAsync(scene, Line(scene, "CV-2026-004512"), 300);
            await HighlightForAsync(scene, Line(scene, "US-FIT"), 1000);
            await HighlightForAsync(scene, Line(scene, "CV-2026-004512"), 2500);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            var warning = scene.Page.Locator(".alert").Filter(new() { HasTextString = "asked for" }).First;

            if (await warning.CountAsync() > 0)
            {
                await HighlightForAsync(scene, warning, 3500);
            }

            await scene.NavigateAsync(new Uri(runUrl).PathAndQuery);
            var register = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Riley Chen" }).First;
            await ScrollToAsync(scene, register, 300);
            await SubmitAsync(scene, register.Locator("a").Filter(new() { HasTextString = "Open" }).First);
            await ScrollToAsync(scene, Line(scene, "FC-2026-000123"), 300);
            await HighlightForAsync(scene, Line(scene, "FC-2026-000123"), 2500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 06-sent -----

    private static async Task SentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, GarnPath);
        await WarmAsync(scene, GarnPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-3", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Garnishments");
            await SubmitAsync(scene, EditLink(GarnRow(scene, "Jordan Smith")));
            await ScrollToAsync(scene, Text(scene, "Withheld so far"), 260);
            await HighlightForAsync(scene, Text(scene, "Withheld so far"), 2200);
            await ScrollToAsync(scene, Text(scene, "Sent to the Payee"), 160);
            await HighlightForAsync(scene, SentRow(scene), 2500);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await ScrollToAsync(scene, Text(scene, "A check or a deposit is made from the employer's funding account"), 260);
            await HighlightForAsync(scene, Text(scene, "A check or a deposit is made from the employer's funding account"), 3500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static ILocator SentRow(Scene scene) => scene.Page.Locator("main li, main tr").Filter(new() { HasTextString = "Check" }).Last;

    // ----- 07-release -----

    private static async Task ReleaseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await ConfirmPasswordAsync(scene, GarnPath);
        await WarmAsync(scene, GarnPath);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rel-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Garnishments");
            await SubmitAsync(scene, EditLink(GarnRow(scene, "Riley Chen")));
            await ScrollToAsync(scene, Field(scene, "GarnishmentOrder_Status"), 260);
            await scene.SelectAsync(Field(scene, "GarnishmentOrder_Status"), "Suspended", 900);
            await SubmitAsync(scene, SaveButton(scene));
            await HighlightForAsync(scene, GarnRow(scene, "Riley Chen"), 1800);
        });

        await scene.StepAsync("rel-2", async () =>
        {
            var jordan = GarnRow(scene, "Jordan Smith");
            await OpenRowMenuAsync(scene, jordan);
            await HighlightForAsync(scene, MenuItem(jordan, "Release"), 1500);
            await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
            await scene.ClickAsync(MenuItem(jordan, "Release"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 300);
            await scene.PauseAsync(900);
            await HighlightForAsync(scene, GarnRow(scene, "Jordan Smith"), 1500);
            var sam = GarnRow(scene, "Sam Rivera");
            await OpenRowMenuAsync(scene, sam);
            await HighlightForAsync(scene, sam.Locator(".dropdown-menu.show"), 2500);
        });

        await scene.ClearHighlightsAsync();
    }

    // ----- 08-automation -----

    private static async Task AutomationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Workflows/Types", "/Admin/DeploymentPlan/Index");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows");
            await SubmitAsync(scene, EditLink(scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Garnishment notices" }).First));
            await scene.PauseAsync(1500);
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search activities"), "Garnishment", 40);
            await scene.PauseAsync(600);
            await HighlightForAsync(scene, Text(scene, "Garnishment Order Created"), 1300);
            await HighlightForAsync(scene, Text(scene, "Garnishment Withheld"), 1300);
            await HighlightForAsync(scene, Text(scene, "Garnishment Remittance Voided"), 1300);
            await HighlightForAsync(scene, Text(scene, "Garnishment Order Completed"), 1300);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            await ClickMenuAsync(scene, ["Tools", "Deployments"], "Plans");
            await SubmitAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Contoso payroll" }).First.Locator("a").Filter(new() { HasTextString = "Manage Steps" }).First);
            await scene.ClickAsync(scene.Page.Locator("main button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 1200);
            await scene.TypeAsync(scene.Page.Locator(".modal.show input").First, "Garnish", 60);
            await scene.PauseAsync(500);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Garnishment orders" }).First;
            await HighlightForAsync(scene, card, 1500);
            await SubmitAsync(scene, card.Locator("a").Filter(new() { HasTextString = "Add" }).First);
            await HighlightForAsync(scene, LabelOf(scene, "GarnishmentsDeploymentStep_IncludeSensitiveData"), 2000);
            await SubmitAsync(scene, scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await HighlightForAsync(scene, Text(scene, "Without case numbers"), 1800);
        });

        await scene.ClearHighlightsAsync();
    }
}
