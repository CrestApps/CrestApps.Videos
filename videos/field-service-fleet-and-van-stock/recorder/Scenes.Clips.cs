using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = text }).First;

    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card, fieldset.card").Filter(new() { HasTextString = title }).Last;

    // Opens the editor of Van 1 from the asset list.
    private static async Task EditVanAsync(Scene scene)
    {
        await scene.NavigateAsync("/Admin/assets");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Van 1").Locator("a:has-text('Edit')").First);
        await scene.PauseAsync(500);
    }

    private static async Task SaveAsync(Scene scene)
    {
        await scene.ScrollAsync(0, 3000);
        await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
        await scene.PauseAsync(1200);
    }

    // 03-book: the Fleet card, the Vehicle card, the badges, the calendar, and the Equipment row of a visit.
    private static async Task BookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("flt-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Van 1").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(600);
            await Id(scene, "Asset_Documents").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 500);
            await ShowAsync(scene, CardOf(scene, "Vehicle"), 1100);
            await ShowAsync(scene, CardOf(scene, "Fleet"), 1100);
            await scene.ClickAsync(Id(scene, "Asset_Schedulable"), pauseAfter: 700);
            await ShowAsync(scene, scene.Page.GetByText("It gets its own Equipment calendar").First, 1200);
        });

        await scene.StepAsync("flt-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "Asset_Capacity"), "2 seats, 800 kg", delay: 45);
            await scene.TypeAsync(Id(scene, "Asset_FuelType"), "Diesel", delay: 60);
            await Id(scene, "Asset_Plate").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, -120);
            await scene.TypeAsync(Id(scene, "Asset_Plate"), "CHA-1001", delay: 60);
            await scene.TypeAsync(Id(scene, "Asset_Vin"), "1FTBR1C80PKA00001", delay: 30);
            await SaveAsync(scene);
        });

        await scene.StepAsync("flt-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Bookable on its calendar").First, 1400);
            await scene.NavigateAsync("/Admin/assets");
            await scene.PauseAsync(700);
            await ShowAsync(scene, RowOf(scene, "Van 1").Locator(".badge:has-text('Bookable')").First, 1300);
            await scene.NavigateAsync("/Admin/calendars");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Van 1" }).First, 1800);
        });

        await scene.StepAsync("flt-4", async () =>
        {
            await scene.NavigateAsync("/Admin/dispatch/visits");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Install a new furnace").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("dt:has-text('Equipment'), :text-is('Equipment')").First, 600);
            await ShowAsync(scene, scene.Page.GetByText("Lift 1").First, 2000);
        });
    }

    // 04-driver: Drives it by default, picked and saved.
    private static async Task DriverAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("drv-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Van 1").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(600);
            await Id(scene, "Asset_Capacity").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 350);
            await PickAsync(scene, "staff-picker-Asset-DefaultDriverWorkerId", "Jamie", "Jamie Chen");
            await ShowAsync(scene, scene.Page.GetByText("The technician app shows this vehicle").First, 1500);
        });

        await scene.StepAsync("drv-2", async () =>
        {
            await SaveAsync(scene);
            await ShowAsync(scene, scene.Page.GetByText("Bookable on its calendar").First, 1500);
        });
    }

    // 05-van-stock: It carries stock, loading the van, moving stock, and the Locations setting.
    private static async Task VanStockAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("stk-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Van 1").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(600);
            await Id(scene, "Asset_Capacity").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 300);
            await scene.ClickAsync(Id(scene, "Asset_CarriesStock"), pauseAfter: 700);
            await ShowAsync(scene, scene.Page.GetByText("Its parts are kept at its own Inventory location").First, 1400);
            await SaveAsync(scene);
            await ShowAsync(scene, scene.Page.GetByText("Carries stock at its own location").First, 1500);
            await scene.NavigateAsync("/Admin/assets");
            await scene.PauseAsync(600);
            await ShowAsync(scene, RowOf(scene, "Van 1").Locator(".badge:has-text('Carries stock')").First, 1200);
        });

        await scene.StepAsync("stk-2", async () =>
        {
            await scene.NavigateAsync("/Admin/inventory");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".list-group-item.item a:has-text('Furnace filter')").First);
            await scene.PauseAsync(700);
            var card = CardOf(scene, "Receive or adjust");
            await ShowAsync(scene, card, 800);
            await scene.SelectAsync(card.Locator("select[name$='LocationId']").First, "At Van 1", pauseAfter: 700);
            await scene.SelectAsync(Id(scene, "Adjust_Kind"), "Received: stock arrived", pauseAfter: 600);
            await scene.Page.Locator("#Adjust_Quantity").FillAsync("");
            await scene.TypeAsync(Id(scene, "Adjust_Quantity"), "10", delay: 90);
            await scene.ClickAndWaitForNavigationAsync(card.Locator("button:has-text('Record')").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("10 received").First, 1500);
        });

        await scene.StepAsync("stk-3", async () =>
        {
            await Id(scene, "Transfer_FromLocationId").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 150);
            await scene.PauseAsync(500);
            await scene.SelectAsync(Id(scene, "Transfer_FromLocationId"), "Main warehouse (20)", pauseAfter: 600);
            await scene.SelectAsync(Id(scene, "Transfer_ToLocationId"), "Van 1", pauseAfter: 600);
            await scene.TypeAsync(Id(scene, "Transfer_Quantity"), "2", delay: 90);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form:has(#Transfer_Quantity) button[type=submit]").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.GetByText("Moved 2 from Main warehouse to Van 1").First, 1400);
            var table = scene.Page.Locator("table").Filter(new() { HasTextString = "By location" }).First;
            var byLocation = scene.Page.GetByText("By location").First;
            await byLocation.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, byLocation.Locator("xpath=ancestor::*[self::div or self::section or self::fieldset][1]"), 2200);
        });

        await scene.StepAsync("stk-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Settings/inventory");
            await scene.PauseAsync(800);
            var locations = scene.Page.GetByText("The places you keep stock").First;
            await locations.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 250);
            await scene.PauseAsync(600);
            await ShowAsync(scene, locations, 1400);
            await ShowAsync(scene, scene.Page.GetByText("Default location").First, 1400);
            await ShowAsync(scene, scene.Page.GetByText("Add a location").First, 1600);
        });
    }

    // 06-parts: the Stock item column, using a part from the van, the refusal, the Field page on a phone, and the KPIs.
    private static async Task PartsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene);
        await scene.OpenAsync("/Admin/work-orders/settings/types");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prt-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Furnace repair").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            var lines = CardOf(scene, "Lines Every Work Order Starts With");
            await lines.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 250);
            await scene.PauseAsync(500);
            await ShowAsync(scene, lines.Locator("th:has-text('Stock item')").First, 1100);
            await scene.SelectAsync(lines.Locator("select[name='Lines[1].StockItemId']").First, "Furnace filter (FF-1620)", pauseAfter: 900);
            await ShowAsync(scene, lines.Locator("select[name='Lines[0].StockItemId']").First, 1300);
            await scene.ScrollAsync(0, 3000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("prt-2", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "No heat upstairs").Locator("a[href*='/view/']").First);
            await scene.PauseAsync(700);
            var linesCard = scene.Page.Locator("form:has(select[name='locationId'])").First;
            await linesCard.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 150);
            await scene.PauseAsync(500);
            await scene.Page.Locator("form:has(select[name='locationId']) input[name='quantity']").First.FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("form:has(select[name='locationId']) input[name='quantity']").First, "1", delay: 90);
            await scene.SelectAsync(scene.Page.Locator("select[name='locationId']").First, "Van 1", pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form:has(select[name='locationId']) button[type=submit]").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("Recorded.").First, 1500);
        });

        await scene.StepAsync("prt-3", async () =>
        {
            await scene.Page.Locator("form:has(select[name='locationId']) input[name='quantity']").First.FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("form:has(select[name='locationId']) input[name='quantity']").First, "50", delay: 90);
            await scene.SelectAsync(scene.Page.Locator("select[name='locationId']").First, "Van 1", pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form:has(select[name='locationId']) button[type=submit]").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("available there").First, 1800);
        });

        await PartsOnPhoneAsync(scene);
    }
}
