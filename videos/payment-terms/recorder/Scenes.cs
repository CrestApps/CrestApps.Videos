using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03-add to 06-manage keep the list of terms (they
/// build on each other), 07-use issues an invoice and 08-deploy adds a step to the plan "Store setup", so record them in
/// order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/commerce/payment-terms";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-kinds", KindsAsync),
        ("05-discount", DiscountAsync),
        ("06-manage", ManageAsync),
        ("07-use", UseAsync),
        ("08-deploy", DeployAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text, bool last)
    {
        var buttons = scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text });
        return last ? buttons.Last : buttons.First;
    }

    // Opens the menu groups that are closed (a group below the first has a top-level twin of the same name: take the
    // last one), then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        for (var i = 0; i < groups.Length; i++)
        {
            var button = NavButton(scene, groups[i], i > 0);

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

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator Term(Scene scene, string name) => scene.Page.Locator($"[id='PaymentTerm_{name}']");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("form button[type=submit].btn-primary").Last;

    private static ILocator RowOf(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { Has = scene.Page.Locator("a", new() { HasTextString = name }) }).First;

    private static ILocator NameLink(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item.item .title a").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 70)
    {
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(500);
    }

    private static async Task SaveAsync(Scene scene, int pause = 1500)
    {
        await ScrollToAsync(SaveBtn(scene), "center");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
        await scene.PauseAsync(pause);
    }

    private static async Task NewTermAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
        await scene.PauseAsync(540);
    }

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce"], List);
            await scene.PauseAsync(720);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(540);
            await ShowAsync(scene, Card(scene, "Term"), "Term", 720);
            await TypeInAsync(scene, Term(scene, "Name"), "Net 30", 54);
            await ShowAsync(scene, Wrap(Term(scene, "Name")), "Name", 1560);
            await TypeInAsync(scene, Term(scene, "Description"), "Our standard terms", 36);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await ShowAsync(scene, Wrap(Term(scene, "Enabled")), "Can be chosen for new documents", 2520);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await ScrollToAsync(Card(scene, "When It Is Due"), "start");
            await scene.PauseAsync(600);
            var kind = Term(scene, "Kind");
            await OpenListAsync(scene, kind, rows: 4, pauseAfter: 1560);
            await CloseListAsync(scene, kind);
            await PickAsync(scene, kind, "A number of days", pauseAfter: 540);
            await TypeInAsync(scene, Term(scene, "Days"), "30", 72);
            await ShowAsync(scene, Wrap(Term(scene, "Days")), "Days", 1320);
            await SaveAsync(scene, 1320);
        });

        await scene.StepAsync("add-4", async () =>
        {
            var row = RowOf(scene, "Net 30");
            await ShowAsync(scene, row, "Net 30", 1320);
            await ShowAsync(scene, row.Locator(".badge").First, "30 days after issue", 1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task KindsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("kind-1", async () =>
        {
            await NewTermAsync(scene);
            await TypeInAsync(scene, Term(scene, "Name"), "Due on receipt", 42);
            await ScrollToAsync(Card(scene, "When It Is Due"), "start");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Wrap(Term(scene, "Kind")), "Due on receipt", 1800);
            await SaveAsync(scene, 1080);
            await ShowAsync(scene, RowOf(scene, "Due on receipt"), "Due on receipt", 1200);
        });

        await scene.StepAsync("kind-2", async () =>
        {
            await NewTermAsync(scene);
            await TypeInAsync(scene, Term(scene, "Name"), "End of month", 42);
            await ScrollToAsync(Card(scene, "When It Is Due"), "start");
            await scene.PauseAsync(480);
            await PickAsync(scene, Term(scene, "Kind"), "End of the month", pauseAfter: 540);
            await TypeInAsync(scene, Term(scene, "Days"), "0", 72);
            await ShowAsync(scene, Wrap(Term(scene, "Days")), "Days", 1560);
            await SaveAsync(scene, 1080);
            await ShowAsync(scene, RowOf(scene, "End of month"), "End of the month", 1320);
        });

        await scene.StepAsync("kind-3", async () =>
        {
            await NewTermAsync(scene);
            await TypeInAsync(scene, Term(scene, "Name"), "15th of next month", 42);
            await ScrollToAsync(Card(scene, "When It Is Due"), "start");
            await scene.PauseAsync(480);
            await PickAsync(scene, Term(scene, "Kind"), "A day of the next month", pauseAfter: 540);
            await TypeInAsync(scene, Term(scene, "DayOfMonth"), "15", 72);
            await ShowAsync(scene, Wrap(Term(scene, "DayOfMonth")), "Day of the next month", 1800);
            await SaveAsync(scene, 1080);
            await ShowAsync(scene, RowOf(scene, "15th of next month"), "Day 15 of the next month", 1320);
        });

        await scene.StepAsync("kind-4", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(2520);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DiscountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("disc-1", async () =>
        {
            await NewTermAsync(scene);
            await TypeInAsync(scene, Term(scene, "Name"), "2/10 Net 30", 48);
            await ScrollToAsync(Card(scene, "When It Is Due"), "start");
            await scene.PauseAsync(480);
            await PickAsync(scene, Term(scene, "Kind"), "A number of days", pauseAfter: 540);
            await TypeInAsync(scene, Term(scene, "Days"), "30", 72);
        });

        await scene.StepAsync("disc-2", async () =>
        {
            await ScrollToAsync(Card(scene, "Early-Payment Discount"), "start");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Early-Payment Discount"), "Early-Payment Discount", 720);
            await TypeInAsync(scene, Term(scene, "DiscountPercent"), "2", 72);
            await ShowAsync(scene, Wrap(Term(scene, "DiscountPercent")), "Discount (%)", 1320);
            await TypeInAsync(scene, Term(scene, "DiscountDays"), "10", 72);
            await ShowAsync(scene, Wrap(Term(scene, "DiscountDays")), "Offered for (days)", 1920);
            await SaveAsync(scene, 1080);
        });

        await scene.StepAsync("disc-3", async () =>
        {
            var row = RowOf(scene, "2/10 Net 30");
            await ShowAsync(scene, row, "2/10 Net 30", 1080);
            await ShowAsync(scene, row.Locator(".badge").Last, "2% within 10 days", 1920);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(NameLink(scene, "Net 30"));
            await scene.PauseAsync(720);
            await TypeInAsync(scene, Term(scene, "Description"), "Our standard terms for companies", 30);
            await SaveAsync(scene, 1560);
        });

        await scene.StepAsync("man-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "15th of next month").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Wrap(Term(scene, "Enabled")), "Can be chosen for new documents", 1080);
            await scene.ClickAsync(scene.Page.Locator("label[for='PaymentTerm_Enabled']"), pauseAfter: 720);
            await SaveAsync(scene, 1080);
            await ShowAsync(scene, RowOf(scene, "15th of next month"), "Turned off", 1800);
        });

        await scene.StepAsync("man-3", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "End of month").Locator("a").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 2160);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").First, pauseAfter: 720);
            var search = scene.Page.Locator("input[type=search], input[placeholder*='Search' i]").First;
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "net", delay: 120);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1440);
            await search.FillAsync(string.Empty);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(900);
        });

        await scene.HoldAsync(2);
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/invoicing");
            await scene.PauseAsync(600);
            var term = scene.Page.Locator("[id='ISite_InvoicingSettings_DefaultPaymentTermId']");
            await OpenListAsync(scene, term, rows: 5, pauseAfter: 1800);
            await CloseListAsync(scene, term);
            await PickAsync(scene, term, "Net 30", pauseAfter: 540);
            await ShowAsync(scene, Wrap(term), "Default payment term", 2160);
            await SaveAsync(scene, 1080);
        });

        await scene.StepAsync("use-2", async () =>
        {
            await GoMenuAsync(scene, ["Commerce"], "/Admin/invoices");
            await scene.PauseAsync(540);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(600);

            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("a, button").Filter(new() { HasTextString = "Add Line" }).First.ClickAsync();
                await scene.Page.Locator("[name='Currency'], #Currency").First.FillAsync("USD");
                await scene.Page.Locator("#ContactName").FillAsync("Fabrikam Inc");
                await scene.Page.Locator("#ContactEmail").FillAsync("ap@fabrikam.example.com");
                await scene.Page.Locator("[name='Lines[0].Name']").FillAsync("Website support, March");
                await scene.Page.Locator("[name='Lines[0].UnitPrice']").FillAsync("600.00");
            });

            await ScrollToAsync(scene.Page.Locator("#PaymentTermId"), "center");
            await scene.PauseAsync(720);
            var term = scene.Page.Locator("#PaymentTermId");
            await OpenListAsync(scene, term, rows: 6, pauseAfter: 1800);
            await CloseListAsync(scene, term);
            await PickAsync(scene, term, "2/10 Net 30", pauseAfter: 540);
            await ShowAsync(scene, Wrap(term), "Payment term", 1920);
            var issue = scene.Page.Locator("button").Filter(new() { HasTextString = "Save and Issue" }).First;
            await scene.ClickAndWaitForNavigationAsync(issue);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("use-3", async () =>
        {
            var due = scene.Page.Locator("dt, th, td, strong, span, div").Filter(new() { HasTextString = "2/10 Net 30" }).Last;
            await ShowAsync(scene, due, "Due", 2160);
            await GoMenuAsync(scene, ["Commerce"], "/Admin/recurring-invoices");
            await scene.PauseAsync(540);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(600);
            var plan = scene.Page.Locator("select[name*='PaymentTerm' i]").First;
            await ScrollToAsync(plan, "center");
            await scene.PauseAsync(600);
            await OpenListAsync(scene, plan, rows: 6, pauseAfter: 1800);
            await CloseListAsync(scene, plan);
            await ShowAsync(scene, Wrap(plan), "Payment term", 1800);
        });

        await scene.StepAsync("use-4", async () =>
        {
            await GoMenuAsync(scene, ["Settings", "Commerce"], "/Admin/Settings/paylater");
            await scene.PauseAsync(600);
            var term = scene.Page.Locator("select[name='ISite.PayLaterSettings.PaymentTermId']").First;
            await ScrollToAsync(term, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Wrap(term), "Payment term", 2160);
            await ShowAsync(scene, Wrap(scene.Page.Locator("[id='ISite_PayLaterSettings_NetTermDays']")), "Net term (days)", 2160);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await GoMenuAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(720);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item a").Filter(new() { HasTextString = "Store setup" }).First);
            await scene.PauseAsync(720);
            await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalSteps']"), pauseAfter: 840);
            await scene.ClickAsync(scene.Page.Locator("#modalSteps a.nav-link[href='#commerce']"), pauseAfter: 840);
            var card = scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextString = "Payment terms" }) }).First;
            await ShowAsync(scene, card, "Payment terms", 2160);
            await scene.ClickAndWaitForNavigationAsync(card.Locator("a.btn"));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            if (await scene.Page.Locator("button.create").CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
                await scene.PauseAsync(900);
            }

            var step = scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Payment terms" }).Last;
            await ShowAsync(scene, step, "Payment terms", 1920);
            await scene.MoveToAsync(scene.Page.Locator("a, button").Filter(new() { HasTextString = "Execute" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.HoldAsync(2);
    }
}
