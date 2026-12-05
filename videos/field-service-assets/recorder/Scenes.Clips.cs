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
        => scene.Page.Locator(".card").Filter(new() { HasTextString = title }).Last;

    // Opens a filter drop-down of the asset list and closes it again (or picks an option).
    private static async Task FilterAsync(Scene scene, string selectId, string option)
    {
        var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#" + selectId) }).First;
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 900);
        if (option is null)
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
            return;
        }

        await scene.ClickAndWaitForNavigationAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First);
        await scene.PauseAsync(500);
    }

    private static async Task ConfirmAsync(Scene scene)
    {
        var ok = scene.Page.Locator("#modalOkButton");
        await ok.WaitForAsync(new() { Timeout = 10000 });
        await scene.PauseAsync(900);
        await scene.ClickAsync(ok, pauseAfter: 1800);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await scene.PauseAsync(600);
    }

    private static async Task TypeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets/types");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("typ-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Asset Type"));
            await scene.TypeAsync(Id(scene, "Name"), "Furnace", delay: 60);
            await scene.ClickAsync(Id(scene, "Category"), pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "Category"), "CustomerUnit", pauseAfter: 600);
            await scene.TypeAsync(Id(scene, "Description"), "A customer's gas furnace.", delay: 25);
        });

        await scene.StepAsync("typ-2", async () =>
        {
            await Id(scene, "Attributes_0__Name").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.TypeAsync(Id(scene, "Attributes_0__Name"), "Fuel", delay: 60);
            await scene.SelectAsync(Id(scene, "Attributes_0__Kind"), "Text", pauseAfter: 400);
            await scene.TypeAsync(Id(scene, "Attributes_1__Name"), "Output (kW)", delay: 45);
            await scene.ClickAsync(Id(scene, "Attributes_1__Kind"), pauseAfter: 1300);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "Attributes_1__Kind"), "Number", pauseAfter: 400);
        });

        await scene.StepAsync("typ-3", async () =>
        {
            await Id(scene, "Meters_0__Name").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.TypeAsync(Id(scene, "Meters_0__Name"), "Run hours", delay: 55);
            await scene.TypeAsync(Id(scene, "Meters_0__Unit"), "h", delay: 55);
            if (!await Id(scene, "Meters_0__Cumulative").IsCheckedAsync())
            {
                await scene.ClickAsync(Id(scene, "Meters_0__Cumulative"), pauseAfter: 500);
            }

            await ShowAsync(scene, Id(scene, "Meters_0__Cumulative"), 900);
        });

        await scene.StepAsync("typ-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, RowOf(scene, "Furnace"), 1200);
            await ShowAsync(scene, RowOf(scene, "Furnace").Locator("a:has-text('Add Asset')").First, 900);
        });
    }

    private static async Task AssetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets/types");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ast-1", async () =>
        {
            await scene.NavigateAsync("/Admin/assets");
            await scene.ClickAsync(Btn(scene, "Add Asset"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Furnace" }).First);
            await scene.TypeAsync(Id(scene, "Asset_Name"), "Alder Street furnace", delay: 45);
            await ShowAsync(scene, Id(scene, "Asset_Number"), 700);
            await scene.TypeAsync(Id(scene, "Asset_SerialNumber"), "NW-24-0451", delay: 40);
            await scene.TypeAsync(Id(scene, "Asset_Manufacturer"), "Northwind Heating", delay: 30);
            await scene.TypeAsync(Id(scene, "Asset_Model"), "NW-24", delay: 40);
        });

        await scene.StepAsync("ast-2", async () =>
        {
            await scene.ClickAsync(Id(scene, "Asset_Status"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("ast-3", async () =>
        {
            await Id(scene, "Asset_OwnerKind").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 200);
            await scene.ClickAsync(Id(scene, "Asset_OwnerKind"), pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "Asset_OwnerKind"), "A contact", pauseAfter: 700);
            await PickAsync(scene, "asset-owner-contact", "Priya", "Priya Patel");
        });

        await scene.StepAsync("ast-4", async () =>
        {
            await scene.ClickAsync(Id(scene, "Asset_ParentAssetId"), pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.TypeAsync(Id(scene, "Asset_AddressLine1"), "12 Alder Street", delay: 20);
            await scene.TypeAsync(Id(scene, "Asset_City"), "Cambridge", delay: 20);
            await scene.TypeAsync(Id(scene, "Asset_Region"), "MA", delay: 30);
            await scene.TypeAsync(Id(scene, "Asset_PostalCode"), "02139", delay: 30);
            await scene.TypeAsync(Id(scene, "Asset_Country"), "US", delay: 30);
        });

        await scene.StepAsync("ast-5", async () =>
        {
            await Id(scene, "Asset_InstallDate").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 120);
            var installed = DateTime.Now.AddYears(-2);
            await scene.Page.Locator("#Asset_InstallDate").FillAsync(installed.ToString("yyyy-MM-dd"));
            await scene.Page.Locator("#Asset_WarrantyStart").FillAsync(installed.ToString("yyyy-MM-dd"));
            await scene.Page.Locator("#Asset_WarrantyEnd").FillAsync(DateTime.Now.AddYears(3).ToString("yyyy-MM-dd"));
            await ShowAsync(scene, Id(scene, "Asset_InstallDate"), 500);
            await scene.TypeAsync(Id(scene, "Asset_WarrantyProvider"), "Northwind Heating", delay: 25);
            var details = CardOf(scene, "Type Details");
            await details.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await scene.TypeAsync(details.Locator("input:not([type=hidden])").Nth(0), "Natural gas", delay: 30);
            await scene.TypeAsync(details.Locator("input:not([type=hidden])").Nth(1), "24", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.TypeAsync(Id(scene, "Asset_Documents"), "manuals/northwind-nw-24.pdf", delay: 20);
        });

        await scene.StepAsync("ast-6", async () =>
        {
            await scene.ScrollAsync(0, 3000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".badge:has-text('Under warranty')").First, 1500);
        });

        await scene.StepAsync("ast-7", async () =>
        {
            await scene.NavigateAsync("/Admin/assets");
            await scene.TypeAsync(Id(scene, "Q"), "Van 1", delay: 60);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Van 1").Locator("a:has-text('Edit')").First);
            await Id(scene, "Asset_Plate").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.TypeAsync(Id(scene, "Asset_Plate"), "CHA-1001", delay: 60);
            await scene.TypeAsync(Id(scene, "Asset_Vin"), "1FTBR1C80PKA00001", delay: 30);
            await scene.ScrollAsync(0, 3000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task OwnersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();
        const string contact = "/Admin/Contents/ContentItems/4priyapatelcontact00000001/Display";
        const string account = "/Admin/Contents/ContentItems/4fabrikamaccount000000000001/Display";

        await scene.StepAsync("own-1", async () =>
        {
            await scene.TypeAsync(Id(scene, "Q"), "NW-24", delay: 70);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(700);
            await scene.Page.Locator("#Q").FillAsync("");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await FilterAsync(scene, "assets-category", null);
            await FilterAsync(scene, "assets-type", null);
            await FilterAsync(scene, "assets-status", null);
            await FilterAsync(scene, "assets-category", "Vehicle");
            await FilterAsync(scene, "assets-category", "Every category");
            await ShowAsync(scene, scene.Page.Locator(".list-group-item.item").First, 900);
        });

        await scene.StepAsync("own-2", async () =>
        {
            await scene.NavigateAsync(contact);
            var assets = scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Assets" }).First;
            await assets.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, assets, 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Add an Asset')").First);
            await scene.PauseAsync(1200);
            await scene.NavigateAsync(account);
            await scene.ClickAsync(Id(scene, "account-service-nav"), pauseAfter: 800);
            var all = scene.Page.Locator("#account-service a:has-text('All')").First;
            await ShowAsync(scene, all, 700);
            await scene.ClickAndWaitForNavigationAsync(all);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("own-3", async () =>
        {
            await scene.NavigateAsync("/Admin/assets");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Alder Street furnace").Locator("a[href*='/view/']").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn:has-text('Work Orders')").First);
            await scene.PauseAsync(1500);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn:has-text('Add a Part')").First);
            await scene.SelectAsync(Id(scene, "Asset_AssetTypeId"), "Furnace", pauseAfter: 500);
            await scene.TypeAsync(Id(scene, "Asset_Name"), "Burner assembly", delay: 45);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1000);
            await scene.NavigateAsync("/Admin/assets");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Alder Street furnace").Locator("a[href*='/view/']").First);
            var parts = scene.Page.GetByText("Parts and Assets Inside It").First;
            await parts.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, parts, 1500);
        });

        await scene.StepAsync("own-4", async () =>
        {
            await scene.NavigateAsync("/Admin/assets");
            await scene.ClickAsync(RowOf(scene, "Alder Street furnace").Locator("a:has-text('Delete')").First, pauseAfter: 700);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1500);
            await scene.NavigateAsync(new Uri(scene.Page.Url).AbsolutePath.Replace("/view/", "/edit/"));
            await scene.ClickAsync(Id(scene, "Asset_Status"), pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("own-5", async () =>
        {
            await scene.NavigateAsync("/Admin/assets/types");
            await scene.ClickAsync(RowOf(scene, "Furnace").Locator("a:has-text('Delete')").First, pauseAfter: 700);
            await ConfirmAsync(scene);
            await scene.PauseAsync(900);
        });
    }

    private static async Task ReadingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/assets");
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Alder Street furnace").Locator("a[href*='/view/']").First);
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        async Task RecordAsync(string value)
        {
            await scene.Page.Locator("#Value").FillAsync("");
            await scene.TypeAsync(Id(scene, "Value"), value, delay: 80);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Record')").Last);
            await scene.PauseAsync(1000);
        }

        await scene.StepAsync("mtr-1", async () =>
        {
            var meter = Id(scene, "Meter");
            await meter.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, meter, 800);
            await RecordAsync("1250");
            await RecordAsync("1310");
        });

        await scene.StepAsync("mtr-2", async () =>
        {
            await RecordAsync("1200");
            await ShowAsync(scene, scene.Page.Locator(".text-danger, .validation-summary-errors, .alert-danger").First, 1500);
        });
    }
}
