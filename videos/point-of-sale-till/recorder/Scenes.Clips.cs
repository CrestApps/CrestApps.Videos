using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption, int pause = 2400)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
        await ClearAsync(scene);
    }

    // The card of the shift page that has this heading.
    private static ILocator Card(Scene scene, string heading) => scene.Page.Locator("main .card, .card").Filter(new() { Has = scene.Page.GetByText(heading, new() { Exact = true }), Visible = true }).Last;

    // One line of a card: the label and its amount.
    private static ILocator Line(ILocator card, string label) => card.Locator("dt").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First.Locator("xpath=following-sibling::dd[1]");

    // Opens the menu one level at a time, as a person does, and goes to the page of the last item.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var item = scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(path[i]) + "\\s*$"), Visible = true }).First;

            if (i == path.Length - 1)
            {
                await scene.ClickAndWaitForNavigationAsync(item);
            }
            else if (!await scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(path[i + 1]) + "\\s*$"), Visible = true }).First.IsVisibleAsync())
            {
                await scene.ClickAsync(item, pauseAfter: 500);
            }
        }
    }

    private static async Task GoToShiftAsync(Scene scene, string state)
    {
        await scene.ClickAndWaitForNavigationAsync(Row(scene, state).GetByRole(AriaRole.Link, new() { Name = "View", Exact = true }).First);
    }

    private static async Task OpenShiftAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await MenuAsync(scene, "Commerce", "Point of Sale", "Registers");
            var row = Row(scene, "Downtown till 1");
            await ShowAsync(scene, row.Locator(".admin-list-secondary").First, "Its store address", 2200);
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextRegex = new Regex("^\\s*On\\s*$") }).First, "On or Off", 1800);
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextString = "Cashier" }).First, "The roles that may sell here", 2200);
            await ShowAsync(scene, row.Locator("a.btn").Filter(new() { HasTextString = "Shifts" }).First, "Its shifts", 1800);
            await ShowAsync(scene, row.Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First, "Edit", 1600);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Downtown till 1").Locator("a.btn").Filter(new() { HasTextString = "Shifts" }).First);
            await ShowAsync(scene, Row(scene, "Open"), "Open: the shift at the till now", 2600);
            await ShowAsync(scene, Row(scene, "Closed"), "Closed, with its difference", 2600);
            var filter = scene.Page.Locator("button.dropdown-toggle.btn-sm").First;
            await scene.ClickAsync(filter, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await GoToShiftAsync(scene, "Open");
            var sales = Card(scene, "Sales");
            await scene.PauseAsync(800);

            foreach (var label in new[] { "Sales", "Total", "Cash kept", "Card", "Gift cards and balances", "Refunded", "Tax collected" })
            {
                await ShowAsync(scene, Line(sales, label), label, 1300);
            }
        });

        await scene.StepAsync("open-4", async () =>
        {
            var drawer = Card(scene, "Cash drawer");
            await ShowAsync(scene, Line(drawer, "Opening float"), "The float the shift opened with", 2200);
            await ShowAsync(scene, Line(drawer, "Put in, less taken out"), "Cash put in, less taken out", 2200);
            await ShowAsync(scene, Line(drawer, "Expected"), "The cash that should be in the drawer", 2600);
        });
    }

    private static async Task ClosedShiftAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/point-of-sale/shifts");
        await scene.StartCaptureAsync();

        await scene.StepAsync("closed-1", async () =>
        {
            var row = Row(scene, "Closed");
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextString = "1.48" }).First, "What the count was off by", 2800);
            await GoToShiftAsync(scene, "Closed");
            var drawer = Card(scene, "Cash drawer");
            await ShowAsync(scene, Line(drawer, "Counted"), "What staff counted", 2400);
            await ShowAsync(scene, Line(drawer, "Difference"), "Short: shown in red", 2800);
        });

        await scene.StepAsync("closed-2", async () =>
        {
            await ShowAsync(scene, Card(scene, "Departments"), "What each department rang up", 3600);
        });

        await scene.StepAsync("closed-3", async () =>
        {
            var last = scene.Page.Locator(".card").Filter(new() { HasTextString = "Short 1.48", Visible = true }).Last;
            await ShowAsync(scene, last.Locator("xpath=.//*[contains(.,'Opened by')]").First, "Who opened it, who closed it", 2800);
            await ShowAsync(scene, last, "The cash movements and the closing note", 4200);
        });
    }

    private static async Task TipsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/point-of-sale/shifts");
        await GoToShiftAsync(scene, "Closed");
        await scene.StartCaptureAsync();
        var tips = Card(scene, "Tips");
        var onCard = scene.Page.GetByLabel("Added on card");
        var cash = scene.Page.GetByLabel("Cash tips kept");

        await scene.StepAsync("tips-1", async () =>
        {
            await tips.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, onCard, "Added on card", 2800);
            await ShowAsync(scene, cash, "Cash tips kept", 2800);
        });

        await scene.StepAsync("tips-2", async () =>
        {
            await scene.ClickAsync(onCard, pauseAfter: 300);
            await scene.TypeAsync(onCard, "42.50", 90);
            await scene.ClickAsync(cash, pauseAfter: 300);
            await scene.TypeAsync(cash, "18.00", 90);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(tips.GetByRole(AriaRole.Button, new() { Name = "Save Tips", Exact = true }));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("tips-3", async () =>
        {
            var card = Card(scene, "Tips");
            await ShowAsync(scene, card.Locator(".hint").First, "With Payroll on", 5200);
        });
    }

    private static async Task SalesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/orders");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sales-1", async () =>
        {
            var row = Row(scene, "Avery Brooks");
            await ShowAsync(scene, row.Locator(".badge, span").Filter(new() { HasTextString = "Downtown till 1" }).Last, "The register that made the sale", 2800);
            var channel = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Every channel" }).First;
            await scene.ClickAsync(channel, pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Point of sale" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sales-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Avery Brooks").GetByRole(AriaRole.Link).Filter(new() { HasTextRegex = new Regex("^\\d{6}-") }).First);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, 300);
            await scene.PauseAsync(2200);
            await scene.ScrollAsync(0, 300);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("sales-3", async () =>
        {
            await scene.NavigateAsync("/Admin/orders");
            await ShowAsync(scene, Row(scene, "Jordan Lane").Locator(".badge").Filter(new() { HasTextString = "Refunded" }).First, "A return is a refund", 2600);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Jordan Lane").GetByRole(AriaRole.Link).Filter(new() { HasTextRegex = new Regex("^\\d{6}-") }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText(new Regex("^\\s*Refunded \\d")).First, "The refund", 3600);
        });
    }
}
