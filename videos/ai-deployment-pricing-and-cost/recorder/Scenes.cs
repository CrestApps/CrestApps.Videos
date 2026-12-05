using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI deployment pricing video, one method per "clip" of storyboard.json. The site is seeded outside
/// the capture (two deployments created in the admin, three profiles and their chats); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-pricing", PricingAsync),
        ("04-units", UnitsAsync),
        ("05-report", ReportAsync),
        ("06-carrier", CarrierAsync),
    ];

    private static ILocator EditLink(Scene scene, int index)
        => scene.Page.Locator("a[href*='/deployment/edit/']").Filter(new() { HasTextString = "Edit" }).Nth(index);

    private static ILocator Pricing(Scene scene) => scene.Page.Locator("#deploymentPricing");

    private static ILocator AddPrice(Scene scene) => Pricing(scene).Locator(".dropdown-toggle");

    private static ILocator PriceItem(Scene scene, string meter) => Pricing(scene).Locator($"[data-price-add='{meter}']");

    private static ILocator Row(Scene scene, int index) => Pricing(scene).Locator("[data-price-row]").Nth(index);

    // Picks the option of a drop-down whose text contains a word, with a visible click on the drop-down first.
    private static async Task PickAsync(Scene scene, ILocator select, string contains, int pauseAfter = 700)
    {
        await scene.ClickAsync(select, pauseAfter: 300);
        await select.EvaluateAsync("(select, text) => { const option = [...select.options].find(o => o.text.includes(text)); select.value = option.value; select.dispatchEvent(new Event('change', { bubbles: true })); }", contains);
        await scene.PauseAsync(pauseAfter);
    }

    private static async Task GoToPricingAsync(Scene scene)
    {
        await scene.ScrollAsync(0, 3000);
        await scene.PauseAsync(500);
    }

    private static async Task AddRowAsync(Scene scene, string meter, string amount)
    {
        await scene.ClickAsync(AddPrice(scene), pauseAfter: 500);
        await scene.ClickAsync(PriceItem(scene, meter), pauseAfter: 500);
        var rows = Pricing(scene).Locator("[data-price-row]");
        var row = rows.Nth(await rows.CountAsync() - 1);
        await scene.TypeAsync(row.Locator("input[data-name='Amount']"), amount, delay: 120);
        await PickAsync(scene, row.Locator("select[data-name='Per']"), "1M");
    }

    private static async Task PricingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/deployments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("prc-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/ai/deployments"), "Artificial Intelligence > Deployments", 1500);
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, 1));
            await GoToPricingAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("[data-price-empty]"), "No prices", 1800);
        });

        await scene.StepAsync("prc-2", async () =>
        {
            var currency = scene.Page.Locator("[data-price-currency-input]");
            await currency.FillAsync("");
            await scene.TypeAsync(currency, "USD", delay: 120);
            await scene.ClickAsync(AddPrice(scene), pauseAfter: 600);
            await scene.ClickAsync(PriceItem(scene, "InputTokens"), pauseAfter: 600);
        });

        await scene.StepAsync("prc-3", async () =>
        {
            var row = Row(scene, 0);
            await scene.TypeAsync(row.Locator("input[data-name='Amount']"), "2", delay: 120);
            await PickAsync(scene, row.Locator("select[data-name='Per']"), "1M");
            await AddRowAsync(scene, "OutputTokens", "8");
        });

        await scene.StepAsync("prc-4", async () =>
        {
            await AddRowAsync(scene, "CachedInputTokens", "0.5");
            await ShowAsync(scene, Pricing(scene).Locator("p.text-muted").First, "Taken out of the input and output tokens", 2600);
        });

        await scene.StepAsync("prc-5", async () =>
        {
            await scene.MoveToAsync(Row(scene, 2).Locator("[data-price-remove]"));
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }

    private static async Task UnitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/deployments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("unt-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, 0));
            await GoToPricingAsync(scene);
            await scene.ClickAsync(AddPrice(scene), pauseAfter: 500);
            await scene.MoveToAsync(PriceItem(scene, "AudioSeconds"));
            await scene.PauseAsync(700);
            await scene.MoveToAsync(PriceItem(scene, "Characters"));
            await scene.PauseAsync(700);
            await scene.ClickAsync(PriceItem(scene, "AudioSeconds"), pauseAfter: 600);
            await PickAsync(scene, Row(scene, 0).Locator("select[data-name='Per']"), "hour");
            await PickAsync(scene, Row(scene, 0).Locator("select[data-name='Per']"), "minute");
        });

        await scene.StepAsync("unt-2", async () =>
        {
            await scene.ClickAsync(AddPrice(scene), pauseAfter: 400);
            await scene.MoveToAsync(PriceItem(scene, "Requests"));
            await scene.PauseAsync(900);
            await scene.MoveToAsync(PriceItem(scene, "AdditionalCount"));
            await scene.PauseAsync(700);
            await scene.ClickAsync(PriceItem(scene, "AdditionalCount"), pauseAfter: 600);
            await ShowAsync(scene, Pricing(scene).Locator("[data-price-count]").Nth(1), "Count name", 2200);
            await scene.ClickAsync(Row(scene, 1).Locator("[data-price-remove]"), pauseAfter: 600);
        });

        await scene.StepAsync("unt-2b", async () =>
        {
            await scene.ClickAsync(AddPrice(scene), pauseAfter: 400);

            foreach (var meter in new[] { "CacheWriteInputTokens", "InputAudioTokens", "CachedInputAudioTokens", "OutputAudioTokens", "InputImageTokens", "OutputImageTokens", "Images", "WebSearches", "WebFetches" })
            {
                await scene.MoveToAsync(PriceItem(scene, meter));
                await scene.PauseAsync(350);
            }
        });

        await scene.StepAsync("unt-3", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(Row(scene, 0).Locator("[data-price-options]"), pauseAfter: 700);
            await scene.ScrollAsync(0, 250);
            var increment = Row(scene, 0).Locator("input[data-name='Increment']");
            await increment.FillAsync("");
            await scene.TypeAsync(increment, "15", delay: 150);
        });
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Reports/view/ai-usage-analytics");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rpt-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/Reports/view/ai-usage-analytics"), "Reports > Billing & Usage > AI Usage Analytics", 1800);
            await scene.ClickAsync(scene.Page.Locator("[data-drp-toggle]"), pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("label[for$='last-30']").First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Show" }).First);
            await scene.ScrollAsync(0, 300);
            await scene.HighlightAsync(scene.Page.Locator("h2").Filter(new() { HasTextString = "Estimated cost" }).First, "Estimated cost");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("rpt-2", async () =>
        {
            await scene.ScrollAsync(0, 400);
            var headers = scene.Page.Locator("table").First.Locator("th").Filter(new() { HasTextString = "Est. cost" }).First;
            await ShowAsync(scene, headers, "Est. cost", 2200);
            await scene.ScrollAsync(0, 700);
            await ShowAsync(scene, scene.Page.Locator("table").Nth(1).Locator("th").Filter(new() { HasTextString = "Est. cost" }).First, "Est. cost", 2200);
        });

        await scene.StepAsync("rpt-2b", async () =>
        {
            await scene.ScrollAsync(0, -1100);
            var table = scene.Page.Locator("table").First;
            await scene.HighlightAsync(table.Locator("th").Filter(new() { HasTextString = "Cache writes" }).First, "Cache writes");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, table.Locator("th").Filter(new() { HasTextString = "Other usage" }).First, "Other usage", 2000);
        });

        await scene.StepAsync("rpt-3", async () =>
        {
            await scene.ScrollAsync(0, -1500);
            await PickAsync(scene, scene.Page.Locator("select[name='ReportFilter.GroupBy']"), "AI profile");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Show" }).First);
            await scene.ScrollAsync(0, 1100);
        });

        await scene.StepAsync("rpt-4", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "AI completion usage" }).First.Locator("button", new() { HasTextString = "Add" }), pauseAfter: 900);
            var model = scene.Page.Locator("[draggable=true]").Filter(new() { HasTextRegex = new Regex("^Abc\\s*Model$") }).First;
            var cost = scene.Page.Locator("[draggable=true]").Filter(new() { HasTextRegex = new Regex("^#\\s*Estimated cost$") }).First;
            var columns = scene.Page.Locator("[data-shelf='columns']").First;
            await scene.DragToAsync(model, columns);
            await scene.PauseAsync(300);
            await cost.ScrollIntoViewIfNeededAsync();
            await scene.DragToAsync(cost, columns);
            await scene.Page.GetByText("result rows").First.WaitForAsync();
            await scene.HoldAsync(3);
        });
    }

    private static async Task CarrierAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Settings/telephony");
        await scene.StartCaptureAsync();

        await scene.StepAsync("car-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/Settings/telephony"), "Settings > Communication > Telephony", 1500);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-costs']"), pauseAfter: 700);
            var currency = scene.Page.Locator("[name='ISite.TelephonyCostSettings.Currency']");
            await currency.FillAsync("");
            await scene.TypeAsync(currency, "USD", delay: 120);
            var perMinute = scene.Page.Locator("[name='ISite.TelephonyCostSettings.PerMinute']");
            await perMinute.FillAsync("");
            await scene.TypeAsync(perMinute, "0.02", delay: 150);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-costs']"), pauseAfter: 400);
        });

        await scene.StepAsync("car-2", async () =>
        {
            await scene.HighlightAsync(Field(scene, "Phone call, per minute"), "Phone call, per minute");
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }
}
