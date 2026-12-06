using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextString = text }).First;

    private static ILocator Text(Scene scene, string text)
        => scene.Page.GetByText(text, new() { Exact = false }).First;

    // The row of a form field: its label, the field and the hint.
    private static ILocator Row(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static ILocator SideLink(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator SideLinkLast(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).Last;

    // Clicks the entries of the admin menu in turn, such as Service Desk, Statuses.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var link = i == 0 ? SideLink(scene, path[i]) : SideLinkLast(scene, path[i]);
            if (i < path.Length - 1)
            {
                // An open group stays open: clicking it again would close it.
                if (await link.GetAttributeAsync("aria-expanded") != "true")
                {
                    await scene.ClickAsync(link, pauseAfter: 700);
                }
            }
            else
            {
                await scene.ClickAndWaitForNavigationAsync(link);
                await scene.PauseAsync(700);
            }
        }
    }

    private static ILocator Picker(IPage page, string selectId)
        => page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#" + selectId) }).First;

    private static ILocator ModalButton(Scene scene, string pattern)
        => scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(pattern) }).First;

    // Replaces the number in a field, typing it so it shows.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await Id(scene, id).FillAsync("");
        await scene.TypeAsync(Id(scene, id), value, delay: 140);
    }

    private static async Task ToAsync(Scene scene, string id)
    {
        await scene.Page.Locator("#" + id).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

    private static async Task StatusesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Statuses");
            await scene.PauseAsync(900);
            foreach (var name in new[] { "New", "Open", "Waiting for the requester", "On hold", "Solved", "Closed" })
            {
                await scene.MoveToAsync(scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\b") }).First);
                await scene.PauseAsync(550);
            }

            await ShowAsync(scene, RowOf(scene, "Waiting for the requester").Locator(":text('Pauses timers')").First, 1800);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Ticket Status"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "TicketStatus_Name"), "Waiting for a part", delay: 100);
            await scene.ClickAsync(Id(scene, "TicketStatus_Category"), pauseAfter: 3500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "TicketStatus_Category"), "On hold: waiting for someone else");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("st-3", async () =>
        {
            await scene.ClickAsync(Id(scene, "TicketStatus_Category"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Row(scene, "TicketStatus_Category"), 2200);
        });

        await scene.StepAsync("st-4", async () =>
        {
            await scene.TypeAsync(Id(scene, "TicketStatus_CustomerLabel"), "In progress", delay: 100);
            await ShowAsync(scene, Row(scene, "TicketStatus_CustomerLabel"), 1800);
        });

        await scene.StepAsync("st-5", async () =>
        {
            await ToAsync(scene, "TicketStatus_PausesTimers");
            await ShowAsync(scene, Row(scene, "TicketStatus_PausesTimers"), 1500);
            await scene.ClickAsync(Id(scene, "TicketStatus_PausesTimers"), pauseAfter: 900);
            await Id(scene, "TicketStatus_Color").FillAsync("#0d9488");
            await ShowAsync(scene, Row(scene, "TicketStatus_Color"), 1500);
        });

        await scene.StepAsync("st-6", async () =>
        {
            await ToAsync(scene, "TicketStatus_Order");
            await TypeNumberAsync(scene, "TicketStatus_Order", "45");
            await ShowAsync(scene, Row(scene, "TicketStatus_Order"), 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").First);
            await scene.PauseAsync(3000);
        });
    }

    private static async Task PrioritiesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pr-1", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Priorities");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Ticket Priority"));
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "TicketPriority_Name"), "Critical", delay: 110);
            await ShowAsync(scene, Row(scene, "TicketPriority_Name"), 2000);
        });

        await scene.StepAsync("pr-2", async () =>
        {
            await TypeNumberAsync(scene, "TicketPriority_Rank", "5");
            await ShowAsync(scene, Row(scene, "TicketPriority_Rank"), 2000);
            await Id(scene, "TicketPriority_Color").FillAsync("#991b1b");
            await ShowAsync(scene, Row(scene, "TicketPriority_Color"), 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").First);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("pr-3", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "Critical").Locator("a:has-text('Delete')").First, pauseAfter: 2800);
            await scene.ClickAsync(ModalButton(scene, "^\\s*(Cancel|No)\\s*$"), pauseAfter: 900);
            await scene.ClickAsync(RowOf(scene, "Urgent").Locator("a:has-text('Delete')").First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(ModalButton(scene, "^\\s*(Yes|Ok|OK|Delete)\\s*$"));
            await scene.PauseAsync(3000);
        });
    }

    private static async Task ViewsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("vw-1", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Views");
            await scene.PauseAsync(2000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Ticket View"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("vw-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "TicketView_Name"), "Urgent IT", delay: 110);
            var host = Picker(scene.Page, "team-picker-TicketView-SharedWithTeamId");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 2000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Row(scene, "team-picker-TicketView-SharedWithTeamId"), 1800);
            await TypeNumberAsync(scene, "TicketView_Order", "50");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("vw-3", async () =>
        {
            await ToAsync(scene, "category-New");
            await scene.ClickAsync(Id(scene, "category-New"), pauseAfter: 800);
            await scene.ClickAsync(Id(scene, "category-Open"), pauseAfter: 1000);
            await ShowAsync(scene, Text(scene, "Leave all unchecked to list every category."), 1800);
        });

        await scene.StepAsync("vw-4", async () =>
        {
            var host = Picker(scene.Page, "TicketView_DeskIds");
            await ToAsync(scene, "TicketView_DeskIds");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 1500);
            await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*IT\\s*$") }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Id(scene, "TicketView_Assignee"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("vw-5", async () =>
        {
            await ToAsync(scene, "TicketView_DueWithinHours");
            await ShowAsync(scene, Row(scene, "TicketView_DueWithinHours"), 2200);
            await scene.ClickAsync(Id(scene, "TicketView_Sort"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "TicketView_Sort"), "Most urgent first");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").First);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("vw-6", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Tickets");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Urgent IT\\s*$") }).First);
            await scene.PauseAsync(3500);
        });
    }
}
