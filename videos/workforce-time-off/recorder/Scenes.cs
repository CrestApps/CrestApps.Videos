using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Time Off: Types, Policies and Balances" video, one method per "clip" of storyboard.json. The clips
/// build on each other (the type made in 03-types is used by the policy of 04-policies, whose balances 05-balances reads
/// and 06-adjust changes), so record them in this order, from the snapshot made after the seed.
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
        ("03-types", TypesAsync),
        ("04-policies", PoliciesAsync),
        ("05-balances", BalancesAsync),
        ("06-adjust", AdjustAsync),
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

    // Opens the dashboard, before the capture starts: the menu is closed there.
    private static async Task OpenDashboardAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
    }

    // Clicks the menus (the ones that are closed) and then the item.
    private static async Task GoToAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

        foreach (var menu in menus)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            await scene.ClickAsync(scene.Page.GetByText(menu, new() { Exact = true }).First, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
        await scene.PauseAsync(1200);
    }

    private static Task GoToTimeOffAsync(Scene scene, string item) => GoToAsync(scene, item, "Workforce", "Time Management");

    private static async Task ShowAsync(Scene scene, ILocator locator, int milliseconds = 1800)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator);
        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // The field with its label and hint: the parent of the input.
    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=..");

    private static async Task SetAsync(Scene scene, ILocator field, string value)
    {
        await scene.ClickAsync(field, pauseAfter: 250);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    // Picks an option of a native select by the text it starts with (a headless browser draws no open list).
    private static async Task PickAsync(Scene scene, ILocator select, string startsWith, int pauseAfter = 800)
    {
        var label = await select.EvaluateAsync<string>("(s, t) => [...s.options].find(o => o.text.replace(/\\u00a0/g, ' ').trim().startsWith(t)).text", startsWith);
        await scene.SelectAsync(select, label, pauseAfter);
    }

    // The list of a bootstrap-select, picked by the id of its select.
    private static async Task OpenPickerAsync(Scene scene, string selectId)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 700);
    }

    private static async Task TickAsync(Scene scene, string selectId, string text)
    {
        await scene.ClickAsync(scene.Page.Locator($"div.bootstrap-select:has(button[data-id='{selectId}']) .dropdown-item").Filter(new() { HasTextString = text }).First, pauseAfter: 500);
    }

    private static async Task ClosePickerAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    private static ILocator Row(Scene scene, string name)
        => scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;

    private static async Task ActionsAsync(Scene scene, string name, string action)
    {
        var row = Row(scene, name);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = action }).First, pauseAfter: 1500);
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Save')").First);
        await scene.PauseAsync(1200);
    }

    private static async Task AddAsync(Scene scene, string text)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = text }).First);
        await scene.PauseAsync(1000);
    }

    // The delete confirmation of a list row: shown for a moment and canceled.
    private static async Task ShowDeleteAsync(Scene scene, string name)
    {
        await scene.ClickAsync(Row(scene, name).Locator("button.actions"), pauseAfter: 700);
        await scene.ClickAsync(Row(scene, name).Locator(".dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1200);
        var modal = scene.Page.Locator(".modal.show").First;
        await ShowAsync(scene, modal.Locator(".modal-body"), 3500);
        await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 900);
    }

    private static async Task TypesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Types");
            await ShowAsync(scene, Row(scene, "Vacation"), 2000);
            await AddAsync(scene, "Add Time-Off Type");
            await SetAsync(scene, scene.Page.Locator("#Name"), "Sick time");
            await SetAsync(scene, scene.Page.Locator("#Description"), "When you or someone you care for is unwell.");
            await scene.MoveToAsync(scene.Page.Locator("#Color"));
            await scene.Page.Locator("#Color").EvaluateAsync("e => { e.value = '#ec4899'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); }");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Field(scene, "Enabled"), 1500);
        });

        await scene.StepAsync("type-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Unit"), 1800);
            await SetAsync(scene, scene.Page.Locator("#HoursPerDay"), "8");
            await ShowAsync(scene, Field(scene, "HoursPerDay"), 2200);
        });

        await scene.StepAsync("type-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#PayCode"), "SICK");
            await ShowAsync(scene, Field(scene, "PayCode"), 1800);
            await ShowAsync(scene, Field(scene, "IsPaid"), 2200);
        });

        await scene.StepAsync("type-4", async () =>
        {
            await ShowAsync(scene, Field(scene, "RequiresBalance"), 2200);
            await ShowAsync(scene, Field(scene, "AllowPartialDay"), 2200);
            await ShowAsync(scene, Field(scene, "RequiresReason"), 2200);
        });

        await scene.StepAsync("type-5", async () =>
        {
            var allotments = scene.Page.Locator("#CountsAgainstAllotment");
            await allotments.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(allotments, pauseAfter: 1000);
            await ShowAsync(scene, Field(scene, "CountsAgainstAllotment"), 2200);
            await ShowAsync(scene, Field(scene, "VisibleToWorkers"), 2200);
        });

        await scene.StepAsync("type-6", async () =>
        {
            var stage = scene.Page.Locator("#StageId");
            await stage.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "StageId"), 2600);
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Sick time"), 2200);
        });
    }

    private static async Task PoliciesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pol-1", async () =>
        {
            await GoToTimeOffAsync(scene, "Time-Off Policies");
            await AddAsync(scene, "Add Time-Off Policy");
            await SetAsync(scene, scene.Page.Locator("#Name"), "Vacation");
            await PickAsync(scene, scene.Page.Locator("#TypeId"), "Vacation");
            await ShowAsync(scene, Field(scene, "Enabled"), 1800);
        });

        await scene.StepAsync("pol-2", async () =>
        {
            var method = scene.Page.Locator("#AccrualMethod");
            await method.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "AccrualMethod"), 3000);
            await PickAsync(scene, method, "A set amount each period", 1200);
        });

        await scene.StepAsync("pol-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#Rate"), "8");
            await PickAsync(scene, scene.Page.Locator("#Frequency"), "Monthly", 1000);
            await ShowAsync(scene, Field(scene, "Frequency"), 2200);
        });

        await scene.StepAsync("pol-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#TenureTiers"), "24 = 10");
            await ShowAsync(scene, Field(scene, "TenureTiers"), 1800);
            await SetAsync(scene, scene.Page.Locator("#WaitingPeriodDays"), "30");
            await ShowAsync(scene, Field(scene, "WaitingPeriodDays"), 1800);
        });

        await scene.StepAsync("pol-5", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MaxBalance"), "160");
            await PickAsync(scene, scene.Page.Locator("#ResetMonth"), "January", 800);
            await SetAsync(scene, scene.Page.Locator("#ResetDay"), "1");
            await SetAsync(scene, scene.Page.Locator("#CarryoverMax"), "40");
            await ShowAsync(scene, Field(scene, "NegativeBalanceLimit"), 2200);
        });

        await scene.StepAsync("pol-6", async () =>
        {
            await scene.Page.Locator("button[data-id='TeamIds']").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await OpenPickerAsync(scene, "TeamIds");
            await TickAsync(scene, "TeamIds", "Seattle Depot");
            await ClosePickerAsync(scene);
            await ShowAsync(scene, Field(scene, "TeamIds"), 1800);
            await ShowAsync(scene, Field(scene, "EffectiveFrom"), 2000);
            await SetAsync(scene, scene.Page.Locator("#EffectiveFrom"), DateTime.Today.ToString("yyyy-MM-dd"));
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Vacation"), 2200);
        });

        await scene.StepAsync("pol-7", async () =>
        {
            await ShowDeleteAsync(scene, "Vacation");
            await GoToTimeOffAsync(scene, "Time-Off Types");
            await ShowDeleteAsync(scene, "Sick time");
        });
    }

    private static ILocator Heading(Scene scene, string text)
        => scene.Page.Locator("h1, h2, h3, h4, h5, .card-header, legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task BalancesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bal-1", async () =>
        {
            await GoToAsync(scene, "All Staff", "Staff");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jamie Chen").Locator("a:has-text('Jamie Chen')").First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Work\\s*$") }).First, pauseAfter: 1200);
            var link = scene.Page.Locator("a").Filter(new() { HasTextString = "Their balances, requests and the policies they are on" }).First;
            await ShowAsync(scene, link, 1500);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("bal-2", async () =>
        {
            foreach (var column in new[] { "Policy", "Balance", "Approved, to come", "Waiting", "Available" })
            {
                await scene.HighlightAsync(scene.Page.Locator("table th").Filter(new() { HasTextString = column }).First);
                await scene.PauseAsync(1300);
                await scene.ClearHighlightsAsync();
            }

            await ShowAsync(scene, scene.Page.GetByText("Available is what can still be requested").First, 2500);
        });

        await scene.StepAsync("bal-3", async () =>
        {
            await GoToAsync(scene, "All Staff", "Staff");
            await ActionsAsync(scene, "Jamie Chen", "Time Off");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Requests" }).First, 2200);
            await ShowAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Request Time Off" }).First, 2200);
        });
    }

    private static async Task AdjustAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/staff");
        await scene.PauseAsync(1000);
        await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jamie Chen").Locator("a:has-text('Jamie Chen')").First);
        await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Work\\s*$") }).First, pauseAfter: 800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Their balances, requests and the policies they are on" }).First);
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adj-1", async () =>
        {
            await ShowAsync(scene, Heading(scene, "Change a balance"), 1500);
            await ShowAsync(scene, Field(scene, "adjust-policy"), 1500);
            var kind = scene.Page.Locator("#adjust-kind");
            await ShowAsync(scene, Field(scene, "adjust-kind"), 3500);
            await PickAsync(scene, kind, "Grant with a last day", 1500);
            await ShowAsync(scene, Field(scene, "adjust-expires"), 1500);
            await PickAsync(scene, kind, "Opening balance", 1000);
        });

        await scene.StepAsync("adj-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#adjust-amount"), "40");
            await SetAsync(scene, scene.Page.Locator("#adjust-note"), "Brought over from the old system.");
            await ShowAsync(scene, scene.Page.GetByText("A negative correction takes away").First, 2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Change the Balance" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("adj-3", async () =>
        {
            var ledger = Heading(scene, "Ledger");
            await ledger.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("li.item").First, 3500);
        });

        await scene.StepAsync("adj-4", async () =>
        {
            await scene.Page.Locator("form:has(#assign-policy)").First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("takes their policies from their teams").First, 2000);
            await ShowAsync(scene, scene.Page.Locator("form:has(#assign-policy)").First, 3500);
        });
    }
}
