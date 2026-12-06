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

    private static ILocator SideLink(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator SideLinkLast(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).Last;

    // Clicks the entries of the admin menu in turn, such as Service Desk, Desks.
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

    // Opens a selectpicker and chooses one entry (the dropdown is closed again by Escape).
    private static async Task ChooseAsync(Scene scene, string selectId, string option)
    {
        var host = Picker(scene.Page, selectId);
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 900);
        await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(option) + "\\s*$") }).First, pauseAfter: 800);
    }

    private static async Task ChooseQuietAsync(IPage page, string selectId, string option)
    {
        var host = Picker(page, selectId);
        await host.Locator("button.dropdown-toggle").First.ClickAsync();
        await host.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(option) + "\\s*$") }).First.ClickAsync();
        await page.Keyboard.PressAsync("Escape");
    }

    // Fills the new desk form off camera, up to the given stage, so a clip starts where the story is.
    private static async Task PrefillAsync(IPage page, int stage)
    {
        await page.Locator("#TicketDesk_Name").FillAsync("HR");
        await page.Locator("#TicketDesk_Description").FillAsync("Questions about pay, leave and benefits.");
        await page.Locator("#TicketDesk_Audience").SelectOptionAsync(new SelectOptionValue { Label = "People inside the organization" });
        await ChooseQuietAsync(page, "TicketDesk_TicketTypes", "Ticket");
        if (stage >= 2)
        {
            await ChooseQuietAsync(page, "team-picker-TicketDesk-DefaultTeamId", "People Operations");
            await page.Locator("#TicketDesk_AssignmentStrategy").SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }

        if (stage >= 3)
        {
            await ChooseQuietAsync(page, "hours-schedule-picker-TicketDesk-HoursScheduleId", "Help desk hours");
            await page.Locator("#TicketDesk_ServiceLevelPolicyId").SelectOptionAsync(new SelectOptionValue { Label = "Standard help desk" });
        }

        if (stage >= 4)
        {
            await page.Locator("#TicketDesk_ReopenWindowDays").FillAsync("7");
            await page.Locator("#TicketDesk_AutoCloseDays").FillAsync("4");
            await page.Locator("#TicketDesk_DeleteProtectedInformationDays").FillAsync("30");
        }
    }

    // Opens the new desk form and fills it to the stage, then starts the capture.
    private static async Task<Scene> FormSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, int stage)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets/desks/create");
        await PrefillAsync(scene.Page, stage);
        await ToAsync(scene, "TicketDesk_Name");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();
        return scene;
    }

    // Scrolls so the element with the id is at the middle of the window.
    private static async Task ToAsync(Scene scene, string id)
    {
        await scene.Page.Locator("#" + id).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

    private static async Task DeskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("desk-1", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Desks");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Support"), 1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextRegex = new Regex("^\\s*IT\\b") }).First, 1200);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Desk"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("desk-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "TicketDesk_Name"), "HR", delay: 110);
            await scene.TypeAsync(Id(scene, "TicketDesk_Description"), "Questions about pay, leave and benefits.", delay: 40);
            await scene.PauseAsync(600);
            await scene.SelectAsync(Id(scene, "TicketDesk_Audience"), "People inside the organization");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("desk-3", async () =>
        {
            var host = Picker(scene.Page, "TicketDesk_TicketTypes");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 1500);
            await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*Ticket\\s*$") }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Text(scene, "Leave none selected to offer every ticket type."), 1800);
        });
    }

    private static async Task RoutingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await FormSceneAsync(browser, directory, durations, 1);

        await scene.StepAsync("route-1", async () =>
        {
            await ToAsync(scene, "team-picker-TicketDesk-DefaultTeamId");
            await ChooseAsync(scene, "team-picker-TicketDesk-DefaultTeamId", "People Operations");
            await ShowAsync(scene, Row(scene, "team-picker-TicketDesk-DefaultTeamId"), 1500);
        });

        await scene.StepAsync("route-2", async () =>
        {
            await scene.ClickAsync(Id(scene, "TicketDesk_AssignmentStrategy"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "TicketDesk_AssignmentStrategy"), "The team member with the fewest open tickets");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("route-3", async () =>
        {
            await ShowAsync(scene, Row(scene, "TicketDesk_AssignmentStrategy"), 1500);
            await ShowAsync(scene, scene.Page.Locator(".ocat-wrapper").Filter(new() { HasTextString = "A team member can take tickets now when" }).First, 1500);
            await ShowAsync(scene, Row(scene, "TicketDesk_AvailabilitySources_0"), 1800);
        });
    }

    private static async Task HoursAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await FormSceneAsync(browser, directory, durations, 2);

        await scene.StepAsync("hours-1", async () =>
        {
            await ToAsync(scene, "hours-schedule-picker-TicketDesk-HoursScheduleId");
            var host = Picker(scene.Page, "hours-schedule-picker-TicketDesk-HoursScheduleId");
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 1800);
            await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*Help desk hours\\s*$") }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("hours-2", async () =>
        {
            await scene.ClickAsync(Id(scene, "TicketDesk_ServiceLevelPolicyId"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "TicketDesk_ServiceLevelPolicyId"), "Standard help desk");
            await ShowAsync(scene, Text(scene, "Used when the ticket's type names no policy"), 2200);
        });
    }

    private static async Task SolvedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await FormSceneAsync(browser, directory, durations, 3);

        await scene.StepAsync("solved-1", async () =>
        {
            await ToAsync(scene, "TicketDesk_ReopenWindowDays");
            await Id(scene, "TicketDesk_ReopenWindowDays").FillAsync("");
            await scene.TypeAsync(Id(scene, "TicketDesk_ReopenWindowDays"), "7", delay: 120);
            await ShowAsync(scene, Row(scene, "TicketDesk_ReopenWindowDays"), 1800);
        });

        await scene.StepAsync("solved-2", async () =>
        {
            await Id(scene, "TicketDesk_AutoCloseDays").FillAsync("");
            await scene.TypeAsync(Id(scene, "TicketDesk_AutoCloseDays"), "4", delay: 120);
            await ShowAsync(scene, Row(scene, "TicketDesk_AutoCloseDays"), 1800);
        });

        await scene.StepAsync("solved-3", async () =>
        {
            await Id(scene, "TicketDesk_DeleteProtectedInformationDays").FillAsync("");
            await scene.TypeAsync(Id(scene, "TicketDesk_DeleteProtectedInformationDays"), "30", delay: 120);
            await ShowAsync(scene, Row(scene, "TicketDesk_DeleteProtectedInformationDays"), 1800);
        });
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await FormSceneAsync(browser, directory, durations, 4);

        await scene.StepAsync("people-1", async () =>
        {
            await ToAsync(scene, "TicketDesk_NotifyRequester");
            await ShowAsync(scene, Row(scene, "TicketDesk_NotifyRequester"), 2200);
        });

        await scene.StepAsync("people-2", async () =>
        {
            await ShowAsync(scene, Row(scene, "TicketDesk_NotifyAssignee"), 2200);
        });

        await scene.StepAsync("people-3", async () =>
        {
            await ToAsync(scene, "TicketDesk_RatingRequestDelayHours");
            await ShowAsync(scene, Row(scene, "TicketDesk_RatingRequestDelayHours"), 2200);
        });
    }

    // The row of a form field: its label, the field and the hint.
    private static ILocator Row(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static ILocator Cell(Scene scene, int index) => scene.Page.Locator($"select[name='TicketDesk.Cells[{index}]']").First;

    private static async Task MatrixAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await FormSceneAsync(browser, directory, durations, 4);

        await scene.StepAsync("matrix-1", async () =>
        {
            await scene.Page.Locator("table").Filter(new() { HasTextString = "High urgency" }).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(1200);
            foreach (var i in new[] { 8, 7, 6 })
            {
                await scene.MoveToAsync(Cell(scene, i));
                await scene.PauseAsync(500);
            }
        });

        await scene.StepAsync("matrix-2", async () =>
        {
            await scene.ClickAsync(Cell(scene, 8), pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, scene.Page.Locator(".hint").Filter(new() { HasTextString = "sets a ticket's impact and urgency" }).First, 1500);
        });

        await scene.StepAsync("matrix-3", async () =>
        {
            await scene.SelectAsync(Cell(scene, 8), "Urgent");
            await scene.SelectAsync(Cell(scene, 7), "High");
            await scene.SelectAsync(Cell(scene, 5), "High");
            await scene.SelectAsync(Cell(scene, 4), "Normal");
            await scene.SelectAsync(Cell(scene, 0), "Low");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").First);
            await scene.PauseAsync(2500);
        });
    }

    private static ILocator ModalButton(Scene scene, string pattern)
        => scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(pattern) }).First;

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets/desks");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            var row = RowOf(scene, "HR");
            await ShowAsync(scene, row.Locator("a:has-text('Edit')").First, 1000);
            await ShowAsync(scene, row.Locator("a:has-text('Delete'), button:has-text('Delete')").First, 1000);
            await scene.ClickAsync(row.Locator("button:has-text('Actions'), a:has-text('Actions')").First, pauseAfter: 1200);
            var copy = row.Locator("a:has-text('Copy')").First;
            await ShowAsync(scene, copy, 2400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "HR").Locator("a:has-text('Delete'), button:has-text('Delete')").First, pauseAfter: 2800);
            await scene.ClickAsync(ModalButton(scene, "^\\s*(Cancel|No)\\s*$"), pauseAfter: 900);
            var it = scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextRegex = new Regex("^\\s*IT\\b") }).First;
            await scene.ClickAsync(it.Locator("a:has-text('Delete'), button:has-text('Delete')").First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(ModalButton(scene, "^\\s*(Yes|Ok|OK|Delete)\\s*$"));
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Support Agent").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("input[type=search], input[placeholder*='earch']").First, "HR", delay: 120);
            await scene.PauseAsync(2800);
        });
    }
}
