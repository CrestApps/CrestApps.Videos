using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. They work on the transactions of four invoices
/// (INV-1002 to INV-1005) and leave them in the state the next video starts from, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/transactions";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-summary", SummaryAsync),
        ("05-payment", PaymentAsync),
        ("06-credit", CreditAsync),
        ("07-adjust", AdjustAsync),
        ("08-remind", RemindAsync),
        ("10-close", CloseAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text, bool last)
    {
        var buttons = scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text });
        return last ? buttons.Last : buttons.First;
    }

    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        for (var i = 0; i < groups.Length; i++)
        {
            var button = NavButton(scene, groups[i], i > 0);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(500);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    // The block of a field in the cards on the right: its label, the box and the hint.
    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Sum(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(label)}\\s*$") }).First.Locator("xpath=following-sibling::dd[1]");

    private static ILocator Entry(Scene scene, string heading)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = "Timeline" }).First
            .Locator("xpath=following-sibling::ul[1]/li").Filter(new() { HasTextString = heading }).First;

    private static ILocator Btn(Scene scene, string text)
        => scene.Page.Locator("main button[type=submit], .card button[type=submit]").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(text)}\\s*$") }).First;

    private static ILocator Message(Scene scene) => scene.Page.Locator(".message, .alert, .notification, [role=alert]").First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // Opens the transaction of an invoice from the list, before the capture starts.
    private static async Task OpenTxAsync(Scene scene, string number)
    {
        await scene.OpenAsync(List);
        await scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = $"INV-{number}" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Task.Delay(800);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce"], List);
            await scene.PauseAsync(600);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1002" }).First;
            await ShowAsync(scene, row, "Invoice INV-1002", 1200);
            await ShowAsync(scene, row.Locator(".badge").First, "Status", 1300);
            await ShowAsync(scene, row.Locator("a", new() { HasTextString = "Manage" }).First, "Manage", 1000);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var search = scene.Page.Locator("input[name='Options.Search']");
            await TypeInAsync(scene, search, "1005", 80);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(1500);
            search = scene.Page.Locator("input[name='Options.Search']");
            await search.FillAsync(string.Empty);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(600);
            var status = scene.Page.Locator("select[name='Options.Status']");
            await OpenListAsync(scene, status, rows: 8, pauseAfter: 2200);
            await CloseListAsync(scene, status);
        });

        await scene.StepAsync("list-3", async () =>
        {
            var source = scene.Page.Locator("select[name='Options.Source']");
            await OpenListAsync(scene, source, rows: 4, pauseAfter: 2200);
            await CloseListAsync(scene, source);
            var link = scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "INV-1002" }).First;
            await ShowAsync(scene, link, "Title", 1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1002" }).First.Locator("a", new() { HasTextString = "Manage" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task SummaryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1002");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sum-1", async () =>
        {
            foreach (var label in new[] { "Owner", "Payer", "Source", "Reference", "Total", "Paid", "Outstanding" })
            {
                await ShowAsync(scene, Sum(scene, label), label, 900);
            }
        });

        await scene.StepAsync("sum-2", async () =>
        {
            foreach (var label in new[] { "Tax", "Part payments", "Created", "Due", "Invoice", "Reminders sent" })
            {
                await ShowAsync(scene, Sum(scene, label), label, 800);
            }

            await ScrollToAsync(Entry(scene, "Created"), "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Entry(scene, "Created"), "Created", 1600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PaymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1002");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Record an offline payment"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, CardOf(scene, "Record an offline payment").Locator(".card-header"), "Record an offline payment", 1000);
            await TypeInAsync(scene, scene.Page.Locator("#Amount"), "250.00", 90);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Amount")), "Amount", 1200);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#PaymentMethod"), "Check", 90);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#PaymentMethod")), "Payment method", 1000);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#ReceivedAt")), "Received", 1000);
            await TypeInAsync(scene, scene.Page.Locator("#Reference"), "Check 1042", 60);
            await TypeInAsync(scene, scene.Page.Locator("#Note"), "Thank you for your payment", 40);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Record Payment"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Sum(scene, "Paid"), "Paid", 1000);
            await ScrollToAsync(Entry(scene, "Payment received"), "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Entry(scene, "Payment received"), "Payment received", 2000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task CreditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1003");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cred-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Record an offline payment"), "start");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.Locator("#Amount"), "450.00", 90);
            await scene.ClickAsync(scene.Page.Locator("label[for='CreditExcess']"), pauseAfter: 400);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#CreditExcess")), "Customer credit", 1800);
            await TypeInAsync(scene, scene.Page.Locator("#PaymentMethod"), "Bank transfer", 60);
        });

        await scene.StepAsync("cred-2", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Record Payment"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Sum(scene, "Settled"), "Settled", 2200);
        });

        await scene.StepAsync("cred-3", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + List);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1004" }).First.Locator("a", new() { HasTextString = "Manage" }).First);
            await scene.PauseAsync(700);
            var card = CardOf(scene, "Apply customer credit");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, card, "Apply customer credit", 1800);
            await scene.ClickAsync(card.Locator("button[type=submit]").First, pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Sum(scene, "Paid"), "Paid", 1400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AdjustAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1002");
        await scene.StartCaptureAsync();

        await scene.StepAsync("adj-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Adjust or waive"), "start");
            await scene.PauseAsync(900);
            var kind = scene.Page.Locator("#AdjustmentKind");
            await OpenListAsync(scene, kind, rows: 4, pauseAfter: 1800);
            await CloseListAsync(scene, kind);
            await PickAsync(scene, kind, "Discount", pauseAfter: 500);
            await TypeInAsync(scene, scene.Page.Locator("#AdjustmentAmount"), "50.00", 90);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#AdjustmentAmount")), "Amount", 1400);
            await TypeInAsync(scene, scene.Page.Locator("#AdjustmentReason"), "Loyal customer discount", 40);
        });

        await scene.StepAsync("adj-2", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Adjust"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Sum(scene, "Adjusted"), "Adjusted", 1500);
            await ShowAsync(scene, Sum(scene, "Outstanding"), "Outstanding", 1200);
        });

        await scene.StepAsync("back-1", async () =>
        {
            var entry = Entry(scene, "Adjusted");
            await ScrollToAsync(entry, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, entry.Locator("input[type=text], textarea").First, "Discount given by mistake", 45);
            await scene.ClickAsync(entry.Locator("button[type=submit]").First, pauseAfter: 200);
            await ConfirmAsync(scene);
        });

        await scene.StepAsync("back-2", async () =>
        {
            await scene.PauseAsync(600);
            await ScrollToAsync(Entry(scene, "Taken back"), "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Taken back" }).First, "Taken back", 1500);
            await ShowAsync(scene, Entry(scene, "Taken back"), "Taken back", 1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task RemindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1004");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rem-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Send a reminder"), "start");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Btn(scene, "Send Reminder"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1000);
            await ScrollToAsync(CardOf(scene, "Send the invoice"), "center");
            await scene.PauseAsync(700);
            await scene.MoveToAsync(Btn(scene, "Send Invoice"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rem-2", async () =>
        {
            var card = CardOf(scene, "Scheduled reminders");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, card, "Scheduled reminders", 1600);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Pause Reminders"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("rem-3", async () =>
        {
            var card = CardOf(scene, "Scheduled reminders");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, card, "Paused", 1600);
            await ShowAsync(scene, Sum(scene, "Reminders sent"), "Reminders sent", 1400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task CloseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenTxAsync(scene, "1004");
        await scene.StartCaptureAsync();

        await scene.StepAsync("close-1", async () =>
        {
            var card = CardOf(scene, "Add a note");
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, card.Locator("textarea").First, "Customer asked to pay the rest by phone", 40);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Note"));
            await scene.PauseAsync(700);
            await ScrollToAsync(Entry(scene, "Note"), "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Entry(scene, "Note"), "Note", 1500);
        });

        await scene.StepAsync("close-2", async () =>
        {
            await ScrollToAsync(Btn(scene, "Mark as Paid"), "center");
            await scene.PauseAsync(800);
            await scene.ClickAsync(Btn(scene, "Mark as Paid"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(800);
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".card-header .badge").First, "Paid", 1500);
        });

        await scene.StepAsync("close-3", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + List);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "INV-1005" }).First.Locator("a", new() { HasTextString = "Manage" }).First);
            await scene.PauseAsync(600);
            var reason = scene.Page.Locator("input[name='note']");
            await ScrollToAsync(reason, "center");
            await scene.PauseAsync(800);
            await TypeInAsync(scene, reason, "Job canceled by the customer", 40);
            await scene.ClickAsync(Btn(scene, "Cancel Transaction"), pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(800);
            await ScrollToAsync(Btn(scene, "Cancel Transaction"), "center");
            await scene.PauseAsync(1200);
        });

        await scene.HoldAsync(2);
    }
}
