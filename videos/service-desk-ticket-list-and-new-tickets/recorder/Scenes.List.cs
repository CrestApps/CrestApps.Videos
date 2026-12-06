using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator TicketRow(Scene scene, string subject)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = subject }).First;

    // Service Desk, Tickets, with the list shown.
    private static async Task OpenListAsync(Scene scene)
    {
        await MenuAsync(scene, "Service Desk", "Tickets");
        await scene.PauseAsync(900);
    }

    private static ILocator FilterToggle(Scene scene, string id)
        => Picker(scene.Page, id).Locator("button.dropdown-toggle").First;

    // Opens one of the pickers of the toolbar and shows its choices.
    private static async Task OpenFilterAsync(Scene scene, string id, int pause = 1800)
    {
        await scene.ClickAsync(FilterToggle(scene, id), pauseAfter: pause);
    }

    // Opens a picker and chooses one of its entries; choosing one reloads the list.
    private static async Task ChooseFilterAsync(Scene scene, string id, string text, int pause = 1500, bool open = false)
    {
        if (!open)
        {
            await scene.ClickAsync(FilterToggle(scene, id), pauseAfter: 1200);
        }

        var item = Picker(scene.Page, id).Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;
        await scene.ClickAsync(item, pauseAfter: 400);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(pause);
    }

    private static async Task CloseFilterAsync(Scene scene)
    {
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await OpenListAsync(scene);
            await ShowAsync(scene, scene.Page.Locator(".nav-pills a.active").First, 1800);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var wifi = TicketRow(scene, "Wi-Fi is down in the Seattle office");
            await ToLocatorAsync(scene, wifi);
            await ShowAsync(scene, wifi.Locator(".summary .me-2 a").First, 1200);
            await ShowAsync(scene, wifi.Locator(".tags").First, 2200);
            await ShowAsync(scene, wifi.Locator("[title='Requester']").First, 1100);
            await ShowAsync(scene, wifi.Locator("[title='Assignee']").First, 1100);
            await ShowAsync(scene, wifi.Locator("[title='Team']").First, 1100);
            var two = TicketRow(scene, "Invoice shows the wrong billing address");
            await ToLocatorAsync(scene, two);
            await ShowAsync(scene, two.Locator("[title='Assignee']").First, 1800);
        });

        await scene.StepAsync("list-3", async () =>
        {
            var wifi = TicketRow(scene, "Wi-Fi is down in the Seattle office");
            await ToLocatorAsync(scene, wifi);
            await ShowAsync(scene, wifi.Locator("[title='Next service-level target']").First, 1800);
            await ShowAsync(scene, wifi.Locator("[title='Last change']").First, 1800);
            var protectedRow = TicketRow(scene, "Need access to the reporting system");
            await ToLocatorAsync(scene, protectedRow);
            await ShowAsync(scene, protectedRow.Locator("[title='Contains protected information']").First, 2200);
        });

        await scene.StepAsync("list-4", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".nav-pills a").Filter(new() { HasTextRegex = new Regex("^\\s*Unassigned\\s*$") }).First);
            await scene.PauseAsync(2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".nav-pills a").Filter(new() { HasTextRegex = new Regex("^\\s*Still being worked on\\s*$") }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "Q"), "printer", delay: 110);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("list-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".admin-list-layout-selector a[title='Grid']").First);
            await scene.PauseAsync(2500);
            await ShowAsync(scene, scene.Page.Locator(".admin-list-grid-header").First, 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".admin-list-layout-selector a[title='List']").First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task FiltersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("flt-1", async () =>
        {
            await OpenFilterAsync(scene, "tickets-state", 2600);
            await ChooseFilterAsync(scene, "tickets-state", "Every state", 2200, open: true);
            await OpenFilterAsync(scene, "tickets-status", 2000);
            await CloseFilterAsync(scene);
            await OpenFilterAsync(scene, "tickets-priority", 1800);
            await CloseFilterAsync(scene);
            await ChooseFilterAsync(scene, "tickets-priority", "High", 1800);
            await ChooseFilterAsync(scene, "tickets-priority", "Every priority", 1500);
        });

        await scene.StepAsync("flt-2", async () =>
        {
            await OpenFilterAsync(scene, "tickets-assignee", 1800);
            await CloseFilterAsync(scene);
            await ChooseFilterAsync(scene, "tickets-assignee", "Me", 2000);
            await ChooseFilterAsync(scene, "tickets-assignee", "Anyone", 1200);
            foreach (var id in new[] { "tickets-team", "tickets-desk", "tickets-type" })
            {
                await OpenFilterAsync(scene, id, 1500);
                await CloseFilterAsync(scene);
            }

            await ChooseFilterAsync(scene, "tickets-desk", "IT", 2200);
        });

        await scene.StepAsync("flt-3", async () =>
        {
            await scene.ClickAsync(FilterToggle(scene, "tickets-category"), pauseAfter: 1800);
            var item = Picker(scene.Page, "tickets-category").Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*Hardware\\s*$") }).First;
            await scene.ClickAsync(item, pauseAfter: 400);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2200);
            await OpenFilterAsync(scene, "tickets-due", 2200);
            await CloseFilterAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("flt-4", async () =>
        {
            await OpenFilterAsync(scene, "tickets-sort", 2200);
            await CloseFilterAsync(scene);
            await ChooseFilterAsync(scene, "tickets-sort", "Highest priority", 2400);
            await ChooseFilterAsync(scene, "tickets-state", "Any state", 900);
            await ChooseFilterAsync(scene, "tickets-desk", "Every desk", 900);
            await ChooseFilterAsync(scene, "tickets-category", "Every category", 900);
            await ChooseFilterAsync(scene, "tickets-sort", "Default order", 1500);
        });
    }

    private static async Task BulkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/tickets");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bulk-1", async () =>
        {
            var two = TicketRow(scene, "Invoice shows the wrong billing address");
            await ToLocatorAsync(scene, two);
            await scene.ClickAsync(two.Locator("label.form-check-label").First, pauseAfter: 900);
            var eight = TicketRow(scene, "No internet at my desk");
            await ToLocatorAsync(scene, eight);
            await scene.ClickAsync(eight.Locator("label.form-check-label").First, pauseAfter: 900);
            await scene.Page.EvaluateAsync("window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Id(scene, "selected-items"), 1500);
            await scene.ClickAsync(Id(scene, "bulk-action-menu-button"), pauseAfter: 3500);
        });

        await scene.StepAsync("bulk-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#actions .dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*Assign to me\\s*$") }).First, pauseAfter: 1400);
            await scene.ClickAsync(ModalButton(scene, "^\\s*Ok\\s*$"), pauseAfter: 400);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(3500);
        });
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.ClickAsync(Btn(scene, "New Ticket"), pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*IT request\\s*$") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("new-2", async () =>
        {
            await ShowAsync(scene, Picker(scene.Page, "party-picker-Requester"), 1500);
            await ShowAsync(scene, Text(scene, "Someone who is not on the site yet"), 2200);
            await scene.TypeAsync(Id(scene, "RequesterName"), "Sam Carter", delay: 90);
            await scene.TypeAsync(Id(scene, "RequesterEmail"), "sam@example.com", delay: 70);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("new-3", async () =>
        {
            var first = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Choose a category" }).First;
            await ToLocatorAsync(scene, first);
            await scene.ClickAsync(first, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(first, "Hardware");
            await scene.PauseAsync(1200);
            var second = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Laptop" }).First;
            await scene.ClickAsync(second, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(second, "Laptop");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Text(scene, "The category decides which questions below apply"), 2400);
            await scene.ClickAsync(Id(scene, "DeskId"), pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Row(scene, "DeskId"), 1500);
        });

        await scene.StepAsync("new-4", async () =>
        {
            await scene.ClickAsync(Id(scene, "PriorityId"), pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Row(scene, "PriorityId"), 1200);
            await scene.TypeAsync(Id(scene, "TitlePart_Title"), "Laptop screen flickers", delay: 70);
            await scene.PauseAsync(700);
            await scene.TypeAsync(Id(scene, "ITRequest_LaptopModel_Text"), "Contoso Book 15", delay: 80);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("new-5", async () =>
        {
            await ToAsync(scene, "Body");
            await scene.TypeAsync(Id(scene, "Body"), "The screen flickers when the laptop runs on battery.", delay: 45);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Text(scene, "The first message of the ticket"), 2000);
            await ShowAsync(scene, Row(scene, "ticket-files"), 2200);
        });

        await scene.StepAsync("new-6", async () =>
        {
            await ToAsync(scene, "ProtectedLabel");
            await ShowAsync(scene, Row(scene, "ProtectedLabel"), 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit].btn-primary").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("new-7", async () =>
        {
            var desk = Id(scene, "ticket-desk");
            await ToLocatorAsync(scene, desk);
            await ShowAsync(scene, desk.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 3200);
        });
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await MenuAsync(scene, "Accounts");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Fabrikam Dental\\s*$") }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Id(scene, "account-tickets-nav"), pauseAfter: 1800);
            await ShowAsync(scene, Text(scene, "1 open"), 1800);
            await ShowAsync(scene, Btn(scene, "New Ticket"), 2200);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "View all in the ticket list" }).First);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("a[title^='Show Every']").First, 2600);
        });
    }
}
