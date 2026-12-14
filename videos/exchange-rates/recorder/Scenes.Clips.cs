using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    // The hint under a field: the next element of its block that holds a hint.
    private static ILocator HintOf(Scene scene, string fieldId)
        => scene.Page.Locator("#" + fieldId).Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'mb-2')][1]").Locator(".hint, .form-text, small").First;

    private static string FirstOfMonth => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");

    private static string Today => DateTime.Today.ToString("yyyy-MM-dd");

    // A select that is drawn by the browser, outside the page, does not show in the recording: it is opened as a list instead.
    private static async Task OpenAsListAsync(Scene scene, ILocator select, int size, int pause = 1800)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await scene.PauseAsync(500);
        await scene.HighlightAsync(select, padding: 3);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CloseListAsync(ILocator select)
        => await select.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");

    private static async Task OpenSettingsMenuAsync(Scene scene)
    {
        var settings = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact("Settings") }).First;

        if (await settings.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(settings, pauseAfter: 600);
        }

        var commerce = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact("Commerce") }).Last;

        if (await commerce.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(commerce, pauseAfter: 600);
        }
    }

    private static async Task FillRateAsync(Scene scene, string currency, string rate, string from)
    {
        await SetAsync(scene, scene.Page.Locator("#ExchangeRate_Currency"), currency);
        await SetAsync(scene, scene.Page.Locator("#ExchangeRate_Rate"), rate);

        if (from != null)
        {
            var date = scene.Page.Locator("#ExchangeRate_Date");
            await scene.ClickAsync(date, pauseAfter: 200);
            await date.FillAsync(from);
            await scene.PauseAsync(400);
        }
    }

    // ---- 03-settings ------------------------------------------------------------------------------------------

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        var reporting = scene.Page.Locator("#ISite_ExchangeRateSettings_BaseCurrency");
        var provider = scene.Page.Locator("#ISite_ExchangeRateSettings_ProviderName");
        var currencies = scene.Page.Locator("#ISite_ExchangeRateSettings_Currencies");

        await scene.StepAsync("set-1", async () =>
        {
            await OpenSettingsMenuAsync(scene);
            await ClickCutAsync(scene, scene.Page.Locator("#left-nav a[href='/Admin/Settings/exchangeRates']").First);
            await scene.PauseAsync(1200);
            await SetAsync(scene, reporting, "USD");
            await ShowManyAsync(scene, 3500, HintOf(scene, "ISite_ExchangeRateSettings_BaseCurrency"));
        });

        await scene.StepAsync("set-2", async () =>
        {
            await OpenAsListAsync(scene, provider, 2, 2500);
            await ShowManyAsync(scene, 4000, HintOf(scene, "ISite_ExchangeRateSettings_ProviderName"));
            await CloseListAsync(provider);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await SetAsync(scene, currencies, "EUR, GBP");
            await ShowManyAsync(scene, 3000, HintOf(scene, "ISite_ExchangeRateSettings_Currencies"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(3000);
        });
    }

    // ---- 04-add -----------------------------------------------------------------------------------------------

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await GoToCutAsync(scene, "Exchange Rates", "Commerce");
            await scene.PauseAsync(2000);
            await ClickCutAsync(scene, scene.Page.Locator("main a:has-text('Add Exchange Rate')").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ExchangeRate_Currency"), "EUR");
            await ShowManyAsync(scene, 2500, HintOf(scene, "ExchangeRate_Currency"));
            await ShowManyAsync(scene, 4500, scene.Page.Locator("#ExchangeRate_BaseCurrency"), HintOf(scene, "ExchangeRate_BaseCurrency"));
        });

        await scene.StepAsync("add-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ExchangeRate_Rate"), "1.08");
            await ShowManyAsync(scene, 4000, HintOf(scene, "ExchangeRate_Rate"));
        });

        await scene.StepAsync("add-4", async () =>
        {
            var date = scene.Page.Locator("#ExchangeRate_Date");
            await scene.ClickAsync(date, pauseAfter: 200);
            await date.FillAsync(FirstOfMonth);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 4000, HintOf(scene, "ExchangeRate_Date"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(4500);
        });
    }

    // ---- 05-list ----------------------------------------------------------------------------------------------

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoToCutAsync(scene, "Exchange Rates", "Commerce");
            await scene.PauseAsync(800);

            // The rate of the pound is added before the step, off camera.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/commerce/exchange-rates/create");
                await scene.Page.FillAsync("#ExchangeRate_Currency", "GBP");
                await scene.Page.FillAsync("#ExchangeRate_Rate", "1.27");
                await scene.Page.FillAsync("#ExchangeRate_Date", FirstOfMonth);
                await scene.Page.RunAndWaitForNavigationAsync(() => SaveButton(scene).ClickAsync());
            });

            var row = ListRow(scene, "EUR");
            await ShowManyAsync(scene, 2500, row.Locator("a").First);
            await ShowManyAsync(scene, 2500, row.Locator(".badge").First);
            await ShowManyAsync(scene, 3000, row.Locator(".badge").Nth(1));
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("main a:has-text('Add Exchange Rate')").First);
            await scene.PauseAsync(800);
            await FillRateAsync(scene, "EUR", "1.09", null);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(5000);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("main a:has-text('Add Exchange Rate')").First);
            await scene.PauseAsync(800);
            await FillRateAsync(scene, "EUR", "1.10", null);
            await scene.ClickAsync(SaveButton(scene), pauseAfter: 2500);
            await scene.Page.Locator(".text-danger:visible, .field-validation-error:visible, .validation-summary-errors:visible").First.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".text-danger:visible, .field-validation-error:visible, .validation-summary-errors:visible").First);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Cancel')").First);
        });

        await scene.StepAsync("list-4", async () =>
        {
            await ShowManyAsync(scene, 3000, ListRow(scene, "1.08").Locator(".badge").First);
            await scene.PauseAsync(8000);
        });

        await scene.StepAsync("list-5", async () =>
        {
            var todays = ListRow(scene, "1.09");
            await ClickCutAsync(scene, todays.Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(3000);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Cancel')").First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(ListRow(scene, "1.09").Locator("a:has-text('Delete'), button:has-text('Delete')").First, pauseAfter: 1500);
            await ShowManyAsync(scene, 3500, scene.Page.Locator(".modal-body:visible").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Ok", Exact = true }));
            await scene.PauseAsync(5000);
        });
    }

    // ---- 06-used ----------------------------------------------------------------------------------------------

    private static async Task UsedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await GoToCutAsync(scene, "Invoices", "Commerce");
            await scene.PauseAsync(1500);
            await ClickCutAsync(scene, ListRow(scene, "Jamie Chen").Locator("a").First);
            await scene.PauseAsync(2500);
            await scene.ClickAsync(scene.Page.Locator("main").GetByRole(AriaRole.Button, new() { Name = "Issue", Exact = true }).First, pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Issue", Exact = true }).Last);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("use-2", async () =>
        {
            var link = scene.Page.Locator("a:has-text('Open the transaction')").First;
            await link.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2500, link);
            await ClickCutAsync(scene, link);
            await scene.PauseAsync(1200);
            await ShowTermsAsync(scene, 5000, "Exchange rate");
        });

        await scene.StepAsync("use-3", async () =>
        {
            await scene.PauseAsync(9000);
        });
    }

    private static ILocator Term(Scene scene, string label)
        => scene.Page.Locator("dt, th, .fw-bold, label").Filter(new() { HasTextRegex = Exact(label) }).First;

    private static async Task ShowTermsAsync(Scene scene, int milliseconds, params string[] labels)
    {
        var targets = new List<ILocator>();

        foreach (var label in labels)
        {
            var term = Term(scene, label);
            targets.Add(term);
            targets.Add(term.Locator("xpath=following-sibling::*[1]"));
        }

        await ShowManyAsync(scene, milliseconds, targets.ToArray());
    }
}
