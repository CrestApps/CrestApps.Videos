using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Workforce = "Workforce & Payroll";

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Reports/view/payroll-register");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await OpenMenusAsync(scene, "Reports", Workforce);
            await ShowManyAsync(
                scene,
                2200,
                MenuLink(scene, "Cash Requirement"),
                MenuLink(scene, "Deductions and Contributions"),
                MenuLink(scene, "Labor Distribution"),
                MenuLink(scene, "Payroll Register"),
                MenuLink(scene, "Payroll Summary"),
                MenuLink(scene, "Year-to-date Earnings"));
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Payroll Register"));
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2600, scene.Page.Locator("table thead tr").First);
            await ShowManyAsync(scene, 2000, scene.Page.Locator("table tbody tr").Filter(new() { HasTextRegex = Exact("Total") }).Last);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Last 30 Days" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextRegex = Exact("This Year") }).Locator("visible=true").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Show") }).First);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2400, Text(scene, "Statements"), Text(scene, "People paid"));
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Payroll Summary"));
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("table thead tr").First);
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Cash Requirement"));
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("table thead tr").First);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Deductions and Contributions"));
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3200, scene.Page.Locator("table thead tr").First);
            await ShowManyAsync(scene, 2600, TableRow(scene, "401(k)"), TableRow(scene, "Child support"));
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Labor Distribution"));
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("table thead tr").First);
        });

        await scene.StepAsync("rep-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Year-to-date Earnings"));
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 2400, scene.Page.Locator("h1, h2, h3, h4, h5, .card-header").Filter(new() { HasTextString = "Year-to-date earnings" }).First, TableRow(scene, "Riley Chen"));
            await scene.MoveToAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Export" }).First);
            await ShowManyAsync(scene, 2400, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Export" }).First);
        });
    }

    private static async Task SubscribeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Reports/subscriptions");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            await GoToAsync(scene, "Subscriptions", "Reports");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Add Subscription") }).First);
            await SetAsync(scene, scene.Page.Locator("#Name"), "Weekly payroll summary");
            var option = scene.Page.Locator("#ReportName option").Filter(new() { HasTextString = "Payroll Summary" }).First;
            await scene.SelectAsync(scene.Page.Locator("#ReportName"), await option.GetAttributeAsync("value"), 800);
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await scene.Page.Locator("#Frequency").ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(scene.Page.Locator("#Frequency"), "Every week, for the 7 days before", 700);
            await scene.SelectAsync(scene.Page.Locator("#DayOfWeek"), "Monday", 700);
            await SetAsync(scene, scene.Page.Locator("#Hour"), "7");
            await SetAsync(scene, scene.Page.Locator("#Recipients"), "priya.patel@example.com");
            await ShowManyAsync(scene, 1200, Field(scene, "AttachmentFormat"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Save") }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await ShowManyAsync(scene, 2600, scene.Page.Locator(".alert").First);
            await GoToAsync(scene, "Subscriptions", "Reports");
            await ShowManyAsync(scene, 3200, scene.Page.Locator("li.list-group-item-action").First);
            await scene.MoveToAsync(900, 520);
            await scene.PauseAsync(800);
        });
    }

    private static async Task DashboardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.OpenAsync("/Admin/calendar");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dash-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Manage Dashboard" }).First);
            await scene.ClickAsync(scene.Page.Locator("#new-dropdown"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Payroll Cash Requirement") }).First);
            await SetAsync(scene, scene.Page.Locator("#DashboardPart_Width"), "4");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish']").Filter(new() { HasTextRegex = Exact("Publish") }).First);
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator(".toast .btn-close, .toast button, [data-bs-dismiss=toast]").First, pauseAfter: 300);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Close Editor" }).First);
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("dash-2", async () =>
        {
            await SignInAsAsync(scene, State(Staff));
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(600);
            await GoToAsync(scene, "Calendar", "Calendars");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Tab, new() { Name = "Month view" }), pauseAfter: 1500);
            await ShowManyAsync(scene, 3200, scene.Page.Locator(".fc-event, .fc-daygrid-event").Filter(new() { HasTextString = "Pay day" }).First, scene.Page.Locator(".fc-event, .fc-daygrid-event").Filter(new() { HasTextString = "Pay day" }).Last);
        });
    }

    private static async Task AuditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/AuditTrail");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("aud-1", async () =>
        {
            await GoToAsync(scene, "Audit Trail", "Settings");
            await scene.PauseAsync(500);
            var first = Text(scene, "Tax id shown");
            await first.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowManyAsync(
                scene,
                5200,
                Text(scene, "Tax id shown"),
                Text(scene, "Tax id changed"),
                Text(scene, "Tax election changed"),
                Text(scene, "Net pay split changed"),
                Text(scene, "Pay profile saved"),
                Text(scene, "Pay run submitted"),
                Text(scene, "Pay run approved or rejected"),
                Text(scene, "Pay run processed"));
        });

        await scene.StepAsync("aud-2", async () =>
        {
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Pay profile saved" }).Last;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Save") }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("aud-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav button[aria-expanded=true]:visible").Filter(new() { HasTextRegex = Exact("Settings") }).First, pauseAfter: 900);
            await GoToAsync(scene, "Audit Trail", "Tools");
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("li.list-group-item-action").Nth(1), scene.Page.Locator("li.list-group-item-action").Nth(2), scene.Page.Locator("li.list-group-item-action").Nth(3));
            await ShowManyAsync(scene, 2400, scene.Page.Locator("li.list-group-item-action").First);
        });

        await scene.StepAsync("aud-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item-action").First.Locator("a").Filter(new() { HasTextRegex = Exact("Details") }).First);
            await scene.PauseAsync(1800);
        });
    }

    private static async Task HistoryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/DeploymentPlan/Index");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("his-1", async () =>
        {
            await OpenMenusAsync(scene, "Tools", "Deployments");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Plans"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Contoso payroll history") }).First);
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = Exact("Add Step") }).First, pauseAfter: 600);
        });

        await scene.StepAsync("his-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[href='#payroll']").First, pauseAfter: 900);
            await ShowManyAsync(
                scene,
                4200,
                Text(scene, "Employers"),
                Text(scene, "Garnishment orders"),
                Text(scene, "Pay codes"),
                Text(scene, "Pay history"),
                Text(scene, "Pay profiles and pay items"),
                Text(scene, "Pay schedules"),
                Text(scene, "Tax deposits and filings"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='PayHistory']").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("his-3", async () =>
        {
            await ShowManyAsync(scene, 4200, scene.Page.Locator("p, .hint, .form-text").Filter(new() { HasTextString = "The file holds" }).First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*(Create|Save)\\s*$") }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("his-4", async () =>
        {
            await OpenMenusAsync(scene, "Tools", "Deployments");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Package Import"));
            await scene.PauseAsync(3000);
            await GoToAsync(scene, "Pay Runs", "Payroll");
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("his-5", async () =>
        {
            await OpenMenusAsync(scene, "Tools", "Deployments");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(MenuLink(scene, "Plans"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Contoso payroll history") }).First);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2600, scene.Page.Locator("li.list-group-item-action").First, scene.Page.Locator("button").Filter(new() { HasTextRegex = Exact("Execute") }).First);
        });
    }
}
