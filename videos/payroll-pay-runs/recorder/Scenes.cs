using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll Pay Runs" video, one method per "clip" of storyboard.json. The site is the one README.md describes:
/// a fresh Contoso site; 03-sample runs the Payroll sample recipe on camera. Signed in as admin.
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
        ("03-sample", SampleAsync),
        ("04-add", AddAsync),
        ("05-page", PageAsync),
        ("06-inputs", InputsAsync),
        ("07-bonus", BonusAsync),
        ("08-list", ListAsync),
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

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator($"#{id}");

    // The block (label, control and hint) of a field of the form.
    private static ILocator Block(Scene scene, string id) => scene.Page.Locator($"#{id}").First.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    // ----- 03: try it with the sample -----

    private static async Task SampleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Recipes", "/Admin/staff", "/Admin/payroll/company");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("smp-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Recipes");
            await scene.TypeAsync(scene.Page.Locator("#search-box, input[type=search]").First, "Payroll sample", 30);
            await scene.PauseAsync(500);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Payroll sample" }).First;
            await ShowAsync(scene, row, 700);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-PayrollSample"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("has been run successfully").First.WaitForAsync(new() { Timeout = 240000 }), 200);
            await scene.PauseAsync(400);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("smp-2", async () =>
        {
            await ClickMenuAsync(scene, ["Staff"], "All Staff");

            foreach (var name in new[] { "Avery Lee", "Jordan Smith", "Riley Chen", "Sam Rivera" })
            {
                await ShowAsync(scene, scene.Page.Locator("#ta-main .list-group-item, #ta-main li").Filter(new() { HasTextString = name }).Last, 650);
            }

            await ClickMenuAsync(scene, ["Payroll", "Management"], "Company");
            await scene.PauseAsync(3000);
        });
    }

    // ----- 04: add a pay run -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/payroll/pay-runs", "/Admin/payroll/pay-runs/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await ClickMenuAsync(scene, ["Payroll"], "Pay Runs");
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Pay Run" }).First);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await ShowAsync(scene, Block(scene, "PayRun_Title"), 2500);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await scene.SelectAsync(Field(scene, "PayRun_PayScheduleId"), "Every two weeks", 700);
            await ShowAsync(scene, Block(scene, "PayRun_PayScheduleId"), 2000);
        });

        await scene.StepAsync("add-4", async () =>
        {
            var all = Field(scene, "PayRun_Paid-schedule");
            var some = Field(scene, "PayRun_Paid-people");
            await ShowAsync(scene, all.Locator("xpath=ancestor::*[contains(@class,'form-check')][1]"), 1800);
            await scene.ClickAsync(some, pauseAfter: 1500);
            await scene.ClickAsync(all, pauseAfter: 700);
        });

        await scene.StepAsync("add-5", async () =>
        {
            await ShowOptionsAsync(scene, "PayRun_Type", 6);
            await scene.PauseAsync(2500);
            await HideOptionsAsync(scene, "PayRun_Type");
            await ShowOptionsAsync(scene, "PayRun_SupplementalMethod", 2);
            await scene.PauseAsync(2500);
            await HideOptionsAsync(scene, "PayRun_SupplementalMethod");
        });

        await scene.StepAsync("add-6", async () =>
        {
            await ShowAsync(scene, Block(scene, "PayRun_PeriodStart"), 2200);
            await ShowAsync(scene, Field(scene, "PayRun_PayDate").Locator("xpath=ancestor::div[contains(@class,'ocat-end')][1]"), 1500);
            await SubmitAsync(scene, scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextString = "Add" }).Last);
        });
    }

    // A native list is not captured while it is open: show its options as a list box instead.
    private static async Task ShowOptionsAsync(Scene scene, string id, int size)
    {
        await scene.MoveToAsync(Field(scene, id));
        await Field(scene, id).EvaluateAsync($"e => {{ e.size = {size}; }}");
        await scene.PauseAsync(500);
    }

    private static async Task HideOptionsAsync(Scene scene, string id)
    {
        await Field(scene, id).EvaluateAsync("e => { e.removeAttribute('size'); }");
        await scene.PauseAsync(300);
    }

    private static async Task<string> FirstRunUrlAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        var link = scene.Page.Locator("a[href*='/Admin/payroll/pay-runs/']").Filter(new() { HasTextString = "Open" }).First;
        return await link.GetAttributeAsync("href");
    }

    // ----- 05: the run's page -----

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var url = await FirstRunUrlAsync(scene);
        await scene.OpenAsync(url);
        await scene.StartCaptureAsync();

        await scene.StepAsync("page-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("won't ask again").First, 2500);
            await scene.TypeAsync(Field(scene, "Password"), Password, 90);
            await scene.PauseAsync(400);
            await SubmitAsync(scene, scene.Page.Locator("button:has-text('Confirm')").First);
        });

        await scene.StepAsync("page-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ta-main .card").First, 3500);
            await scene.ScrollAsync(0, 400, 20);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("#ta-main .card").Filter(new() { HasTextString = "No statement yet" }).Last, 2500);
        });
    }

    // ----- 06: enter hours and amounts -----

    private static async Task AddInputAsync(Scene scene, string person, string code, string hours, string amount, string note)
    {
        await scene.SelectAsync(Field(scene, "NewInput_StaffMemberId"), person, 400);
        await scene.SelectAsync(Field(scene, "NewInput_PayCodeId"), code, 400);

        if (hours is not null)
        {
            await scene.TypeAsync(Field(scene, "NewInput_Hours"), hours, 90);
        }

        if (amount is not null)
        {
            await scene.TypeAsync(Field(scene, "NewInput_Amount"), amount, 90);
        }

        if (note is not null)
        {
            await scene.TypeAsync(Field(scene, "NewInput_Note"), note, 40);
        }

        var before = await scene.Page.Locator("#ta-main").Locator("text=Typed on the pay run").CountAsync();
        await scene.ClickAsync(scene.Page.Locator("#ta-main button[type=submit]").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("n => (document.querySelector('#ta-main')?.innerText.match(/Typed on the pay run/g) || []).length > n", before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
        await scene.NudgeAsync();
    }

    private static async Task InputsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync(await FirstRunUrlAsync(scene));
        await scene.ScrollAsync(0, 250, 1);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inp-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Hours and amounts for this run only").First, 3500);
        });

        await scene.StepAsync("inp-2", async () =>
        {
            await AddInputAsync(scene, "Jordan Smith", "REG · Regular", "80", null, null);
        });

        await scene.StepAsync("inp-3", async () =>
        {
            await AddInputAsync(scene, "Jordan Smith", "OT · Overtime", "4", null, null);
            await AddInputAsync(scene, "Riley Chen", "BONUS · Bonus", null, "500", "Q4 sales target");
        });

        await scene.StepAsync("inp-4", async () =>
        {
            var card = scene.Page.Locator("#ta-main .card").Filter(new() { HasTextString = "Inputs of this run" }).First;
            await ShowAsync(scene, card.GetByText("Typed on the pay run").First, 1200);
            await scene.MoveToAsync(card.GetByRole(AriaRole.Button, new() { Name = "Remove" }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("inp-5", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Save pay inputs").First, 2200);
            var line = scene.Page.Locator("summary").Filter(new() { HasTextString = "A take-home amount" }).First;
            await scene.ClickAsync(line, pauseAfter: 2500);
            await scene.ClickAsync(line, pauseAfter: 600);
        });
    }

    // ----- 07: a bonus run -----

    private static async Task BonusAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await WarmAsync(scene, "/Admin/payroll/pay-runs/create");
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bon-1", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "Add Pay Run" }).First);
            await scene.TypeAsync(Field(scene, "PayRun_Title"), "Quarterly bonus", 60);
            await scene.SelectAsync(Field(scene, "PayRun_PayScheduleId"), "Every two weeks", 700);
        });

        await scene.StepAsync("bon-2", async () =>
        {
            await scene.SelectAsync(Field(scene, "PayRun_Type"), "Supplemental (bonuses and commissions: inputs only)", 800);
            await scene.SelectAsync(Field(scene, "PayRun_SupplementalMethod"), "At each tax's flat supplemental rate", 800);
        });

        await scene.StepAsync("bon-3", async () =>
        {
            await ShowOptionsAsync(scene, "PayRun_Type", 6);
            await scene.PauseAsync(3000);
            await HideOptionsAsync(scene, "PayRun_Type");
            await SubmitAsync(scene, scene.Page.Locator("main button[type=submit]").Filter(new() { HasTextString = "Add" }).Last);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 08: find a run -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").First, 2200);
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").Nth(1), 2200);
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "bonus", 90);
            await scene.PauseAsync(2000);
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(600);
            var regular = scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "Every two weeks" }).Filter(new() { HasNotTextString = "Quarterly" }).First;
            await SubmitAsync(scene, regular.Locator("a").Filter(new() { HasTextString = "Open" }).First);
        });
    }
}
