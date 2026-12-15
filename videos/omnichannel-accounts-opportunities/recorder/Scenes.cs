using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Omnichannel Accounts and Opportunities video, one method per "clip" of storyboard.json.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5504";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    // The customers file made by make-data.py.
    public static string DataFolder { get; } = Environment.GetEnvironmentVariable("VIDEO_DATA") ?? Path.Combine(Root, "data");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("02-accounts", AccountsAsync),
        ("03-join", JoinAsync),
        ("04-find", FindAsync),
        ("05-opportunity", OpportunityAsync),
        ("06-delete", DeleteAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    /// <summary>
    /// Enables the provider features (not recorded).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            StorageStatePath = StatePath,
            ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height },
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);

        foreach (var feature in new[]
        {
            "CrestApps.OrchardCore.ContentTransfer",
        })
        {
            await page.GotoAsync(BaseUrl + "/Admin/Features");
            var enable = page.Locator($"a[href$=\"/{feature}/Enable\"]");

            if (await enable.CountAsync() > 0)
            {
                await page.RunAndWaitForNavigationAsync(() => enable.First.ClickAsync());
                Console.WriteLine($"Enabled {feature}");
            }
        }

        

        // The starter recipe turns the CRM on, adds the contact and opportunity types and lets an account list them.
        if (Environment.GetEnvironmentVariable("VIDEO_SKIP_RECIPE") != "1")
        {
            await RunRecipeAsync(page, "Omnichannel CRM starter");
        }

        await ImportCsvAsync(page, "Account", Path.Combine(DataFolder, "accounts.csv"));
        await Task.Delay(6000);
        await ImportCsvAsync(page, "Contact", Path.Combine(DataFolder, "account-contacts.csv"), "US");
        await Task.Delay(6000);
        await ImportCsvAsync(page, "SalesOpportunity", Path.Combine(DataFolder, "opportunities.csv"));
        await Task.Delay(6000);

        await context.CloseAsync();
    }

    // ----- Helpers -----

    // Runs a recipe of Tools > Recipes by its name (not recorded).
    private static async Task RunRecipeAsync(IPage page, string name)
    {
        await page.GotoAsync(BaseUrl + "/Admin/Recipes");
        var run = page.Locator($"xpath=//*[contains(normalize-space(text()),'{name}')]/ancestor::*[.//a[starts-with(@id,'btn-run-')]][1]//a[starts-with(@id,'btn-run-')]").First;
        await run.ClickAsync();
        await page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextString = "Yes" }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(12000);
        Console.WriteLine($"Ran the {name} recipe");
    }

    // Imports a CSV through Content > Import (not recorded).
    private static async Task ImportCsvAsync(IPage page, string contentType, string path, string leadCountry = null)
    {
        await page.GotoAsync(BaseUrl + $"/Admin/import/contents/{contentType}");
        await page.Locator("input[type=file]").SetInputFilesAsync(path);

        if (leadCountry is not null)
        {
            var country = page.Locator("select[id*='LeadCountry'], select[name*='LeadCountry'], select[name*='Country']").First;
            if (await country.CountAsync() > 0)
            {
                await country.SelectOptionAsync(leadCountry);
            }
        }

        await page.RunAndWaitForNavigationAsync(() => page.Locator("#upload-actions button").ClickAsync());
        Console.WriteLine($"Uploaded {Path.GetFileName(path)}");
    }

    // Runs a recipe through Configuration > Import/Export > JSON Import (not recorded).
    private static async Task ImportRecipeAsync(IPage page, string path)
    {
        await page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Import/Json");
        var status = await page.EvaluateAsync<int>(
            @"async (json) => {
                const form = document.querySelector('form[action*=""Import/Json""], form:has(textarea#Json)');
                const data = new URLSearchParams(new FormData(form));
                data.set('Json', json);
                const response = await fetch(form.action, { method: 'POST', body: data, redirect: 'manual' });
                return response.status;
            }",
            await File.ReadAllTextAsync(path));
        Console.WriteLine($"Imported {Path.GetFileName(path)} ({status})");
    }

    // Creates a user with one role through Access Control > Users, and saves the person's sign-in as state-<name>.json (not recorded).
    private static async Task CreateUserAsync(IBrowser browser, IPage page, string userName, string email, string role)
    {
        await page.GotoAsync(BaseUrl + "/Admin/Users/Create");
        await page.Locator("#User_UserName").FillAsync(userName);
        await page.Locator("#User_Email").FillAsync(email);
        await page.Locator("#User_Password").FillAsync(Password);
        await page.Locator("#User_PasswordConfirmation").FillAsync(Password);
        await page.EvaluateAsync(
            @"(role) => {
                const hidden = [...document.querySelectorAll(""input[type=hidden][name$='.Role']"")].find(input => input.value === role);
                const index = hidden.name.match(/Roles\[(\d+)\]/)[1];
                document.getElementById('User_Roles_' + index + '__IsSelected').click();
            }",
            role);
        await page.RunAndWaitForNavigationAsync(() => page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last.ClickAsync());
        Console.WriteLine($"Created {userName} ({role})");

        var context = await browser.NewContextAsync();
        var login = await context.NewPageAsync();
        await login.GotoAsync(BaseUrl + "/Login");
        await login.Locator("#LoginForm_UserName").FillAsync(userName);
        await login.Locator("#LoginForm_Password").FillAsync(Password);
        await login.Locator("#LoginForm_Password").PressAsync("Enter");
        await login.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = Path.Combine(Root, $"state-{userName}.json") });
        await context.CloseAsync();
    }

    private static ILocator Menu(Scene scene, string href) => scene.Page.Locator($"#left-nav a[href$='{href}']").First;

    private static ILocator Block(ILocator field) => field.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    private static ILocator Section(ILocator field) => field.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Limited(ILocator field) => field.Locator("xpath=ancestor::*[contains(@class,'ocat-limited-wrapper')][1]");

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static async Task TickAsync(Scene scene, string id, bool on)
    {
        var box = scene.Page.Locator("#" + id);

        if (await box.IsCheckedAsync() != on)
        {
            await scene.ClickAsync(box, pauseAfter: 400);
        }
    }

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasText = text }).First;

    private static ILocator Search(Scene scene) => scene.Page.Locator("input[type=search], #search-box, input[name$='Search']").First;

    // ----- Clips -----

    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption, int pause = 2400)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
        await ClearAsync(scene);
    }

    private static ILocator Section(Scene scene, string name) => scene.Page.Locator(".page-sections-nav button").Filter(new() { HasTextString = name }).First;

    private static ILocator AccountField(Scene scene) => scene.Page.Locator("#AccountPicker_AccountContentItemId-selector").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]");

    // Picks an account of the Account field: opens it, searches, and clicks the account.
    private static async Task PickAccountAsync(Scene scene, string search, string account)
    {
        await scene.ClickAsync(scene.Page.Locator("button[data-id='AccountPicker_AccountContentItemId-selector']"), pauseAfter: 900);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1200);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = account }).First, pauseAfter: 900);
    }

    private static async Task AccountsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        var accountPath = string.Empty;

        await scene.OpenAsync("/Admin/Contents/ContentItems/Contact");
        await scene.StartCaptureAsync();

        await scene.StepAsync("accounts-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Contents/ContentItems/Account"));
            await scene.HighlightAsync(Row(scene, "Summit Fitness Group"), "An account");
            await scene.PauseAsync(2200);
            await ClearAsync(scene);
            var listItems = Row(scene, "Summit Fitness Group").Locator("a.btn").Filter(new() { HasTextString = "List Items" }).First;
            await scene.HighlightAsync(listItems, "List Items");
            await scene.PauseAsync(1800);
            await ClearAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(listItems);
        });

        await scene.StepAsync("accounts-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".page-sections-nav").First, "The sections of the account");
            await scene.PauseAsync(2600);
            await ClearAsync(scene);
            await scene.ClickAsync(Section(scene, "Contacts"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByText("3 contacts").First, "Its people", 2600);
            await scene.ClickAsync(Section(scene, "Opportunities"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByText("Summit gym equipment").First, "Stage, amount and close date", 2800);
            await ShowAsync(scene, scene.Page.GetByText("Won", new() { Exact = true }).First, "Won", 2600);
        });

        await scene.StepAsync("accounts-3", async () =>
        {
            await scene.ClickAsync(Section(scene, "Leads"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByText("1 converted lead").First, "Converted leads", 3000);
            await scene.ClickAsync(Section(scene, "Activities"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByText("Scheduled", new() { Exact = true }).First, "Scheduled", 2200);
            await ShowAsync(scene, scene.Page.GetByText("Completed", new() { Exact = true }).First, "Completed", 2200);
            accountPath = new Uri(scene.Page.Url).PathAndQuery;
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "List Activities" }).First);
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("accounts-4", async () =>
        {
            await scene.NavigateAsync(accountPath);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Edit Account" }).First, "Edit Account", 2600);
            await ShowAsync(scene, Section(scene, "Notes"), "Notes", 1800);
            await ShowAsync(scene, Section(scene, "All records"), "All records", 2200);
        });
    }

    private static async Task JoinAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems/Contact");
        await scene.StartCaptureAsync();

        await scene.StepAsync("join-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Tomas Novak").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, AccountField(scene), "Account", 3200);
            await PickAccountAsync(scene, "River", "Riverbend Dental");
            await scene.HighlightAsync(AccountField(scene), "Riverbend Dental");
            await scene.PauseAsync(2200);
            await ClearAsync(scene);
            await scene.ScrollAsync(0, 900);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator("button[name='submit.Publish']").First, pauseAfter: 100));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("join-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems/SalesOpportunity?q=closed%3Afalse");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Riverbend dental chairs").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await ShowAsync(scene, AccountField(scene), "The same field", 3000);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Lead");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "New Lead" }).First);
            await scene.PauseAsync(3600);
        });
    }

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems/Contact");
        await scene.StartCaptureAsync();

        await scene.StepAsync("find-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Contents/ContentItems/SalesOpportunity?q=closed%3Afalse"));
            await scene.HighlightAsync(Row(scene, "Summit gym equipment"), "Account, stage, amount, probability, close date");
            await scene.PauseAsync(3600);
            await ClearAsync(scene);
        });

        await scene.StepAsync("find-2", async () =>
        {
            foreach (var term in new[] { "stage:Prospecting", "closed:true", "won:true", "closed:false" })
            {
                await Search(scene).FillAsync(string.Empty);
                await scene.TypeAsync(Search(scene), term, delay: 60);
                await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
                await scene.PauseAsync(1900);
            }
        });
    }

    private static async Task OpportunityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems/SalesOpportunity?q=closed%3Afalse");
        await scene.StartCaptureAsync();

        await scene.StepAsync("opportunity-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "New Sales Opportunity" }).First);
            await PickAccountAsync(scene, "Harbor", "Harbor Cafe Co");
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Harbor loyalty app", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#OpportunityPart_Amount_Value"), "12000", delay: 90);
            await scene.Page.Locator("#OpportunityPart_CloseDate_Value").FillAsync("2027-03-15");
            await scene.HighlightAsync(scene.Page.Locator("#OpportunityPart_CloseDate_Value"), "Close date");
            await scene.PauseAsync(1800);
            await ClearAsync(scene);
        });

        await scene.StepAsync("opportunity-2", async () =>
        {
            await scene.ScrollAsync(0, 300);
            await scene.ClickAsync(scene.Page.Locator("div.bootstrap-select:has(#OpportunityPart_PrimaryContact_ContentItemIds_Search) > button").First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, "Marcus", delay: 110);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Marcus Brooks" }).First, pauseAfter: 900);
            await scene.SelectAsync(scene.Page.Locator("#OpportunityPart_StageId"), "Qualification (20%)", pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("#OpportunityPart_Probability").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]"), "Probability (%)", 3600);
        });

        await scene.StepAsync("opportunity-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#OpportunityPart_Owner_UserIds_Search").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]"), "Optional", 2000);
            await ShowAsync(scene, scene.Page.Locator("#OpportunityPart_Source_ContentItemIds_Search").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]"), "Optional", 1800);
            await ShowAsync(scene, scene.Page.Locator("#OpportunityPart_CampaignId").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]"), "Optional", 1800);
            await scene.ScrollAsync(0, 700);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator("button[name='submit.Publish']").First, pauseAfter: 100));
            await ShowAsync(scene, Row(scene, "Harbor loyalty app"), "The new opportunity", 2400);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Account");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Harbor Cafe Co").Locator("a.btn").Filter(new() { HasTextString = "List Items" }).First);
            await scene.ClickAsync(Section(scene, "Opportunities"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.GetByText("Harbor loyalty app").First, "In the account too", 3000);
        });
    }

    private static async Task DeleteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems/Contact");
        await scene.StartCaptureAsync();

        await scene.StepAsync("delete-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Contents/ContentItems/Account"));
            await scene.ClickAsync(Row(scene, "Pinecrest Realty").Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1000);
            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Delete" }).First, "Delete");
            await scene.PauseAsync(1500);
            await ClearAsync(scene);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextString = "Ok" }).First);
            await scene.PauseAsync(2400);
        });

        await scene.StepAsync("delete-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Contact");
            await ShowAsync(scene, Row(scene, "Elena Rossi"), "Still a contact", 2400);
            await ShowAsync(scene, Row(scene, "Noah Fischer"), "Still a contact", 2000);
            await scene.NavigateAsync("/Admin/Contents/ContentItems/SalesOpportunity?q=closed%3Afalse");
            await ShowAsync(scene, Row(scene, "Pinecrest signage"), "Still an opportunity, without an account", 3200);
        });
    }
}
