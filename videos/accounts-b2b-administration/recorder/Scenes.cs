using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Accounts and B2B for administrators video, one method per "clip" of storyboard.json. The site, its
/// accounts, price lists, orders, the Account manager role and the empty deployment plan are seeded outside the capture;
/// see README.md. 06-pricelists deletes a price list, so the clips run once per copy of the seeded site.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-features", FeaturesAsync),
        ("04-permissions", PermissionsAsync),
        ("05-find", FindAsync),
        ("06-pricelists", PriceListsAsync),
        ("07-trail", TrailAsync),
        ("08-reports", ReportsAsync),
        ("09-move", MoveAsync),
    ];

    private const string B2B = "/Admin/Contents/ContentItems/Account?q=b2b%3Atrue";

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

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[role=tab]").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator FeatureRow(Scene scene, string id)
        => scene.Page.Locator("code").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(id)}\s*$") }).First
            .Locator("xpath=ancestor::div[contains(@class,'g-0')][1]");

    private static ILocator PermissionRow(Scene scene, string text)
        => scene.Page.Locator("tr").Filter(new() { HasTextString = text }).Last;

    // Types into a search box as a person would: clear it, click it, type, Enter.
    private static async Task SearchAsync(Scene scene, string box, string text, bool navigates = false, bool enter = true)
    {
        var input = scene.Page.Locator(box);
        await input.FillAsync("");
        await scene.TypeAsync(input, text, delay: 90);
        await scene.PauseAsync(500);

        if (navigates)
        {
            await scene.WaitForNavigationAsync(() => input.PressAsync("Enter"));
        }
        else
        {
            if (enter)
            {
                await input.PressAsync("Enter");
            }

            await scene.PauseAsync(1500);
        }
    }

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], "/Admin/Features");
            await scene.PauseAsync(1200);
            await SearchAsync(scene, "#search-box", "Account");
            await scene.PauseAsync(800);
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts"), "Accounts", 3600);
        });

        await scene.StepAsync("feat-2", async () =>
        {
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts.Members"), "Account Members", 2600);
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts.Locations"), "Account Locations", 2600);
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts.Team"), "Account Team", 4200);
        });

        await scene.StepAsync("feat-dom", async () =>
        {
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts.EmailDomains"), "Account E-mail Domains", 6500);
        });

        await scene.StepAsync("feat-3", async () =>
        {
            await ShowAsync(scene, FeatureRow(scene, "CrestApps.OrchardCore.Accounts.B2B"), "Accounts B2B", 7000);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Account manager", "Edit"));
            await scene.PauseAsync(1000);
            await SearchAsync(scene, "#search-box", "Account", enter: false);
            await scene.PauseAsync(600);
            await scene.Page.Locator("table:visible").First.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, scene.Page.Locator("table:visible").First, "The Account type's permissions", 4200);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await SearchAsync(scene, "#search-box", "sign in for accounts", enter: false);
            var row = PermissionRow(scene, "Manage the users who sign in for accounts");
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.ManageAccountMembers']"), pauseAfter: 800);
            await ShowAsync(scene, row, "Manage the users who sign in for accounts", 4500);
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await SearchAsync(scene, "#search-box", "B2B", enter: false);
            var row = PermissionRow(scene, "Manage B2B accounts");
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.ManageB2BAccounts']"), pauseAfter: 800);
            await ShowAsync(scene, row, "Manage B2B accounts", 3200);

            // Leaves the page without saving, then shows the Administrator role.
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Administrator", "Edit"));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("This system role provides comprehensive access").First, "Administrators have every permission", 4500);
        });
    }

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("find-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], B2B);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("ul.list-group").First, "The business accounts", 2600);
            await ShowAsync(scene, scene.Page.Locator("#Options_SearchText"), "The search term", 3200);
        });

        await scene.StepAsync("find-2", async () =>
        {
            await SearchAsync(scene, "#Options_SearchText", "b2b:false", navigates: true);
            await scene.PauseAsync(2600);
            await SearchAsync(scene, "#Options_SearchText", "b2b:true Fabrikam", navigates: true);
            await scene.PauseAsync(3000);
        });
    }

    private static async Task PriceListsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/b2b/price-lists");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("ul.list-group, table").First, "Prices by SKU and the percentage off", 3000);
            await SearchAsync(scene, "#search-box", "Whole", navigates: false);
            await scene.PauseAsync(1200);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.Page.Locator("#search-box").PressAsync("Enter");
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(RowButton(scene, "Wholesale", "Edit"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.ClickAsync(RowButton(scene, "Trade", "Delete"), pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes|Delete)\s*$") }).Last);
            await scene.PauseAsync(2600);
            await MenuPathAsync(scene, ["Commerce"], B2B);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Adventure Works", "Edit"));
            await scene.PauseAsync(900);
            await scene.ClickAsync(Tab(scene, "Business"), pauseAfter: 1000);
            await ShowAsync(scene, Field(scene, "Price list"), "The store's prices", 4000);
        });
    }

    private static async Task TrailAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("trail-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/orders");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "15 items").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*View\s*$") }).First);
            await scene.PauseAsync(1200);
            var asked = scene.Page.GetByText("asked Fabrikam Supply to approve the order").First;
            await asked.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, asked, "Who asked, and why", 3200);
            await ShowAsync(scene, scene.Page.GetByText("approved the order.").First, "Who approved it", 3200);
        });

        await scene.StepAsync("trail-2", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/orders");
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Placed\s*$") }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show").GetByText("Canceled", new() { Exact = true }).First, pauseAfter: 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a").Filter(new() { HasTextRegex = new Regex(@"^\s*View\s*$") }).First);
            await scene.PauseAsync(1000);
            var rejected = scene.Page.GetByText("rejected the order").First;
            await rejected.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, rejected, "Rejected: the order is canceled", 3200);
            await MenuPathAsync(scene, ["Commerce"], B2B);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Fabrikam Supply", "List Items"));
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("#account-orders-nav"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator("#account-orders").First, "Both orders", 3200);
        });
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports"], "/Admin/reports/designs");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Report" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 1200);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.GetByText("B2B accounts").First, pauseAfter: 1200);
            await ShowAsync(scene, modal.Locator(".modal-body").First, "The four data sets", 3600);
            await scene.ClickAsync(modal.Locator(".card").Filter(new() { HasTextString = "One row per account that buys" }).GetByRole(AriaRole.Button, new() { Name = "Add" }), pauseAfter: 2600);
            var columns = scene.Page.Locator("[data-shelf=columns]");

            foreach (var field in new[] { "Name", "Net days", "Credit limit" })
            {
                var item = scene.Page.Locator("li.report-designer-field").Filter(new() { HasTextRegex = new Regex($@"{Regex.Escape(field)}\s*$") }).First;
                await item.ScrollIntoViewIfNeededAsync();
                await scene.DragToAsync(item, columns);
                await scene.PauseAsync(900);
            }

            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 1200);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.GetByText("B2B accounts").First, pauseAfter: 1000);
            await ShowAsync(scene, modal.Locator(".card").Filter(new() { HasTextString = "One row per person who buys" }).First, "B2B buyers", 3200);
            await ShowAsync(scene, modal.Locator(".card").Filter(new() { HasTextString = "One row per price list accounts buy on" }).First, "Price lists", 2400);
            await ShowAsync(scene, modal.Locator(".card").Filter(new() { HasTextString = "One row per price a price list sets" }).First, "Price list entries", 3200);
            await scene.ClickAsync(modal.Locator(".btn-close").First, pauseAfter: 2200);
        });
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("move-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Accounts to staging" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Step\s*$") }).First, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Export all price lists" }).First, "Price Lists", 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='type=PriceListsDeploymentStep']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("All price lists").First.Locator("xpath=ancestor::*[self::tr or self::li or contains(@class,'card')][1]"), "The Price Lists step", 3000);
        });

        await scene.StepAsync("move-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Step\s*$") }).First, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "Export all accounts" }).First, "Accounts", 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='type=AccountsDeploymentStep']").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("fieldset").Filter(new() { HasTextString = "Also export the records" }).First, "Also export the records the accounts hold", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("move-3", async () =>
        {
            await MenuPathAsync(scene, ["Content"], "/Admin/export/contents");
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Export", Exact = true }).First, pauseAfter: 1200);
            await scene.SelectAsync(scene.Page.Locator("#contentTypeId"), "Contact", 1000);
            await ShowAsync(scene, Field(scene, "File type"), "File type", 1800);
            await ShowAsync(scene, Field(scene, "Export scope"), "Export scope", 2600);
            await MenuPathAsync(scene, ["Content"], "/Admin/content-transfer-entries");
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Contact\s*$") }).First);
            await scene.PauseAsync(900);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "The name of the account the record belongs to" }).First;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, row, "Account", 4200);
        });
    }
}
