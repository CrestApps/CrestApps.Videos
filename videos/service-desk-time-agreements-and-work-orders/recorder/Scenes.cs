using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Time, Agreements and Work Orders on Tickets video, one method per "clip" of storyboard.json. They
/// start from the Contoso help desk with the seed described in README.md and run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-desk", DeskAsync),
        ("04-time", TimeAsync),
        ("05-agreement", AgreementAsync),
        ("06-account", AccountAsync),
        ("07-workorder", WorkOrderAsync),
    ];

    private const string TicketTitle = "Cannot sign in to the customer area";
    private const string AccountPage = "/Admin/Contents/ContentItems/4contosoaccount00000000010/Display";

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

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

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;

    // A card of the ticket page or of an editor, found by its title.
    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h1,h2,h3,h4,h5,h6,.card-header,legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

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

    // The ticket list, then the ticket. Off the camera when the clip does not need to show the way.
    private static async Task OpenTicketOffCameraAsync(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/tickets");
        await scene.Page.Locator("a").Filter(new() { HasTextString = TicketTitle }).First.ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Admin/ticket/", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task OpenTicketAsync(Scene scene, string title)
    {
        // The subject wraps onto two lines, so the click goes on the row's Open button.
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"xpath=//a[contains(normalize-space(.), '{title}')]/ancestor::*[.//a[contains(@class,'btn')]][1]//a[contains(@class,'btn')]").First);
        await scene.PauseAsync(900);
    }

    private static ILocator TimeCard(Scene scene) => CardOf(scene, "Time");

    private static ILocator CardButton(Scene scene, string card, string name)
        => CardOf(scene, card).Locator("button, a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$", RegexOptions.IgnoreCase) }).First;

    // The form of a card that logs time. The dates are typed as the box wants them (see the note in the clip).
    private static ILocator LogForm(Scene scene) => scene.Page.Locator("form[action$='/time/log']").First;

    private static async Task SetStartedOffCameraAsync(Scene scene, int hoursAgo)
    {
        await scene.Page.EvaluateAsync(
            """
            (hoursAgo) => {
              const box = document.querySelector("form[action$='/time/log'] input[name=Started]");
              const d = new Date(Date.now() - hoursAgo * 3600000);
              d.setMinutes(0, 0, 0);
              const p = n => String(n).padStart(2, '0');
              box.value = `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:00`;
              box.dispatchEvent(new Event('input', { bubbles: true }));
              box.dispatchEvent(new Event('change', { bubbles: true }));
            }
            """,
            hoursAgo);
    }

    // ----- 03-desk -----

    private static async Task DeskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("desk-1", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets/desks");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Support", "Edit"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, CardOf(scene, "Time Tracking"));
            await scene.PauseAsync(700);
            await scene.SelectAsync(scene.Page.Locator("#TicketDesk_StageId"), "Ticket work", pauseAfter: 800);
            await ShowAsync(scene, Hint(scene, "The Time Tracker stage agents' work"), "Time on tickets: the stage the work is recorded in", 3600);
        });

        await scene.StepAsync("desk-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#TicketDesk_NotBilledStageId"), "Internal ticket work", pauseAfter: 800);
            await ShowAsync(scene, Hint(scene, "A second stage, for time agents log"), "A second stage for time that is not billed", 3600);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2600);
        });
    }

    // ----- 04-time -----

    private static async Task TimeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("time-1", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets");
            await scene.PauseAsync(1200);
            await OpenTicketAsync(scene, TicketTitle);
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.PauseAsync(900);
            await scene.HighlightAsync(TimeCard(scene), "The Time card");
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Time", "Start Working on This Ticket"));
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("time-2", async () =>
        {
            await scene.OffCameraAsync(async () => await Task.Delay(65_000), 700);
            await scene.Page.ReloadAsync();
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Time", "Stop Working on This Ticket"));
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("time-3", async () =>
        {
            await scene.ClickAsync(CardButton(scene, "Time", "Log Time"), pauseAfter: 900);
            await ScrollToAsync(scene, LogForm(scene), 100);
            await scene.TypeAsync(LogForm(scene).Locator("input[name=Spent]"), "1h 30m", delay: 110);
            await SetStartedOffCameraAsync(scene, 4);
            await ShowAsync(scene, Hint(scene, "Leave it empty when you just finished."), "Started: empty when you just finished", 2800);
            await scene.TypeAsync(LogForm(scene).Locator("textarea[name=Note]"), "Checked the sign-in log and unlocked the account.", delay: 45);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("time-4", async () =>
        {
            await ShowAsync(scene, LogForm(scene).Locator(".form-check").First, "Billable: clear it for time that is not billed", 3200);
            await scene.ClickAsync(LogForm(scene).Locator("input[type=checkbox]"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(LogForm(scene).Locator("button[type=submit]"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("time-5", async () =>
        {
            await scene.ClickAsync(CardButton(scene, "Time", "Entries (2)"), pauseAfter: 1200);
            await ScrollToAsync(scene, TimeCard(scene), 80);
            await scene.PauseAsync(1600);
            await ShowAsync(scene, TimeCard(scene).Locator("a").Filter(new() { HasTextString = "Correct time entries" }).First, "Correct time entries opens Time Tracker", 3200);
        });
    }

    // ----- 05-agreement -----

    private static async Task AgreementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("agr-1", async () =>
        {
            await MenuPathAsync(scene, ["Content"], "/Admin/agreements");
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Contoso support plan", "Edit"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, CardOf(scene, "Tickets"), 160);
            await scene.ClickAsync(scene.Page.Locator("#Agreement_CoversTickets"), pauseAfter: 800);
            await ShowAsync(scene, Hint(scene, "A new ticket of the account on a desk"), "Covers the account's tickets", 3800);
        });

        await scene.StepAsync("agr-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button[data-id=Agreement_DeskIds]"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Support" }).First, pauseAfter: 700);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(900);
            await scene.SelectAsync(scene.Page.Locator("#Agreement_ServiceLevelPolicyId"), "Standard help desk", pauseAfter: 800);
            await ShowAsync(scene, Hint(scene, "The targets of the agreement's tickets"), "Service level of the agreement's tickets", 3200);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("agr-3", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets");
            await scene.PauseAsync(900);
            await OpenTicketAsync(scene, TicketTitle);
            await ScrollToAsync(scene, CardOf(scene, "Planning"));
            await scene.PauseAsync(800);
            await scene.SelectAsync(scene.Page.Locator("select[name=AgreementId]"), "SA-00001 Contoso support plan", pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Planning", "Save Planning"));
            await scene.PauseAsync(1200);
            await ScrollToAsync(scene, CardOf(scene, "Agreement"));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("agr-4", async () =>
        {
            await ScrollToAsync(scene, CardOf(scene, "Planning"));
            await scene.HighlightAsync(scene.Page.Locator("select[name=BillingType]"), "Billing type");
            await scene.PauseAsync(2800);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(scene.Page.Locator("select[name=BillingType]"), "Covered by the agreement", pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Planning", "Save Planning"));
            await ScrollToAsync(scene, CardOf(scene, "Planning"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("agr-5", async () =>
        {
            await ScrollToAsync(scene, TimeCard(scene));
            await scene.ClickAsync(CardButton(scene, "Time", "Log Time"), pauseAfter: 900);
            await ScrollToAsync(scene, LogForm(scene), 100);
            await scene.TypeAsync(LogForm(scene).Locator("input[name=Spent]"), "45m", delay: 110);
            await SetStartedOffCameraAsync(scene, 8);
            await scene.TypeAsync(LogForm(scene).Locator("textarea[name=Note]"), "Call with Jamie to confirm the fix.", delay: 45);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(LogForm(scene).Locator("button[type=submit]"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, CardOf(scene, "Agreement"));
            await scene.HighlightAsync(CardOf(scene, "Agreement"), "Hours used, and hours left");
            await scene.PauseAsync(3800);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 06-account -----

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Contents/ContentItems/Account']").First);
            await scene.PauseAsync(1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Display']").Filter(new() { HasTextString = "Contoso" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Tickets" }), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator("#account-tickets").GetByText("Cannot sign in to the customer area").First, "The account's tickets", 2000);
            await ShowAsync(scene, scene.Page.Locator("#account-tickets a, #account-tickets button").Filter(new() { HasTextString = "New Ticket" }).First, "New Ticket for this account", 2200);
            await ShowAsync(scene, scene.Page.Locator("#account-tickets a").Filter(new() { HasTextString = "View all in the ticket list" }).First, "View all in the ticket list", 2200);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Service" }), pauseAfter: 1000);
            var agreements = scene.Page.Locator(".tab-pane.active").GetByText("Contoso support plan").First;
            await ScrollToAsync(scene, agreements, 260);
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.GetByText("0.75 of 20 hours used").First.Locator("xpath=.."), "Hours used, next to the agreement", 4200);
        });
    }

    // ----- 07-workorder -----

    private static async Task WorkOrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wo-1", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets");
            await scene.PauseAsync(1000);
            await OpenTicketAsync(scene, TicketTitle);
            await ScrollToAsync(scene, CardOf(scene, "Work Order"), 160);
            await scene.PauseAsync(800);
            await scene.SelectAsync(CardOf(scene, "Work Order").Locator("select[name=priority]"), "High", pauseAfter: 900);
            await ShowAsync(scene, Hint(scene, "When someone has to go on site"), "When someone has to go on site", 4200);
        });

        await scene.StepAsync("wo-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Work Order", "Create a Work Order"));
            await scene.PauseAsync(900);
            await ScrollToAsync(scene, CardOf(scene, "Links"), 160);
            await scene.HighlightAsync(CardOf(scene, "Links").Locator("a").Filter(new() { HasTextString = "WO-" }).First, "The work order, linked to the ticket");
            await scene.PauseAsync(3400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("wo-3", async () =>
        {
            var link = CardOf(scene, "Links").Locator("a").Filter(new() { HasTextString = "WO-" }).First;
            var box = await link.BoundingBoxAsync();

            // The link wraps onto two lines: aim at the end of its first line.
            await scene.ClickAsync(link, offsetX: (box.Width / 2) - 60, offsetY: -(box.Height / 4), pauseAfter: 0);
            await scene.Page.WaitForURLAsync(url => url.Contains("/Admin/work-orders/", StringComparison.OrdinalIgnoreCase));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.NudgeAsync();
            await scene.PauseAsync(2800);
            var workOrder = scene.Page.Url;

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("select[name=status]").SelectOptionAsync("Canceled");
                await scene.Page.GetByPlaceholder("Required to cancel").FillAsync("The customer fixed it themselves.");
                await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Move", Exact = true }).ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 400);

            await scene.Page.GotoAsync(BaseUrl + "/Admin/tickets");
            await OpenTicketAsync(scene, TicketTitle);
            var note = scene.Page.GetByText("was canceled: The customer fixed it themselves.").First;
            await ScrollToAsync(scene, note, 240);
            await scene.HighlightAsync(note, "The ticket's internal note");
            await scene.PauseAsync(3800);
            await scene.ClearHighlightsAsync();
        });
    }
}
