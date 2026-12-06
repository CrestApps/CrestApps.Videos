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

    // From the ticket list, opens a ticket by its subject.
    private static async Task OpenTicketAsync(Scene scene, string subject)
    {
        await OpenListAsync(scene);
        await scene.ClickAndWaitForNavigationAsync(TicketRow(scene, subject).Locator(".summary .me-2 a .text-muted").First);
        await scene.PauseAsync(1200);
    }

    // A card of the ticket page, found by its heading or the title in its header.
    private static ILocator CardWith(Scene scene, string heading)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2, .card-header span").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(heading) + "\\s*$") }) }).Last;

    private static ILocator SideCard(Scene scene) => CardWith(scene, "Ticket");

    private static ILocator SideSelect(Scene scene, string id) => SideCard(scene).Locator("#" + id).First;

    private static async Task SaveSideAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(SideCard(scene).Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
        await scene.PauseAsync(1500);
    }

    private static async Task SendReplyAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/reply'] button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Send\\s*$") }).First);
        await scene.PauseAsync(1500);
    }

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal");
            var bar = scene.Page.Locator(".action-bar").First;
            await ShowAsync(scene, bar.Locator("[title='Status']").First, 1100);
            await ShowAsync(scene, bar.Locator("[title='Priority']").First, 1100);
            await ShowAsync(scene, bar.Locator(".text-muted.small").First, 1300);
            await ShowAsync(scene, bar.Locator("button").Filter(new() { HasTextString = "Merge" }).First, 1100);
            await ShowAsync(scene, bar.Locator("button.btn-danger").First, 1300);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await ShowAsync(scene, Id(scene, "ticket-details"), 2500);
            await ShowAsync(scene, Id(scene, "ticket-details").Locator("button.btn-primary").First, 1800);
        });

        await scene.StepAsync("read-3", async () =>
        {
            var conversation = CardWith(scene, "Conversation");
            await ToLocatorAsync(scene, conversation);
            await ShowAsync(scene, conversation, 2800);
            await ToLocatorAsync(scene, Id(scene, "ticket-files"));
            await ShowAsync(scene, Id(scene, "ticket-files"), 2600);
            var history = CardWith(scene, "History");
            await ToLocatorAsync(scene, history);
            await ShowAsync(scene, history, 2800);
        });

        await scene.StepAsync("read-4", async () =>
        {
            var requester = CardWith(scene, "Requester");
            await ToLocatorAsync(scene, requester);
            await ShowAsync(scene, requester, 4500);
        });
    }

    private static async Task ReplyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal");
            await ToAsync(scene, "ticket-reply-body");
            await ShowAsync(scene, scene.Page.Locator("[aria-label='Who sees it']").First, 2000);
            await scene.ClickAsync(scene.Page.Locator("label[for='ticket-reply-public']").First, pauseAfter: 800);
            await scene.TypeAsync(Id(scene, "ticket-reply-body"), "Hello Alex, could you tell us which browser you use? We reset the sign-in on our side.", delay: 40);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await ShowAsync(scene, Id(scene, "ticket-reply-files"), 1800);
            await scene.ClickAsync(Id(scene, "ticket-reply-status"), pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "ticket-reply-status"), "Waiting for the requester");
            await scene.PauseAsync(1200);
            await SendReplyAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            var conversation = CardWith(scene, "Conversation");
            await ToLocatorAsync(scene, conversation);
            await ShowAsync(scene, conversation, 2500);
            await ShowAsync(scene, Text(scene, "Not delivered yet"), 3000);
        });
    }

    private static async Task NoteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("note-1", async () =>
        {
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal");
            await ToAsync(scene, "ticket-reply-body");
            await scene.ClickAsync(scene.Page.Locator("label[for='ticket-reply-note']").First, pauseAfter: 1500);
            await scene.TypeAsync(Id(scene, "ticket-reply-body"), "@jamie the customer is on an old browser, can you call them tomorrow?", delay: 45);
            await scene.PauseAsync(1500);
            await SendReplyAsync(scene);
        });

        await scene.StepAsync("note-2", async () =>
        {
            var conversation = CardWith(scene, "Conversation");
            await ToLocatorAsync(scene, conversation);
            await ShowAsync(scene, conversation.Locator(".badge[title*='Seen only']").First, 2200);
            var older = conversation.Locator(".timeline-entry").Filter(new() { HasTextString = "Asked the customer to clear the browser cache" }).First;
            await ToLocatorAsync(scene, older);
            await scene.ClickAsync(older.Locator("button[data-title='Redact']").First, pauseAfter: 2500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, 1500);
            await scene.ClickAsync(ModalButton(scene, "^\\s*Cancel\\s*$"), pauseAfter: 900);
        });
    }

    private static async Task TemplatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tpl-1", async () =>
        {
            await MenuAsync(scene, "Messaging", "Templates");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Template" }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "MessageTemplate_Name"), "Ask for details", delay: 90);
            await scene.TypeAsync(Id(scene, "MessageTemplate_Body"), "Thanks for getting in touch. Could you send us a screenshot of the message you see, and tell us when it started?", delay: 30);
            await scene.PauseAsync(700);
            await scene.ClickAsync(Id(scene, "MessageTemplate_Scope"), pauseAfter: 2000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "MessageTemplate_Scope"), "Tickets");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            await ToAsync(scene, "MessageTemplate_StatusId");
            await ShowAsync(scene, Text(scene, "For a template used on tickets"), 2200);
            await scene.ClickAsync(Id(scene, "MessageTemplate_StatusId"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "MessageTemplate_StatusId"), "Waiting for the requester");
            await ShowAsync(scene, Row(scene, "MessageTemplate_PriorityId"), 1500);
            await ShowAsync(scene, Picker(scene.Page, "team-picker-MessageTemplate-TeamId"), 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").Filter(new() { HasTextString = "Save" }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            await OpenTicketAsync(scene, "Invoice shows the wrong billing address");
            await ToAsync(scene, "ticket-reply-template");
            await scene.ClickAsync(Id(scene, "ticket-reply-template"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "ticket-reply-template"), "Ask for details");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Id(scene, "ticket-reply-body"), 1800);
            await ShowAsync(scene, Id(scene, "ticket-reply-status"), 2200);
        });
    }

    private static async Task ChangeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("chg-1", async () =>
        {
            await OpenTicketAsync(scene, "Invoice shows the wrong billing address");
            await ToLocatorAsync(scene, SideCard(scene));
            foreach (var id in new[] { "ticket-status", "ticket-priority", "ticket-desk" })
            {
                await scene.ClickAsync(SideSelect(scene, id), pauseAfter: 1400);
                await scene.Page.Keyboard.PressAsync("Escape");
            }

            var team = SideCard(scene).Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#team-picker-TeamId") }).First;
            await scene.ClickAsync(team.Locator("button.dropdown-toggle").First, pauseAfter: 1300);
            await scene.ClickAsync(team.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*Customer Support\\s*$") }).First, pauseAfter: 700);
            await scene.Page.Keyboard.PressAsync("Escape");
            await PickAsync(scene, "user-picker-AssigneeId", "Priya", "Priya Patel");
            await scene.Page.Keyboard.PressAsync("Escape");
            await SaveSideAsync(scene);
            await ToLocatorAsync(scene, SideCard(scene));
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Assign to Me" }).First, 2000);
        });

        await scene.StepAsync("chg-2", async () =>
        {
            await OpenTicketAsync(scene, "Printer on floor 2 is offline");
            await ToLocatorAsync(scene, SideCard(scene));
            var first = SideCard(scene).Locator("select:visible").Filter(new() { HasTextString = "Network" }).First;
            await scene.ClickAsync(first, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(first, "Network");
            await scene.PauseAsync(900);
            await SaveSideAsync(scene);
            await ToLocatorAsync(scene, SideCard(scene));
            var apply = scene.Page.Locator("button").Filter(new() { HasTextString = "Apply the Category's Routing" }).First;
            await ShowAsync(scene, apply, 2500);
            await scene.ClickAndWaitForNavigationAsync(apply);
            await scene.PauseAsync(1500);
            await ToLocatorAsync(scene, SideCard(scene));
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal");
            await ToLocatorAsync(scene, SideCard(scene));
            await ShowAsync(scene, SideCard(scene).Locator("dl").First, 2600);
            await OpenListAsync(scene);
            await ChooseFilterAsync(scene, "tickets-state", "Solved", 1200);
            await scene.ClickAndWaitForNavigationAsync(TicketRow(scene, "How do I change my delivery address?").Locator(".summary .me-2 a .text-muted").First);
            await scene.PauseAsync(1200);
            await ToLocatorAsync(scene, SideCard(scene));
            await ShowAsync(scene, SideCard(scene).Locator("dl").First, 3000);
        });
    }

    private static async Task LifeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // A second agent, signed in as jamie, has the same ticket open while the first step plays.
        var jamie = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1920, Height = 1080 } });
        var other = await jamie.NewPageAsync();
        await other.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await other.Locator("#LoginForm_UserName, input[name='LoginForm.UserName']").First.FillAsync("jamie");
        await other.Locator("#LoginForm_Password, input[name='LoginForm.Password']").First.FillAsync("Password1!");
        await other.Locator("form button[type=submit], form input[type=submit]").Filter(new() { HasNot = other.Locator("[formaction]") }).Last.ClickAsync();
        await other.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await other.GotoAsync(BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await other.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Cannot sign in to the customer portal" }).Locator(".summary .me-2 a").First.ClickAsync();
        await other.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("live-1", async () =>
        {
            await OpenTicketAsync(scene, "Cannot sign in to the customer portal");
            var presence = Id(scene, "ticket-presence");
            await Assertions.Expect(presence).ToContainTextAsync("Also viewing", new() { Timeout = 20000 });
            await ShowAsync(scene, presence, 2500);

            // jamie starts to write: the check-in of her page says so at once, ours picks it up with the next one.
            await other.Locator("#ticket-reply-body").FillAsync("Hello Alex, I am looking at this now.");
            await other.EvaluateAsync("() => { const box = document.getElementById('ticket-presence'); const data = new FormData(); data.append('__RequestVerificationToken', document.querySelector('input[name=\"__RequestVerificationToken\"]').value); data.append('writing', 'true'); return fetch(box.dataset.url, { method: 'POST', body: data }); }");
            await Assertions.Expect(presence).ToContainTextAsync("is writing on this ticket", new() { Timeout = 25000 });
            await ShowAsync(scene, presence, 2500);

            // jamie changes the status and saves.
            await other.Locator("#ticket-status").SelectOptionAsync(new SelectOptionValue { Label = "Open" });
            await other.Locator(".card").Filter(new() { Has = other.Locator("h2").Filter(new() { HasTextString = "Ticket" }) }).Last
                .Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First.ClickAsync();
            await other.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Assertions.Expect(presence).ToContainTextAsync("This ticket changed since you opened it", new() { Timeout = 25000 });
            await ShowAsync(scene, presence, 2800);
            await scene.ClickAndWaitForNavigationAsync(presence.Locator("a").Filter(new() { HasTextString = "Reload" }).First);
            await scene.PauseAsync(1500);
        });

        await jamie.CloseAsync();

        await scene.StepAsync("life-1", async () =>
        {
            await ToLocatorAsync(scene, SideCard(scene));
            await scene.ClickAsync(SideSelect(scene, "ticket-status"), pauseAfter: 1600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(SideSelect(scene, "ticket-status"), "Solved");
            await scene.PauseAsync(1000);
            await SaveSideAsync(scene);
            await scene.Page.EvaluateAsync("window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator(".action-bar [title='Status']").First, 2000);
        });

        await scene.StepAsync("life-2", async () =>
        {
            await OpenListAsync(scene);
            await ChooseFilterAsync(scene, "tickets-state", "Closed", 1200);
            await scene.ClickAndWaitForNavigationAsync(TicketRow(scene, "Update my e-mail address").Locator(".summary .me-2 a .text-muted").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".alert").Filter(new() { HasTextString = "This ticket is closed" }).First, 3000);
            var delete = scene.Page.Locator(".action-bar button.btn-danger").First;
            await ShowAsync(scene, delete, 1200);
            await scene.ClickAsync(delete, pauseAfter: 2500);
            await scene.ClickAsync(ModalButton(scene, "^\\s*Cancel\\s*$"), pauseAfter: 900);
        });
    }
}
