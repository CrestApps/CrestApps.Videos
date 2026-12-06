using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // A card of an edit form, found by the title in its header.
    private static ILocator CardWith(Scene scene, string heading)
        => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(heading) + "\\s*$") }) }).First;

    private static ILocator BoardCard(Scene scene, string text)
        => scene.Page.Locator("article.ticket-board-card").Filter(new() { HasTextString = text }).First;

    private static ILocator BoardColumn(Scene scene, string name)
        => scene.Page.Locator("section.ticket-board-column")
            .Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }) }).First;

    private static ILocator BoardCards(Scene scene, string column) => BoardColumn(scene, column).Locator(".ticket-board-cards").First;

    // The column editor's column at a position, whatever its ids say after columns were removed.
    private static ILocator EditorColumn(Scene scene, int index) => scene.Page.Locator("li[data-board-column]").Nth(index);

    private static async Task WaitForBoardAsync(Scene scene, int pause = 1200)
    {
        await scene.Page.Locator("section.ticket-board-column").First.WaitForAsync(new() { Timeout = 20000 });

        // Dragging a card must not select the text of the cards it passes over.
        await scene.Page.AddStyleTagAsync(new() { Content = ".ticket-board, .ticket-board * { user-select: none; }" });
        await scene.PauseAsync(pause);
    }

    // Clicks a button that leads to a board: the page never settles on a quiet network (the board keeps a live connection), so wait for the board itself.
    private static async Task ClickToBoardAsync(Scene scene, ILocator target, int pause = 1200)
    {
        await scene.ClickAsync(target, pauseAfter: 0);
        await scene.Page.WaitForURLAsync(new Regex("/Admin/tickets/board/"), new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 20000 });
        await WaitForBoardAsync(scene, pause);
    }

    // From the admin menu to the list of boards.
    private static async Task OpenBoardsAsync(Scene scene)
    {
        await MenuAsync(scene, "Service Desk", "Boards");
        await scene.PauseAsync(900);
    }

    // Opens a board of the list with its Open button.
    private static async Task OpenBoardAsync(Scene scene, string name)
    {
        await OpenBoardsAsync(scene);
        await ClickToBoardAsync(scene, RowOf(scene, name).Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*Open\\s*$") }).First);
    }

    private static async Task DragCardAsync(Scene scene, string card, string column)
    {
        await ToLocatorAsync(scene, BoardCard(scene, card));
        await scene.DragToAsync(BoardCard(scene, card), BoardCards(scene, column));
        await scene.PauseAsync(1200);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await OpenBoardsAsync(scene);
            await ShowAsync(scene, RowOf(scene, "Service desk"), 3500);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var row = RowOf(scene, "Service desk");
            ILocator Button(string text) => row.Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

            await ShowAsync(scene, Button("Open"), 1000);
            await scene.MoveToAsync(Button("Pin to Menu"));
            await ShowAsync(scene, Button("Pin to Menu"), 1800);
            await ShowAsync(scene, Button("Edit"), 900);
            await ShowAsync(scene, Button("Delete"), 900);
        });
    }

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await OpenBoardAsync(scene, "Service desk");
            await ShowAsync(scene, scene.Page.Locator("[data-board-columns]").First, 3500);

            // The board is wider than the window: the last column, Solved, is at the right.
            var columns = scene.Page.Locator("[data-board-columns]").First;
            await columns.EvaluateAsync("e => e.scrollTo({ left: e.scrollWidth, behavior: 'smooth' })");
            await scene.PauseAsync(2500);
            await columns.EvaluateAsync("e => e.scrollTo({ left: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("read-2", async () =>
        {
            await ShowAsync(scene, BoardCard(scene, "Laptop will not start"), 4200);
            await ShowAsync(scene, BoardCard(scene, "Printer on floor 2"), 3000);
        });

        await scene.StepAsync("read-3", async () =>
        {
            await scene.ClickAsync(Id(scene, "ticket-board-search"), pauseAfter: 500);
            await scene.TypeAsync(Id(scene, "ticket-board-search"), "printer", delay: 110);
            await scene.PauseAsync(2200);
            await ShowAsync(scene, scene.Page.Locator("[data-board-columns]").First, 1800);
            await Id(scene, "ticket-board-search").FillAsync("");
            await Id(scene, "ticket-board-search").PressAsync("Enter");
            await scene.PauseAsync(1500);

            await scene.ClickAsync(Id(scene, "ticket-board-assignee"), pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "ticket-board-assignee"), "Unassigned tickets");
            await scene.PauseAsync(2200);
            await scene.SelectAsync(Id(scene, "ticket-board-assignee"), "Anybody's tickets");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("read-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-board-hidden-statuses]").First, 3800);
        });
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // A second agent, signed in as marcus, has the ticket T-4 open and will change its status.
        var second = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1920, Height = 1080 } });
        var other = await second.NewPageAsync();
        await other.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await other.Locator("#LoginForm_UserName, input[name='LoginForm.UserName']").First.FillAsync("marcus");
        await other.Locator("#LoginForm_Password, input[name='LoginForm.Password']").First.FillAsync("Password1!");
        await other.Locator("form button[type=submit], form input[type=submit]").Filter(new() { HasNot = other.Locator("[formaction]") }).Last.ClickAsync();
        await other.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await other.GotoAsync(BaseUrl + "/Admin/tickets", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await other.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Need access to the reporting system" }).Locator(".summary .me-2 a").First.ClickAsync();
        await other.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("move-1", async () =>
        {
            await OpenBoardAsync(scene, "Service desk");
            await DragCardAsync(scene, "Printer on floor 2", "Open");
            await Assertions.Expect(BoardColumn(scene, "Open").Locator("article").Filter(new() { HasTextString = "Printer on floor 2" })).ToBeVisibleAsync(new() { Timeout = 15000 });
            await scene.PauseAsync(1200);
            await ShowAsync(scene, BoardCard(scene, "Printer on floor 2"), 2800);
        });

        await scene.StepAsync("move-2", async () =>
        {
            await ToLocatorAsync(scene, BoardCard(scene, "Laptop screen flickers"));
            await scene.ClickAsync(BoardCard(scene, "Laptop screen flickers").Locator(".ticket-board-card-move").First, pauseAfter: 1500);
            await scene.Page.Locator(".modal.show").First.WaitForAsync(new() { Timeout = 10000 });
            await scene.PauseAsync(3500);
            await scene.ClickAsync(ModalButton(scene, "^\\s*Cancel\\s*$"), pauseAfter: 1200);
        });

        await scene.StepAsync("move-3", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, BoardCard(scene, "Need access to the reporting system"), 2200);

            // marcus changes the status and saves.
            await other.Locator("#ticket-status").SelectOptionAsync(new SelectOptionValue { Label = "Open" });
            await other.Locator(".card").Filter(new() { Has = other.Locator("h2").Filter(new() { HasTextString = "Ticket" }) }).Last
                .Locator("button.btn-primary").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First.ClickAsync();
            await other.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await Assertions.Expect(BoardColumn(scene, "Open").Locator("article").Filter(new() { HasTextString = "Need access to the reporting system" })).ToBeVisibleAsync(new() { Timeout = 40000 });
            await scene.PauseAsync(1200);
            await ShowAsync(scene, BoardCard(scene, "Need access to the reporting system"), 3000);
        });

        await second.CloseAsync();
    }

    private static async Task ColumnsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("col-1", async () =>
        {
            await OpenBoardAsync(scene, "Service desk");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Edit Board" }).First);
            await scene.PauseAsync(1200);
            await ToLocatorAsync(scene, CardWith(scene, "Columns"));
            await ShowAsync(scene, scene.Page.Locator("[data-board-columns-section] p.hint").First, 3200);
        });

        await scene.StepAsync("col-2", async () =>
        {
            var column = EditorColumn(scene, 3);
            await ToLocatorAsync(scene, column);
            await ShowAsync(scene, column.Locator("[data-board-handle]").First, 1500);
            await ShowAsync(scene, column.Locator(".btn-group").First, 1800);
            await ShowAsync(scene, column.Locator("input[data-board-column-name]").First, 1500);
            await ShowAsync(scene, column.Locator(".ocat-wrapper").Nth(1), 1500);
            await ShowAsync(scene, column.Locator(".ocat-wrapper").Nth(2), 1800);
            await scene.ClickAsync(column.Locator("input[data-status-name='Waiting for a part']").First, pauseAfter: 1200);
            await ShowAsync(scene, column.Locator(".ocat-wrapper").Nth(2), 2200);
        });

        await scene.StepAsync("col-3", async () =>
        {
            var column = EditorColumn(scene, 3);
            await ShowAsync(scene, column.Locator("[data-board-default-row]").First, 1500);
            await ClickToBoardAsync(scene, Btn(scene, "Save"), 300);

            await DragCardAsync(scene, "Invoice shows the wrong billing address", "On hold");
            await scene.Page.Locator(".modal.show").First.WaitForAsync(new() { Timeout = 10000 });
            await scene.PauseAsync(1500);
            await scene.ClickAsync(ModalButton(scene, "Waiting for a part"), pauseAfter: 500);
            await Assertions.Expect(BoardColumn(scene, "On hold").Locator("article").Filter(new() { HasTextString = "Invoice shows the wrong billing address" })).ToBeVisibleAsync(new() { Timeout = 15000 });
            await scene.PauseAsync(500);
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(600);
            await ShowAsync(scene, BoardColumn(scene, "On hold").Locator("header").First, 3400);
        });
    }

    private static async Task NewBoardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await OpenBoardsAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Board" }).First);
            await scene.PauseAsync(1200);
            await scene.TypeAsync(Id(scene, "TicketBoard_Name"), "IT triage", delay: 40);
            await scene.TypeAsync(Id(scene, "TicketBoard_Description"), "IT requests from new to done.", delay: 30);
            await ShowAsync(scene, Row(scene, "TicketBoard_Order"), 2400);
        });

        await scene.StepAsync("new-2", async () =>
        {
            var sharing = scene.Page.Locator("[data-board-sharing]").First;
            await ToLocatorAsync(scene, sharing);
            await ShowAsync(scene, scene.Page.Locator("label[for='board-sharing-personal']").First, 1500);
            await ShowAsync(scene, scene.Page.Locator("label[for='board-sharing-everybody']").First, 1500);
            await scene.ClickAsync(Id(scene, "board-sharing-team"), pauseAfter: 1000);
            var picker = Picker(scene.Page, "team-picker-TicketBoard-SharedWithTeamId");
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAsync(picker.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "IT Help Desk" }).First, pauseAfter: 900);
            await ShowAsync(scene, sharing.Locator(".hint").First, 2800);
        });

        await scene.StepAsync("new-3", async () =>
        {
            var card = CardWith(scene, "Which Tickets It Shows");
            await ToLocatorAsync(scene, card);
            var desks = Picker(scene.Page, "TicketBoard_DeskIds");
            await scene.ClickAsync(desks.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAsync(desks.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*IT\\s*$") }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Row(scene, "team-picker-TicketBoard-TeamIds"), 1500);
            await ShowAsync(scene, Row(scene, "TicketBoard_ContentTypes"), 1500);
            await ShowAsync(scene, Row(scene, "TicketBoard_Assignee"), 1500);
            await scene.ClickAsync(Id(scene, "TicketBoard_Sort"), pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "TicketBoard_Sort"), "Most urgent first");
            await ShowAsync(scene, card, 2400);
        });

        await scene.StepAsync("new-4", async () =>
        {
            var card = CardWith(scene, "Columns");
            await ToLocatorAsync(scene, card);
            await ShowAsync(scene, card.Locator("ol").First, 3500);

            async Task Rename(int index, string name)
            {
                var input = EditorColumn(scene, index).Locator("input[data-board-column-name]").First;
                await scene.ClickAsync(input, pauseAfter: 300);
                await input.FillAsync("");
                await scene.TypeAsync(input, name);
                await scene.PauseAsync(500);
            }

            await Rename(0, "To do");
            await Rename(1, "Working");
            await scene.ClickAsync(EditorColumn(scene, 2).Locator("[data-board-remove]").First, pauseAfter: 1300);
            await scene.ClickAsync(EditorColumn(scene, 2).Locator("[data-board-remove]").First, pauseAfter: 1500);
            await ShowAsync(scene, card.Locator("ol").First, 2200);
        });

        await scene.StepAsync("new-5", async () =>
        {
            var working = EditorColumn(scene, 1);
            await working.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
            await scene.PauseAsync(300);
            await scene.ClickAsync(working.Locator("input[data-status-name='Waiting for the requester']").First, pauseAfter: 500);

            var done = EditorColumn(scene, 2).Locator("input[data-board-column-name]").First;
            await scene.ClickAsync(done, pauseAfter: 200);
            await done.FillAsync("");
            await scene.TypeAsync(done, "Done", delay: 40);
            await scene.PauseAsync(300);

            var limit = working.Locator("input[type=number]").First;
            await scene.ClickAsync(limit, pauseAfter: 200);
            await scene.TypeAsync(limit, "2", delay: 100);
            await ShowAsync(scene, working.Locator(".ocat-wrapper").Nth(1), 900);

            await ClickToBoardAsync(scene, Btn(scene, "Save"), 300);
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(4000);
        });
    }

    private static async Task PinAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);

        // The video starts on the new board, as the clip before it ended.
        await OpenBoardAsync(scene, "IT triage");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pin-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-board-columns]").First, 2200);
            var counter = BoardColumn(scene, "Working").Locator("header .badge").First;
            await scene.MoveToAsync(counter);
            await ShowAsync(scene, counter, 2000);

            await ClickToBoardAsync(scene, scene.Page.Locator("form button").Filter(new() { HasTextString = "Pin to Menu" }).First, 300);
            await ShowAsync(scene, scene.Page.Locator("form button").Filter(new() { HasTextString = "Unpin" }).First, 1000);
            await ShowAsync(scene, SideLinkLast(scene, "IT triage"), 1800);
        });

        await scene.StepAsync("pin-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Other Boards" }).First, pauseAfter: 700);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").First, 1100);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);

            await MenuAsync(scene, "Service Desk", "Boards");
            await scene.ClickAsync(RowOf(scene, "IT triage").Locator("a.btn-danger").First, pauseAfter: 600);
            await scene.Page.Locator(".modal.show").First.WaitForAsync(new() { Timeout = 10000 });
            await scene.PauseAsync(4000);
        });
    }
}
