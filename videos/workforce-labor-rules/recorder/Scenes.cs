using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Workforce Labor Rules" video, one method per "clip" of storyboard.json. The site is the one README.md
/// describes: the team Customer Support, three workers and a draft schedule of next week. Signed in as admin.
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-ruleset", RuleSetAsync),
        ("04-rules", RulesAsync),
        ("05-check", CheckAsync),
        ("06-overrides", OverridesAsync),
        ("07-pay", PayAsync),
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

    private static Task<Scene> NewUserSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, Path.Combine(Root, $"state-{user}.json"), Path.GetDirectoryName(directory), durations);

    // ----- helpers -----

    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator($"#{id}").First.Locator("xpath=ancestor::div[1]");

    private static ILocator CheckRow(Scene scene, string text) => scene.Page.Locator(".form-check").Filter(new() { HasTextString = text }).First;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li, tr").Filter(new() { HasTextString = text }).Last;

    private static ILocator Link(Scene scene, string text) => scene.Page.Locator("a, button").Filter(new() { HasTextString = text }).First;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByText(title, new() { Exact = true }) }).First;

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1800)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    // Clicks and waits for the page that answers, then lets it paint before the next frame is taken.
    private static async Task GoAsync(Scene scene, ILocator button)
    {
        await scene.ClickAndWaitForNavigationAsync(button);
        await scene.PauseAsync(700);
        await scene.NudgeAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(400);
        await scene.NudgeAsync();
    }

    private static async Task SetNumberAsync(Scene scene, string id, string value)
    {
        var box = scene.Page.Locator($"#{id}");
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.PressAsync("Control+A");
        await scene.Page.Keyboard.TypeAsync(value, new() { Delay = 80 });
        await scene.PauseAsync(300);
    }

    // The multi-select of Bootstrap Select that belongs to a field.
    private static ILocator BsToggle(Scene scene, string id) => scene.Page.Locator($".bootstrap-select:has(#{id}) > button").First;

    private static ILocator BsOption(Scene scene, string id, string text)
        => scene.Page.Locator($".bootstrap-select:has(#{id}) a[role=option]").Filter(new() { HasTextString = text }).First;

    private static ILocator Rule(Scene scene, int index) => scene.Page.Locator($"input[name='Rules[{index}].RuleKey']").First.Locator("xpath=ancestor::div[contains(@class,'border')][1]");

    private static ILocator Enforcement(Scene scene, int index) => scene.Page.Locator($"select[name='Rules[{index}].Enforcement']");

    private static async Task AddRuleAsync(Scene scene, string name)
    {
        await scene.SelectAsync(scene.Page.Locator("#AddRuleKey"), name);
        await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Rule" }));
    }

    // ----- 03: create a rule set -----

    private static async Task RuleSetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/labor-rules");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ta-main a").Filter(new() { HasTextString = "Add Rule Set" }).First, 1000);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Add Rule Set" }).First);
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Contoso hourly staff", delay: 60);
            await scene.TypeAsync(scene.Page.Locator("#Jurisdiction"), "California", delay: 70);
            await ShowAsync(scene, scene.Page.GetByText("Optional. The place or law the set follows").First, 1500);
            await ShowAsync(scene, Block(scene, "Enabled"), 1500);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await CenterAsync(scene, BsToggle(scene, "TeamIds"));
            await scene.ClickAsync(BsToggle(scene, "TeamIds"), pauseAfter: 700);
            await scene.ClickAsync(BsOption(scene, "TeamIds", "Customer Support"), pauseAfter: 700);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.ClickAsync(BsToggle(scene, "EmploymentTypes"), pauseAfter: 3500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await scene.ClickAsync(BsToggle(scene, "WorkerIds"), pauseAfter: 2000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await ShowAsync(scene, scene.Page.GetByText("Optional. Workers who follow this set").First, 1500);
        });
    }

    // ----- 04: add the rules -----

    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/labor-rules/edit");
        await scene.Page.Locator("#Name").FillAsync("Contoso hourly staff");
        await scene.Page.Locator("#Jurisdiction").FillAsync("California");
        await BsToggle(scene, "TeamIds").ClickAsync();
        await BsOption(scene, "TeamIds", "Customer Support").ClickAsync();
        await scene.Page.Keyboard.PressAsync("Escape");
        await CenterAsync(scene, scene.Page.Locator("#AddRuleKey"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("rules-1", async () =>
        {
            await AddRuleAsync(scene, "Most hours a week");
            await CenterAsync(scene, Rule(scene, 0));
            await ShowAsync(scene, scene.Page.GetByText("A rule that warns shows the problem").First, 2000);
            await ShowAsync(scene, Rule(scene, 0), 2500);
        });

        await scene.StepAsync("rules-2", async () =>
        {
            await AddRuleAsync(scene, "Rest between shifts");
            await scene.SelectAsync(Enforcement(scene, 1), "Block");
            await AddRuleAsync(scene, "Most hours a day");
            await CenterAsync(scene, Rule(scene, 2));
            await scene.SelectAsync(Enforcement(scene, 2), "Needs an override");
            await ShowAsync(scene, Enforcement(scene, 2), 800);
        });

        await scene.StepAsync("rules-3", async () =>
        {
            var list = scene.Page.Locator("#AddRuleKey");
            await CenterAsync(scene, list);
            await list.EvaluateAsync("e => { e.size = 15; }");
            await scene.PauseAsync(600);
            await scene.NudgeAsync();
            await ShowAsync(scene, list, 5000);
        });

        await scene.StepAsync("rules-3b", async () =>
        {
            await scene.PauseAsync(4500);
            await scene.Page.Locator("#AddRuleKey").EvaluateAsync("e => { e.size = 1; }");
            await scene.PauseAsync(400);
            await CenterAsync(scene, Rule(scene, 1));
            await ShowAsync(scene, scene.Page.GetByText("A worker may not be paid for more than a number of hours").First, 2200);
        });

        await scene.StepAsync("rules-4", async () =>
        {
            await AddRuleAsync(scene, "Predictability pay");
            await CenterAsync(scene, Rule(scene, 3));
            await ShowAsync(scene, Rule(scene, 3).GetByText("Records only").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("#rule-3-NoticeDays"), 1500);
            await GoAsync(scene, SaveButton(scene));
        });
    }

    // ----- 05: check a schedule -----

    private static ILocator BrokenCard(Scene scene) => scene.Page.GetByText("labor rules broken").First.Locator("xpath=ancestor::div[2]");

    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/schedules");
        await scene.StartCaptureAsync();

        await scene.StepAsync("check-1", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Plan" }).First, 1000);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Plan" }).First);
            await ShowAsync(scene, BrokenCard(scene), 3000);
        });

        await scene.StepAsync("check-2", async () =>
        {
            foreach (var badge in new[] { "Blocks", "Needs an override", "Warning" })
            {
                await ShowAsync(scene, scene.Page.GetByText(badge, new() { Exact = true }).First, 1400);
            }

            await ShowAsync(scene, scene.Page.GetByText("Change the shifts that break a rule that blocks").First, 2000);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Auto-Schedule" }).First.Locator("xpath=ancestor::div[2]"), 1800);
        });

        await scene.StepAsync("check-3", async () =>
        {
            await GoAsync(scene, scene.Page.Locator("a[href*='schedules/shift']").Filter(new() { HasTextString = "06:00" }).First);
            await scene.Page.Locator("#Start").FillAsync("08:00");
            await scene.Page.Locator("#End").FillAsync("16:00");
            await ShowAsync(scene, Block(scene, "Start"), 1000);
            await GoAsync(scene, SaveButton(scene));
        });

        await scene.StepAsync("check-4", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[name='overrideReason']"), "Month-end close, agreed with Jamie", delay: 45);
            await scene.PauseAsync(500);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish With an Override" }));
        });

        await scene.StepAsync("check-5", async () =>
        {
            await ShowAsync(scene, BrokenCard(scene), 3500);
            await ShowAsync(scene, scene.Page.GetByText("Published, version 1").First, 2500);
        });
    }

    // ----- 06: rule overrides -----

    private static async Task OverridesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/rule-overrides");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ovr-1", async () =>
        {
            await scene.NudgeAsync();
            foreach (var text in new[] { "Most hours a day", "would work 11 hours", "Month-end close, agreed with Jamie", "admin", "Contoso hourly staff" })
            {
                await ShowAsync(scene, scene.Page.Locator("#ta-main").GetByText(text).First, 1500);
            }

            var schedule = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Schedule" }).First;
            await ShowAsync(scene, schedule, 1000);
            await GoAsync(scene, schedule);
        });
    }

    // ----- 07: predictability pay -----

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/schedules");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Plan" }).First);
            await GoAsync(scene, scene.Page.Locator("a[href*='schedules/shift']").Filter(new() { HasTextString = "12:00" }).First);
            var reason = scene.Page.Locator("#published-reason");
            await CenterAsync(scene, reason);
            await ShowAsync(scene, scene.Page.GetByText("Saving above changes the draft").First, 3000);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#published-reason"), "Evening callbacks moved to Wednesday", delay: 40);
            await scene.Page.Locator("#published-start").FillAsync("13:00");
            await scene.Page.Locator("input[name='end']").FillAsync("21:00");
            await ShowAsync(scene, Block(scene, "published-start"), 800);
            await ShowAsync(scene, scene.Page.Locator("#published-worker-asked").Locator("xpath=ancestor::div[1]"), 1500);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Change the Hours Now" }));
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.NavigateAsync("/Admin/workforce/predictability-pay");
            await scene.PauseAsync(700);
            await scene.NudgeAsync();
            foreach (var text in new[] { "Priya Patel", "Shift moved", "1 hour", "notice", "To decide" })
            {
                await ShowAsync(scene, scene.Page.Locator("#ta-main").GetByText(text).First, 1400);
            }
        });

        await scene.StepAsync("pay-4", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve" }).First, 1300);
            await ShowAsync(scene, scene.Page.Locator("input[name='reason']").First, 1300);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Waive" }).First, 1300);
            await GoAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve" }).First);
            var status = scene.Page.Locator(".bootstrap-select:has(select[name='status'])");
            await scene.ClickAsync(status.Locator("> button"), pauseAfter: 800);
            await GoAsync(scene, status.Locator("a[role=option]").Filter(new() { HasTextString = "Approved" }).First);
        });
    }
}
