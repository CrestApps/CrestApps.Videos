using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, My Pay" video. The site is the one payroll-liabilities-and-deposits left, with Jamie Chen's
/// user linked to her staff member, the Notifications feature on, a voided bonus for Jamie and a user without a staff
/// member (see README.md). The people sign in off camera.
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
        ("03-open", OpenAsync),
        ("04-statements", StatementsAsync),
        ("05-setting", SettingAsync),
        ("05-review", ReviewAsync),
        ("06-tax-forms", TaxFormsAsync),
        ("07-details", DetailsAsync),
        ("08-access", AccessAsync),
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
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        var link = Exactly(nav, "a", linkText);
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await SubmitAsync(scene, link);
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

    // ----- helpers of this video -----

    // Clicks a button that posts back to the same address; the wait for the message is cut out.
    private static async Task PostAsync(Scene scene, ILocator button, string message)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.GetByText(message).First.WaitForAsync(new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(700);
        await scene.NudgeAsync();
    }

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { HasTextString = title }).Last;

    private static ILocator ListRow(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Heading(Scene scene, string text) => scene.Page.Locator("h5").Filter(new() { HasTextString = text }).First;

    private static ILocator Bell(Scene scene) => scene.Page.Locator("button[aria-label='Notifications']").First;

    private static ILocator Link(Scene scene, string text) => scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator TableRow(Scene scene, string text) => scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextString = text }).First;

    // Signs in as the person off camera (before or during the capture).
    private static async Task LoginAsync(Scene scene, string user)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.Page.GotoAsync(BaseUrl + "/Login");
            await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
            await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
            await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Login"), new() { Timeout = 30000 });
        }, 200);
    }

    // The address of the signed-in person's own profile at the Pay section (the link My pay of My Profile).
    private static async Task<string> PayPathAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/staff/me");
        return await scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First.GetAttributeAsync("href");
    }

    // Confirms the password for the pay pages off camera (it holds for ten minutes).
    private static async Task ConfirmPayAsync(Scene scene, string payPath)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/confirm-password?returnUrl=" + Uri.EscapeDataString(payPath));
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("#Password").PressAsync("Enter");
            await scene.Page.WaitForURLAsync(url => !url.Contains("confirm-password"), new() { Timeout = 30000 });
            await scene.Page.Locator("h5").Filter(new() { HasTextString = "Pay statements" }).First.WaitForAsync(new() { Timeout = 30000 });
        }, 200);
    }

    // Starts a signed-in person at the dashboard with the pay pages warm and the password confirmed.
    // The Pay section asks for the password each time it opens, so the pages are warmed first and the password is
    // confirmed last: the clip starts on the profile at its Pay section (or on the dashboard when pay is false).
    private static async Task<string> PrepareAsync(Scene scene, string user, bool onProfile, params string[] warm)
    {
        await LoginAsync(scene, user);
        var payPath = await PayPathAsync(scene);
        await ConfirmPayAsync(scene, payPath);
        await WarmAsync(scene, warm);
        await ConfirmPayAsync(scene, payPath);

        if (!onProfile)
        {
            await scene.OpenAsync("/Admin");
        }

        return payPath;
    }

    // Opens the bell, shows the notices and closes it again.
    private static async Task ShowBellAsync(Scene scene, int hold = 3000)
    {
        await scene.ClickAsync(Bell(scene), pauseAfter: 900);
        await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").First, hold);
        await scene.ClickAsync(Bell(scene), pauseAfter: 400);
    }

    // Clicks a link that downloads a PDF and shows its first page over the page: a headless browser has no PDF viewer.
    private static async Task ShowPdfAsync(Scene scene, ILocator link, string regions)
    {
        var download = await scene.Page.RunAndWaitForDownloadAsync(async () => await scene.ClickAsync(link, pauseAfter: 600));

        await scene.OffCameraAsync(async () =>
        {
            var pdf = Path.Combine(Path.GetTempPath(), "cavideo-mypay.pdf");
            var png = Path.Combine(Path.GetTempPath(), "cavideo-mypay.png");
            await download.SaveAsAsync(pdf);
            var info = new ProcessStartInfo("python", $"\"{Path.Combine(Root, "recorder", "pdf2png.py")}\" \"{pdf}\" \"{png}\"") { UseShellExecute = false };
            using var process = Process.Start(info);
            await process.WaitForExitAsync();
            var data = Convert.ToBase64String(await File.ReadAllBytesAsync(png));
            var html = $"<div style='position:relative;height:100vh;width:77.27vh'><img style='height:100%;width:100%;display:block' src='data:image/png;base64,{data}'>{regions}</div>";
            await scene.Page.EvaluateAsync("html => { document.getElementById('stub-view')?.remove(); const v = document.createElement('div'); v.id = 'stub-view'; v.style.cssText = 'position:fixed;inset:0;z-index:2147483000;background:#525659;display:flex;justify-content:center;overflow:hidden'; v.innerHTML = html; document.body.appendChild(v); }", html);
        }, 200);

        await scene.PauseAsync(600);
    }

    private static ILocator Region(Scene scene, string id) => scene.Page.Locator("#" + id);

    // ----- 03: open My Pay -----

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene, "jamie.chen");
        var payPath = await PayPathAsync(scene);
        await WarmAsync(scene, payPath, "/Admin/confirm-password?returnUrl=" + Uri.EscapeDataString(payPath), "/Admin/staff/me", "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "My Profile");
            await CenterAsync(scene, Card(scene, "My work"));
            await ShowAsync(scene, Card(scene, "My work"), 1500);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First, 2500);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First);
            await CenterAsync(scene, Card(scene, "Pay is private"));
            await ShowAsync(scene, Card(scene, "Pay is private"), 1500);
            await SubmitAsync(scene, Link(scene, "Confirm Your Password"));
            await scene.TypeAsync(scene.Page.Locator("#Password"), Password, 60);
            await scene.PauseAsync(400);
            await SubmitAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Confirm\\s*$") }).First);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await CenterAsync(scene, Card(scene, "My pay"));
            await ShowAsync(scene, Heading(scene, "Your pay details"), 1800);
            await ShowAsync(scene, Heading(scene, "Pay statements"), 2500);
        });
    }

    // ----- 04: pay statements and stubs -----

    private static async Task StatementsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var payPath = await PrepareAsync(scene, "jamie.chen", true);
        var statement = await ListRow(scene, "Net 1,567.88").Locator("a").Filter(new() { HasTextString = "Open" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(statement);
        await ConfirmPayAsync(scene, payPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stm-1", async () =>
        {
            await CenterAsync(scene, Heading(scene, "Pay statements"));
            await ShowAsync(scene, ListRow(scene, "Net 1,567.88"), 3500);
            await SubmitAsync(scene, ListRow(scene, "Net 1,567.88").Locator("a").Filter(new() { HasTextString = "Open" }).First);
        });

        await scene.StepAsync("stm-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Statement" }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Period" }).First, 1500);
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, TableRow(scene, "Salary"), 1500);
            await ShowAsync(scene, TableRow(scene, "Federal income tax"), 1800);
            await ShowAsync(scene, TableRow(scene, "Michigan income tax"), 1800);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Gross") }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tr").Filter(new() { HasTextRegex = new Regex("^\\s*Net pay") }).First, 2000);
        });

        await scene.StepAsync("stm-3", async () =>
        {
            var card = Card(scene, "Your net pay is paid");
            await CenterAsync(scene, card);
            await ShowAsync(scene, card, 2500);
            await ShowAsync(scene, Link(scene, "Download the Stub"), 1200);
            await ShowAsync(scene, Link(scene, "Print"), 1200);
            var regions = "<div id='r-current' style='position:absolute;left:67%;top:27.5%;width:7.5%;height:36.5%'></div><div id='r-ytd' style='position:absolute;left:82.5%;top:27.5%;width:10%;height:36.5%'></div>";
            await ShowPdfAsync(scene, Link(scene, "Download the Stub"), regions);
            await ShowAsync(scene, Region(scene, "r-ytd"), 3000);
        });

        await scene.StepAsync("stm-4", async () =>
        {
            await scene.Page.EvaluateAsync("() => document.getElementById('stub-view')?.remove()");
            await ConfirmPayAsync(scene, payPath);
            await scene.PauseAsync(600);
            await CenterAsync(scene, Heading(scene, "Pay statements"));
            await ShowAsync(scene, ListRow(scene, "Net 1,567.88").Locator("a").Filter(new() { HasTextString = "Stub" }).First, 1800);
            await ShowAsync(scene, ListRow(scene, "Voided"), 2000);
            await ShowAsync(scene, ListRow(scene, "Reversal"), 2500);
            await ShowAsync(scene, Heading(scene, "Pay statements").Locator("xpath=following-sibling::form[1]"), 1500);
        });
    }

    // ----- 05: the setting (as admin) -----

    private static async Task SettingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await WarmAsync(scene, "/Admin/settings/payroll", "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await ClickMenuAsync(scene, ["Settings"], "Payroll");
            var card = Card(scene, "Separation of Duties");
            await CenterAsync(scene, card);
            var box = scene.Page.Locator("#ISite_PayrollSettings_EmployeeReview");
            await scene.ClickAsync(box, pauseAfter: 500);
            await ShowAsync(scene, box.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 3500);
            await PostAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First, "Site settings updated");
            await CenterAsync(scene, Card(scene, "Separation of Duties"));
            await ShowAsync(scene, scene.Page.Locator("#ISite_PayrollSettings_EmployeeReview").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 1500);
        });
    }

    // ----- 05: review the coming pay (as Jamie) -----

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var payPath = await PrepareAsync(scene, "jamie.chen", true);
        var review = await ListRow(scene, "To review").Locator("a").Filter(new() { HasTextString = "Review" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(review);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-2", async () =>
        {
            await ShowBellAsync(scene, 2800);
            await ClickMenuAsync(scene, ["Staff"], "My Profile");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First);
            await ConfirmPayAsync(scene, payPath);
            await CenterAsync(scene, Heading(scene, "Your coming pay"));
            await ShowAsync(scene, ListRow(scene, "12/24/2026"), 2500);
            await SubmitAsync(scene, ListRow(scene, "To review").Locator("a").Filter(new() { HasTextString = "Review" }).First);
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "will pay you on" }).First, 2500);
            await CenterAsync(scene, scene.Page.Locator("#ta-main table").First);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table").First, 1800);
            var card = Card(scene, "Something wrong?");
            await CenterAsync(scene, card);
            await scene.TypeAsync(card.Locator("textarea, input[type=text]").First, "My overtime from 18 December is missing.", 45);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, Link(scene, "Ask About It"));
        });

        await scene.StepAsync("rev-4", async () =>
        {
            if (await scene.Page.Locator("h5").Filter(new() { HasTextString = "Your coming pay" }).CountAsync() == 0)
            {
                await ConfirmPayAsync(scene, payPath);
            }

            await CenterAsync(scene, Heading(scene, "Your coming pay"));
            await ShowAsync(scene, ListRow(scene, "12/24/2026"), 3500);
        });
    }

    // ----- 06: tax forms -----

    private static async Task TaxFormsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var payPath = await PrepareAsync(scene, "jamie.chen", false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tf-1", async () =>
        {
            await ShowBellAsync(scene, 2800);
            await ClickMenuAsync(scene, ["Staff"], "My Profile");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First);
            await ConfirmPayAsync(scene, payPath);
            await CenterAsync(scene, Heading(scene, "Tax forms"));
            await ShowAsync(scene, ListRow(scene, "Form W-2"), 2500);
            var regions = "<div id='r-form' style='position:absolute;left:3%;top:3%;width:94%;height:30%'></div>";
            await ShowPdfAsync(scene, ListRow(scene, "Form W-2").Locator("a").Filter(new() { HasTextString = "Download" }).First, regions);
            await ShowAsync(scene, Region(scene, "r-form"), 3500);
        });
    }

    // ----- 07: change your pay details -----

    private static async Task DetailsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var payPath = await PrepareAsync(scene, "jamie.chen", true);
        var details = await scene.Page.Locator("a").Filter(new() { HasTextString = "Tax elections and where your pay goes" }).First.GetAttributeAsync("href");
        await scene.OpenAsync(details);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("det-1", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "My Profile");
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "My pay" }).First);
            await ConfirmPayAsync(scene, payPath);
            await SubmitAsync(scene, Link(scene, "Tax elections and where your pay goes"));
            await CenterAsync(scene, Card(scene, "Tax Elections"));
            await ShowAsync(scene, TableRow(scene, "US-MI"), 2200);
            await ShowAsync(scene, scene.Page.Locator("#ta-main table tbody tr").First, 2200);
        });

        await scene.StepAsync("det-2", async () =>
        {
            var card = Card(scene, "New Tax Election");
            await CenterAsync(scene, card);
            await scene.TypeAsync(Field(scene, "EmployeePayProfileElections_NewJurisdiction"), "US", 90);
            await ShowAsync(scene, Field(scene, "EmployeePayProfileElections_NewEffectiveFrom"), 1200);
            await scene.SelectAsync(Field(scene, "election-FormYear"), "2020 or later", 400);
            await scene.SelectAsync(Field(scene, "election-FilingStatus"), "Single or married filing separately", 400);
            await scene.TypeAsync(Field(scene, "election-ExtraWithholding"), "25", 90);
            await ShowAsync(scene, card.Locator("p, .form-text, .text-muted").Filter(new() { HasTextString = "An election applies" }).First, 2800);
        });

        await scene.StepAsync("det-3", async () =>
        {
            var card = Card(scene, "Net Pay");
            await CenterAsync(scene, card);
            await ShowAsync(scene, card.Locator("p, .form-text, .text-muted").Filter(new() { HasTextString = "How net pay is paid" }).First, 2500);
            var row = card.Locator("tbody tr").First;
            await ShowAsync(scene, row, 1500);
            await scene.SelectAsync(Field(scene, "EmployeePayProfileDistribution_Rows_0__Method"), "Check", 500);
            await scene.SelectAsync(Field(scene, "EmployeePayProfileDistribution_Rows_0__Split"), "What is left", 500);
        });

        await scene.StepAsync("det-4", async () =>
        {
            var card = Card(scene, "Net Pay");
            await ShowAsync(scene, card.Locator("p, .form-text, .text-muted").Filter(new() { HasTextString = "has no bank account" }).First, 3000);
            await scene.ScrollAsync(0, -3000, 1);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#ta-main p").Filter(new() { HasTextString = "My bank accounts" }).First, 3500);
        });

        await scene.StepAsync("det-5", async () =>
        {
            await scene.ScrollAsync(0, 4000, 1);
            await scene.PauseAsync(500);
            await SubmitAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await ShowAsync(scene, scene.Page.Locator(".alert, .toast, [role=alert]").First, 1800);
            await ShowBellAsync(scene, 3200);
        });
    }

    // ----- 08: who can use My Pay -----

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await LoginAsync(scene, "taylor.morgan");
        await WarmAsync(scene, "/Admin/my-pay", "/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/my-pay");
                await scene.Page.Locator("#Password").FillAsync(Password);
                await scene.Page.Locator("#Password").PressAsync("Enter");
                await scene.Page.Locator(".alert-info").First.WaitForAsync(new() { Timeout = 30000 });
            }, 200);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".alert-info").First, 4500);
        });

        await LoginAsync(scene, "admin");
        await WarmAsync(scene, "/Admin/Roles", "/Admin");

        await scene.StepAsync("acc-2", async () =>
        {
            await ClickMenuAsync(scene, ["Access Control"], "Roles");
            await SubmitAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Staff" }).First.Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            var view = scene.Page.Locator("tr").Filter(new() { HasTextString = "View own pay" }).First;
            var manage = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage own pay details" }).First;
            await CenterAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage payroll filings" }).First);
            await scene.MoveToAsync(1200, 300);
            await ShowAsync(scene, manage, 3000);
            await ShowAsync(scene, view, 3500);
        });
    }

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator($"#{id}");
}
