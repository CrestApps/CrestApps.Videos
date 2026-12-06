using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Check Layouts video, one method per "clip" of storyboard.json. The page New Check Layout is
/// one visit in the script; each clip opens it again and fills in off the camera what the clips before it did, and
/// 07-calibrate saves it. See README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-layout", LayoutAsync),
        ("04-designer", DesignerAsync),
        ("05-payer", PayerAsync),
        ("06-micr", MicrAsync),
        ("07-calibrate", CalibrateAsync),
        ("08-default", DefaultAsync),
    ];

    private const string Layouts = "/Admin/banking/check-layouts";
    private const string NewLayout = "/Admin/banking/check-layouts/create";
    private const string Accounts = "/Admin/banking/accounts";
    private const string Signature = "C:/cavideo/r4/L6/signature.png";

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

    private static ILocator AddButton(Scene scene, string name = "Add Bank Account")
        => scene.Page.Locator("a.btn, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card, fieldset, .ta-card").Filter(new() { Has = scene.Page.Locator("h1,h2,h3,h4,h5,h6,.card-header,legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // The picker with a live search (bootstrap-select): open it, type, pick an option.
    private static async Task PickOwnerAsync(Scene scene, string buttonText, string search, string option)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = buttonText }).First, pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 800);
    }

    // Off the camera: the list, then a row's Edit.
    private static async Task OpenEditOffCameraAsync(Scene scene, string listPath, string row)
    {
        await scene.Page.GotoAsync(BaseUrl + listPath);
        await RowButton(scene, row, "Edit").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/edit/", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs a fake user in off the camera, and saves the session as state-<user>.json in the workspace.
    private static async Task SaveSignInAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State(user) });
        await context.CloseAsync();
    }

    // The confirmation dialog of the admin: its last button confirms.
    private static async Task ConfirmAsync(Scene scene)
        => await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .modal-footer button").Last);

    private static async Task RowMenuAsync(Scene scene, string row, string item)
    {
        await scene.ClickAsync(RowOf(scene, row).Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 900);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(item)}\s*$") }).First, pauseAfter: 1400);
    }

    // A date box takes its digits segment by segment, so the click goes on the month, the left part of the box.
    private static async Task TypeDateAsync(Scene scene, ILocator box, string digits)
    {
        await scene.ClickAsync(box, offsetX: -48, pauseAfter: 400);
        await scene.Page.Keyboard.TypeAsync(digits, new() { Delay = 120 });
        await scene.PauseAsync(500);
    }

    private static ILocator Notice(Scene scene, string text)
        => scene.Page.Locator(".notification, .alert, .toast, .message-error").Filter(new() { HasTextString = text }).First;


    private static ILocator LayoutField(Scene scene, string name) => scene.Page.Locator($"#CheckLayout_{name}");

    // Off the camera: what the earlier clips of the one visit already did.
    private static async Task PrefillAsync(Scene scene, bool payer = false, bool signature = false, bool micr = false)
    {
        var page = scene.Page;
        await page.Locator("#CheckLayout_Name").FillAsync("Contoso blank stock");
        await page.Locator("#CheckLayout_Description").FillAsync("Blank check paper, office laser printer");

        if (payer)
        {
            await page.Locator("#CheckLayout_PayerName").FillAsync("Contoso Ltd");
            await page.Locator("#CheckLayout_PayerAddress_Country").SelectOptionAsync("US");
            await page.Locator("#CheckLayout_PayerAddress_AddressLine1").WaitForAsync();
            await page.Locator("#CheckLayout_PayerAddress_AddressLine1").FillAsync("100 Main Street");
            await page.Locator("#CheckLayout_PayerAddress_City").FillAsync("Seattle");
            await page.Locator("#CheckLayout_PayerAddress_Region").SelectOptionAsync(new SelectOptionValue { Label = "Washington" });
            await page.Locator("#CheckLayout_PayerAddress_PostalCode").FillAsync("98101");
        }

        if (signature)
        {
            await page.Locator("#CheckLayout_SignatureFile").SetInputFilesAsync(Signature);
            await page.Locator("#CheckLayout_SecondSignatureAbove").FillAsync("5000.00");
        }

        if (micr)
        {
            await page.Locator("#CheckLayout_PrintMicr").CheckAsync();
        }

        await page.Locator("#CheckLayout_Name").ScrollIntoViewIfNeededAsync();
        await page.EvaluateAsync("() => window.scrollTo(0, 0)");
    }

    private static ILocator DesignerCard(Scene scene) => CardOf(scene, "Check Designer");

    private static ILocator DesignerField(Scene scene, string name) => scene.Page.Locator($".check-designer-field[data-field='{name}']");

    private static ILocator PanelBox(Scene scene, string prop) => scene.Page.Locator($"[data-panel-prop='{prop}']");

    // A real drag with the mouse: down on the point, moves in steps, up at the end.
    private static async Task DragPointAsync(Scene scene, double fromX, double fromY, double toX, double toY)
    {
        await scene.MoveToAsync(fromX, fromY, 20);
        await scene.Page.Mouse.DownAsync();
        await scene.MoveToAsync(toX, toY, 25);
        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(500);
    }

    private static async Task<(double X, double Y, double W, double H)> BoxAsync(ILocator locator)
    {
        var box = await locator.BoundingBoxAsync();
        return (box.X, box.Y, box.Width, box.Height);
    }

    private static async Task LayoutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lay-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Layouts);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Woodgrove pre-printed"), "Each row: the paper and what it prints", 3200);
            await scene.ClickAndWaitForNavigationAsync(AddButton(scene, "Add Check Layout"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("lay-2", async () =>
        {
            await scene.TypeAsync(LayoutField(scene, "Name"), "Contoso blank stock", delay: 80);
            await scene.TypeAsync(LayoutField(scene, "Description"), "Blank check paper, office laser printer", delay: 55);
            await ShowAsync(scene, Hint(scene, "Such as the stock and the printer"), "The stock and the printer", 2600);
        });

        await scene.StepAsync("lay-3", async () =>
        {
            await ShowAsync(scene, LayoutField(scene, "Stock"), "Paper", 1800);
            await scene.SelectAsync(LayoutField(scene, "Stock"), "PrePrinted", 1500);
            await scene.SelectAsync(LayoutField(scene, "Stock"), "Blank", 1200);
            await ShowAsync(scene, Hint(scene, "On blank check paper the layout also prints"), "Blank paper prints the payer, the bank and the check line", 4200);
        });

        await scene.StepAsync("lay-4", async () =>
        {
            await ShowAsync(scene, LayoutField(scene, "Form"), "Sheet", 1600);

            foreach (var option in new[] { "CheckInMiddle", "CheckOnBottom", "ThreePerPage", "CheckOnTop" })
            {
                await scene.SelectAsync(LayoutField(scene, "Form"), option, 1500);
            }

            await scene.PauseAsync(800);
        });
    }

    private static async Task DesignerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(NewLayout);
        await PrefillAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("des-1", async () =>
        {
            await DesignerCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("[data-check-canvas]"), "The check at its real proportions", 3000);

            var memo = await BoxAsync(DesignerField(scene, "Memo"));
            await DragPointAsync(scene, memo.X + 40, memo.Y + memo.H / 2, memo.X + 190, memo.Y + memo.H / 2);

            var words = DesignerField(scene, "AmountInWords");
            var edge = await BoxAsync(words.Locator(".check-designer-resize"));
            await DragPointAsync(scene, edge.X + edge.W / 2, edge.Y + edge.H / 2, edge.X - 320, edge.Y + edge.H / 2);
            edge = await BoxAsync(words.Locator(".check-designer-resize"));
            await DragPointAsync(scene, edge.X + edge.W / 2, edge.Y + edge.H / 2, edge.X + 320, edge.Y + edge.H / 2);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("des-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-check-panel]"), "Choose a field", 2400);
            await scene.ClickAsync(DesignerField(scene, "Payee"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("[data-check-panel]"), "Left, Top, Width, Size", 2600);

            for (var i = 0; i < 3; i++)
            {
                await scene.Page.Keyboard.PressAsync("ArrowRight");
                await scene.PauseAsync(700);
            }

            await ShowAsync(scene, PanelBox(scene, "x"), "Left: +3", 2400);
        });

        await scene.StepAsync("des-3", async () =>
        {
            await scene.ClickAsync(DesignerField(scene, "Memo"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("label[for='check-designer-hidden']"), pauseAfter: 1600);
            await scene.ClickAsync(scene.Page.Locator("label[for='check-designer-hidden']"), pauseAfter: 900);
            await scene.ClickAsync(PanelBox(scene, "y"), pauseAfter: 300);
            await PanelBox(scene, "y").FillAsync("");
            await scene.Page.Keyboard.TypeAsync("216", new() { Delay = 150 });
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(2000);
            await PanelBox(scene, "y").FillAsync("");
            await scene.Page.Keyboard.TypeAsync("204", new() { Delay = 150 });
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Hint(scene, "A field drawn in red reaches into the band"), "Red: into the band of the check line", 4600);
        });

        await scene.StepAsync("des-4", async () =>
        {
            var summary = scene.Page.Locator("summary").Filter(new() { HasTextString = "Exact positions" }).First;
            await scene.ClickAsync(summary, pauseAfter: 1200);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, -1000);
            await scene.PauseAsync(800);
            await scene.ClickAsync(summary, pauseAfter: 1000);
        });
    }

    private static async Task PayerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(NewLayout);
        await PrefillAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await LayoutField(scene, "PayerName").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.TypeAsync(LayoutField(scene, "PayerName"), "Contoso Ltd", delay: 80);
            await scene.SelectAsync(LayoutField(scene, "PayerAddress_Country"), "US", 1400);
            await scene.TypeAsync(LayoutField(scene, "PayerAddress_AddressLine1"), "100 Main Street", delay: 60);
            await scene.TypeAsync(LayoutField(scene, "PayerAddress_City"), "Seattle", delay: 70);
            await scene.SelectAsync(LayoutField(scene, "PayerAddress_Region"), "Washington", 1000);
            await scene.TypeAsync(LayoutField(scene, "PayerAddress_PostalCode"), "98101", delay: 90);
            await scene.PauseAsync(800);
            await DesignerCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1000);
            await ShowAsync(scene, DesignerField(scene, "Payer"), "The payer, from the card", 3200);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            var card = CardOf(scene, "Signatures");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.HighlightAsync(LayoutField(scene, "SignatureFile"), "Signature: a PNG or JPEG");
            await scene.Page.Locator("#CheckLayout_SignatureFile").SetInputFilesAsync(Signature);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Hint(scene, "Optional. A PNG or JPEG printed above"), "Kept encrypted, not in the media library", 4200);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.TypeAsync(LayoutField(scene, "SecondSignatureAbove"), "5000.00", delay: 110);
            await ShowAsync(scene, Hint(scene, "Checks for more than this amount"), "Above this amount: a second signature", 4200);
            await ShowAsync(scene, LayoutField(scene, "SecondSignatureFile"), "Second signature: left empty", 2600);
            await DesignerCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1800);
        });
    }

    private static async Task MicrAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(NewLayout);
        await PrefillAsync(scene, payer: true, signature: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("micr-1", async () =>
        {
            await CardOf(scene, "Check Line (MICR)").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("label[for='CheckLayout_PrintMicr']"), pauseAfter: 900);
            await ShowAsync(scene, Hint(scene, "The routing, account and check numbers at the bottom"), "The check line, in the E-13B font", 4600);
            await DesignerCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("micr-2", async () =>
        {
            await LayoutField(scene, "MicrFontFile").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, LayoutField(scene, "MicrFontFile"), "Check line font: a TrueType file", 2800);
            await ShowAsync(scene, scene.Page.Locator(".alert, .text-warning, .text-danger").Filter(new() { HasTextString = "No check line font" }).First, "No font yet: it can't print", 4200);
        });

        await scene.StepAsync("micr-3", async () =>
        {
            await ShowAsync(scene, LayoutField(scene, "MicrSymbolCharacters"), "Symbol characters: ABCD", 3200);
            await ShowAsync(scene, LayoutField(scene, "MicrFontSize"), "Font size: 12", 2600);
        });

        await scene.StepAsync("micr-4", async () =>
        {
            await ShowAsync(scene, Hint(scene, "The check number prints left of the routing number"), "Business check format: on", 4600);
        });
    }

    private static async Task CalibrateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(NewLayout);
        await PrefillAsync(scene, payer: true, signature: true, micr: true);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cal-1", async () =>
        {
            await CardOf(scene, "Calibration").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, Hint(scene, "Print a check on plain paper"), "Print on plain paper, hold it to the stock", 4200);
            await LayoutField(scene, "OffsetX").FillAsync("");
            await scene.TypeAsync(LayoutField(scene, "OffsetX"), "4", delay: 150);
            await ShowAsync(scene, Hint(scene, "Negative moves left"), "Move right: 4 points", 2400);
            await LayoutField(scene, "OffsetY").FillAsync("");
            await scene.TypeAsync(LayoutField(scene, "OffsetY"), "-2", delay: 150);
            await ShowAsync(scene, Hint(scene, "Negative moves up"), "Move down: -2 points", 2400);
        });

        await scene.StepAsync("cal-2", async () =>
        {
            await DesignerCard(scene).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2400);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Notice(scene, "The check layout has been added"), "Saved", 3000);
            await ShowAsync(scene, RowOf(scene, "Contoso blank stock"), "Blank paper, check line font missing, signature", 4600);
        });

        await scene.StepAsync("cal-3", async () =>
        {
            await ShowAsync(scene, RowButton(scene, "Contoso blank stock", "Edit"), "Edit", 1800);
            await scene.ClickAsync(RowOf(scene, "Contoso blank stock").Locator("button.actions, button.dropdown-toggle").First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").First, "Delete", 3000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(1000);
        });
    }

    private static async Task DefaultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("def-1", async () =>
        {
            await MenuPathAsync(scene, ["Banking"], Accounts);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Contoso Operating", "Edit"));
            await scene.PauseAsync(900);
            await ScrollAsync(scene, 0, 700);
            await scene.PauseAsync(1200);
            var card = CardOf(scene, "Checks");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("def-2", async () =>
        {
            var select = CardOf(scene, "Checks").Locator("select").First;
            await ShowAsync(scene, select, "Default check layout", 1600);
            await scene.SelectAsync(select, "Contoso blank stock", 1500);
            await scene.SelectAsync(select, "Woodgrove pre-printed", 1500);
            await ShowAsync(scene, Hint(scene, "The layout this account's checks print with"), "Used when nobody chooses one", 4200);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2400);
        });
    }
}
