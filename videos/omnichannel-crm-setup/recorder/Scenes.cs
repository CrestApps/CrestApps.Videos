using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Omnichannel CRM Setup" video, one method per "clip" of storyboard.json. They run on a Blank
/// site named Contoso that has no CRM yet: 03-recipe runs the starter recipe on camera and the later clips work on
/// what it made. admin is the only user.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-recipe", RecipeAsync),
        ("04-statuses", StatusesAsync),
        ("05-stages", StagesAsync),
        ("06-sources", SourcesAsync),
        ("07-types", TypesAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // The link of the left menu whose address holds the text, once its group is open.
    private static ILocator Nav(Scene scene, string hrefPart)
        => scene.Page.Locator($"#left-nav a[href*='{hrefPart}']").Filter(new() { Visible = true }).First;

    private static ILocator Group(Scene scene, string className) => scene.Page.Locator($"#left-nav button.{className}").First;

    // Opens the menu groups that hide the link, like a person would, and returns the link.
    private static async Task<ILocator> ReachAsync(Scene scene, string hrefPart, params string[] groups)
    {
        foreach (var group in groups)
        {
            if (await Nav(scene, hrefPart).CountAsync() == 0)
            {
                await scene.ClickAsync(Group(scene, group), pauseAfter: 700);
            }
        }

        return Nav(scene, hrefPart);
    }

    private static async Task RecipeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("recipe-1", async () =>
        {
            await ShowAsync(scene, Group(scene, "tools"), "Tools", 900);
            var recipes = await ReachAsync(scene, "/Admin/Recipes", "tools");
            await ShowAsync(scene, recipes, "Tools > Recipes", 1500);
            await scene.ClickAndWaitForNavigationAsync(recipes);
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("input[type=search], input[name$='Search'], #search-box").First, "CRM", delay: 90);
            await scene.PauseAsync(900);
            var card = scene.Page.Locator("a[id^='btn-run-']:visible").First.Locator("xpath=ancestor::*[contains(@class,'list-group-item') or contains(@class,'card')][1]");
            await ShowAsync(scene, card, "Omnichannel CRM starter", 4500);
        });

        await scene.StepAsync("recipe-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[id^='btn-run-']:visible").First, pauseAfter: 1400);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextString = "Yes" }).First, pauseAfter: 500);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Task.Delay(12000);
            });
        });

        await scene.StepAsync("recipe-3", async () =>
        {
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Group(scene, "interaction-center"), pauseAfter: 900);

            foreach (var (part, caption) in new[] { ("/ContentItems/Lead", "Leads"), ("/ContentItems/Account", "Accounts"), ("/ContentItems/SalesOpportunity", "Opportunities") })
            {
                await ShowAsync(scene, Nav(scene, part), caption, 1300);
            }

            await scene.ClickAsync(Group(scene, "interaction-center-management"), pauseAfter: 900);

            foreach (var (part, caption) in new[] { ("/omnichannel/lead-statuses", "Lead Statuses"), ("/ContentItems/LeadSource", "Lead Sources"), ("/omnichannel/opportunity-stages", "Opportunity Stages") })
            {
                await ShowAsync(scene, Nav(scene, part), caption, 1300);
            }

            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task StatusesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/omnichannel/cadences");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        var row = (string name) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*" + System.Text.RegularExpressions.Regex.Escape(name)) }).First;

        await scene.StepAsync("statuses-1", async () =>
        {
            var link = Nav(scene, "/omnichannel/lead-statuses");
            await ShowAsync(scene, link, "Interaction Center > Management > Lead Statuses", 1800);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await ShowAsync(scene, row("Open - Not Contacted"), "Open, and the default", 2600);
            await ShowAsync(scene, row("Working - Contacted").Locator(".badge").First, "Contacted", 1800);
            await ShowAsync(scene, row("Closed - Not Converted").Locator(".badge").First, "Closed", 1800);
            await ShowAsync(scene, row("Converted").Locator(".badge").Last, "Converted", 1800);
        });

        await scene.StepAsync("statuses-2", async () =>
        {
            await ShowAsync(scene, row("Nurturing"), "Open: still worked and loaded", 4200);
            await ShowAsync(scene, row("Closed - Not Converted"), "Closed: finished, not converted", 4200);
            await ShowAsync(scene, row("Converted"), "Converted: the lead became a contact", 4200);
        });

        await scene.StepAsync("statuses-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Lead Status"));
            await scene.Page.WaitForSelectorAsync("#LeadStatus_Name", new() { Timeout = 30000 });
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#LeadStatus_Name"), "Callback requested", delay: 45);
            await scene.TypeAsync(scene.Page.Locator("#LeadStatus_Description"), "The lead asked to be called back.", delay: 18);
            await scene.ClickAsync(scene.Page.Locator("#LeadStatus_Order"), pauseAfter: 200);
            await scene.Page.Locator("#LeadStatus_Order").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#LeadStatus_Order"), "25");
            await ShowAsync(scene, Field(scene, "Type"), "Type", 2000);
            await ShowAsync(scene, scene.Page.Locator("#LeadStatus_IsDefault").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"), "A new lead starts in this status", 3200);
        });

        await scene.StepAsync("statuses-4", async () =>
        {
            var box = scene.Page.Locator("#LeadStatus_IsContacted").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]");
            await ScrollToAsync(scene, scene.Page.Locator("#LeadStatus_IsContacted"), 300);
            await ShowAsync(scene, box, "A lead moves here once it is contacted", 4500);
            await scene.SelectAsync(scene.Page.Locator("#LeadStatus_Kind"), "Closed", 1700);
            await scene.SelectAsync(scene.Page.Locator("#LeadStatus_Kind"), "Open", 1500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("statuses-5", async () =>
        {
            await scene.Page.WaitForSelectorAsync(".list-group-item", new() { Timeout = 30000 });
            var badge = row("Working - Contacted").Locator(".badge").First;
            await scene.HighlightAsync(badge, "Contacted");
            await scene.MoveToAsync(badge);
            await scene.PauseAsync(3800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, row("Callback requested"), "The new status", 2200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task StagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/omnichannel/cadences");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        var row = (string name) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^\\s*" + System.Text.RegularExpressions.Regex.Escape(name)) }).First;

        await scene.StepAsync("stages-1", async () =>
        {
            var link = Nav(scene, "/omnichannel/opportunity-stages");
            await ShowAsync(scene, link, "Interaction Center > Management > Opportunity Stages", 1800);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await ShowAsync(scene, row("Prospecting"), "Name, order and probability", 2600);
            await ShowAsync(scene, row("Closed Won"), "Probability 100", 2200);
        });

        await scene.StepAsync("stages-2", async () =>
        {
            await ShowAsync(scene, row("Closed Won").Locator(".badge").First, "Closed", 2200);
            await ShowAsync(scene, row("Closed Won").Locator(".badge").Last, "Won", 2200);
            await ShowAsync(scene, row("Closed Lost"), "Closed, not won", 3000);
        });

        await scene.StepAsync("stages-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Opportunity Stage"));
            await scene.Page.WaitForSelectorAsync("#OpportunityStage_Name", new() { Timeout = 30000 });
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#OpportunityStage_Name"), "Verbal agreement", delay: 45);
            await scene.ClickAsync(scene.Page.Locator("#OpportunityStage_Order"), pauseAfter: 200);
            await scene.Page.Locator("#OpportunityStage_Order").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#OpportunityStage_Order"), "45");
            await scene.ClickAsync(scene.Page.Locator("#OpportunityStage_Probability"), pauseAfter: 200);
            await scene.Page.Locator("#OpportunityStage_Probability").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#OpportunityStage_Probability"), "90");
            await ShowAsync(scene, Field(scene, "Probability"), "Probability", 2000);
            await ScrollToAsync(scene, scene.Page.Locator("#OpportunityStage_IsWon"), 300);
            await ShowAsync(scene, scene.Page.Locator("#OpportunityStage_IsClosed").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"), "Closed: leave clear", 1800);
            await ShowAsync(scene, scene.Page.Locator("#OpportunityStage_IsWon").Locator("xpath=ancestor::div[contains(@class,'form-check') or contains(@class,'mb-3')][1]"), "Won: leave clear", 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2000);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task SourcesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/omnichannel/cadences");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sources-1", async () =>
        {
            var link = Nav(scene, "/ContentItems/LeadSource");
            await ShowAsync(scene, link, "Interaction Center > Management > Lead Sources", 1800);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Trade show" }).Last, "Trade show", 2600);
            await ShowAsync(scene, scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Web form" }).Last, "Web form", 2200);
        });

        await scene.StepAsync("sources-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "New Lead Source"));
            await scene.Page.WaitForSelectorAsync("#TitlePart_Title", new() { Timeout = 30000 });
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Partner event", delay: 50);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[name='submit.Publish']").First, pauseAfter: 100);
            await scene.PauseAsync(3500);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task TypesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("types-1", async () =>
        {
            var link = await ReachAsync(scene, "/Admin/ContentTypes/List", "design", "oc-navigation-admin-design-content_definition");
            await ShowAsync(scene, link, "Design > Content Definition > Content Types", 1800);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("input[type=search], input[name$='Search'], #search-box, input[placeholder*='Search']").First, "Lead", delay: 90);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Lead']").Filter(new() { Visible = true }).Last);
            await ScrollToAsync(scene, scene.Page.Locator("a[href$='/Admin/ContentTypes/Lead/ContentParts/LeadPart/Edit']").First, 340);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Lead/ContentParts/LeadPart/Edit']").First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("types-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Converts into"), "Converts into", 2600);
            await ShowAsync(scene, Field(scene, "Opportunity type"), "Opportunity type", 3200);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("types-3", async () =>
        {
            await scene.NavigateAsync("/Admin/ContentTypes/List");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/SalesOpportunity']").Filter(new() { Visible = true }).Last);
            await ScrollToAsync(scene, scene.Page.Locator("a[href$='/Admin/ContentTypes/SalesOpportunity/ContentParts/OpportunityPart/Edit']").First, 340);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/SalesOpportunity/ContentParts/OpportunityPart/Edit']").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("input[name$='StageIds']").First.Locator("xpath=ancestor::div[count(.//input[contains(@name,'StageIds')])>=6][1]"), "Stages", 3500);
            await ShowAsync(scene, scene.Page.Locator(".hint").Filter(new() { HasTextString = "pipeline order" }).First, "Leave every stage cleared to use them all", 3800);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Cancel"));
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ScrollToAsync(Scene scene, ILocator target, double top)
    {
        await scene.Page.EvaluateAsync("() => document.activeElement && document.activeElement.blur()");
        var y = await target.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await scene.ScrollAsync(0, y - top);
        await scene.PauseAsync(500);
    }
}
