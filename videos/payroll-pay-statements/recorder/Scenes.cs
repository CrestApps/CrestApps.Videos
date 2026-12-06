using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, Pay Statements" video. The site is the one payroll-process-and-pay left, with Sam Rivera's
/// raise and a second regular run for the next period, calculated once (see README.md). Signed in as admin.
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
        ("03-read", ReadAsync),
        ("04-stub", StubAsync),
        ("05-take-home", TakeHomeAsync),
        ("06-earned", EarnedAsync),
        ("07-retro", RetroAsync),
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

    // ----- helpers of this video -----

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator($"#{id}");

    private static ILocator Badge(Scene scene) => scene.Page.Locator(".card-header .badge").First;

    private static ILocator Register(Scene scene) => scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextString = text }).First;

    private static ILocator StatementOpen(Scene scene, string person) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = person }).First.Locator("a").Filter(new() { HasTextString = "Open" }).First;

    // The run of the first period (run 1, Paid) or of the next one (Calculated), by the first day of its period.
    private static ILocator PeriodRun(Scene scene, bool next) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = next ? "Dec 6" : "Nov 22" }).First.Locator("a").Filter(new() { HasTextString = "Open" }).First;

    private static async Task OpenPeriodRunAsync(Scene scene, bool next)
    {
        await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
        await scene.PauseAsync(500);
        await SubmitAsync(scene, PeriodRun(scene, next));
    }

    private static async Task<string> RunUrlAsync(Scene scene, bool next)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        return await PeriodRun(scene, next).GetAttributeAsync("href");
    }

    // Opens a statement of the run at the given address and returns its address.
    private static async Task<string> StatementUrlAsync(Scene scene, string runUrl, string person)
    {
        await scene.OpenAsync(runUrl);
        return await StatementOpen(scene, person).GetAttributeAsync("href");
    }

    // Clicks Download the Stub and shows the PDF as an image: a headless browser has no PDF viewer.
    private static async Task<IDownload> DownloadStubAsync(Scene scene)
    {
        var button = scene.Page.Locator("a, button").Filter(new() { HasTextString = "Download the Stub" }).First;
        await CenterAsync(scene, button);
        return await scene.Page.RunAndWaitForDownloadAsync(async () => await scene.ClickAsync(button, pauseAfter: 600));
    }

    private static async Task ShowStubAsync(Scene scene, IDownload download, bool draft)
    {
        string png = null;

        await scene.OffCameraAsync(async () =>
        {
            var pdf = Path.Combine(Path.GetTempPath(), "cavideo-stub.pdf");
            png = Path.Combine(Path.GetTempPath(), "cavideo-stub.png");
            await download.SaveAsAsync(pdf);
            var info = new ProcessStartInfo("python", $"\"{Path.Combine(Root, "recorder", "pdf2png.py")}\" \"{pdf}\" \"{png}\"") { UseShellExecute = false };
            using var process = Process.Start(info);
            await process.WaitForExitAsync();
            var data = Convert.ToBase64String(await File.ReadAllBytesAsync(png));

            // The regions are where the stub draws its columns and sections (percentages of the page).
            var regions = draft
                ? "<div id='r-draft' style='position:absolute;left:84%;top:8%;width:9.5%;height:3.6%'></div><div id='r-ytd' style='position:absolute;left:83%;top:17%;width:10%;height:18%'></div>"
                : "<div id='r-current' style='position:absolute;left:67%;top:27.5%;width:7.5%;height:36.5%'></div><div id='r-ytd' style='position:absolute;left:82.5%;top:27.5%;width:10%;height:36.5%'></div><div id='r-paidby' style='position:absolute;left:7%;top:48.5%;width:86%;height:7%'></div><div id='r-employer' style='position:absolute;left:7%;top:53%;width:86%;height:11%'></div>";

            var html = $"<div style='position:relative;height:100vh;width:77.27vh'><img style='height:100%;width:100%;display:block' src='data:image/png;base64,{data}'>{regions}</div>";

            // The stub covers the page like a viewer would; the highlights need no other page.
            await scene.Page.EvaluateAsync("html => { document.getElementById('stub-view')?.remove(); const v = document.createElement('div'); v.id = 'stub-view'; v.style.cssText = 'position:fixed;inset:0;z-index:2147483000;background:#525659;display:flex;justify-content:center;overflow:hidden'; v.innerHTML = html; document.body.appendChild(v); }", html);
        }, 200);

        await scene.PauseAsync(600);
    }

    private static ILocator Region(Scene scene, string id) => scene.Page.Locator("#" + id);

    // ----- 03: read a statement -----

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        var runUrl = await RunUrlAsync(scene, false);
        var riley = await StatementUrlAsync(scene, runUrl, "Riley Chen");
        await scene.OpenAsync(riley);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await OpenPeriodRunAsync(scene, false);
            await CenterAsync(scene, Register(scene));
            await SubmitAsync(scene, StatementOpen(scene, "Riley Chen"));
            await ShowAsync(scene, scene.Page.Locator(".card-header").First, 1800);
            await ShowAsync(scene, Badge(scene), 1500);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Statement" }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Period" }).First, 1500);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, Row(scene, "Salary"), 1800);
            await ShowAsync(scene, Row(scene, "Bonus"), 1800);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table th").Filter(new() { HasTextString = "Type" }).First, 2200);
        });

        await scene.StepAsync("read-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ta-main table th").Filter(new() { HasTextString = "Taxable wages" }).First, 1500);
            await ShowAsync(scene, Row(scene, "Federal income tax"), 2200);
            await ShowAsync(scene, Row(scene, "Texas unemployment"), 3000);
        });

        await scene.StepAsync("read-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextString = "Deduction" }).Filter(new() { HasTextString = "401(k)" }).First, 2200);
            await ShowAsync(scene, Row(scene, "employer match"), 2200);
            await ShowAsync(scene, Row(scene, "Child support"), 2800);
        });

        await scene.StepAsync("read-5", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Gross") }).First, 2200);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Net pay") }).First, 5500);
        });
    }

    // ----- 04: the pay stub -----

    private static async Task StubAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        var run1 = await RunUrlAsync(scene, false);
        var run2 = await RunUrlAsync(scene, true);
        var riley = await StatementUrlAsync(scene, run1, "Riley Chen");
        var draft = await StatementUrlAsync(scene, run2, "Riley Chen");
        await WarmAsync(scene, draft, run2, riley);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stub-1", async () =>
        {
            var download = await DownloadStubAsync(scene);
            await ShowStubAsync(scene, download, false);
            await ShowAsync(scene, Region(scene, "r-current"), 2500);
            await ShowAsync(scene, Region(scene, "r-ytd"), 2500);
        });

        await scene.StepAsync("stub-2", async () =>
        {
            await ShowAsync(scene, Region(scene, "r-employer"), 3500);
            await ShowAsync(scene, Region(scene, "r-paidby"), 3500);
        });

        await scene.StepAsync("stub-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => document.getElementById('stub-view')?.remove()");
            await scene.NavigateAsync(run2);
            await scene.PauseAsync(800);
            await CenterAsync(scene, Register(scene));
            await SubmitAsync(scene, StatementOpen(scene, "Riley Chen"));
            var download = await DownloadStubAsync(scene);
            await ShowStubAsync(scene, download, true);
            await ShowAsync(scene, Region(scene, "r-draft"), 3000);
            await ShowAsync(scene, Region(scene, "r-ytd"), 3000);
        });
    }

    // ----- 05: a take-home bonus -----

    private static async Task AddInputAsync(Scene scene, string person, string code, string amount, Func<Task> options)
    {
        await scene.SelectAsync(Field(scene, "NewInput_StaffMemberId"), person, 400);
        await scene.SelectAsync(Field(scene, "NewInput_PayCodeId"), code, 400);
        await scene.TypeAsync(Field(scene, "NewInput_Amount"), amount, 90);
        var line = scene.Page.Locator("summary").Filter(new() { HasTextString = "A take-home amount" }).First;
        await scene.ClickAsync(line, pauseAfter: 600);
        await options();
        await PostAsync(scene, scene.Page.Locator("#ta-main button[type=submit]").Filter(new() { HasTextString = "Add" }).First, "The input has been added");
    }

    private static async Task TakeHomeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        var run2 = await RunUrlAsync(scene, true);
        await scene.OpenAsync(run2);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("net-1", async () =>
        {
            await OpenPeriodRunAsync(scene, true);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Period" }).First, 2500);
            await ShowAsync(scene, Badge(scene), 2500);
        });

        await scene.StepAsync("net-2", async () =>
        {
            await CenterAsync(scene, scene.Page.Locator("#inputs"));
            await AddInputAsync(scene, "Riley Chen", "BONUS · Bonus", "500", async () =>
            {
                await scene.ClickAsync(Field(scene, "NewInput_IsNet"), pauseAfter: 600);
                await ShowAsync(scene, scene.Page.Locator("#ta-main").GetByText("The gross is worked out").First, 2200);
            });
        });

        await scene.StepAsync("net-3", async () =>
        {
            var calculate = Bar(scene, "Calculate");

            if (await calculate.CountAsync() > 0)
            {
                await PostAsync(scene, calculate, "has been calculated");
            }

            await CenterAsync(scene, Register(scene));
            await SubmitAsync(scene, StatementOpen(scene, "Riley Chen"));
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, Row(scene, "Bonus"), 4500);
        });
    }

    // ----- 06: earned in earlier weeks -----

    private static async Task EarnedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        var run2 = await RunUrlAsync(scene, true);
        await scene.OpenAsync(run2);
        await CenterAsync(scene, scene.Page.Locator("#inputs"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("ern-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#inputs"), 5500);
        });

        await scene.StepAsync("ern-2", async () =>
        {
            await AddInputAsync(scene, "Jordan Smith", "COMM · Commission", "400", async () =>
            {
                await scene.ClickAsync(Field(scene, "NewInput_EarnedFrom"), pauseAfter: 300);
                await Field(scene, "NewInput_EarnedFrom").FillAsync("2026-11-22");
                await scene.PauseAsync(500);
                await scene.ClickAsync(Field(scene, "NewInput_EarnedTo"), pauseAfter: 300);
                await Field(scene, "NewInput_EarnedTo").FillAsync("2026-12-05");
                await scene.PauseAsync(1200);
            });
        });

        await scene.StepAsync("ern-3", async () =>
        {
            var calculate = Bar(scene, "Calculate");

            if (await calculate.CountAsync() > 0)
            {
                await PostAsync(scene, calculate, "has been calculated");
            }

            await CenterAsync(scene, Register(scene));
            await SubmitAsync(scene, StatementOpen(scene, "Jordan Smith"));
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, Row(scene, "Commission"), 2500);
            await ShowAsync(scene, Row(scene, "premium on the regular rate"), 4500);
        });
    }

    // ----- 07: retro pay -----

    private static async Task RetroAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        var run2 = await RunUrlAsync(scene, true);
        var sam = await StatementUrlAsync(scene, run2, "Sam Rivera");
        await scene.OpenAsync(sam);
        await scene.OpenAsync("/Admin/staff");
        var profile = await scene.Page.Locator("a").Filter(new() { HasTextString = "Sam Rivera" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(profile);
        await scene.Page.Locator("#staff-pay-nav").ClickAsync();
        await scene.PauseAsync(400);
        var profileUrl = await scene.Page.Locator("a").Filter(new() { HasTextString = "Open" }).Last.GetAttributeAsync("href");
        await scene.OpenAsync(profileUrl);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ret-1", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");
            await SubmitAsync(scene, scene.Page.Locator("#ta-main a").Filter(new() { HasTextString = "Sam Rivera" }).First);
            await scene.ClickAsync(scene.Page.Locator("#staff-pay-nav"), pauseAfter: 600);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Yearly salary" }).First;
            await CenterAsync(scene, card);
            await ShowAsync(scene, card.Locator("table"), 5500);
        });

        await scene.StepAsync("ret-2", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await SubmitAsync(scene, PeriodRun(scene, true));
            await CenterAsync(scene, Register(scene));
            await SubmitAsync(scene, StatementOpen(scene, "Sam Rivera"));
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, Row(scene, "retro pay"), 5500);
        });

        await scene.StepAsync("ret-3", async () =>
        {
            await scene.OpenAsync(profile);
            await scene.ClickAsync(scene.Page.Locator("#staff-pay-nav"), pauseAfter: 600);
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open" }).Last);
            var field = Field(scene, "EmployeePayProfile_RetroPayFrom");
            await CenterAsync(scene, field);
            await ShowAsync(scene, field, 5000);
        });
    }
}
