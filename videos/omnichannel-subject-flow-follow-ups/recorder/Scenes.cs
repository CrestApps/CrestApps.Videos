using System.Diagnostics;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Subject Flows: Who Works the Follow-Up, the Dialer or an Agent" video, one method per "clip" of storyboard.json. They run
/// on the Contoso site described in README.md (the subject Tune-Up Call with a Finish action on Not Interested, three
/// dispositions, the dialer profile Spring power dialer, the Sales team and Marcus Hill's open activity). admin is the
/// only user who signs in on camera. 03 to 05 are one take of the Add Action page for Try Again, saved at the end of 05.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-open", OpenAsync),
        ("04-dial", DialAsync),
        ("05-assign", AssignAsync),
        ("06-result", ResultAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator Box(Scene scene, string id) => scene.Page.Locator("#SubjectAction_" + id);

    // The block of a field: its label, the control and the hint.
    private static ILocator FieldOf(Scene scene, string id)
        => Box(scene, id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator HintOf(Scene scene, string id) => FieldOf(scene, id).Locator(".hint").First;

    private static ILocator ListMenu(Scene scene) => scene.Page.Locator("div.dropdown-menu.show").Filter(new() { Visible = true }).First;

    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 220)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 8; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null || (box.Y >= 120 && box.Y + Math.Min(box.Height, 200) <= height - 140))
            {
                return;
            }

            var before = await scene.Page.EvaluateAsync<double>("() => window.scrollY");
            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
            var after = await scene.Page.EvaluateAsync<double>("() => window.scrollY");

            if (Math.Abs(after - before) < 1)
            {
                return;
            }
        }
    }

    private static async Task OpenFormAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/messaging/routing-rules/create");
        await scene.Page.WaitForSelectorAsync("#MessagingRoutingRule_DisplayText", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
    }

    // What 03 and 05 entered, put in without the camera.
    private static async Task FillQuietlyAsync(Scene scene, bool scope)
    {
        await Box(scene, "DisplayText").FillAsync("Lead replies to sales");
        await Box(scene, "Description").FillAsync("Texts to the Sales line go to the sales team");
        await Box(scene, "Order").FillAsync("10");

        if (scope)
        {
            await Box(scene, "ServiceAddresses").EvaluateAsync("select => { [...select.options].forEach(o => o.selected = o.text.startsWith('Sales line')); select.dispatchEvent(new Event('change', { bubbles: true })); }");
        }
    }

    private static async Task CloseListAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(600);
    }

    // Opens the menu groups that hide a link, as a person would, then clicks the link.
    private static async Task GoToMenuAsync(Scene scene, string href)
    {
        var link = Menu(scene, href);

        var management = scene.Page.Locator("#left-nav button.interaction-center-management").First;

        if (!await link.IsVisibleAsync() && !await management.IsVisibleAsync())
        {
            var group = scene.Page.Locator("#left-nav button.nav-group-label").Filter(new() { HasTextString = "Interaction Center" }).First;
            await scene.ClickAsync(group, pauseAfter: 700);
        }

        if (!await link.IsVisibleAsync())
        {
            await scene.ClickAsync(management, pauseAfter: 700);
        }

        await scene.ClickAndWaitForNavigationAsync(link);
    }

    private const string AddActionUrl = "/Admin/omnichannel/subject-flows/TuneUpCall/actions/create/TryAgain";

    // A native list, drawn open as a list box for the capture (a headless browser draws no open native list): each entry
    // is marked in turn with its caption, and the list goes back to what it was.
    private static async Task WalkSelectAsync(Scene scene, string id, params (int Index, string Caption, int Hold)[] entries)
    {
        var box = Box(scene, id);
        await ScrollToAsync(scene, box, 260);
        await scene.MoveToAsync(box);
        var original = await box.EvaluateAsync<int>("s => s.selectedIndex");
        await box.EvaluateAsync("s => { s.size = s.options.length + s.querySelectorAll('optgroup').length; }");
        await scene.PauseAsync(600);

        foreach (var (index, caption, hold) in entries)
        {
            await box.EvaluateAsync("(s, i) => { s.selectedIndex = i; }", index);
            await ShowAsync(scene, box, caption, hold);
        }

        await box.EvaluateAsync("(s, i) => { s.selectedIndex = i; s.removeAttribute('size'); }", original);
        await scene.PauseAsync(500);
    }

    // What 03 entered, put in without the camera, so a clip can start on the follow-up settings.
    private static async Task OpenFormQuietlyAsync(Scene scene)
    {
        await scene.OpenAsync(AddActionUrl);
        await scene.Page.WaitForSelectorAsync("#SubjectAction_DispositionId", new() { Timeout = 30000 });
        await Box(scene, "DispositionId").SelectOptionAsync(new SelectOptionValue { Label = "Call Back" });
        await Box(scene, "MaxAttempt").FillAsync("3");
        await Box(scene, "DefaultScheduleHours").FillAsync("24");
        await scene.PauseAsync(800);
    }

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.nav-group-label").Filter(new() { HasTextString = "Interaction Center" }).First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.interaction-center-management").First, pauseAfter: 700);
            await ShowAsync(scene, Menu(scene, "/Admin/omnichannel/subject-flows"), "Interaction Center > Management > Subject Flows", 1800);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/omnichannel/subject-flows"));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Tune-Up Call").Locator("a").Filter(new() { HasTextString = "Manage Flow" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Link(scene, "Add Action"), pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/actions/create/TryAgain']").First);
            await scene.Page.WaitForSelectorAsync("#SubjectAction_DispositionId", new() { Timeout = 30000 });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await scene.SelectAsync(Box(scene, "DispositionId"), "Call Back", 900);
            await scene.ClickAsync(Box(scene, "MaxAttempt"), pauseAfter: 200);
            await scene.TypeAsync(Box(scene, "MaxAttempt"), "3");
            await ShowAsync(scene, FieldOf(scene, "MaxAttempt"), "Maximum attempts", 1400);
            await ShowAsync(scene, FieldOf(scene, "UrgencyLevel"), "Urgency level", 1400);
            await scene.ClickAsync(Box(scene, "DefaultScheduleHours"), pauseAfter: 200);
            await scene.TypeAsync(Box(scene, "DefaultScheduleHours"), "24");
            await ShowAsync(scene, FieldOf(scene, "DefaultScheduleHours"), "Default schedule hours", 1400);
            await ScrollToAsync(scene, Box(scene, "DialWith"), 300);
            await ShowAsync(scene, FieldOf(scene, "CampaignId"), "Campaign", 1200);
            await ShowAsync(scene, FieldOf(scene, "DialWith"), "Dial with", 1200);
            await ShowAsync(scene, FieldOf(scene, "AssignTo"), "Assign to", 1500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task DialAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenFormQuietlyAsync(scene);
        await ScrollToAsync(scene, Box(scene, "CampaignId"), 220);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dial-1", async () =>
        {
            await WalkSelectAsync(scene, "CampaignId", (0, "Keep its campaign", 1800), (1, "Spring Tune-Up", 1400), (0, "Keep its campaign", 800));
            await ShowAsync(scene, HintOf(scene, "CampaignId"), "A dialer queues it on this campaign's dialer queue", 3200);
        });

        await scene.StepAsync("dial-2", async () =>
        {
            await ScrollToAsync(scene, Box(scene, "DialWith"), 260);
            await WalkSelectAsync(scene, "DialWith", (0, "Same as before", 3200));
        });

        await scene.StepAsync("dial-3", async () =>
        {
            await scene.SelectAsync(Box(scene, "DialWith"), "Manual: an agent works it", 900);
            await ShowAsync(scene, FieldOf(scene, "DialWith"), "The dialer never calls it", 3000);
        });

        await scene.StepAsync("dial-4", async () =>
        {
            await scene.SelectAsync(Box(scene, "DialWith"), "Spring power dialer", 1200);
            await ShowAsync(scene, FieldOf(scene, "DialWith"), "A dialer profile: Assign to is hidden", 3200);
            await scene.SelectAsync(Box(scene, "DialWith"), "Manual: an agent works it", 1200);
            await ShowAsync(scene, FieldOf(scene, "AssignTo"), "Assign to is back", 2200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task AssignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenFormQuietlyAsync(scene);
        await Box(scene, "DialWith").SelectOptionAsync(new SelectOptionValue { Label = "Manual: an agent works it" });
        await ScrollToAsync(scene, Box(scene, "AssignTo"), 260);
        await scene.StartCaptureAsync();

        await scene.StepAsync("as-1", async () =>
        {
            await WalkSelectAsync(scene, "AssignTo", (0, "The user who completed the activity", 3600));
        });

        await scene.StepAsync("as-2", async () =>
        {
            await scene.SelectAsync(Box(scene, "AssignTo"), "The agent the dialer called for", 900);
            await ShowAsync(scene, HintOf(scene, "AssignTo"), "The agent a dialer call was placed for", 4200);
        });

        await scene.StepAsync("as-3", async () =>
        {
            await scene.SelectAsync(Box(scene, "AssignTo"), "A specific user", 900);
            var picker = scene.Page.Locator("button[data-id='SubjectAction_NormalizedUserName_Selector']");
            await ScrollToAsync(scene, picker, 300);
            await scene.ClickAsync(picker, pauseAfter: 900);
            await scene.TypeAsync(ListMenu(scene).GetByPlaceholder("Search users"), "jamie");
            await scene.PauseAsync(1000);
            await scene.ClickAsync(ListMenu(scene).Locator("a.dropdown-item", new() { HasTextString = "Jamie Chen" }).First, pauseAfter: 1300);
            await CloseListAsync(scene);
        });

        await scene.StepAsync("as-4", async () =>
        {
            await scene.SelectAsync(Box(scene, "AssignTo"), "A pool of agents", 1000);
            await WalkSelectAsync(scene, "PoolSource", (0, "Members of a team", 1300), (1, "Users in roles", 1300), (2, "Specific users", 1300), (0, "Members of a team", 600));
            await WalkSelectAsync(scene, "PoolStrategy", (0, "Round robin", 1800), (1, "Fewest open activities", 1800), (0, "Round robin", 600));
        });

        await scene.StepAsync("as-5", async () =>
        {
            await scene.SelectAsync(Box(scene, "PoolTeamId"), "Sales team", 1000);
            await ShowAsync(scene, HintOf(scene, "PoolStrategy"), "Nobody to pick: any agent can take it", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
            await scene.PauseAsync(2800);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ResultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("see-1", async () =>
        {
            await GoToMenuAsync(scene, "/Admin/omnichannel/activities");
            await scene.Page.WaitForSelectorAsync("a[href*='/activities/complete/']", new() { Timeout = 30000 });
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/activities/complete/']").Filter(new() { HasTextString = "Complete" }).First);
            await scene.Page.WaitForSelectorAsync("#OmnichannelActivity_DispositionId", new() { Timeout = 30000 });
            await scene.PauseAsync(900);
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivity_DispositionId"), "Call Back", 1800);
            await ScrollToAsync(scene, scene.Page.Locator("#OmnichannelActivity_DispositionId"), 300);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Last);
            await scene.PauseAsync(1800);
            await GoToMenuAsync(scene, "/Admin/omnichannel/manage-activities");
            await scene.Page.WaitForSelectorAsync("text=2nd attempt", new() { Timeout = 30000 });
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Row(scene, "2nd attempt"), "The next attempt belongs to Priya Patel", 3600);
        });

        await scene.StepAsync("see-2", async () =>
        {
            await GoToMenuAsync(scene, "/Admin/omnichannel/subject-flows");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Tune-Up Call").Locator("a").Filter(new() { HasTextString = "Manage Flow" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(Link(scene, "Add Action"), pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/actions/create/NewActivity']").First);
            await scene.Page.WaitForSelectorAsync("#SubjectAction_DispositionId", new() { Timeout = 30000 });
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, Box(scene, "DialWith"), 300);
            await ShowAsync(scene, FieldOf(scene, "CampaignId"), "Campaign", 1400);
            await ShowAsync(scene, FieldOf(scene, "DialWith"), "Dial with", 1400);
            await ShowAsync(scene, FieldOf(scene, "AssignTo"), "Assign to", 1600);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
        });

        await scene.ClearHighlightsAsync();
    }
}
