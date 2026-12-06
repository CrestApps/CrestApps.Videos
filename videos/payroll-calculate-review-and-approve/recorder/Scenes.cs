using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, Calculate, Review and Approve" video. The site is the one of payroll-pay-runs left: the
/// Payroll sample, the two runs, the sample roles and the user priya.patel (see README.md). Signed in as admin, except
/// 07-decide, which signs in as priya.patel off camera.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // The pay profile of Sam Rivera (its tax id is removed before 03-calculate and put back after iss-2).
    private const string SamProfile = "/Admin/payroll/employees/edit/4q0pnr8gfq2tvdrt4099571z6d";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-calculate", CalculateAsync),
        ("04-issues", IssuesAsync),
        ("05-register", RegisterAsync),
        ("06-submit", SubmitForApprovalAsync),
        ("07-decide", DecideAsync),
        ("08-cancel", CancelAsync),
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
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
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

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    // Confirms the password before the capture starts (it holds for 10 minutes).
    private static async Task ConfirmPasswordAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var link = scene.Page.Locator("a[href*='/Admin/payroll/pay-runs/']").Filter(new() { HasTextString = "Open" }).First;

        if (await link.CountAsync() == 0)
        {
            return;
        }

        await scene.OpenAsync(await link.GetAttributeAsync("href"));

        if (scene.Page.Url.Contains("confirm-password"))
        {
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("button:has-text('Confirm')").ClickAsync();
            await scene.Page.WaitForURLAsync(url => !url.Contains("confirm-password"));
            await scene.PauseAsync(500);
        }
    }

    // ----- more helpers -----

    // Clicks a button of the run's page that posts back to the same address; the wait for the message is cut out.
    private static async Task PostAsync(Scene scene, ILocator button, string message)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.GetByText(message).First.WaitForAsync(new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(700);
        await scene.NudgeAsync();
    }

    private static ILocator RunRow(Scene scene, bool bonus)
    {
        var rows = scene.Page.Locator("li.list-group-item");
        rows = bonus ? rows.Filter(new() { HasTextString = "Quarterly" }) : rows.Filter(new() { HasTextString = "Every two weeks" }).Filter(new() { HasNotTextString = "Quarterly" });
        return rows.First.Locator("a").Filter(new() { HasTextString = "Open" }).First;
    }

    private static async Task OpenRunAsync(Scene scene, bool bonus = false)
    {
        await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
        await scene.PauseAsync(500);
        await SubmitAsync(scene, RunRow(scene, bonus));
    }

    private static ILocator Total(Scene scene, string label) => scene.Page.Locator("div.text-muted.small").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First.Locator("xpath=..");

    private static ILocator InputRow(Scene scene, string person, string code) => scene.Page.Locator("#inputs tbody tr").Filter(new() { HasTextString = person }).Filter(new() { HasTextString = code }).First;

    private static ILocator Alert(Scene scene) => scene.Page.Locator(".alert-warning").First;

    private static ILocator Bar(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Signs in as another user off camera and confirms the password on the pay pages.
    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.Page.GotoAsync(BaseUrl + "/Login");
            await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
            await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
            await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Login"), new() { Timeout = 30000 });
            await ConfirmPasswordAsync(scene);
            await scene.OpenAsync("/Admin");
        }, 200);
    }

    // ----- 03: calculate the run -----

    private static async Task CalculateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/payroll/pay-runs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("calc-1", async () =>
        {
            await OpenRunAsync(scene);
            await CenterAsync(scene, scene.Page.Locator("#inputs"));

            foreach (var row in new[] { ("Jordan Smith", "REG"), ("Jordan Smith", "OT"), ("Riley Chen", "BONUS") })
            {
                await ShowAsync(scene, InputRow(scene, row.Item1, row.Item2), 700);
            }

            await PostAsync(scene, Bar(scene, "Calculate"), "has been calculated");
        });

        await scene.StepAsync("calc-2", async () =>
        {
            await scene.ScrollAsync(0, -2000, 1);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator(".badge.ta-badge").First, 2000);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextRegex = new Regex("^\\s*Calculated .* by admin") }).First, 3200);
        });

        await scene.StepAsync("calc-3", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Totals" }).First);

            foreach (var label in new[] { "Gross", "Employees' taxes", "Deductions", "Net pay" })
            {
                await ShowAsync(scene, Total(scene, label), 1200);
            }

            await ShowAsync(scene, Total(scene, "Employer's taxes"), 1000);
            await ShowAsync(scene, Total(scene, "Employer contributions"), 1000);
        });

        await scene.StepAsync("calc-4", async () =>
        {
            await ShowAsync(scene, Total(scene, "Cash needed"), 4500);
        });
    }

    // ----- 04: blockers and warnings -----

    private static async Task IssuesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, SamProfile);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.OpenAsync(await RunRow(scene, false).GetAttributeAsync("href"));
        await scene.StartCaptureAsync();
        var runUrl = scene.Page.Url;

        await scene.StepAsync("iss-1", async () =>
        {
            await CenterAsync(scene, Alert(scene));
            await ShowAsync(scene, Alert(scene), 3500);
            await ShowAsync(scene, Alert(scene).Locator("li").First, 2500);
        });

        await scene.StepAsync("iss-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("button:has-text('Submit for Approval')").First, 4500);

            // Off camera: Sam's tax id is put back (the sample's own value).
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + SamProfile);
                await scene.Page.Locator("#EmployeePayProfile_TaxId").FillAsync("987-65-4323");
                await scene.Page.Locator("button:has-text('Save')").First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.WaitForTimeoutAsync(1500);
                await scene.Page.GotoAsync(runUrl);
            }, 200);
        });

        await scene.StepAsync("iss-3", async () =>
        {
            await PostAsync(scene, Bar(scene, "Calculate"), "has been calculated");

            var notes = scene.Page.Locator(".alert-info, .alert-warning");

            if (await notes.CountAsync() > 0)
            {
                await ShowAsync(scene, notes.First, 2500);
            }
            else
            {
                await ShowAsync(scene, scene.Page.Locator(".badge.ta-badge").First, 2500);
            }
        });

        await scene.StepAsync("iss-4", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#inputs"));
            await ShowAsync(scene, InputRow(scene, "Jordan Smith", "OT"), 3500);
        });
    }

    // ----- 05: the register -----

    private static ILocator Statement(Scene scene, string person) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = person }).First;

    private static async Task RegisterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await scene.OpenAsync(runUrl);
        var jordan = await Statement(scene, "Jordan Smith").Locator("a").Filter(new() { HasTextString = "Open" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(jordan);
        await scene.OpenAsync(runUrl);
        await scene.StartCaptureAsync();

        await scene.StepAsync("reg-1", async () =>
        {
            await CenterAsync(scene, Statement(scene, "Avery Lee"));

            foreach (var name in new[] { "Avery Lee", "Jordan Smith", "Riley Chen", "Sam Rivera" })
            {
                await ShowAsync(scene, Statement(scene, name), 1500);
            }
        });

        await scene.StepAsync("reg-2", async () =>
        {
            await SubmitAsync(scene, Statement(scene, "Jordan Smith").Locator("a").Filter(new() { HasTextString = "Open" }).First);
            await ShowAsync(scene, scene.Page.Locator(".badge").First, 1500);
            await CenterAsync(scene, scene.Page.Locator("table").First);
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextString = "Regular" }).First, 2500);
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextString = "Overtime" }).First, 2500);
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextString = "Federal income tax" }).First, 1500);
        });

        await scene.StepAsync("reg-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Gross") }).First, 2000);
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Net pay") }).First, 2000);
            await SubmitAsync(scene, scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Pay for" }).First);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 06: submit for approval -----

    private static async Task SubmitForApprovalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.OpenAsync(await RunRow(scene, false).GetAttributeAsync("href"));
        await WarmAsync(scene, "/Admin/settings/payroll");
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.OpenAsync(await RunRow(scene, false).GetAttributeAsync("href"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            await PostAsync(scene, Bar(scene, "Submit for Approval"), "has been submitted for approval");
            await scene.ScrollAsync(0, -2000, 1);
            await ShowAsync(scene, scene.Page.Locator(".badge.ta-badge").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Approval:" }).First, 3000);
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".alert-info, .alert").Filter(new() { HasTextString = "You asked for this approval" }).First, 5000);
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await ClickMenuAsync(scene, ["Settings"], "Payroll");
            var box = scene.Page.Locator("#ta-main label, #ta-main .form-check").Filter(new() { HasTextString = "may approve it" }).First;
            await CenterAsync(scene, box);
            await ShowAsync(scene, box.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'form-check')][1]"), 5000);
        });

        await scene.StepAsync("sub-4", async () =>
        {
            foreach (var text in new[] { "People may change their own pay", "review their coming pay" })
            {
                var item = scene.Page.Locator("#ta-main label, #ta-main .form-check").Filter(new() { HasTextString = text }).First;
                await CenterAsync(scene, item);
                await ShowAsync(scene, item.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'form-check')][1]"), 3500);
            }
        });
    }

    // ----- 07: reject or approve -----

    private static async Task DecideAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await SignInAsync(scene, "priya.patel");
        await WarmAsync(scene, "/Admin/payroll/pay-runs", runUrl, "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dec-1", async () =>
        {
            await OpenRunAsync(scene);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Your approval" }).First;
            await CenterAsync(scene, card);
            await scene.TypeAsync(scene.Page.Locator("#decide-note"), "Check Jordan's overtime", 60);
            await scene.PauseAsync(400);
            await PostAsync(scene, Bar(scene, "Reject"), "decision has been recorded");
        });

        await scene.StepAsync("dec-2", async () =>
        {
            await SignInAsync(scene, "admin");
            await scene.OpenAsync(runUrl);
            await ShowAsync(scene, scene.Page.Locator(".alert").Filter(new() { HasTextString = "approval was rejected" }).First, 3500);
            await PostAsync(scene, Bar(scene, "Submit for Approval"), "has been submitted for approval");
        });

        await scene.StepAsync("dec-3", async () =>
        {
            await SignInAsync(scene, "priya.patel");
            await scene.OpenAsync(runUrl);
            await PostAsync(scene, Bar(scene, "Approve"), "approval has been recorded");
            await scene.ScrollAsync(0, -2000, 1);
            await ShowAsync(scene, scene.Page.Locator(".badge.ta-badge").First, 1800);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Approval:" }).First, 2500);
        });

        await scene.StepAsync("dec-4", async () =>
        {
            await SignInAsync(scene, "admin");
            await scene.OpenAsync(runUrl);
            await scene.ClickAsync(Bar(scene, "Calculate Again"), pauseAfter: 1800);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body, .modal.show").First, 3000);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).First, pauseAfter: 1500);
        });
    }

    // ----- 08: cancel a run -----

    private static async Task CancelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/payroll/pay-runs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("can-1", async () =>
        {
            await OpenRunAsync(scene, bonus: true);
            await scene.ClickAsync(Bar(scene, "Cancel the Run"), pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show").First, 2500);
        });

        await scene.StepAsync("can-2", async () =>
        {
            await scene.MoveToAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Keep It" }).First);
            await scene.PauseAsync(1500);
            var before = scene.Page.Url;
            await scene.ClickAsync(scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel the Run\\s*$") }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("has been cancelled").First.WaitForAsync(new() { Timeout = 60000 }), 200);
            await scene.PauseAsync(1500);
            await SubmitAsync(scene, scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Pay Runs" }).First);
            await scene.PauseAsync(2500);
        });
    }
}

