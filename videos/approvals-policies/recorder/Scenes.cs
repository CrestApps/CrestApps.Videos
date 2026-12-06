using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Approvals: Policies and Stages video, one method per "clip" of storyboard.json. They start from the
/// Contoso site after the video Approvals: Deciding Requests (README.md). The policy Large pay run approval is made in one
/// take across 04-add, 05-stages and 06-rules: each clip fills what the one before it did, off the camera, and goes on.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-add", AddAsync),
        ("05-stages", StagesAsync),
        ("06-rules", RulesAsync),
        ("07-two-stages", TwoStagesAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs priya and marcus in and keeps their sessions in state-<user>.json (the recorder's `prepare`).
    public static async Task PrepareAsync(IBrowser browser)
    {
        foreach (var user in new[] { "priya", "marcus" })
        {
            var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);
            await page.GotoAsync(BaseUrl + "/Login");
            await page.Locator("#LoginForm_UserName").FillAsync(user);
            await page.Locator("#LoginForm_Password").FillAsync(Password);
            await page.Locator("#LoginForm_Password").PressAsync("Enter");
            await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
            await context.StorageStateAsync(new() { Path = State(user) });
            await context.CloseAsync();
        }
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchUserAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    // Off camera: opens a pay run, which asks for the password once (and for 10 minutes), and confirms it.
    private static async Task ConfirmPasswordAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/pay-runs");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextRegex = new Regex(@"^\s*Open\s*$") }).First);

        if (scene.Page.Url.Contains("confirm-password", StringComparison.OrdinalIgnoreCase))
        {
            await scene.Page.Locator("#Password").FillAsync(Password);
            await scene.Page.Locator("#Password").PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).Last;

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Badge(Scene scene, string text)
        => scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // The block of a field: its label and hint, found by the label's text.
    private static ILocator Labeled(Scene scene, string label)
        => scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(label)}\s*$") }).First.Locator("xpath=..");

    private static ILocator Stage(Scene scene, int index) => scene.Page.Locator("[data-approval-stage]").Nth(index);

    private static ILocator Rule(Scene scene, int stage, int index) => Stage(scene, stage).Locator("[data-approver-rule]").Nth(index);

    private static ILocator Kind(Scene scene, int stage, int index) => Rule(scene, stage, index).Locator("select[data-approver-rule-kind]");

    private static ILocator RoleSelect(Scene scene, int stage, int index) => Rule(scene, stage, index).Locator("select[name$='[Role]']");

    // The picker that is on screen in a rule: a permission or a user.
    private static ILocator Picker(Scene scene, int stage, int index) => Rule(scene, stage, index).Locator("button.dropdown-toggle:visible").First;

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    private static async Task ScrollToShowAsync(Scene scene, ILocator target, string caption, int hold, double margin = 140)
    {
        await ScrollToAsync(scene, target, margin);
        await ShowAsync(scene, target, caption, hold);
    }

    // Picks a user or a permission in the searchable list that is open.
    private static async Task ChooseFromListAsync(Scene scene, string search, string item)
    {
        var box = scene.Page.Locator(".dropdown-menu.show input[type=search]:visible").First;
        await scene.TypeAsync(box, search, delay: 70);
        await scene.PauseAsync(500);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a:visible").Filter(new() { HasTextString = item }).First, pauseAfter: 700);
    }

    // What 04-add shows, filled with no camera, so a later clip can start where the one before it stopped.
    private static async Task FillPolicyFormAsync(Scene scene, bool stage)
    {
        await scene.OpenAsync("/Admin/approvals/policies/create?type=PayRun");
        await scene.Page.Locator("#ApprovalPolicy_Title").FillAsync("Large pay run approval");
        await scene.Page.Locator("#ApprovalPolicy_Name").FillAsync("LargePayRunApproval");
        await scene.Page.Locator("#ApprovalPolicy_Description").FillAsync("Two approvers for runs of 50,000 or more.");
        await scene.Page.Locator("#ApprovalPolicy_MinimumAmount").FillAsync("50000");
        await scene.Page.Locator("#ApprovalPolicy_AccessScope").SelectOptionAsync(new SelectOptionValue { Label = "Contoso" });

        if (stage)
        {
            await scene.Page.Locator("#ApprovalPolicy_Stages_0_Title").FillAsync("Payroll approver");
            await Kind(scene, 0, 0).SelectOptionAsync("Role");
            await RoleSelect(scene, 0, 0).SelectOptionAsync("Payroll approver");
            await scene.Page.Locator("#ApprovalPolicy_Stages_0_RequiredApprovals").FillAsync("2");
        }
    }

    // ----- 03-list -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuPathAsync(scene, ["Approvals"], "/Admin/approvals/policies");
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Pay run approval"), null, 2200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowAsync(scene, Badge(scene, "Pay run"), null, 900);
            await scene.MoveToAsync(Badge(scene, "1 approval"));
            await scene.PauseAsync(1600);
            await ShowAsync(scene, Badge(scene, "Due in 48 hours"), null, 1200);
        });
    }

    // ----- 04-add -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/approvals/policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Approval Policy\s*$") }).First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .card").First, null, 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First);
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await ShowAsync(scene, Labeled(scene, "Approval type"), null, 1200);
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_Title"), "Large pay run approval");
            await scene.Page.Locator("#ApprovalPolicy_Name").FillAsync(string.Empty);
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_Name"), "LargePayRunApproval");
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_Description"), "Two approvers for runs of 50,000 or more.", delay: 35);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "When It Is Used"), 180);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Choose this policy for requests that name none" }).First.Locator("xpath=.."), null, 2600);
            await ShowAsync(scene, scene.Page.Locator("#ApprovalPolicy_Order"), null, 2200);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Conditions"), 160);
            await scene.Page.Locator("#ApprovalPolicy_MinimumAmount").FillAsync(string.Empty);
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_MinimumAmount"), "50000");
            await ShowAsync(scene, Labeled(scene, "Amount"), null, 1800);
            await scene.SelectAsync(scene.Page.Locator("#ApprovalPolicy_AccessScope"), "Contoso", pauseAfter: 1400);
            await ShowAsync(scene, Labeled(scene, "Scope"), null, 1600);
        });
    }

    // ----- 05-stages -----

    private static async Task StagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await FillPolicyFormAsync(scene, stage: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stage-1", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Stages"), 150);
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_Stages_0_Title"), "Payroll approver");
            await scene.MoveToAsync(Kind(scene, 0, 0));

            foreach (var option in new[] { "Permission", "Role", "Users", "Manager", "Staff" })
            {
                await Kind(scene, 0, 0).SelectOptionAsync(option);
                await scene.PauseAsync(900);
            }

            await Kind(scene, 0, 0).SelectOptionAsync(string.Empty);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("stage-2", async () =>
        {
            await scene.SelectAsync(Kind(scene, 0, 0), "Role", pauseAfter: 900);
            await scene.SelectAsync(RoleSelect(scene, 0, 0), "Payroll approver", pauseAfter: 1400);
            await ShowAsync(scene, Rule(scene, 0, 0), null, 1500);
        });

        await scene.StepAsync("stage-3", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add a Rule" }).First, pauseAfter: 900);
            await scene.SelectAsync(Kind(scene, 0, 1), "Permission", pauseAfter: 900);
            await scene.ClickAsync(Picker(scene, 0, 1), pauseAfter: 700);
            await ChooseFromListAsync(scene, "approve pay", "Approve pay runs");
            await ShowAsync(scene, Stage(scene, 0), null, 1500);
        });

        await scene.StepAsync("stage-4", async () =>
        {
            await scene.SelectAsync(Kind(scene, 0, 1), "Users", pauseAfter: 900);
            await scene.ClickAsync(Picker(scene, 0, 1), pauseAfter: 1600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.SelectAsync(Kind(scene, 0, 1), "Manager", pauseAfter: 900);
            await ShowAsync(scene, Rule(scene, 0, 1), null, 2200);
            await scene.ClickAsync(Rule(scene, 0, 1).Locator(".btn-outline-danger"), pauseAfter: 1000);
        });

        await scene.StepAsync("stage-5", async () =>
        {
            var field = scene.Page.Locator("#ApprovalPolicy_Stages_0_RequiredApprovals");
            await ScrollToAsync(scene, field, 300);
            await field.FillAsync(string.Empty);
            await scene.TypeAsync(field, "2");
            await ShowAsync(scene, Labeled(scene, "Approvals needed"), null, 2800);
        });

        await scene.StepAsync("stage-6", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add a Stage" }).First, pauseAfter: 1000);
            await ShowAsync(scene, Stage(scene, 1), null, 2400);
            await scene.ClickAsync(Stage(scene, 1).Locator("[data-approval-stage-remove]"), pauseAfter: 1000);
        });
    }

    // ----- 06-rules -----

    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await FillPolicyFormAsync(scene, stage: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rules-1", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Built-in Rules"), 160);
            await scene.TypeAsync(scene.Page.Locator("#ApprovalPolicy_DueAfterHours"), "24");
            await ShowAsync(scene, Labeled(scene, "Due after (hours)"), null, 2400);
        });

        await scene.StepAsync("rules-2", async () =>
        {
            foreach (var id in new[] { "ApprovalPolicy_AllowRequesterToApprove", "ApprovalPolicy_AllowSubjectToDecide", "ApprovalPolicy_AllowSamePersonAcrossStages" })
            {
                await ShowAsync(scene, scene.Page.Locator($"#{id}").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"), null, 2400);
            }
        });

        await scene.StepAsync("rules-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Large pay run approval"), null, 2800);
        });
    }

    // ----- 07-two-stages -----

    private static async Task TwoStagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await ConfirmPasswordAsync(scene);
        await scene.OpenAsync("/Admin/approvals/policies");
        await scene.StartCaptureAsync();

        await scene.StepAsync("two-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Pay run approval", "Edit"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, CardOf(scene, "Stages"), 150);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add a Stage" }).First, pauseAfter: 900);
            await scene.TypeAsync(Stage(scene, 1).Locator("input[name$='.Title']"), "Finance");
            await scene.SelectAsync(Kind(scene, 1, 0), "Users", pauseAfter: 800);
            await scene.ClickAsync(Picker(scene, 1, 0), pauseAfter: 700);
            await ChooseFromListAsync(scene, "marcus", "marcus");
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Stage(scene, 1), null, 1400);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Pay run approval"), null, 2200);
        });

        await scene.StepAsync("two-2", async () =>
        {
            await MenuPathAsync(scene, ["Payroll"], "/Admin/payroll/pay-runs");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 4", "Open"));
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit for Approval" }));
            await scene.PauseAsync(1000);
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, State("priya"));
                await scene.OpenAsync("/Admin/approvals");
            });
            await ShowAsync(scene, RowOf(scene, "Regular pay 4"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 4", "Open"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, CardOf(scene, "Stages"), null, 2600);
        });

        await scene.StepAsync("two-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve" }));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".alert, .toast, .message").Filter(new() { HasTextString = "Your approval is recorded" }).First, null, 2800);
        });

        await scene.StepAsync("two-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, State("marcus"));
                await scene.OpenAsync("/Admin/approvals");
            });
            await ShowAsync(scene, RowOf(scene, "Regular pay 4"), null, 1800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Regular pay 4", "Open"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, CardOf(scene, "Stages"), null, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve" }));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".alert, .toast, .message").Filter(new() { HasTextString = "Approved" }).First, null, 1800);
        });

        await scene.StepAsync("two-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchUserAsync(scene, StatePath);
                await scene.OpenAsync("/Admin/approvals/policies");
            });
            await scene.ClickAsync(RowOf(scene, "Large pay run approval").Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*Actions\s*$") }).First, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 2400);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button, .bootbox button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).First, pauseAfter: 900);
        });
    }
}
