using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator TicketRow(Scene scene, string subject)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = subject }).First;

    private static async Task OpenListAsync(Scene scene)
    {
        await MenuAsync(scene, "Service Desk", "Tickets");
        await scene.PauseAsync(900);
    }

    private static ILocator FilterToggle(Scene scene, string id)
        => Picker(scene.Page, id).Locator("button.dropdown-toggle").First;

    private static async Task ChooseFilterAsync(Scene scene, string id, string text, int pause = 1200)
    {
        await scene.ClickAsync(FilterToggle(scene, id), pauseAfter: 1000);
        var item = Picker(scene.Page, id).Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;
        await scene.ClickAsync(item, pauseAfter: 400);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(pause);
    }

    // From the ticket list, opens a ticket by its subject (the click goes on the number: a subject that wraps can be missed).
    private static async Task OpenTicketAsync(Scene scene, string subject, string state = null)
    {
        await OpenListAsync(scene);
        if (state is not null)
        {
            await ChooseFilterAsync(scene, "tickets-state", state);
        }

        await scene.ClickAndWaitForNavigationAsync(TicketRow(scene, subject).Locator(".summary .me-2 a .text-muted").First);
        await scene.PauseAsync(1200);
    }

    // A card of the ticket page, found by its heading or the title in its header.
    private static ILocator CardWith(Scene scene, string heading)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2, .card-header span").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(heading) + "\\s*$") }) }).Last;

    // The block of a field of the side cards: the field with its label.
    private static ILocator Wrap(Scene scene, string id) => scene.Page.Locator("#" + id).Locator("xpath=..");

    // A link that wraps over two lines is clicked on its box, not on the text: make the box solid.
    private static async Task ClickWrappedLinkAsync(Scene scene, ILocator link)
    {
        await link.EvaluateAsync("e => { e.style.display = 'inline-block'; }");
        await scene.ClickAndWaitForNavigationAsync(link);
    }

    private static ILocator PlanningCard(Scene scene) => CardWith(scene, "Planning");

    private static ILocator LinksCard(Scene scene) => CardWith(scene, "Links");

    private static async Task SavePlanningAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(PlanningCard(scene).Locator("button").Filter(new() { HasTextString = "Save Planning" }).First);
        await scene.PauseAsync(1500);
    }

    private static ILocator LinkKind(Scene scene) => LinksCard(scene).Locator("select[data-ticket-link-kind]").First;

    private static ILocator LinkRelation(Scene scene) => LinksCard(scene).Locator("select[name='kind']").First;

    // Chooses a ticket to link to: the kind Ticket, then the record picker.
    private static async Task ChooseLinkTicketAsync(Scene scene, string search, string option)
    {
        await scene.ClickAsync(LinkKind(scene), pauseAfter: 2000);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.SelectAsync(LinkKind(scene), "Ticket");
        await scene.PauseAsync(900);
        await PickAsync(scene, "record-picker-record-Ticket", search, option);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(700);
    }

    private static async Task ImpactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await OpenTicketAsync(scene, "Laptop will not start");
            await ToLocatorAsync(scene, PlanningCard(scene));
            await ShowAsync(scene, Wrap(scene, "ticket-impact"), 1500);
            await ShowAsync(scene, Wrap(scene, "ticket-urgency"), 1500);
            await ShowAsync(scene, PlanningCard(scene), 1800);
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await scene.ClickAsync(Id(scene, "ticket-impact"), pauseAfter: 2000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "ticket-impact"), "High");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Id(scene, "ticket-urgency"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "ticket-urgency"), "Medium");
            await scene.PauseAsync(900);
            await ShowAsync(scene, PlanningCard(scene).Locator("p.hint").First, 2800);
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await SavePlanningAsync(scene);
            await scene.Page.EvaluateAsync("window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".action-bar [title='Priority']").First, 2200);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 4000);
        });
    }

    private static async Task EstimateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("est-1", async () =>
        {
            await OpenTicketAsync(scene, "Laptop will not start");
            await ToLocatorAsync(scene, PlanningCard(scene));
            await Id(scene, "ticket-estimated-start").FillAsync(DateTime.Now.Date.AddDays(1).AddHours(9).ToString("yyyy-MM-dd'T'HH:mm"));
            await ShowAsync(scene, Wrap(scene, "ticket-estimated-start"), 2200);
            await ShowAsync(scene, Id(scene, "ticket-estimate"), 1800);
            await scene.TypeAsync(Id(scene, "ticket-estimate"), "1:30", delay: 180);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("est-2", async () =>
        {
            await scene.ClickAsync(Id(scene, "ticket-billing"), pauseAfter: 3500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("est-3", async () =>
        {
            await scene.SelectAsync(Id(scene, "ticket-billing"), "Not billable");
            await scene.PauseAsync(1000);
            await SavePlanningAsync(scene);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 3000);
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal", "Solved");
            await ToLocatorAsync(scene, PlanningCard(scene));
            await ShowAsync(scene, Text(scene, "Solved by"), 3000);
        });
    }

    private static async Task LinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lnk-1", async () =>
        {
            await OpenTicketAsync(scene, "Invoice shows the wrong billing address");
            await ToLocatorAsync(scene, LinksCard(scene));
            await ShowAsync(scene, LinksCard(scene), 1800);
            await scene.ClickAsync(LinkKind(scene), pauseAfter: 3000);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("lnk-2", async () =>
        {
            await ChooseLinkTicketAsync(scene, "refund", "Refund for order 5521");
            await scene.ClickAsync(LinkRelation(scene), pauseAfter: 3500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("lnk-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(LinksCard(scene).Locator("button").Filter(new() { HasTextString = "Add Link" }).First);
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, LinksCard(scene));
            await ShowAsync(scene, LinksCard(scene), 2400);
            await ShowAsync(scene, LinksCard(scene).Locator("button[title='Remove the Link'], a[title='Remove the Link']").First, 2000);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 3000);
        });

        await scene.StepAsync("lnk-4", async () =>
        {
            await ToLocatorAsync(scene, LinksCard(scene));
            await scene.ClickAsync(LinkRelation(scene), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(LinkRelation(scene), "Parent of this ticket");
            await scene.PauseAsync(2200);
            await scene.SelectAsync(LinkRelation(scene), "Part of this ticket");
            await scene.PauseAsync(2600);
        });
    }

    private static async Task ProblemAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prb-1", async () =>
        {
            await OpenTicketAsync(scene, "No internet at my desk");
            await ToLocatorAsync(scene, LinksCard(scene));
            await ChooseLinkTicketAsync(scene, "Wi-Fi", "Wi-Fi is down in the Seattle office");
            await scene.ClickAsync(LinkRelation(scene), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(LinkRelation(scene), "Its problem (solving it solves this one)");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(LinksCard(scene).Locator("button").Filter(new() { HasTextString = "Add Link" }).First);
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, LinksCard(scene));
            await ShowAsync(scene, LinksCard(scene), 2800);
        });

        await scene.StepAsync("prb-2", async () =>
        {
            await ClickWrappedLinkAsync(scene, LinksCard(scene).Locator("a").Filter(new() { HasTextString = "Wi-Fi is down" }).First);
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, LinksCard(scene));
            await ShowAsync(scene, LinksCard(scene), 4500);
        });

        await scene.StepAsync("prb-3", async () =>
        {
            var side = CardWith(scene, "Ticket");
            await ToLocatorAsync(scene, side);
            await scene.ClickAsync(side.Locator("#ticket-status").First, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(side.Locator("#ticket-status").First, "Solved");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(side.Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, LinksCard(scene));
            await scene.PauseAsync(800);
            await ClickWrappedLinkAsync(scene, LinksCard(scene).Locator("a").Filter(new() { HasTextString = "No internet at my desk" }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".action-bar [title='Status']").First, 1800);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 3500);
        });
    }

    private static async Task MergeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mrg-1", async () =>
        {
            await OpenTicketAsync(scene, "Printer on floor 2 does not print");
            var merge = scene.Page.Locator(".action-bar button").Filter(new() { HasTextString = "Merge" }).First;
            await ShowAsync(scene, merge, 1500);
            await scene.ClickAsync(merge, pauseAfter: 2500);
        });

        await scene.StepAsync("mrg-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "ticket-merge-number"), "T-5", delay: 200);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Text(scene, "The requester and the participants of this ticket"), 3500);
        });

        await scene.StepAsync("mrg-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#ticket-merge button.btn-primary").Filter(new() { HasTextString = "Merge" }).First);
            await scene.PauseAsync(2500);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 2200);
            var requester = CardWith(scene, "Requester");
            await ToLocatorAsync(scene, requester);
            await ShowAsync(scene, requester, 3000);
        });

        await scene.StepAsync("mrg-4", async () =>
        {
            await ToLocatorAsync(scene, Id(scene, "ticket-files"));
            await ShowAsync(scene, Id(scene, "ticket-files"), 3000);
            await OpenTicketAsync(scene, "Printer on floor 2 does not print", "Every state");
            await ShowAsync(scene, scene.Page.Locator(".alert").Filter(new() { HasTextString = "was merged into" }).First, 3500);
        });
    }
}
