using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    // A card of a form, found by the title in its header.
    private static ILocator CardTitled(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new()
        {
            Has = scene.Page.Locator(".card-header, legend, h2, h3").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }),
        }).First;

    private static ILocator Tool(Scene scene, string title)
        => scene.Page.Locator($".button-container[title='{title}'] a, .button-container[title='{title}']").First;

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = text }).First;

    // Shows the choices of a select as an open list in place (a screen capture doesn't draw a browser's own list), then closes it.
    private static async Task ShowListAsync(Scene scene, ILocator select, int pause = 1800)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(select);
        await select.EvaluateAsync("e => { e.dataset.size = e.size; e.size = e.options.length; }");
        await scene.PauseAsync(300);
        await scene.HighlightAsync(select);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
        await select.EvaluateAsync("e => { e.size = Number(e.dataset.size) || 0; if (e.size === 0) e.removeAttribute('size'); }");
        await scene.PauseAsync(300);
    }

    // The mouse wheel zooms a map: scroll with the pointer beside it.
    private static async Task ScrollPageAsync(Scene scene, double dy)
    {
        await scene.MoveToAsync(1893, 640, 14);
        await scene.ScrollAsync(0, dy);
    }

    private static ILocator Map(Scene scene) => scene.Page.Locator(".leaflet-container").First;

    // A point on the map at a fraction of its width and height.
    private static async Task<(double X, double Y)> OnMapAsync(Scene scene, double fx, double fy)
    {
        var box = await Map(scene).BoundingBoxAsync();
        return (box.X + box.Width * fx, box.Y + box.Height * fy);
    }

    // 03-territory: Add Territory, Details, the Area card with the drawing tools, Postal codes, Time and Travel.
    private static async Task TerritoryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ter-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("nav a, .ta-sidebar a, aside a").Filter(new() { HasTextRegex = new Regex("^\\s*Territories\\s*$") }).First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add Territory"));
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "Name"), "Cambridge", delay: 70);
            await scene.SelectAsync(Id(scene, "ParentId"), "Boston", pauseAfter: 1200);
        });

        await scene.StepAsync("ter-2", async () =>
        {
            var area = CardTitled(scene, "Area");
            await area.ScrollIntoViewIfNeededAsync();
            await ScrollPageAsync(scene, 180);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Tool(scene, "Draw Rectangle"), 700);
            await scene.ClickAsync(Tool(scene, "Draw Rectangle"), pauseAfter: 500);

            // The rectangle: click one corner, then the opposite one.
            var (x1, y1) = await OnMapAsync(scene, 0.425, 0.30);
            var (x2, y2) = await OnMapAsync(scene, 0.52, 0.51);
            await scene.MoveToAsync(x1, y1);
            await scene.PauseAsync(200);
            await scene.Page.Mouse.ClickAsync((float)x1, (float)y1);
            await scene.MoveToAsync(x2, y2, 40);
            await scene.PauseAsync(300);
            await scene.Page.Mouse.ClickAsync((float)x2, (float)y2);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Tool(scene, "Draw Polygons"), 1200);
        });

        await scene.StepAsync("ter-3", async () =>
        {
            await scene.ClickAsync(Tool(scene, "Edit Layers"), pauseAfter: 900);

            // Drag the bottom right corner of the rectangle a little.
            var corner = await scene.Page.EvaluateAsync<double[]>("""
                () => {
                  const marks = [...document.querySelectorAll('.marker-icon:not(.marker-icon-middle)')].map(m => m.getBoundingClientRect());
                  if (!marks.length) return [];
                  const best = marks.reduce((a, b) => (b.x + b.y > a.x + a.y ? b : a));
                  return [best.x + best.width / 2, best.y + best.height / 2];
                }
                """);

            if (corner.Length == 2)
            {
                await scene.MoveToAsync(corner[0], corner[1]);
                await scene.PauseAsync(300);
                await scene.Page.Mouse.DownAsync();
                await scene.MoveToAsync(corner[0] + 28, corner[1] + 14, 30);
                await scene.Page.Mouse.UpAsync();
                await scene.PauseAsync(900);
            }

            await ShowAsync(scene, Tool(scene, "Drag Layers"), 900);
            await ShowAsync(scene, Tool(scene, "Cut Layers"), 900);
            await ShowAsync(scene, Tool(scene, "Remove Layers"), 1000);
            await scene.ClickAsync(Tool(scene, "Edit Layers"), pauseAfter: 600);
        });

        await scene.StepAsync("ter-4", async () =>
        {
            await ScrollPageAsync(scene, 260);
            await scene.TypeAsync(Id(scene, "PostalCodes"), "02138, 02139, 02140, 02141, 02142", delay: 55);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("ter-5", async () =>
        {
            var card = CardTitled(scene, "Time and Travel");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.SelectAsync(Id(scene, "TimeZoneId"), "America/New_York", pauseAfter: 900);
            await scene.TypeAsync(Id(scene, "TravelSpeedKmh"), "30", delay: 120);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ter-6", async () =>
        {
            await CardTitled(scene, "Area").ScrollIntoViewIfNeededAsync();
            await ScrollPageAsync(scene, 160);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("summary").Filter(new() { HasTextString = "The shape as GeoJSON" }).First, 1800);
            await ShowAsync(scene, Map(scene), 1800);

            // Saved off camera: the next clip picks the saved territory up.
            await scene.OffCameraAsync(async () =>
            {
                await ScrollPageAsync(scene, 3000);
                await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
                await scene.PauseAsync(600);
            });
        });
    }

    // 04-who-serves: the Who Serves It card of the saved territory.
    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/geo/territories");
        await scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Cambridge" }).First.Locator("a:has-text('Edit')").First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await CardTitled(scene, "Who Serves It").ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            var card = CardTitled(scene, "Who Serves It");
            await ShowAsync(scene, card, 1400);
            var technicians = card.Locator(".bootstrap-select").First;
            await scene.ClickAsync(technicians.Locator("button.dropdown-toggle").First, pauseAfter: 900);
            await scene.ClickAsync(technicians.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Jamie Chen" }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);

            var teams = card.Locator(".bootstrap-select").Nth(1);
            await scene.ClickAsync(teams.Locator("button.dropdown-toggle").First, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Cambridge"), 2200);
        });
    }

    // 05-find: the Territories page, Find the Territory of a Place, Edit and Delete.
    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/geo/territories");
        await scene.PauseAsync(2500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fnd-1", async () =>
        {
            await ShowAsync(scene, Map(scene), 1800);
            await ShowAsync(scene, scene.Page.Locator("form.card").First, 1000);
            await ShowAsync(scene, RowOf(scene, "Boston"), 1100);
            await ShowAsync(scene, RowOf(scene, "Cambridge"), 1100);
        });

        await scene.StepAsync("fnd-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "Latitude"), "42.3736", delay: 90);
            await scene.TypeAsync(Id(scene, "Longitude"), "-71.1097", delay: 90);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Find"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("fnd-3", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("by its shape on the map").First, 2200);
            await ShowAsync(scene, Map(scene), 1500);
            await scene.Page.Locator("#Latitude").FillAsync("");
            await scene.Page.Locator("#Longitude").FillAsync("");
            await scene.TypeAsync(Id(scene, "PostalCode"), "02118", delay: 110);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Find"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("by its postal code").First, 2200);
        });

        await scene.StepAsync("fnd-4", async () =>
        {
            var row = RowOf(scene, "Cambridge");
            await row.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, row.Locator("a:has-text('Edit')").First, 1100);
            await ShowAsync(scene, row.Locator("a:has-text('Delete')").First, 1100);
            await scene.ClickAsync(row.Locator("a:has-text('Delete')").First, pauseAfter: 1800);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, 2200);
            await scene.ClickAsync(scene.Page.Locator(".modal.show").GetByRole(AriaRole.Button, new() { Name = "Cancel" }).First, pauseAfter: 1000);
        });
    }

    // 06-settings: Settings, Maps and Geocoding.
    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/geo");
        await scene.PauseAsync(900);
        await scene.StartCaptureAsync();

        await scene.StepAsync("geo-1", async () =>
        {
            await ShowListAsync(scene, Id(scene, "ISite_GeoSettings_GeocodingProvider"), 1800);
            await ShowAsync(scene, scene.Page.GetByText("waiting").First, 1300);
            await ShowAsync(scene, scene.Page.GetByText("Addresses wait until a geocoding provider is chosen").First, 1500);
        });

        await scene.StepAsync("geo-2", async () =>
        {
            await ShowListAsync(scene, Id(scene, "ISite_GeoSettings_TravelTimeProvider"), 1700);
            await ShowListAsync(scene, Id(scene, "ISite_GeoSettings_RouteProvider"), 1700);
        });

        await scene.StepAsync("geo-3", async () =>
        {
            var card = CardTitled(scene, "Built-in Travel Estimate");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_AverageSpeedKmh"), 1200);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_RoadFactor"), 1200);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_MatrixCacheMinutes"), 1400);
        });

        await scene.StepAsync("geo-4", async () =>
        {
            var card = CardTitled(scene, "Maps");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 250);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_TileUrl"), 1400);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_TileAttribution"), 1200);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_DefaultLatitude"), 700);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_DefaultLongitude"), 700);
            await ShowAsync(scene, Id(scene, "ISite_GeoSettings_DefaultZoom"), 1200);
        });
    }

    // 07-providers: turn on the three provider features, fill their cards, choose OSRM, save.
    private static async Task ProvidersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Features");
        await scene.PauseAsync(900);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prv-1", async () =>
        {
            await scene.TypeAsync(Id(scene, "search-box"), "Maps", delay: 110);
            await scene.PauseAsync(1200);

            foreach (var feature in new[] { "CrestApps.OrchardCore.Geo.AzureMaps", "CrestApps.OrchardCore.Geo.GoogleMaps" })
            {
                await scene.ClickAsync(scene.Page.Locator($"input[name='featureIds'][value='{feature}']").First, pauseAfter: 450);
            }

            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(Id(scene, "search-box"), "OSRM", delay: 110);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("input[name='featureIds'][value='CrestApps.OrchardCore.Geo.Osrm']").First, pauseAfter: 450);

            await scene.ClickAsync(Id(scene, "bulk-action-menu-button"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("a.dropdown-item[data-action='Enable']").First, pauseAfter: 900);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // A made-up Azure Maps key is saved off camera, so "A key is saved" can be shown later; no provider is chosen for it.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/Settings/geo", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await Id(scene, "ISite_AzureMapsSettings_Key").FillAsync("not-a-real-key");
                await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
                await scene.PauseAsync(600);
                await scene.Page.GotoAsync(BaseUrl + "/Admin/Settings/geo", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });

            await scene.ScrollAsync(0, 4000);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("prv-2", async () =>
        {
            await ShowAsync(scene, CardTitled(scene, "Azure Maps"), 1600);
            await ShowAsync(scene, Id(scene, "ISite_AzureMapsSettings_Key"), 1100);
            await ShowAsync(scene, CardTitled(scene, "Google Maps"), 1800);
            await ShowAsync(scene, Id(scene, "ISite_GoogleMapsSettings_Key"), 900);
        });

        await scene.StepAsync("prv-3", async () =>
        {
            await CardTitled(scene, "OSRM").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.TypeAsync(Id(scene, "ISite_OsrmSettings_BaseUrl"), "http://osrm.contoso.example:5000", delay: 40);
            await ShowAsync(scene, Id(scene, "ISite_OsrmSettings_Profile"), 1500);
        });

        await scene.StepAsync("prv-4", async () =>
        {
            await scene.ScrollAsync(0, -5000);
            await scene.PauseAsync(900);
            await scene.SelectAsync(Id(scene, "ISite_GeoSettings_TravelTimeProvider"), "OSRM", pauseAfter: 900);
            await scene.SelectAsync(Id(scene, "ISite_GeoSettings_RouteProvider"), "OSRM", pauseAfter: 900);
            await scene.ScrollAsync(0, 4000);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1200);
            await CardTitled(scene, "Azure Maps").ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 80);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("A key is saved").First, 1500);
            await ShowAsync(scene, scene.Page.GetByText("Remove the key").First, 1800);
        });

        await scene.StepAsync("prv-5", async () =>
        {
            await scene.ScrollAsync(0, -5000);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("When the provider is missing or fails").First, 1600);
            await ShowAsync(scene, scene.Page.GetByText("waiting").First, 1500);
        });
    }
}
