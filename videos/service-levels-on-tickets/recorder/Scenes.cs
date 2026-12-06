using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03 saves the account's service level and 04 replies to a ticket,
/// 05 changes a status and 07 saves a view, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Tickets = "/Admin/tickets";
    private const string AccountsList = "/Admin/Contents/ContentItems/Account";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-account", AccountAsync),
        ("04-ticket", TicketAsync),
        ("05-pause", PauseTimersAsync),
        ("06-list", ListAsync),
        ("07-view", ViewAsync),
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


    private static ILocator SideCard(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("h2.h6", new() { HasTextString = title }) }).First;

    private static async Task OpenTicketAsync(Scene scene, string subject)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = subject }).First);
        await scene.PauseAsync(900);
    }

    private static async Task ShowServiceCardAsync(Scene scene, string caption, int hold = 2600)
    {
        var card = SideCard(scene, "Service Levels");
        await ScrollToAsync(card, "center");
        await scene.PauseAsync(900);
        await ShowAsync(scene, card, caption, hold);
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, AccountsList));
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Contoso Retail" }).First);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Edit Account" }).First);
            await scene.PauseAsync(900);
            var pick = scene.Page.Locator("select[name='TicketAccountPart.ServiceLevelPolicyId']");
            await ScrollToAsync(pick, "center");
            await scene.PauseAsync(700);
            await PickAsync(scene, pick, "Premium support", 900);
            await ShowAsync(scene, Wrap(pick), "Ticket service level", 2200);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, AccountsList));
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Contoso Retail" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("#account-service-nav"), pauseAfter: 1200);
            var card = scene.Page.Locator("#account-service div.card").First;
            await ShowAsync(scene, card, "Service Level", 2600);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await GoMenuAsync(scene, "Content", "/Admin/agreements");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Add Agreement" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("input[type=checkbox][name='Agreement.CoversTickets']").First, pauseAfter: 900);

            foreach (var name in new[] { "Agreement.DeskIds", "Agreement.TicketTypes" })
            {
                var holder = Holder(scene, name);
                await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: 1300);
                await scene.Page.Keyboard.PressAsync("Escape");
                await scene.PauseAsync(400);
            }

            var level = scene.Page.Locator("select[name='Agreement.ServiceLevelPolicyId']");
            await ScrollToAsync(level, "center");
            await scene.PauseAsync(700);
            await OpenListAsync(scene, level, rows: 4, pauseAfter: 2600);
            await CloseListAsync(scene, level);
            await ShowAsync(scene, Wrap(level), "Service level", 1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task TicketAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tk-1", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", Tickets);
            await OpenTicketAsync(scene, "Cannot open the shared drive");
            await ShowServiceCardAsync(scene, "Service Levels");
        });

        await scene.StepAsync("tk-2", async () =>
        {
            var line = SideCard(scene, "Service Levels").Locator("li").Filter(new() { HasTextString = "Resolution" }).First;
            await ShowAsync(scene, line, "Resolution", 2800);
        });

        await scene.StepAsync("tk-3", async () =>
        {
            var form = scene.Page.Locator("form").Filter(new() { Has = scene.Page.Locator("#ticket-reply-body") }).First;
            await ScrollToAsync(form, "center");
            await scene.PauseAsync(700);
            await TypeInAsync(scene, scene.Page.Locator("#ticket-reply-body"), "Hi Jamie, we are restoring your access now.", 40);
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]").Filter(new() { HasTextString = "Send" }).First);
            await scene.PauseAsync(900);
            await ShowServiceCardAsync(scene, "Met", 2200);
            await GoMenuAsync(scene, "Service Desk", Tickets);
            await OpenTicketAsync(scene, "Printer on floor 2 is offline");
            await ShowServiceCardAsync(scene, "Met late", 2600);
        });

        await scene.StepAsync("tk-4", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", Tickets);
            await OpenTicketAsync(scene, "Wi-Fi drops in the meeting room");
            await ShowServiceCardAsync(scene, "Past its target", 2800);
        });

        await scene.StepAsync("tk-5", async () =>
        {
            await scene.PauseAsync(3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PauseTimersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ps-1", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", "/Admin/tickets/statuses");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Waiting for the requester").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var box = scene.Page.Locator("#TicketStatus_PausesTimers");
            await ShowAsync(scene, Wrap(box), "Pauses service-level timers", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Cancel" }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("ps-2", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", Tickets);
            await OpenTicketAsync(scene, "Cannot open the shared drive");
            var status = scene.Page.Locator("#ticket-status");
            await ScrollToAsync(status, "center");
            await scene.PauseAsync(700);
            await PickAsync(scene, status, "Waiting for the requester", 900);
            var form = scene.Page.Locator("form").Filter(new() { Has = status }).First;
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(900);
            await ShowServiceCardAsync(scene, "Paused", 2400);
        });

        await scene.StepAsync("ps-3", async () =>
        {
            var status = scene.Page.Locator("#ticket-status");
            await ScrollToAsync(status, "center");
            await scene.PauseAsync(600);
            await PickAsync(scene, status, "Open", 900);
            var form = scene.Page.Locator("form").Filter(new() { Has = status }).First;
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(900);
            await ShowServiceCardAsync(scene, "Due again", 2400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ls-1", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", Tickets);
            var rows = scene.Page.Locator("li.list-group-item");
            await ShowAsync(scene, rows.First, "Due", 1200);

            var badges = await scene.Page.Locator("li.list-group-item .badge").Filter(new() { HasTextRegex = new Regex("^(Due|Past)") }).AllAsync();

            foreach (var badge in badges.Take(3))
            {
                await scene.MoveToAsync(badge);
                await scene.PauseAsync(1200);
            }
        });

        await scene.StepAsync("ls-2", async () =>
        {
            await ChooseAsync(scene, "due", "Past a target", 1800, 2600);
            await ChooseAsync(scene, "due", "Due within 4 hours", 1200, 2400);
        });

        await scene.StepAsync("ls-3", async () =>
        {
            await ChooseAsync(scene, "due", "Any service level", 900, 900);
            await ChooseAsync(scene, "sort", "Due first", 1500, 2600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ViewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("vw-1", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", "/Admin/tickets/views");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Add Ticket View" }).First);
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.Locator("#TicketView_Name"), "Due today", 70);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("vw-2", async () =>
        {
            var due = scene.Page.Locator("#TicketView_DueWithinHours");
            await ScrollToAsync(due, "center");
            await scene.PauseAsync(700);
            await TypeInAsync(scene, due, "8", 120);
            await ShowAsync(scene, Wrap(due), "Due within (hours)", 2800);
            await PickAsync(scene, scene.Page.Locator("#TicketView_Sort"), "Soonest due first", 1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("vw-3", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", Tickets);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Due today" }).First);
            await scene.PauseAsync(3000);
        });

        await scene.HoldAsync(2);
    }
}
