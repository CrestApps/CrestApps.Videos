using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Btn(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextString = text }).First;

    private static ILocator Id(Scene scene, string id) => scene.Page.Locator("#" + id);

    // Picks an option of an ajax selectpicker: opens it, searches, and clicks the result.
    private static async Task PickAsync(Scene scene, string selectId, string search, string option)
    {
        var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#" + selectId) }).First;
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.TypeAsync(host.Locator(".bs-searchbox input").First, search, delay: 80);
        var result = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await result.WaitForAsync(new() { Timeout = 15000 });
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    private static async Task PickQuietAsync(IPage page, string selectId, string search, string option)
    {
        var host = page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#" + selectId) }).First;
        await host.Locator("button.dropdown-toggle").First.ClickAsync();
        await host.Locator(".bs-searchbox input").First.FillAsync(search);
        var result = host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First;
        await result.WaitForAsync(new() { Timeout = 15000 });
        await result.ClickAsync();
    }

    /// <summary>Seeds what the recipes can't: the asset Alder Street furnace, and Furnace repair's photos set to 0.</summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();

        // VIDEO_PREPARE="Type|Summary|hold" makes a work order for clip 05; no value seeds the asset and the type.
        var make = Environment.GetEnvironmentVariable("VIDEO_PREPARE");
        if (!string.IsNullOrEmpty(make))
        {
            var parts = make.Split('|');
            await page.GotoAsync(BaseUrl + "/Admin/work-orders");
            var link = page.Locator(".dropdown-menu a").Filter(new() { HasTextString = parts[0] }).First;
            await page.GotoAsync(BaseUrl + await link.GetAttributeAsync("href"));
            await page.Locator("#WorkOrder_Summary").FillAsync(parts[1]);
            await page.Locator("button:has-text('Create')").First.ClickAsync();
            await page.WaitForURLAsync("**/view/**");
            if (parts.Length > 2)
            {
                await page.Locator("#status").SelectOptionAsync(new SelectOptionValue { Label = "On hold" });
                await page.Locator("#subStatusId").SelectOptionAsync(new SelectOptionValue { Label = "Waiting for parts" });
                await page.Locator("form[action$='/status'] button").First.ClickAsync();
                await Task.Delay(1500);
            }

            Console.WriteLine("made: " + parts[1] + " " + page.Url);
            await context.CloseAsync();
            return;
        }

        await page.GotoAsync(BaseUrl + "/Admin/assets/types");
        var add = page.GetByRole(AriaRole.Link, new() { Name = "Add Asset", Exact = true }).First;
        Console.WriteLine("add: " + await add.GetAttributeAsync("href"));
        await page.GotoAsync(BaseUrl + await add.GetAttributeAsync("href"));
        Console.WriteLine("at: " + page.Url + " " + await page.TitleAsync());
        await page.Locator("#Asset_Name").FillAsync("Alder Street furnace");
        await page.Locator("#Asset_SerialNumber").FillAsync("NW-24-0451");
        await page.Locator("#Asset_OwnerKind").SelectOptionAsync(new SelectOptionValue { Label = "A contact" });
        await Task.Delay(800);
        await PickQuietAsync(page, "asset-owner-contact", "Priya", "Priya Patel");
        await page.Locator("#Asset_AddressLine1").FillAsync("12 Alder Street");
        await page.Locator("#Asset_City").FillAsync("Cambridge");
        await page.Locator("#Asset_Region").FillAsync("MA");
        await page.Locator("#Asset_PostalCode").FillAsync("02139");
        await page.Locator("#Asset_Country").FillAsync("US");
        await page.Locator("button.save, button:has-text('Save')").First.ClickAsync();
        await Task.Delay(2500);
        Console.WriteLine("asset: " + page.Url);

        await page.GotoAsync(BaseUrl + "/Admin/work-orders/settings/types");
        var row = page.Locator(".list-group-item").Filter(new() { HasTextString = "Furnace repair" }).First;
        await page.GotoAsync(BaseUrl + await row.Locator("a").Filter(new() { HasTextString = "Edit" }).First.GetAttributeAsync("href"));
        await page.Locator("#RequiredPhotos").FillAsync("0");
        await page.Locator("button.save").First.ClickAsync();
        await Task.Delay(2000);
        Console.WriteLine("type: " + page.Url);

        await context.CloseAsync();
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("create-1", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Add Work Order"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Furnace repair" }).First);
            await scene.TypeAsync(Id(scene, "WorkOrder_Summary"), "No heat upstairs", delay: 45);
            await scene.HighlightAsync(Id(scene, "WorkOrder_Priority"));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Id(scene, "WorkOrder_EstimatedMinutes"));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(Id(scene, "WorkOrder_Description"), "Furnace runs but the upstairs rooms stay cold.", delay: 20);
        });

        await scene.StepAsync("create-2", async () =>
        {
            await scene.ScrollAsync(0, 420);
            foreach (var label in new[] { "work-order-customer", "work-order-account", "work-order-contact" })
            {
                await scene.HighlightAsync(Id(scene, label));
                await scene.PauseAsync(700);
                await scene.ClearHighlightsAsync();
            }

            await PickAsync(scene, "work-order-contact", "Priya", "Priya Patel");
            await scene.TypeAsync(Id(scene, "WorkOrder_ContactPhone"), "555-0142", delay: 50);
            await scene.TypeAsync(Id(scene, "WorkOrder_ContactEmail"), "priya.patel@example.com", delay: 25);
        });

        await scene.StepAsync("create-3", async () =>
        {
            await scene.ScrollAsync(0, 500);
            await scene.TypeAsync(Id(scene, "WorkOrder_AddressLine1"), "12 Alder Street", delay: 12);
            await scene.TypeAsync(Id(scene, "WorkOrder_City"), "Cambridge", delay: 12);
            await scene.TypeAsync(Id(scene, "WorkOrder_Region"), "MA", delay: 12);
            await scene.TypeAsync(Id(scene, "WorkOrder_PostalCode"), "02139", delay: 12);
            await scene.ScrollAsync(0, 300);
            var map = scene.Page.Locator("#work-order-map");
            await scene.ClickAsync(map, pauseAfter: 900);
            await scene.TypeAsync(Id(scene, "WorkOrder_AccessNotes"), "Side door. Ring the bell twice.", delay: 20);
        });

        await scene.StepAsync("create-4", async () =>
        {
            await scene.ScrollAsync(0, 400);
            var now = DateTime.Now;
            await Id(scene, "WorkOrder_Earliest").FillAsync(now.ToString("yyyy-MM-dd") + "T13:00");
            await Id(scene, "WorkOrder_Latest").FillAsync(now.AddDays(1).ToString("yyyy-MM-dd") + "T17:00");
            await scene.HighlightAsync(Id(scene, "WorkOrder_Earliest"));
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 350);
            var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select[name='WorkOrder.AssetIds'], select[name*='Asset']") }).First;
            await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 600);
            await scene.ClickAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Alder Street furnace" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ScrollAsync(0, 3000);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("create-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Create"));
            await scene.PauseAsync(1200);
        });
    }

    private static ILocator Complete(Scene scene)
        => scene.Page.Locator("a.btn, button").Filter(new() { HasTextString = "Complete" }).Filter(new() { HasNotTextString = "Completed" }).First;

    private static ILocator Move(Scene scene) => scene.Page.Locator("form[action$='/status'] button").First;

    private static async Task MoveToAsync(Scene scene, string status, string subStatus, string note)
    {
        await scene.SelectAsync(Id(scene, "status"), status, pauseAfter: 400);
        if (subStatus is not null)
        {
            await scene.SelectAsync(Id(scene, "subStatusId"), subStatus, pauseAfter: 400);
        }

        if (note is not null)
        {
            await scene.TypeAsync(Id(scene, "note"), note, delay: 25);
        }

        await scene.ClickAndWaitForNavigationAsync(Move(scene));
        await scene.PauseAsync(700);
    }

    private static async Task WorkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders?status=");
        var open = scene.Page.Locator(".list-group-item a[href*='/view/']").First;
        var workPath = new Uri(BaseUrl + await open.GetAttributeAsync("href")).AbsolutePath;
        await scene.OpenAsync(workPath);
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("work-1", async () =>
        {
            await MoveToAsync(scene, "In progress", null, "Jamie is on site.");
            await scene.ScrollAsync(0, 3000);
            await scene.HighlightAsync(scene.Page.Locator(".timeline-entry, .list-group-item").Filter(new() { HasTextString = "Jamie is on site" }).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, -3000);
        });

        await scene.StepAsync("work-2", async () =>
        {
            await MoveToAsync(scene, "On hold", "Waiting for parts", "Igniter on order.");
            await scene.HighlightAsync(scene.Page.GetByText("Stopped since").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await MoveToAsync(scene, "In progress", "None", null);
            await scene.HighlightAsync(Id(scene, "note"));
            await scene.PauseAsync(1300);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("work-2b", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.ScrollAsync(0, 200);
            await Id(scene, "WorkOrder_EstimatedMinutes").FillAsync("90");
            await scene.HighlightAsync(Id(scene, "WorkOrder_EstimatedMinutes"));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("work-3", async () =>
        {
            await scene.ScrollAsync(0, 350);
            var quantities = scene.Page.Locator("form[action$='/use'] input[name=quantity]");
            await scene.TypeAsync(quantities.Nth(0), "1.5", delay: 80);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/use'] button").Nth(0));
            await scene.PauseAsync(600);
            await scene.ScrollAsync(0, 350);
            await scene.TypeAsync(scene.Page.Locator("form[action$='/use'] input[name=quantity]").Nth(1), "1", delay: 80);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/use'] button").Nth(1));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("work-4", async () =>
        {
            await scene.ScrollAsync(0, -3000);
            await scene.ClickAndWaitForNavigationAsync(Complete(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("work-5", async () =>
        {
            await scene.ScrollAsync(0, 650);
            var form = scene.Page.Locator("form[action*='/checklists/']").First;
            await scene.SelectAsync(form.Locator("select").Nth(0), "No", pauseAfter: 400);
            await scene.TypeAsync(form.Locator("input[type=number], input[type=text]").Nth(0), "12", delay: 80);
            await scene.SelectAsync(form.Locator("select").Nth(1), "Pass", pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(form.Locator("button").Filter(new() { HasTextString = "Save Answers" }).First);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("work-6", async () =>
        {
            var signer = scene.Page.Locator("input[name=name]").First;
            await signer.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.TypeAsync(signer, "Priya Patel", delay: 50);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Record Signature"));
            await scene.ScrollAsync(0, 3000);
            await scene.TypeAsync(scene.Page.Locator("form[action$='/timeline/add'] textarea, textarea[name=body]").First, "Igniter replaced, heat restored upstairs.", delay: 18);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add note"));
            await scene.ScrollAsync(0, 3000);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("work-7", async () =>
        {
            await scene.ScrollAsync(0, -3000);
            await scene.ClickAndWaitForNavigationAsync(Complete(scene));
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.GetByText("Billed on completion").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByText("View the invoice").First);
            await scene.PauseAsync(1800);
            await scene.NavigateAsync(workPath);
        });

        string followPath = null;

        await scene.StepAsync("work-8", async () =>
        {
            var follow = scene.Page.Locator("form[action$='/follow-up'] input[name=summary]").First;
            await follow.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.TypeAsync(follow, "Replace the igniter", delay: 40);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Create Follow-up"));
            followPath = new Uri(scene.Page.Url).AbsolutePath;
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("work-9", async () =>
        {
            await scene.NavigateAsync(workPath);
            await MoveToAsync(scene, "Closed", null, null);
            await scene.NavigateAsync(followPath);
            await MoveToAsync(scene, "Canceled", null, null);
            await scene.TypeAsync(Id(scene, "note"), "Customer replaced the furnace.", delay: 25);
            await scene.SelectAsync(Id(scene, "status"), "Canceled", pauseAfter: 300);
            await scene.ClickAndWaitForNavigationAsync(Move(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static ILocator Row(Scene scene, string summary)
        => scene.Page.Locator(".list-group-item.item a[href*='/view/']").Filter(new() { HasTextString = summary }).First;

    // Opens a filter drop-down of the work order list and picks an option (the page reloads with the filter).
    private static async Task FilterAsync(Scene scene, string selectId, string option)
    {
        var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#" + selectId) }).First;
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 350);
        await scene.ClickAndWaitForNavigationAsync(host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = option }).First);
        await scene.PauseAsync(300);
    }

    private static async Task ServiceLevelsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("slp-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Carbon monoxide alarm"));
            await scene.PauseAsync(600);
            await scene.HighlightAsync(scene.Page.Locator("h2").Filter(new() { HasTextString = "Service Level: Emergency" }).First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("dt").Filter(new() { HasTextString = "Respond by" }).First);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("dt").Filter(new() { HasTextString = "Resolve by" }).First);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            if (Environment.GetEnvironmentVariable("VIDEO_DRY") is null)
            {
                await scene.HighlightAsync(scene.Page.Locator(".badge").Filter(new() { HasTextString = "Due soon" }).First);
                await scene.PauseAsync(1500);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("slp-2", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Gas smell in the basement"));
            await scene.HighlightAsync(scene.Page.Locator(".badge").Filter(new() { HasTextString = "Late" }).First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.NavigateAsync("/Admin/work-orders?status=all");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "No heat upstairs"));
            foreach (var met in new[] { 0, 1 })
            {
                await scene.HighlightAsync(scene.Page.Locator(".badge").Filter(new() { HasTextString = "Met" }).Nth(met));
                await scene.PauseAsync(700);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("slp-3", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Thermostat not responding"));
            await scene.HighlightAsync(scene.Page.Locator("dt").Filter(new() { HasTextString = "Clock" }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.GetByText("Stopped since").First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("slp-4", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.PauseAsync(1000);
            await scene.HighlightAsync(scene.Page.Locator(".badge").Filter(new() { HasTextString = "Past its resolution target" }).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            foreach (var filter in new[] { "work-orders-status", "work-orders-type", "work-orders-priority" })
            {
                var host = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("#" + filter) }).First;
                await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 1200);
                await scene.Page.Keyboard.PressAsync("Escape");
                await scene.PauseAsync(300);
            }
        });

        await scene.StepAsync("slp-5", async () =>
        {
            var search = Id(scene, "Q");
            await scene.TypeAsync(search, "heat", delay: 60);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(600);
            await search.FillAsync("");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(300);
            await FilterAsync(scene, "work-orders-status", "Every status");
            await FilterAsync(scene, "work-orders-type", "Furnace repair");
            await FilterAsync(scene, "work-orders-priority", "High");
            await FilterAsync(scene, "work-orders-status", "Still open");
            await scene.HighlightAsync(scene.Page.Locator(".actions a.btn").First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });
    }
}
