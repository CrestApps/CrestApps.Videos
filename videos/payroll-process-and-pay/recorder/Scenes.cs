using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll, Process and Pay" video. The site is the one payroll-calculate-review-and-approve left:
/// the regular run Approved, Quarterly bonus cancelled (see README.md). Signed in as admin; the password is confirmed
/// off camera before each clip.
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
        ("03-process", ProcessAsync),
        ("04-send", SendAsync),
        ("05-paid", PaidAsync),
        ("06-reissue", ReissueAsync),
        ("07-void", VoidAsync),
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

    private static ILocator Badge(Scene scene) => scene.Page.Locator(".card-header .badge").First;

    private static ILocator StatementOpen(Scene scene, string person) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = person }).First.Locator("a").Filter(new() { HasTextString = "Open" }).First;

    private static ILocator PayCard(Scene scene) => scene.Page.Locator(".card").Filter(new() { HasTextString = "Net pay is paid" }).Last;

    private static ILocator VoidCard(Scene scene) => scene.Page.Locator(".card").Filter(new() { HasTextString = "Void this statement" }).Last;

    private static async Task BackAsync(Scene scene)
    {
        await scene.Page.GoBackAsync(new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await scene.PauseAsync(700);
    }

    // ----- 03: process the run -----

    private static async Task ProcessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await WarmAsync(scene, "/Admin/payroll/pay-runs");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pro-1", async () =>
        {
            await OpenRunAsync(scene);
            await ShowAsync(scene, Badge(scene), 2200);
            await scene.ClickAsync(Bar(scene, "Process and Pay"), pauseAfter: 1500);
        });

        await scene.StepAsync("pro-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-body").First, 3000);
            await PostAsync(scene, scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Process and Pay\\s*$") }).First, "has been processed");
        });

        await scene.StepAsync("pro-3", async () =>
        {
            await scene.ScrollAsync(0, -2000, 1);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, Badge(scene), 2000);
            await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last);
        });

        await scene.StepAsync("pro-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last, 6000);
        });

        await scene.StepAsync("pro-5", async () =>
        {
            await scene.ScrollAsync(0, -2000, 1);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Badge(scene), 6000);
        });
    }

    // ----- 04: send the pay -----

    private static async Task SendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await scene.OpenAsync(runUrl);
        await WarmAsync(scene, "/Admin/banking/disbursements?Status=Pending", "/Admin/banking/checks?Status=Issued", runUrl);
        await scene.StartCaptureAsync();

        await scene.StepAsync("snd-1", async () =>
        {
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Next: send the pay" }).Last;
            await CenterAsync(scene, card);
            await ShowAsync(scene, card, 5000);
        });

        await scene.StepAsync("snd-2", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Batch the Deposits" }).First);

            foreach (var name in new[] { "Avery Lee", "Jordan Smith", "Riley Chen" })
            {
                await ShowAsync(scene, scene.Page.Locator("#ta-main li.list-group-item").Filter(new() { HasTextString = name }).First, 1600);
            }
        });

        await scene.StepAsync("snd-3", async () =>
        {
            await BackAsync(scene);
            await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Next: send the pay" }).Last);
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Print the Checks" }).First);
            await ShowAsync(scene, scene.Page.Locator("#ta-main li.list-group-item").Filter(new() { HasTextString = "Sam Rivera" }).First, 3500);
        });

        await scene.StepAsync("snd-4", async () =>
        {
            await scene.PauseAsync(2500);
            await BackAsync(scene);
            await scene.PauseAsync(2500);
        });
    }

    // ----- 05: how a statement was paid -----

    private static async Task PaidAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await scene.OpenAsync(runUrl);
        await scene.OpenAsync(await StatementOpen(scene, "Sam Rivera").GetAttributeAsync("href"));
        await scene.OpenAsync(runUrl);
        await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pd-1", async () =>
        {
            await SubmitAsync(scene, StatementOpen(scene, "Sam Rivera"));
            await ShowAsync(scene, Badge(scene), 2000);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Statement" }).First, 2200);
            await ShowAsync(scene, scene.Page.Locator("p").Filter(new() { HasTextString = "Period" }).First, 2200);
        });

        await scene.StepAsync("pd-2", async () =>
        {
            await CenterAsync(scene, PayCard(scene));
            await ShowAsync(scene, PayCard(scene), 6000);
        });
    }

    // ----- 06: reissue a payment -----

    private static async Task ReissueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await scene.OpenAsync(runUrl);
        var sam = await StatementOpen(scene, "Sam Rivera").GetAttributeAsync("href");
        var jordan = await StatementOpen(scene, "Jordan Smith").GetAttributeAsync("href");
        await scene.OpenAsync(jordan);
        await scene.OpenAsync(sam);
        await CenterAsync(scene, PayCard(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("rei-1", async () =>
        {
            await ShowAsync(scene, PayCard(scene), 2200);
            await scene.TypeAsync(PayCard(scene).Locator("input[placeholder*='paid again']").First, "Check lost in the mail", 60);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rei-2", async () =>
        {
            await PostAsync(scene, PayCard(scene).Locator("button").Filter(new() { HasTextString = "Reissue" }).First, "has been reissued");
            await CenterAsync(scene, PayCard(scene));
            await ShowAsync(scene, PayCard(scene), 3500);
        });

        await scene.StepAsync("rei-3", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Pay for" }).First);
            await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last);
            await SubmitAsync(scene, StatementOpen(scene, "Jordan Smith"));
            await CenterAsync(scene, PayCard(scene));
            await ShowAsync(scene, PayCard(scene).Locator("label").Filter(new() { HasTextString = "Pay it by check" }).First, 4000);
        });
    }

    // ----- 07: void a statement -----

    private static async Task VoidAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var runUrl = await RunRow(scene, false).GetAttributeAsync("href");
        await scene.OpenAsync(runUrl);
        var avery = await StatementOpen(scene, "Avery Lee").GetAttributeAsync("href");
        await WarmAsync(scene, avery, "/Admin/banking/disbursements", runUrl);
        await CenterAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Register" }).Last);
        await scene.StartCaptureAsync();

        await scene.StepAsync("void-1", async () =>
        {
            await SubmitAsync(scene, StatementOpen(scene, "Avery Lee"));
            await CenterAsync(scene, VoidCard(scene));
            await ShowAsync(scene, VoidCard(scene), 5000);
        });

        await scene.StepAsync("void-2", async () =>
        {
            await scene.TypeAsync(VoidCard(scene).Locator("input[placeholder*='voided']").First, "Paid at the wrong salary", 60);
            await scene.PauseAsync(500);
            await scene.ClickAsync(VoidCard(scene).Locator("button").Filter(new() { HasTextString = "Void" }).First, pauseAfter: 1800);
            await PostAsync(scene, scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Void\\s*$") }).First, "has been voided");
        });

        await scene.StepAsync("void-3", async () =>
        {
            await scene.ScrollAsync(0, -2000, 1);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Badge(scene), 1800);
            var link = scene.Page.Locator("a").Filter(new() { HasTextString = "Voided by statement" }).First;
            await ShowAsync(scene, link, 1800);
            await SubmitAsync(scene, link);
            await ShowAsync(scene, Badge(scene), 1800);
            await CenterAsync(scene, scene.Page.Locator("table").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("void-4", async () =>
        {
            await ClickMenuAsync(scene, ["Banking"], "Disbursements");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("#ta-main li.list-group-item").Filter(new() { HasTextString = "Avery Lee" }).First, 4500);
        });
    }
}
