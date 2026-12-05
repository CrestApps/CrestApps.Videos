using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator(".list-group-item.item").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h1, h2, h3, h4, h5, h6, .card-header, legend").Filter(new() { HasTextString = title }) }).Last;

    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static async Task BookingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders/settings/types");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("book-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Furnace repair").Locator("a:has-text('Edit')").First);
            var bookings = scene.Page.GetByText("Made from bookings of").First;
            await bookings.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.GetByText("Made from bookings of").First, 1200);
            var tick = scene.Page.Locator("label[for^='appointment-type-']").First;
            await scene.ClickAsync(tick, pauseAfter: 900);
            await scene.ScrollAsync(0, 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Save')").Last);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("book-2", async () =>
        {
            await scene.NavigateAsync("/Admin/work-orders");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Furnace repair visit").Locator("a[href*='/view/']").First);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("Furnace repair visit").First, 600);
            await ShowAsync(scene, scene.Page.Locator("dt").Filter(new() { HasTextString = "Contact" }).First, 1000);
            await ShowAsync(scene, scene.Page.Locator("dt").Filter(new() { HasTextString = "Not before" }).First, 1000);
        });

        await scene.StepAsync("book-3", async () =>
        {
            await scene.ScrollAsync(0, 3000, steps: 40);
            await scene.PauseAsync(800);
        });
    }

    private static async Task ContactsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        const string contact = "/Admin/Contents/ContentItems/4priyapatelcontact00000001/Display";
        const string account = "/Admin/Contents/ContentItems/4fabrikamaccount000000000001/Display";
        await scene.OpenAsync(contact);
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("con-1", async () =>
        {
            var wo = scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Work Orders" }).First;
            await wo.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, wo, 900);
            await scene.ClickAsync(Btn(scene, "New Work Order"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Furnace repair" }).First);
            await scene.PauseAsync(700);
            await ShowAsync(scene, Id(scene, "work-order-contact").Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 1500);
            await scene.NavigateAsync(contact);
        });

        await scene.StepAsync("con-2", async () =>
        {
            await scene.NavigateAsync(account);
            await scene.ClickAsync(Id(scene, "account-service-nav"), pauseAfter: 800);
            foreach (var title in new[] { "Work Orders", "Agreements", "Assets" })
            {
                await ShowAsync(scene, scene.Page.Locator("#account-service").GetByRole(AriaRole.Heading, new() { Name = title }).First, 700);
            }

            await ShowAsync(scene, scene.Page.Locator("#account-service a:has-text('New Agreement')").First, 900);
        });

        await scene.StepAsync("con-3", async () =>
        {
            await scene.NavigateAsync("/Admin/omnichannel/subject-flows");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('Manage Flow')").First);
            await scene.ClickAsync(Btn(scene, "Add Action"), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/create/CreateWorkOrder']").First);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".alert").First, 1200);
            await scene.SelectAsync(Id(scene, "SubjectAction_TypeId"), "Furnace repair", pauseAfter: 600);
            await ShowAsync(scene, Id(scene, "SubjectAction_Priority"), 900);
            await scene.SelectAsync(Id(scene, "SubjectAction_DispositionId"), "Needs a technician", pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").Last);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("con-4", async () =>
        {
            await scene.PauseAsync(1500);
        });
    }

    private static async Task SeedDraftAgreementAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/agreements/create");
        await page.Locator("#Agreement_Name").FillAsync("Boiler room check");
        await PickQuietAsync(page, "Agreement_AccountId-selector", "Fabrikam", "Fabrikam Apartments");
        await page.Locator("button.btn-primary[type=submit]").Last.ClickAsync();
        await page.WaitForURLAsync("**/Admin/agreements");
        await context.CloseAsync();
    }

    private static async Task AgreementAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        Task seeding = Task.CompletedTask;
        string workOrderPath = null;
        string visitsPath = null;

        await scene.StepAsync("agr-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#ta-sidebar a, nav a, .ta-sidebar a").Filter(new() { HasTextString = "Service Agreements" }).First);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn.create").First);
            await scene.TypeAsync(Id(scene, "Agreement_Name"), "Furnace care plan", delay: 45);
            await PickAsync(scene, "Agreement_AccountId-selector", "Fabrikam", "Fabrikam Apartments");
        });

        await scene.StepAsync("agr-1b", async () =>
        {
            await scene.SelectAsync(Id(scene, "Agreement_Status"), "Active", pauseAfter: 600);
            await ShowAsync(scene, Id(scene, "Agreement_StartDate"), 700);
            await scene.Page.Locator("#Agreement_EndDate").FillAsync(DateTime.Now.AddYears(1).ToString("yyyy-MM-dd"));
            await ShowAsync(scene, Id(scene, "Agreement_EndDate"), 700);
            await ShowAsync(scene, Id(scene, "Agreement_ExpiringNoticeDays"), 700);
            await scene.ScrollAsync(0, 500);
        });

        await scene.StepAsync("agr-2", async () =>
        {
            await Id(scene, "Agreement_Schedules_0__Name").ScrollIntoViewIfNeededAsync();
            foreach (var title in new[] { "Visits", "Pricing", "Who and Where" })
            {
                await ShowAsync(scene, scene.Page.Locator("h2, h3, h4, h5, h6, legend, .card-header").Filter(new() { HasTextString = title }).First, 500);
            }

            await scene.TypeAsync(Id(scene, "Agreement_Schedules_0__Name"), "Furnace service", delay: 40);
            await scene.SelectAsync(Id(scene, "Agreement_Schedules_0__TypeId"), "Furnace service", pauseAfter: 500);
            await scene.SelectAsync(Id(scene, "Agreement_Schedules_0__Rule"), "Every 6 months", pauseAfter: 500);
            await scene.Page.Locator("#Agreement_Schedules_0__LeadDays").FillAsync("14");
            await scene.Page.Keyboard.PressAsync("Tab");
            await ShowAsync(scene, Id(scene, "Agreement_Schedules_0__LeadDays"), 500);
        });

        await scene.StepAsync("agr-3", async () =>
        {
            await scene.ClickAsync(Id(scene, "Agreement_Schedules_0__Rule"), pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Id(scene, "Agreement_Schedules_0__CustomRule"), 1200);
            var assets = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select[aria-label='Assets']") }).First;
            await scene.ClickAsync(assets.Locator("button.dropdown-toggle").First, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(300);
        });

        await scene.StepAsync("agr-4", async () =>
        {
            await Id(scene, "Agreement_Pricing").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await scene.ClickAsync(Id(scene, "Agreement_Pricing"), pauseAfter: 1000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Id(scene, "Agreement_Pricing"), "Invoiced at a price per visit", pauseAfter: 500);
            await scene.Page.Locator("#Agreement_PricePerVisit").FillAsync("129.00");
            await scene.Page.Keyboard.PressAsync("Tab");
            await ShowAsync(scene, Id(scene, "Agreement_PricePerVisit"), 600);
        });

        await scene.StepAsync("agr-5", async () =>
        {
            await Id(scene, "Agreement_ContactName").ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(Id(scene, "Agreement_ContactName"), "Priya Patel", delay: 45);
            await scene.TypeAsync(Id(scene, "Agreement_ContactPhone"), "555-0142", delay: 45);
            await scene.TypeAsync(Id(scene, "Agreement_ContactEmail"), "priya.patel@example.com", delay: 20);
            await scene.ScrollAsync(0, 350);
            await scene.TypeAsync(Id(scene, "Agreement_AccessNotes"), "Boiler room key at the front desk.", delay: 20);
            var covered = scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select.selectpicker[multiple]:not([aria-label])") }).Last;
            await scene.ClickAsync(covered.Locator("button.dropdown-toggle").First, pauseAfter: 700);
            await scene.ClickAsync(covered.Locator(".dropdown-menu li a").Filter(new() { HasTextString = "Fabrikam boiler room furnace" }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ScrollAsync(0, 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("agr-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Furnace care plan").Locator("a:has-text('Edit')").First);
            var link = scene.Page.Locator("a:has-text('Next visits and work orders')").First;
            await link.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            visitsPath = await link.GetAttributeAsync("href");
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Make Due Work Orders Now"));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("agr-7", async () =>
        {
            seeding = SeedDraftAgreementAsync(browser);
            var number = scene.Page.Locator("a[href*='/Admin/work-orders/view/']").First;
            await scene.ClickAndWaitForNavigationAsync(number);
            workOrderPath = new Uri(scene.Page.Url).AbsolutePath;
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("dt").Filter(new() { HasTextString = "Agreement" }).First, 1200);
            await ShowAsync(scene, scene.Page.Locator("a:has-text('View the agreement')").First, 1200);
        });

        await scene.StepAsync("agr-9", async () =>
        {
            await seeding;
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:has-text('View the agreement')").First);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn:has-text('Edit')").First);
            var hours = Id(scene, "Agreement_Kind");
            await hours.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, hours, 700);
            await scene.ClickAsync(hours, pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("agr-8", async () =>
        {
            await scene.NavigateAsync("/Admin/agreements");
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Furnace care plan"), 900);
            await ShowAsync(scene, RowOf(scene, "Boiler room check"), 1200);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Furnace care plan").Locator("a:has-text('Edit')").First);
            await scene.ClickAsync(Id(scene, "Agreement_Status"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
        });
    }
}
