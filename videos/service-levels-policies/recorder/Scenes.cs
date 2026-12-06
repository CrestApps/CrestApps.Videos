using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 05 saves the policy "Premium support", which
/// 06 and 07 use, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/service-levels";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-general", GeneralAsync),
        ("05-targets", TargetsAsync),
        ("06-manage", ManageAsync),
        ("07-assign", AssignAsync),
        ("08-admin", AdminAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }



    private static ILocator Holder(Scene scene, string name)
        => scene.Page.Locator("div.bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[name='{name}']") }).First;

    private static async Task ChooseAsync(Scene scene, string name, string option, int pauseOpen = 1200, int pauseAfter = 800)
    {
        var holder = Holder(scene, name);
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: pauseOpen);
        await scene.ClickAsync(holder.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: pauseAfter);
    }

    private static string Cell(int priority, int metric) => $"#ServiceLevelPolicy_Cells_{(priority * 3) + metric}__Minutes";

    // The new policy editor with the General card filled, before the capture starts.
    private static async Task OpenNewAsync(Scene scene, bool general = false, bool targets = false)
    {
        await scene.OpenAsync(List + "/create?scope=Tickets");

        if (!general)
        {
            return;
        }

        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Locator("#ServiceLevelPolicy_Name").FillAsync("Premium support");
            await scene.Page.Locator("#ServiceLevelPolicy_Description").FillAsync("For customers on the premium plan.");
            await ChooseAsync(scene, "ServiceLevelPolicy.HoursScheduleId", "Support hours", 300, 300);
            await scene.Page.Locator("#ServiceLevelPolicy_WarningPercent").FillAsync("80");
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoMenuAsync(scene, "Content", List);
            var row = Item(scene, "Standard help desk");
            await ShowAsync(scene, row, "A policy", 1400);

            foreach (var badge in new[] { "Tickets", "targets", "Business hours", "Warns" })
            {
                await scene.MoveToAsync(row.Locator(".badge").Filter(new() { HasTextString = badge }).First);
                await scene.PauseAsync(1100);
            }
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.create").First, pauseAfter: 1800);
            await ShowAsync(scene, scene.Page.Locator("#modalAddPolicy .modal-body").First, "The kinds of work", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#modalAddPolicy a.btn").Filter(new() { HasTextString = "Add" }).First);
            await scene.PauseAsync(900);
        });

        await scene.HoldAsync(2);
    }

    private static async Task GeneralAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenNewAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("gen-1", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#ServiceLevelPolicy_Name"), "Premium support", 70);
            await ShowAsync(scene, scene.Page.Locator("input[aria-label='For']").Locator("xpath=ancestor::div[contains(@class,'mb-')][1]"), "The kind of work", 2200);
            await TypeInAsync(scene, scene.Page.Locator("#ServiceLevelPolicy_Description"), "For customers on the premium plan.", 40);
        });

        await scene.StepAsync("gen-2", async () =>
        {
            await ChooseAsync(scene, "ServiceLevelPolicy.HoursScheduleId", "Support hours", 2200, 900);
            await ShowAsync(scene, Holder(scene, "ServiceLevelPolicy.HoursScheduleId").Locator("xpath=ancestor::div[contains(@class,'mb-')][1]"), "Counted on", 2000);
        });

        await scene.StepAsync("gen-3", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#ServiceLevelPolicy_WarningPercent"), "80", 90);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#ServiceLevelPolicy_WarningPercent")), "Warn at", 2400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task FillRowAsync(Scene scene, int priority, params string[] minutes)
    {
        for (var metric = 0; metric < minutes.Length; metric++)
        {
            if (minutes[metric].Length == 0)
            {
                continue;
            }

            await TypeInAsync(scene, scene.Page.Locator(Cell(priority, metric)), minutes[metric], 70);
        }
    }

    private static async Task TargetsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenNewAsync(scene, general: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tar-1", async () =>
        {
            var card = CardOf(scene, "Targets");
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, card.Locator("table").First, "A row for each priority", 2400);
        });

        await scene.StepAsync("tar-2", async () =>
        {
            await FillRowAsync(scene, 0, "30", "60", "240");
            await FillRowAsync(scene, 1, "60", "120", "480");
            var hint = scene.Page.GetByText("Minutes allowed").First;
            await ShowAsync(scene, hint, "Minutes", 2200);
        });

        await scene.StepAsync("tar-3", async () =>
        {
            await FillRowAsync(scene, 2, "120", "240", "960");
            await FillRowAsync(scene, 3, "240", "", "1920");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("tar-4", async () =>
        {
            await FillRowAsync(scene, 4, "240", "", "1920");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Item(scene, "Premium support"), "Premium support", 2800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            var row = Item(scene, "Premium support");
            await scene.ClickAsync(row.Locator("button.actions, .dropdown-toggle").First, pauseAfter: 700);
            await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Copy" }).First, pauseAfter: 200);
            await scene.Page.WaitForURLAsync(url => url.Contains("/edit/", StringComparison.OrdinalIgnoreCase));
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#ServiceLevelPolicy_Name")), "The copy", 1400);
            await TypeInAsync(scene, scene.Page.Locator("#ServiceLevelPolicy_Name"), "Premium support (copy)", 50);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("man-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Standard help desk").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var card = CardOf(scene, "Targets");
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, card.Locator("table").First, "Targets", 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.cancel").First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("man-3", async () =>
        {
            await scene.ClickAsync(Item(scene, "Standard help desk").Locator("a.btn-danger").First, pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1000);
            var error = scene.Page.Locator(".message-error, .alert-danger, .notification, .message").Filter(new() { HasTextString = "in use" }).First;
            await ShowAsync(scene, error, "It is in use", 3000);
            await scene.ClickAsync(Item(scene, "Premium support (copy)").Locator("a.btn-danger").First, pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AssignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("asg-1", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", "/Admin/tickets/desks");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Support").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var card = CardOf(scene, "Business Hours and Service Level");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(800);
            var pick = scene.Page.Locator("select[name='TicketDesk.ServiceLevelPolicyId']");
            await OpenListAsync(scene, pick, rows: 4, pauseAfter: 2400);
            await CloseListAsync(scene, pick);
            await ShowAsync(scene, Wrap(pick), "Service-level policy", 2000);
        });

        await scene.StepAsync("asg-2", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/ContentTypes/ITRequest/ContentParts/TicketPart/Edit");
            await scene.PauseAsync(1200);
            var pick = scene.Page.Locator("select[name$='ServiceLevelPolicyId']");
            await ScrollToAsync(pick, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, pick, rows: 4, pauseAfter: 2600);
            await CloseListAsync(scene, pick);
        });

        await scene.StepAsync("asg-3", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentItems?Options.SelectedContentType=Taxonomy");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "IT categories" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("div.menu-item-title").Filter(new() { HasTextString = "Hardware" }).First.Locator("a.btn-success").First);
            await scene.PauseAsync(1000);
            var pick = scene.Page.Locator("select[name*='ServiceLevelPolicy']").First;
            await ScrollToAsync(pick, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, pick, rows: 4, pauseAfter: 2600);
            await CloseListAsync(scene, pick);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AdminAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("adm-1", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Service desk setup").Locator("a.btn").Filter(new() { HasTextString = "Manage Steps" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalSteps']").First, pauseAfter: 1000);
            var step = scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextString = "Service level policies" }) }).First;
            await ScrollToAsync(step, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, step, "Service level policies", 2200);
            await scene.ClickAsync(step.Locator("a.btn, button").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("adm-2", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Service desk lead").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.GetByPlaceholder("Search permissions").First, "service level", 70);
            await scene.PauseAsync(900);
            var perm = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage service level policies" }).First;
            await scene.ClickAsync(perm.Locator("input[type=checkbox]").First, pauseAfter: 1200);
            await ShowAsync(scene, perm, "The permission", 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit].btn-primary, button.save").Last);
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }
}
