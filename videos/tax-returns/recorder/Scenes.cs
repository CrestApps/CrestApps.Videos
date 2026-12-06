using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. They work on the returns of the seed (see README):
/// 04-prepare prepares the December return, 05-read reads the October draft, 06-file marks it ready and filed, 07-pay
/// records its payment and 08-amend reads the September amendment, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/taxation/returns";
    private const string Washington = "Washington sales and use tax";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-prepare", PrepareAsync),
        ("05-read", ReadAsync),
        ("06-file", FileAsync),
        ("07-pay", PayAsync),
        ("08-amend", AmendAsync),
        ("09-perm", PermAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // Opens the menu groups that are closed, then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        foreach (var group in groups)
        {
            var button = NavButton(scene, group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 500);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(700);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    // The block of a field: its label, the box and the hint.
    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    // A period of the list, such as "Washington sales and use tax · 2026-10".
    private static ILocator Period(Scene scene, string registration, string period)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = registration + " · " + period }).First;

    private static ILocator Button(Scene scene, string name, bool exact = true)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = exact }).First;

    // A card of the return page, by its header.
    private static ILocator Panel(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextString = title }) }).First;

    // The value that goes with a label of the top card.
    private static ILocator Value(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextString = label }).First.Locator("xpath=following-sibling::dd[1]");

    // A badge of a row, by its tooltip (Bootstrap moves the title to data-bs-original-title).
    private static ILocator Tip(ILocator row, string title)
        => row.Locator($"[title='{title}'], [data-bs-original-title='{title}']").First;

    private static ILocator Badge(Scene scene, string text)
        => scene.Page.Locator(".card-header .badge").Filter(new() { HasTextString = text }).First;

    // Opens a period of the list that has a return, before the camera runs.
    private static async Task OpenReturnAsync(Scene scene, string registration, string period)
    {
        await scene.OpenAsync(List);
        await Period(scene, registration, period).GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }).ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(600);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], List);
            await scene.PauseAsync(1200);
            var july = Period(scene, Washington, "2026-07");
            await ShowAsync(scene, july, "Washington sales and use tax · 2026-07", 2000);
            await ShowAsync(scene, july.Locator("span.text-muted").First, "Return form", 1500);
            await ShowAsync(scene, Tip(july, "Status"), "Status", 1500);
            await ShowAsync(scene, Tip(july, "Due date"), "Due date", 1800);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var july = Period(scene, Washington, "2026-07");
            await ShowAsync(scene, Tip(july, "Amount due"), "Amount due", 1800);

            var september = Period(scene, Washington, "2026-09");
            await ShowAsync(scene, Tip(september, "Left to pay"), "Left to pay", 1800);
            await ShowAsync(scene, Tip(september, "Amendment"), "Amendment 1", 1800);

            var annual = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Annual return" }).First;
            await ScrollToAsync(annual, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, annual.Locator(".badge").Last, "Annual return", 2200);
            await ShowAsync(scene, annual.GetByRole(AriaRole.Button, new() { Name = "Prepare" }), "Prepare", 1800);

            await ScrollToAsync(september, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, september.GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }), "Open", 1800);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(900);
            var years = scene.Page.Locator(".btn-group.filter button.dropdown-toggle").First;
            await scene.ClickAsync(years, pauseAfter: 2600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);

            var search = scene.Page.Locator("input[type=search], input[placeholder*='Search' i]").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "idaho", delay: 120);
            await scene.PauseAsync(1800);
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("main a, main button").Filter(new() { HasTextString = "Tax Registrations" }).First, "Tax Registrations", 2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PrepareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prep-1", async () =>
        {
            var december = Period(scene, Washington, "2026-12");
            await ScrollToAsync(december, "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, december, "Not prepared", 1800);
            await scene.ClickAndWaitForNavigationAsync(december.GetByRole(AriaRole.Button, new() { Name = "Prepare" }));
            await scene.PauseAsync(1800);
            await ShowAsync(scene, Badge(scene, "Draft"), "Draft", 2200);
        });

        await scene.StepAsync("prep-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("No module gave figures for the period: the return is empty.").First, "The return is empty", 3000);
            await ShowAsync(scene, Panel(scene, "Figures of the period"), "Figures of the period", 2400);
            await ScrollToAsync(Button(scene, "Prepare Again"), "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Button(scene, "Prepare Again"), "Prepare Again", 2800);
        });

        await scene.StepAsync("prep-3", async () =>
        {
            await ShowAsync(scene, Button(scene, "Delete"), "Delete", 3200);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Back"));
            await scene.PauseAsync(900);
            var december = Period(scene, Washington, "2026-12");
            await ScrollToAsync(december, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, december, "Draft", 2600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            var october = Period(scene, Washington, "2026-10");
            await ScrollToAsync(october, "center");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(october.GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }));
            await scene.PauseAsync(1200);
            var top = Panel(scene, "Washington sales and use tax");
            await ShowAsync(scene, top.Locator(".card-header").First, "Registration, form and period", 2600);

            foreach (var label in new[] { "Due date", "Registration number", "Amount due", "Paid", "Left to pay" })
            {
                await ShowAsync(scene, Value(scene, label), label, 1500);
            }
        });

        await scene.StepAsync("read-2", async () =>
        {
            var figures = Panel(scene, "Figures of the period");
            await ScrollToAsync(figures, "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, figures.Locator("thead").First, "Figure, tax type, amount, tax", 2200);
            await ShowAsync(scene, figures.Locator("tr").Filter(new() { HasTextString = "Taxable sales" }).First, "Taxable sales", 2200);
            await ShowAsync(scene, figures.Locator("tr").Filter(new() { HasTextString = "use tax" }).First, "Purchases subject to use tax", 2400);
        });

        await scene.StepAsync("read-3", async () =>
        {
            var boxes = Panel(scene, "Boxes of the return");
            await ScrollToAsync(boxes, "start");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, boxes.Locator("tr").Filter(new() { HasTextString = "TaxableSales" }).First, "Worked out from the figures", 2200);
            await ShowAsync(scene, boxes.Locator("tr").Filter(new() { HasTextString = "TotalTax" }).First, "Total tax", 1800);
            var amountDue = boxes.Locator("tr").Filter(new() { HasTextString = "AmountDue" }).First;
            await ScrollToAsync(amountDue, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, amountDue, "Amount due", 2800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenReturnAsync(scene, Washington, "2026-10");
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await ScrollToAsync(Button(scene, "Mark Ready to File"), "center");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Mark Ready to File"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Badge(scene, "Ready to file"), "Ready to file", 2400);
            await ScrollToAsync(Button(scene, "Reopen"), "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Button(scene, "Reopen"), "Reopen", 2800);
        });

        await scene.StepAsync("file-2", async () =>
        {
            var card = Panel(scene, "Mark as Filed");
            await ScrollToAsync(scene.Page.Locator("legend").Filter(new() { HasTextString = "Mark as Filed" }).First, "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#filedOn")), "Filed on", 2400);
            var confirmation = scene.Page.Locator("#confirmationNumber");
            await scene.ClickAsync(confirmation, pauseAfter: 300);
            await scene.TypeAsync(confirmation, "WA-2610-8842", delay: 90);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(confirmation), "Confirmation number", 3600);
        });

        await scene.StepAsync("file-3", async () =>
        {
            await ScrollToAsync(Button(scene, "Mark as Filed"), "center");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Mark as Filed"));
            await scene.PauseAsync(1500);
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Badge(scene, "Filed"), "Filed", 2200);
            await ShowAsync(scene, Value(scene, "Filed on"), "Filed on", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenReturnAsync(scene, Washington, "2026-10");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            var payments = Panel(scene, "Payments");
            await ScrollToAsync(payments, "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, payments.Locator("p.hint").First, "Recording a payment moves no money", 3200);

            await SetAsync(scene, "#TaxReturnPaymentEntry_Amount", "2847.00");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#TaxReturnPaymentEntry_PaidOn")), "Paid on", 1800);
            await SetAsync(scene, "#TaxReturnPaymentEntry_Reference", "EFT 90210");
            await SetAsync(scene, "#TaxReturnPaymentEntry_Method", "ACH debit");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#TaxReturnPaymentEntry_Method")), "Method", 2200);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Record Payment"));
            await scene.PauseAsync(1500);
            var payments = Panel(scene, "Payments");
            await ScrollToAsync(payments, "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, payments.Locator("tbody tr").First, "The payment", 2600);
            await ShowAsync(scene, payments.GetByRole(AriaRole.Button, new() { Name = "Remove" }).First, "Remove", 2400);
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Value(scene, "Paid"), "Paid", 1800);
            await ShowAsync(scene, Value(scene, "Left to pay"), "Left to pay", 2400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task SetAsync(Scene scene, string selector, string value)
    {
        var box = scene.Page.Locator(selector);
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: 90);
        await scene.PauseAsync(500);
    }

    private static async Task AmendAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenReturnAsync(scene, Washington, "2026-10");
        await scene.StartCaptureAsync();

        await scene.StepAsync("amd-1", async () =>
        {
            await ScrollToAsync(Button(scene, "Amend"), "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Button(scene, "Amend"), "Amend", 3600);
            await ShowAsync(scene, Panel(scene, "Payments").Locator("tbody tr").First, "Recorded payment", 2400);
        });

        await scene.StepAsync("amd-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Back"));
            await scene.PauseAsync(900);
            var september = Period(scene, Washington, "2026-09");
            await ScrollToAsync(september, "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Tip(september, "Amendment"), "Amendment 1", 1800);
            await ShowAsync(scene, Tip(september, "Left to pay"), "Left to pay", 1800);
            await scene.ClickAndWaitForNavigationAsync(september.GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".card-header").First, "Amendment 1 of 2026-09", 2400);
            await ShowAsync(scene, Value(scene, "Left to pay"), "Left to pay", 1800);
            await ShowAsync(scene, scene.Page.GetByText("Corrects the return filed on").First, "The return it corrects", 3200);
        });

        await scene.StepAsync("amd-3", async () =>
        {
            var payments = Panel(scene, "Payments");
            await ScrollToAsync(payments, "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.GetByText("Paid with the return this one corrects").First, "Paid with the first return", 3200);
            await ScrollToAsync(scene.Page.Locator("div.card").First, "start");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Open it"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Badge(scene, "Amended"), "Amended", 3400);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PermAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoMenuAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Row(scene, "Bookkeeper"), "Bookkeeper", 1800);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Bookkeeper").Locator("a.edit"));
            await scene.PauseAsync(1200);
            var manage = scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage tax returns" }).Last;
            await ScrollToAsync(manage, "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, manage, "Manage tax returns", 3600);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var file = scene.Page.Locator("tr").Filter(new() { HasTextString = "File tax returns" }).Last;
            await ScrollToAsync(file, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, file, "File tax returns", 3600);
        });

        await scene.HoldAsync(2);
    }
}
