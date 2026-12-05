using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // What the shift report says the drawer should hold, read in clip 07 and counted (less 0.20) in clip 08.
    private static decimal s_expected = 92.80m;

    private static ILocator Digit(Scene scene, char key)
        => key == 'x' ? scene.Page.Locator("[data-key='times']") : scene.Page.Locator($"[data-digit='{key}']");

    private static ILocator Department(Scene scene, string name)
        => scene.Page.Locator("[data-department]").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name)) }).First;

    private static ILocator Button(Scene scene, string scope, string text)
        => scene.Page.Locator(scope).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Presses keys on the keypad, one by one.
    private static async Task KeyInAsync(Scene scene, string keys)
    {
        foreach (var key in keys)
        {
            await scene.ClickAsync(Digit(scene, key), pauseAfter: 230);
        }
    }

    private static async Task PressAsync(Scene scene, string department, int pause = 1300)
    {
        await scene.ClickAsync(Department(scene, department), pauseAfter: pause);
    }

    private static async Task OpenModalAsync(Scene scene, ILocator opener, string modal)
    {
        await scene.ClickAsync(opener, pauseAfter: 200);
        await scene.Page.Locator($"#{modal}.show").WaitForAsync();
        await scene.PauseAsync(900);
    }

    // Registers the answer to the browser's "Void the whole ticket?" question.
    private static void AcceptDialogs(Scene scene) => scene.Page.Dialog += (_, dialog) => _ = dialog.AcceptAsync();

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await GoToAsync(scene, "Web Register", "Commerce", "Point of Sale");
            var cards = scene.Page.Locator("a[href*='/pos-register/Till/']");
            await ShowAsync(scene, cards.Nth(0), 1600);
            await ShowAsync(scene, cards.Nth(1), 1600);
            await scene.ClickAndWaitForNavigationAsync(cards.Filter(new() { HasTextString = "Downtown till 1" }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-open-panel]"), 1500);
            await SetAsync(scene, scene.Page.Locator("#web-register-float"), "100.00");
            await scene.ClickAsync(scene.Page.Locator("[data-open-form] button[type=submit]"), pauseAfter: 400);
            await scene.Page.Locator("[data-shift-badge]").WaitForAsync();
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-till] .col-lg-5 .card"), 2000);
            await ShowAsync(scene, scene.Page.Locator("[data-till] .col-lg-7 > .card"), 2000);
            await ShowAsync(scene, scene.Page.Locator("[data-keypad]"), 1600);
            await ShowAsync(scene, scene.Page.Locator("[data-departments]"), 1600);
            await ShowAsync(scene, scene.Page.Locator("#web-register > div").First, 2200);
        });
    }

    private static async Task DepartmentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(await TillPathAsync(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await KeyInAsync(scene, "1000");
            await ShowAsync(scene, scene.Page.Locator("[data-entry]"), 1200);
            await PressAsync(scene, "Candy");
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await ShowAsync(scene, Department(scene, "Coffee"), 1500);
            await PressAsync(scene, "Coffee");
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await KeyInAsync(scene, "3x");
            await ShowAsync(scene, scene.Page.Locator("[data-multiplier]").Locator("xpath=.."), 1000);
            await KeyInAsync(scene, "150");
            await PressAsync(scene, "Candy");
        });

        await scene.StepAsync("dep-4", async () =>
        {
            await KeyInAsync(scene, "100000");
            await PressAsync(scene, "Candy", 400);
            await ShowAsync(scene, scene.Page.Locator("[data-error]"), 2400);
            await scene.ClickAsync(scene.Page.Locator("[data-key='clear']"), pauseAfter: 1000);
        });
    }

    private static async Task ItemAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(await TillPathAsync(scene));
        AcceptDialogs(scene);
        await PreRingAsync(scene, withItem: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("item-1", async () =>
        {
            var sku = scene.Page.Locator("[data-sku]");
            await scene.ClickAsync(sku, pauseAfter: 300);
            await scene.TypeAsync(sku, "BOTTLE-300", 60);
            await scene.PauseAsync(300);
            await sku.PressAsync("Enter");
            await scene.Page.Locator("[data-ticket] li").Filter(new() { HasTextString = "Steel Water Bottle" }).First.WaitForAsync();
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(scene.Page.Locator("[data-sku-form] button[type=submit]"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("item-2", async () =>
        {
            await KeyInAsync(scene, "200");
            await PressAsync(scene, "Grocery");
            await scene.ClickAsync(scene.Page.Locator("[data-ticket] li").Filter(new() { HasTextString = "Grocery" }).First, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("[data-action='void-line']"), pauseAfter: 1300);
            await scene.MoveToAsync(scene.Page.Locator("[data-action='void-ticket']"));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task PayAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(await TillPathAsync(scene));
        AcceptDialogs(scene);
        await PreRingAsync(scene, withItem: true);
        await scene.StartCaptureAsync();
        const string Pay = "#web-register-pay";

        await scene.StepAsync("pay-1", async () =>
        {
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='pay']"), "web-register-pay");
            await ShowAsync(scene, scene.Page.Locator(Pay + " .modal-body"), 3000);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#web-register-cash").Locator("xpath=.."), 1800);
            await ShowAsync(scene, scene.Page.Locator(Pay + " [data-quick-cash]"), 2200);
            await scene.ClickAsync(Button(scene, Pay + " [data-quick-cash]", "$40.00"), pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(Pay + " [data-pay-change]"), 2000);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.ClickAsync(Button(scene, Pay, "New Sale"), pauseAfter: 1000);
            await KeyInAsync(scene, "1250");
            await PressAsync(scene, "Grocery");
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='pay']"), "web-register-pay");
            await SetAsync(scene, scene.Page.Locator("#web-register-cash"), "5.00");
            await scene.ClickAsync(Button(scene, Pay, "Take Cash"), pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(Pay + " [data-pay-due]").Locator("xpath=.."), 1500);
            await SetAsync(scene, scene.Page.Locator("#web-register-approval"), "A1B2C3");
            await scene.ClickAsync(Button(scene, Pay, "Card Paid"), pauseAfter: 1800);
        });

        await scene.StepAsync("pay-4", async () =>
        {
            var receipt = await scene.Page.Context.RunAndWaitForPageAsync(() => scene.ClickAsync(Button(scene, Pay, "Print Receipt"), pauseAfter: 100));
            var till = scene.Page;
            await scene.SwitchToAsync(receipt);
            await scene.PauseAsync(2600);
            await scene.SwitchToAsync(till);
            await receipt.CloseAsync();
            await scene.ClickAsync(Button(scene, Pay, "New Sale"), pauseAfter: 1200);
            await KeyInAsync(scene, "100");
            await PressAsync(scene, "Lottery");
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='pay']"), "web-register-pay");
            await scene.ClickAsync(Button(scene, Pay, "Back to the Ticket"), pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator("[data-action='void-ticket']"), pauseAfter: 1500);
        });
    }

    private static async Task CashAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(await TillPathAsync(scene));
        await scene.StartCaptureAsync();
        const string Cash = "#web-register-cash-modal";

        await scene.StepAsync("cash-1", async () =>
        {
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='cash']"), "web-register-cash-modal");
            await scene.ClickAsync(scene.Page.Locator("label[for='web-register-cash-out']"), pauseAfter: 500);
            await SetAsync(scene, scene.Page.Locator("#web-register-cash-amount"), "50.00");
            await SetAsync(scene, scene.Page.Locator("#web-register-cash-reason"), "Cash drop to the safe");
            await scene.PauseAsync(600);
            await scene.ClickAsync(Button(scene, Cash, "Record"), pauseAfter: 1200);
            await scene.Page.Locator(Cash + ".show").WaitForAsync(new() { State = WaitForSelectorState.Detached, Timeout = 8000 }).ContinueWith(_ => { });
        });

        await scene.StepAsync("cash-2", async () =>
        {
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='report']"), "web-register-report");
            var text = await scene.Page.Locator("#web-register-report [data-report-body]").InnerTextAsync();
            var match = Regex.Match(text, @"Expected in the drawer\s*\$?([\d,]+\.\d\d)");

            if (match.Success)
            {
                s_expected = decimal.Parse(match.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture);
            }

            await ShowAsync(scene, scene.Page.Locator("#web-register-report [data-report-body]"), 3500);
            await ShowAsync(scene, scene.Page.Locator("#web-register-report [data-action='print-report']"), 1500);
            await scene.ClickAsync(Button(scene, "#web-register-report", "Done"), pauseAfter: 800);
        });
    }

    private static async Task CloseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(await TillPathAsync(scene));
        await scene.StartCaptureAsync();
        const string Close = "#web-register-close";

        await scene.StepAsync("close-1", async () =>
        {
            await OpenModalAsync(scene, scene.Page.Locator("[data-action='close']"), "web-register-close");
            await ShowAsync(scene, scene.Page.Locator(Close + " .modal-body p").First, 2200);
            await SetAsync(scene, scene.Page.Locator("#web-register-counted"), (s_expected - 0.20m).ToString("0.00", CultureInfo.InvariantCulture));
            await SetAsync(scene, scene.Page.Locator("#web-register-close-note"), "Short 0.20, a coin under the drawer");
        });

        await scene.StepAsync("close-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(Close + " .modal-footer button.btn-danger"), pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator("#web-register-report [data-report-body]"), 3500);
            await ShowAsync(scene, scene.Page.Locator("#web-register-report [data-action='print-report']"), 1400);
            await scene.ClickAsync(Button(scene, "#web-register-report", "Done"), pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator("[data-open-panel]"), 1500);
        });

        await scene.StepAsync("close-3");
    }

    private static async Task ManagerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgr-1", async () =>
        {
            await GoToAsync(scene, "Shifts", "Commerce", "Point of Sale");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item, tbody tr").Filter(new() { HasTextString = "Downtown till 1" }).First, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*View\\s*$") }).First);
            await ShowAsync(scene, Heading(scene, "Sales"), 1800);
            await ShowAsync(scene, Heading(scene, "Cash drawer"), 2000);
            await ShowAsync(scene, Heading(scene, "Departments"), 2400);
        });

        await scene.StepAsync("mgr-2", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            var sale = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "$37.80" }).First;
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Downtown till 1" }).First, 2000);
            await scene.ClickAndWaitForNavigationAsync(sale.Locator("a").First);
            await ShowAsync(scene, scene.Page.Locator("main .card").First, 3200);
        });
    }

    // The ticket lives in the page until it is paid, so a clip that starts on a fresh page rings up the ticket of
    // the clips before it first, before the capture starts: Candy 10.00, Coffee 1.50, 3 x Candy 1.50 and, when asked,
    // the Steel Water Bottle.
    private static async Task PreRingAsync(Scene scene, bool withItem)
    {
        async Task KeysAsync(string keys)
        {
            foreach (var key in keys)
            {
                await Digit(scene, key).ClickAsync();
            }
        }

        await KeysAsync("1000");
        await Department(scene, "Candy").ClickAsync();
        await Department(scene, "Coffee").ClickAsync();
        await KeysAsync("3x150");
        await Department(scene, "Candy").ClickAsync();

        if (withItem)
        {
            await scene.Page.Locator("[data-sku]").FillAsync("BOTTLE-300");
            await scene.Page.Locator("[data-sku]").PressAsync("Enter");
            await scene.Page.Locator("[data-ticket] li").Filter(new() { HasTextString = "Steel Water Bottle" }).First.WaitForAsync();
        }

        await scene.Page.Locator("[data-ticket] li").Filter(new() { HasTextString = "Candy" }).Nth(1).WaitForAsync();
        await Task.Delay(600);
    }

    // The till of Downtown till 1, as the link of the register picker gives it.
    private static async Task<string> TillPathAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/pos-register");
        var href = await scene.Page.Locator("a[href*='/pos-register/Till/']").Filter(new() { HasTextString = "Downtown till 1" }).First.GetAttributeAsync("href");

        return href.Replace(Scenes.BaseUrl, string.Empty, StringComparison.OrdinalIgnoreCase);
    }
}
