using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Accounts video, one method per "clip" of storyboard.json. The users, staff, accounts, contacts,
/// opportunities, lead, notes, order, invoice and the empty deployment plan are seeded outside the capture; see
/// README.md. The clips change the site and must run in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-find", FindAsync),
        ("04-contact", ContactAsync),
        ("05-page", PageAsync),
        ("06-members", MembersAsync),
        ("07-locations", LocationsAsync),
        ("08-move", MoveAsync),
    ];

    private const string Accounts = "/Admin/Contents/ContentItems/Account";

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

    private static ILocator CardWith(Scene scene, string text)
        => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static ILocator SectionButton(Scene scene, string section) => scene.Page.Locator($"#account-{section}-nav");

    // A section of the account's page, by the id of its side button.
    private static async Task OpenSectionAsync(Scene scene, string section, int pauseAfter = 900)
    {
        await scene.ClickAsync(SectionButton(scene, section), pauseAfter: pauseAfter);
    }

    // Off the camera: opens the page of an account from the list, as List Items does.
    private static async Task OpenAccountOffCameraAsync(Scene scene, string name, string tail = "")
    {
        await scene.Page.GotoAsync(BaseUrl + Accounts);
        await RowButton(scene, name, "List Items").ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Display", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (tail.Length > 0)
        {
            await scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit Account\s*$") }).First.ClickAsync();
            await scene.Page.WaitForURLAsync(url => url.Contains("/Edit", StringComparison.OrdinalIgnoreCase));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    // A bootstrap-select picker with a live search: open it, type what to look for, pick the entry.
    private static async Task PickAsync(Scene scene, string selectId, string search, string option, bool close = false)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']"), pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 800);

        if (close)
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
        }
    }

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("find-1", async () =>
        {
            await MenuPathAsync(scene, ["Interaction Center"], Accounts);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("ul.list-group").First, "The accounts", 2600);
            await scene.TypeAsync(scene.Page.Locator("#Options_SearchText"), "Fabrikam", delay: 110);
            await scene.PauseAsync(500);
            await scene.WaitForNavigationAsync(() => scene.Page.Locator("#Options_SearchText").PressAsync("Enter"));
            await scene.PauseAsync(2500);
        });

        // Off the camera: the full list again.
        await scene.OffCameraAsync(() => scene.NavigateAsync(Accounts), 500);

        await scene.StepAsync("find-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Account" }).First);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(scene.Page.Locator("#TitlePart_Title"), "Title");
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Wingtip Toys", delay: 100);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("find-3", async () =>
        {
            if (!scene.Page.Url.EndsWith("/Account", StringComparison.OrdinalIgnoreCase) && !scene.Page.Url.Contains("/Account?", StringComparison.OrdinalIgnoreCase))
            {
                await MenuPathAsync(scene, ["Interaction Center"], Accounts);
            }

            await scene.PauseAsync(900);
            var row = RowOf(scene, "Wingtip Toys");
            await scene.MoveToAsync(RowButton(scene, "Wingtip Toys", "Edit"));
            await ShowAsync(scene, RowButton(scene, "Wingtip Toys", "Edit"), "Edit opens its editor", 2400);
            await scene.MoveToAsync(RowButton(scene, "Wingtip Toys", "List Items"));
            await ShowAsync(scene, RowButton(scene, "Wingtip Toys", "List Items"), "List Items opens its page", 2600);
        });
    }

    private static async Task ContactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("contact-1", async () =>
        {
            await MenuPathAsync(scene, ["Interaction Center"], "/Admin/Contents/ContentItems/Contact");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Priya Patel", "Edit"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("contact-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("button[data-id='AccountPicker_AccountContentItemId-selector']"), "Account");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await PickAsync(scene, "AccountPicker_AccountContentItemId-selector", "Fab", "Fabrikam Supply");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("contact-3", async () =>
        {
            await MenuPathAsync(scene, ["Interaction Center"], "/Admin/Contents/ContentItems/Contact");
            await scene.PauseAsync(1000);
            var badge = RowOf(scene, "Priya Patel").GetByText("Fabrikam Supply").First;
            await ShowAsync(scene, badge, "Her account", 3500);
        });
    }

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("page-1", async () =>
        {
            await MenuPathAsync(scene, ["Interaction Center"], Accounts);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Fabrikam Supply", "List Items"));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, SectionButton(scene, "overview").Locator("xpath=ancestor::*[1]"), "The sections", 2600);
            await ShowAsync(scene, CardWith(scene, "Members"), "Members", 2200);
            await ShowAsync(scene, CardWith(scene, "Head office"), "Locations", 2200);
            await ShowAsync(scene, CardWith(scene, "Account team"), "Account team", 2400);
        });

        await scene.StepAsync("page-2", async () =>
        {
            await OpenSectionAsync(scene, "contacts", 1400);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Contact" }).First, "New Contact", 2200);
            await OpenSectionAsync(scene, "opportunities", 1400);
            await ShowAsync(scene, scene.Page.Locator("#account-opportunities").First, "Open ones first", 3200);
        });

        await scene.StepAsync("page-3", async () =>
        {
            await OpenSectionAsync(scene, "leads", 1800);
            await OpenSectionAsync(scene, "activities", 1800);
            await OpenSectionAsync(scene, "notes", 1000);
            await ShowAsync(scene, scene.Page.Locator("textarea[name=body]").First, "Write a note", 2000);
            await ShowAsync(scene, scene.Page.Locator("#account-notes").First, "The account's timeline", 2400);
        });

        await scene.StepAsync("page-4", async () =>
        {
            await OpenSectionAsync(scene, "orders", 2200);
            await OpenSectionAsync(scene, "business", 1000);
            await ShowAsync(scene, scene.Page.Locator("#account-business").First, "Terms and what it owes", 3200);
            await OpenSectionAsync(scene, "invoices", 1000);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Invoice" }).First, "New Invoice", 1800);
            await ShowAsync(scene, scene.Page.Locator("#account-invoices table").First, "Invoices billed to the account", 2600);
        });

        await scene.StepAsync("page-5", async () =>
        {
            await OpenSectionAsync(scene, "records", 1500);
            await scene.HoldAsync(1.5);
        });

        await scene.StepAsync("page-6", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "List Activities" }).First, "List Activities", 1600);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit Account" }).First, "Edit Account", 1600);
            var newMenu = scene.Page.GetByRole(AriaRole.Button, new() { Name = "New", Exact = true }).First;
            await scene.ClickAsync(newMenu, pauseAfter: 1800);
            await scene.ClickAsync(newMenu, pauseAfter: 600);
            await OpenSectionAsync(scene, "contacts", 2500);
        });
    }

    private static async Task MembersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenAccountOffCameraAsync(scene, "Fabrikam Supply");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mem-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Edit Account" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(Tab(scene, "Members"), pauseAfter: 1500);
        });

        await scene.StepAsync("mem-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AccountMembersPart_Members_1__User"), "priya.patel@example.com", delay: 80);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("#AccountMembersPart_Members_1__Role"), pauseAfter: 1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await ShowAsync(scene, scene.Page.Locator("#AccountMembersPart_Members_0__Role"), "Admin", 3200);
        });

        await scene.StepAsync("mem-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Tab(scene, "Members"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { NameRegex = new Regex(@"^\s*Contact\s*$") }).First, "Linked to the contact", 3000);
        });

        await scene.StepAsync("dom-1", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Content"), pauseAfter: 900);
            var box = scene.Page.Locator("#AccountEmailDomainsPart_Domains");
            await box.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(Field(scene, "E-mail domains"), "E-mail domains");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(box, "fabrikam.example.com", delay: 90);
            await scene.PauseAsync(1500);
            // The next clip starts on a fresh page, so the domain is saved here.
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(800);
        });
    }

    private static async Task LocationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenAccountOffCameraAsync(scene, "Fabrikam Supply", "edit");
        await scene.StartCaptureAsync();

        await scene.StepAsync("loc-1", async () =>
        {
            await scene.PauseAsync(600);
            await scene.ClickAsync(Tab(scene, "Locations"), pauseAfter: 1500);
            await scene.TypeAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Name"), "Warehouse", delay: 100);
            await scene.PauseAsync(600);
            await scene.SelectAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Address_Country"), "United States", 1800);
        });

        await scene.StepAsync("loc-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Address_AddressLine1"), "120 Harbor Road", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Address_City"), "Sparks", delay: 70);
            await scene.SelectAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Address_Region"), "Nevada", 700);
            await scene.TypeAsync(scene.Page.Locator("#AccountLocationsPart_Locations_1__Address_PostalCode"), "89431", delay: 90);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("label[for='AccountLocationsPart_Locations_0__IsBilling']"), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.GetByText("Invoices and other billing documents").First, "Billing location", 3200);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1000);
            await scene.ClickAsync(Tab(scene, "Locations"), pauseAfter: 2200);
        });

        await scene.StepAsync("team-1", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Content"), pauseAfter: 900);
            await scene.HighlightAsync(CardWith(scene, "Account team"), "Account team");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Field(scene, "Owner"), "Owner", 2000);
            await ShowAsync(scene, Field(scene, "Team"), "Team", 2000);
        });

        await scene.StepAsync("team-2", async () =>
        {
            await PickAsync(scene, "staff-picker-AccountTeamPart-OwnerStaffId", "Mar", "marcus.hill");
            await PickAsync(scene, "staff-picker-AccountTeamPart-TeamStaffIds", "Ave", "avery.stone", close: true);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "List Items" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, CardWith(scene, "Account team"), "The account team", 3200);
        });
    }

    private static async Task MoveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await MenuPathAsync(scene, ["Content"], "/Admin/content-transfer-entries");
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Import", Exact = true }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Contact\s*$") }).First);
            await scene.PauseAsync(1000);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "The name of the account the record belongs to" }).First;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, row, "Account", 4200);
        });

        await scene.StepAsync("move-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Accounts to staging" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add Step\s*$") }).First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='type=AccountsDeploymentStep']").First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("fieldset").Filter(new() { HasTextString = "Also export the records" }).First, "Also export the records the accounts hold", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Create" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("All accounts").First.Locator("xpath=ancestor::*[self::tr or self::li or contains(@class,'card')][1]"), "The step", 2400);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Execute\s*$") }).First, "Execute", 2400);
        });

        await scene.StepAsync("del-1", async () =>
        {
            await MenuPathAsync(scene, ["Interaction Center"], Accounts);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(RowButton(scene, "Tailspin Toys", "Actions"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Delete\s*$") }).First, pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Ok\s*$") }).First);
            await scene.PauseAsync(1800);
            await MenuPathAsync(scene, ["Interaction Center"], "/Admin/Contents/ContentItems/Contact");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "Sam Rivera"), "No account", 3200);
        });
    }
}
