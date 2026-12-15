using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // ----- Helpers -----

    private static ILocator Menu(Scene scene, string href) => scene.Page.Locator($"#left-nav a[href$='{href}']").First;

    private static ILocator ListRow(Scene scene, string text) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button.save, button[type=submit]").Filter(new() { HasTextRegex = new("^\\s*Save\\s*$") }).First;

    private static ILocator LinkNamed(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).First;

    private static ILocator Labeled(Scene scene, string label) => scene.Page.GetByLabel(label).First;

    private static ILocator ButtonNamed(Scene scene, string name) => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    // The form of the customer's own editor (the cards General, Business and Contact).
    private static ILocator EditorSave(Scene scene) => scene.Page.Locator("#FirstName").Locator("xpath=ancestor::form[1]").GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First;

    // ----- Clips -----

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("find-1", async () =>
        {
            await scene.HighlightAsync(Menu(scene, "/Admin/customers"), "Commerce > Customers");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);
            await scene.HighlightAsync(ListRow(scene, "Marcus Hill"), "Guest");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);
            await scene.HighlightAsync(ListRow(scene, "Contoso Supplies"), "Business");
            await scene.PauseAsync(2200);
        });

        await ClearAsync(scene);

        await scene.StepAsync("find-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Options_Search"), "jam", delay: 110);
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("find-3", async () =>
        {
            await scene.NavigateAsync("/Admin/customers");
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select button.dropdown-toggle").First, pauseAfter: 1500);

            foreach (var option in new[] { "With an account", "Guests", "Businesses", "Disabled", "All customers" })
            {
                await scene.Page.Locator(".bootstrap-select .dropdown-menu.show").GetByText(option, new() { Exact = true }).First.HoverAsync();
                await scene.PauseAsync(650);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".bootstrap-select .dropdown-menu.show").GetByText("Businesses", new() { Exact = true }).First);
            await scene.PauseAsync(1800);
        });
    }

    private static async Task EditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("edit-1", async () =>
        {
            await scene.HighlightAsync(LinkNamed(scene, "Add Customer"));
            await scene.PauseAsync(1500);
            await ClearAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Add Customer"));
        });

        await scene.StepAsync("edit-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#Kind"), "Kind");
            await scene.PauseAsync(1800);
            await ClearAsync(scene);
            await scene.SelectAsync(scene.Page.Locator("#Kind"), "Business", pauseAfter: 800);
            await scene.TypeAsync(scene.Page.Locator("#FirstName"), "Sam", delay: 70);
            await scene.TypeAsync(scene.Page.Locator("#LastName"), "Ortiz", delay: 70);
            await scene.HighlightAsync(scene.Page.Locator("#DisplayName"), "Display name");
            await scene.PauseAsync(1500);
        });

        await ClearAsync(scene);

        await scene.StepAsync("edit-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#CompanyName"), "Ortiz Outfitters", delay: 50);
            await scene.TypeAsync(scene.Page.Locator("#TaxId"), "GB123456789", delay: 50);
            await scene.ClickAsync(scene.Page.Locator("#IsTaxExempt"), pauseAfter: 500);
            await scene.TypeAsync(scene.Page.Locator("#TaxExemptionReason"), "Resale certificate 4471", delay: 40);
        });

        await scene.StepAsync("edit-4", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Email"), "sam@example.com", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#Phone"), "+1 555 0123", delay: 60);
            await scene.ClickAsync(scene.Page.Locator("#AcceptsMarketing"), pauseAfter: 500);
            await scene.HighlightAsync(scene.Page.GetByText("The customer agreed to news and offers.").First);
            await scene.PauseAsync(1500);
        });

        await ClearAsync(scene);

        await scene.StepAsync("edit-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditorSave(scene));
            await scene.PauseAsync(1000);
            await scene.HighlightAsync(scene.Page.Locator("#Status"), "Status");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);

            // A customer who has orders shows the Orders heading: Jamie Chen has one.
            await scene.NavigateAsync("/Admin/customers");
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Jamie Chen"));
            await scene.Page.GetByRole(AriaRole.Heading, new() { Name = "Orders" }).First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, 900);
            await scene.PauseAsync(2200);
        });
    }

    private static async Task AddressesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("addr-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Jamie Chen"));
            await scene.PauseAsync(500);
            await scene.Page.GetByText("Default billing").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.HighlightAsync(scene.Page.GetByText("Default billing").First, "Default billing");
            await scene.PauseAsync(2200);
            await ClearAsync(scene);
            await scene.NavigateAsync("/Admin/customers");
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Ortiz Outfitters"));
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Add Address"));
            await scene.HighlightAsync(scene.Page.Locator("#Address_Country"), "Country");
            await scene.PauseAsync(1500);
        });

        await ClearAsync(scene);

        await scene.StepAsync("addr-2", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#Address_Country"), "United Kingdom", pauseAfter: 300);
            await scene.Page.Locator("#Address_Country").DispatchEventAsync("change");
            await scene.PauseAsync(3000);
            await scene.SelectAsync(scene.Page.Locator("#Address_Country"), "United States", pauseAfter: 300);
            await scene.Page.Locator("#Address_Country").DispatchEventAsync("change");
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("addr-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Address_AddressLine1"), "200 Depot Road", delay: 25);
            await scene.TypeAsync(scene.Page.Locator("#Address_City"), "Columbus", delay: 25);
            await scene.SelectAsync(scene.Page.Locator("#Address_Region"), "Ohio", pauseAfter: 150);
            await scene.TypeAsync(scene.Page.Locator("#Address_PostalCode"), "43004", delay: 40);
            await scene.TypeAsync(scene.Page.Locator("#Label"), "Warehouse", delay: 30);
            await scene.ClickAsync(scene.Page.Locator("#IsDefaultShipping"), pauseAfter: 400);

            if (!await scene.Page.Locator("#IsDefaultShipping").IsCheckedAsync())
            {
                await scene.Page.Locator("#IsDefaultShipping").CheckAsync();
            }

            await scene.HighlightAsync(scene.Page.GetByText("Offered first for deliveries.").First);
            await scene.PauseAsync(1800);
            await ClearAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("addr-4", async () =>
        {
            await scene.Page.GetByText("Warehouse").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.HighlightAsync(scene.Page.Locator(".btn-danger, a.btn").Filter(new() { HasTextString = "Delete" }).First, "Delete");
            await scene.PauseAsync(2500);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Settings/customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.HighlightAsync(Menu(scene, "/Admin/Settings/customers"), "Settings > Commerce > Customers");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);
            await scene.HighlightAsync(Labeled(scene, "Billing address at checkout"), "Billing address at checkout");
            await scene.PauseAsync(3500);
            await ClearAsync(scene);
            await scene.HighlightAsync(Labeled(scene, "Erase inactive guests after"), "Erase inactive guests");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);
            await scene.HighlightAsync(Labeled(scene, "Anonymize guest orders after"), "Anonymize guest orders");
            await scene.PauseAsync(1500);
        });

        await ClearAsync(scene);

        await scene.StepAsync("set-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/address-suggestions"));
            await scene.HighlightAsync(Labeled(scene, "Google Places API key"), "Google Places API key");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task PrivacyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/customers");
        await scene.StartCaptureAsync();

        await scene.StepAsync("priv-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Avery Stone"));
            await scene.PauseAsync(500);
            var download = scene.Page.GetByText("Download Data", new() { Exact = true }).First;
            await download.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.HighlightAsync(download, "Download Data");
            await scene.PauseAsync(2200);
        });

        await ClearAsync(scene);

        await scene.StepAsync("priv-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Erase Personal Data", new() { Exact = true }).First, "Erase Personal Data");
            await scene.PauseAsync(2600);
        });

        await ClearAsync(scene);

        await scene.StepAsync("priv-3", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByText("Erase Personal Data", new() { Exact = true }).First, pauseAfter: 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#modalOkButton"));
            await scene.PauseAsync(600);
            await scene.HighlightAsync(scene.Page.GetByText("This customer's personal data was erased").First);
            await scene.PauseAsync(3500);
            await ClearAsync(scene);
            await scene.ScrollAsync(0, 1500);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task AccountAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var state = await BuyerStateAsync(browser, "jamie");
        await using var scene = await NewSceneAsync(browser, directory, durations, state);

        await scene.OpenAsync("/account/details");
        await scene.StartCaptureAsync();

        await scene.StepAsync("acct-1", async () =>
        {
            foreach (var (label, text) in new[] { ("I buy for", "I buy for"), ("First name", "First name"), ("Last name", "Last name"), ("Name we call you by", "Name we call you by"), ("Phone", "Phone"), ("Send me news and offers", "Send me news and offers") })
            {
                await scene.HighlightAsync(Labeled(scene, label), text);
                await scene.PauseAsync(1900);
                await ClearAsync(scene);
            }
        });

        await scene.StepAsync("acct-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(LinkNamed(scene, "Addresses"));
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("acct-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("nav a, .list-group a").Filter(new() { HasTextString = "Account details" }).First);
            await scene.PauseAsync(3500);
            await ClearAsync(scene);
        });
    }
}
