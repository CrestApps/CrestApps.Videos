using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Agreements video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md and run in order: 04-add and 05-hours make Premium support in one take, 06-account and
/// 07-life use it, the rest only look. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-add", AddAsync),
        ("05-hours", HoursAsync),
        ("06-account", AccountAsync),
        ("07-life", LifeAsync),
        ("08-reports", ReportsAsync),
        ("09-more", MoreAsync),
    ];

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").Last);
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).Last;

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.Locator("span.hint").Filter(new() { HasTextString = text }).First;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, legend, h4, h5").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    // The first day of this month and of last month, the end of the first agreement, for the seed and the form.
    private static string Today => DateTime.Today.ToString("yyyy-MM-dd");

    private static string FirstOfThisMonth => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");

    private static string SameDayNextYear => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddYears(1).ToString("yyyy-MM-dd");

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // Picks an account in the account picker (a Bootstrap select with a live search).
    private static async Task PickAccountAsync(Scene scene, string search, string account, bool onCamera)
    {
        var button = scene.Page.Locator("button[data-id='Agreement_AccountId-selector']");

        if (onCamera)
        {
            await scene.ClickAsync(button, pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator(".bs-searchbox input").First, search);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = account }).First, pauseAfter: 700);
        }
        else
        {
            await button.ClickAsync();
            await scene.Page.Locator(".bs-searchbox input").First.FillAsync(search);
            await Task.Delay(1500);
            await scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = account }).First.ClickAsync();
        }
    }

    // The General card of Premium support, filled without the camera (what 04-add showed).
    private static async Task FillGeneralAsync(Scene scene)
    {
        var page = scene.Page;
        await page.Locator("#Agreement_Name").FillAsync("Premium support");
        await page.Locator("#Agreement_Status").SelectOptionAsync("Active");
        await PickAccountAsync(scene, "Fabrikam", "Fabrikam Dental", false);
        await page.Locator("#Agreement_StartDate").FillAsync(FirstOfThisMonth);
        await page.Locator("#Agreement_EndDate").FillAsync(SameDayNextYear);
        await page.Locator("#Agreement_Notes").FillAsync("Renewed each January. Contact: Jamie Chen.");
    }

    // ----- 03-list -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuPathAsync(scene, ["Content"], "/Admin/agreements");
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Maintenance block"), null, 2200);
            await ShowAsync(scene, RowOf(scene, "Pilot support"), null, 2200);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "Maintenance block").Locator(".badge").First, null, 1500);
            await ShowAsync(scene, RowOf(scene, "Maintenance block").Locator(".badge").Last, null, 1500);
            await ShowAsync(scene, RowOf(scene, "Pilot support").Locator(".badge").First, null, 1500);
            await scene.PauseAsync(1200);
        });
    }

    // ----- 04-add -----

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/agreements");
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/agreements/create']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#Agreement_Name"), "Premium support");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#Agreement_Status"), null, 1600);
            await scene.SelectAsync(scene.Page.Locator("#Agreement_Status"), "Active", pauseAfter: 900);
            await ShowAsync(scene, Hint(scene, "Only an active agreement is used for new work."), null, 2400);
        });

        await scene.StepAsync("add-2", async () =>
        {
            await PickAccountAsync(scene, "Fabrikam", "Fabrikam Dental", true);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("add-3", async () =>
        {
            await scene.Page.Locator("#Agreement_StartDate").FillAsync(FirstOfThisMonth);
            await scene.Page.Locator("#Agreement_EndDate").FillAsync(SameDayNextYear);
            await ShowAsync(scene, scene.Page.Locator("#Agreement_StartDate"), null, 1500);
            await ShowAsync(scene, scene.Page.Locator("#Agreement_EndDate"), null, 1200);
            await ShowAsync(scene, Hint(scene, "Leave it empty when it runs until it is canceled."), null, 2400);
            await ShowAsync(scene, scene.Page.Locator("#Agreement_ExpiringNoticeDays"), null, 2200);
        });

        await scene.StepAsync("add-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#Agreement_TimeZoneId"), null, 1600);
            await ShowAsync(scene, Hint(scene, "The days and months of the agreement are counted in this time zone."), null, 2400);
            await scene.TypeAsync(scene.Page.Locator("#Agreement_Notes"), "Renewed each January. Contact: Jamie Chen.", delay: 35);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 05-hours -----

    private static async Task HoursAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/agreements/create");
        await FillGeneralAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("hours-1", async () =>
        {
            var kind = scene.Page.Locator("#Agreement_Kind");
            await ScrollToAsync(scene, kind, 200);
            await ShowAsync(scene, kind, null, 1500);
            await scene.SelectAsync(kind, "A block of hours", pauseAfter: 1400);
            await scene.SelectAsync(kind, "An allowance each month", pauseAfter: 1000);
            await ShowAsync(scene, Hint(scene, "A block is used until it runs out"), null, 2600);
            await scene.Page.Locator("#Agreement_Hours").ClearAsync();
            await scene.TypeAsync(scene.Page.Locator("#Agreement_Hours"), "10");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("hours-2", async () =>
        {
            var round = scene.Page.Locator("#Agreement_RoundingMinutes");
            await ShowAsync(scene, round, null, 1400);
            await scene.SelectAsync(round, "30 minutes", pauseAfter: 900);
            await scene.SelectAsync(round, "15 minutes", pauseAfter: 900);
            await ShowAsync(scene, scene.Page.GetByText("Time past the hours covered keeps being worked").First, null, 3400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("hours-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Premium support", "Edit"));
            await scene.PauseAsync(1000);
            var balance = scene.Page.Locator("text=Used 0 of 10 hours").First;
            await ScrollToAsync(scene, balance, 220);
            await ShowAsync(scene, balance.Locator("xpath=ancestor::div[contains(@class,'card') or contains(@class,'mb-3')][1]"), null, 3600);
        });
    }

    // ----- 06-account -----

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acct-1", async () =>
        {
            await MenuPathAsync(scene, [], "/Admin/Contents/ContentItems/Account");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Display']").Filter(new() { HasTextString = "Fabrikam Dental" }).First);
            await scene.PauseAsync(1200);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Agreements" }).Last;
            await ShowAsync(scene, card, null, 2600);
        });

        await scene.StepAsync("acct-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New Agreement", Visible = true }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("button[data-id='Agreement_AccountId-selector']"), null, 2200);
        });
    }

    // ----- 07-life -----

    private static async Task LifeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("life-1", async () =>
        {
            await MenuPathAsync(scene, ["Content"], "/Admin/agreements");
            await scene.PauseAsync(800);
            await scene.ClickAsync(RowButton(scene, "Maintenance block", "Actions"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Copy as a Draft" }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("A copy has been created successfully").First, null, 2400);
            await ShowAsync(scene, scene.Page.GetByText("Agreement SA-").First, null, 1800);
        });

        await scene.StepAsync("life-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$"), Visible = true }).Last);
            await scene.PauseAsync(900);
            var copy = RowOf(scene, "(copy)");
            await ShowAsync(scene, copy, null, 1500);
            await scene.ClickAsync(copy.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Ok\s*$") }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("life-3", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "Maintenance block"), null, 2000);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Maintenance block", "Edit"));
            await scene.PauseAsync(900);
            var status = scene.Page.Locator("#Agreement_Status");
            await ShowAsync(scene, status, null, 1200);
            await scene.SelectAsync(status, "Paused", pauseAfter: 1700);
            await scene.SelectAsync(status, "Canceled", pauseAfter: 2200);
        });
    }

    // ----- 08-reports -----

    private static ILocator Tile(Scene scene, string label)
        => scene.Page.Locator(".card.h-100").Filter(new() { Has = scene.Page.Locator(".text-uppercase").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(label)}\s*$", RegexOptions.IgnoreCase) }) }).First;

    private static ILocator Section(Scene scene, string heading)
        => scene.Page.Locator("section.report-section").Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(heading)}\s*$") }) }).First;

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports", "Billing & Usage"], "/Admin/Reports/view/agreements-usage");
            await scene.PauseAsync(1000);

            foreach (var label in new[] { "Agreements", "Hours covered", "Hours used", "Overage", "Past 80%", "Used up" })
            {
                await ShowAsync(scene, Tile(scene, label), null, 1000);
            }
        });

        await scene.StepAsync("rep-2", async () =>
        {
            var table = Section(scene, "Agreements");
            await ScrollToAsync(scene, table, 160);
            await ShowAsync(scene, table.Locator("table").First, null, 3600);
            var where = Section(scene, "Where the hours went");
            await ScrollToAsync(scene, where, 200);
            await ShowAsync(scene, where, null, 2400);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await MenuPathAsync(scene, ["Reports", "Billing & Usage"], "/Admin/Reports/view/agreements-burn-down");
            await scene.PauseAsync(1000);
            var agreement = scene.Page.Locator("#ReportFilter_AgreementId");
            await ShowAsync(scene, agreement, null, 1400);
            await scene.SelectAsync(agreement, "SA-00001 Maintenance block", pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }).First);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, 500);
            await scene.PauseAsync(2400);
        });
    }

    // ----- 09-more -----

    private static async Task MoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("more-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Users/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Users/Edit/']").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(900);
            var hours = scene.Page.Locator("tr").Filter(new() { HasTextString = "Agreement hours" }).First;
            await ScrollToAsync(scene, hours, 220);
            await ShowAsync(scene, hours, null, 2800);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Agreements ending" }).First, null, 2800);
        });

        await scene.StepAsync("more-2", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/Editor']").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "agreements");
            await scene.PauseAsync(1200);

            foreach (var name in new[] { "Manage agreements with accounts", "View agreements with accounts and their hours" })
            {
                await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = name }).First, null, 2400);
            }
        });

        await scene.StepAsync("more-3", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Agreements to staging" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box").First, "agreements");
            await scene.PauseAsync(900);
            var add = scene.Page.Locator(".modal.show a[href*='AgreementsDeploymentStep']").First;
            await ShowAsync(scene, add.Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), null, 2600);
            await scene.ClickAndWaitForNavigationAsync(add);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(2000);
        });
    }
}
