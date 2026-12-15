using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static readonly string[] s_siteAgents = ["Content Agent", "Content Type Agent", "Site Structure Agent", "Media Agent", "SEO Agent", "Search Agent"];

    // The site's own pages are opened off camera and shown for a moment.
    private static async Task ShowSiteAsync(Scene scene, string path, int milliseconds)
    {
        await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + path));
        await scene.PauseAsync(milliseconds);
    }

    private static async Task EditAssistantAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
        await scene.PauseAsync(600);
        await ClickCutAsync(scene, ListRow(scene, "Admin Assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
        await TabAsync(scene, "Capabilities");
    }

    // ---- 03-agents --------------------------------------------------------------------------------------------

    private static async Task AgentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await EditAssistantAsync(scene);
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "agent", 80);
            await scene.PauseAsync(800);
            await ScrollByAsync(scene, 520, steps: 10);
            await scene.PauseAsync(1200);
            await ScrollByAsync(scene, 520, steps: 10);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            foreach (var agent in s_siteAgents)
            {
                var box = AgentBox(scene, agent).Locator("input[type=checkbox]");
                await box.ScrollIntoViewIfNeededAsync();

                if (!await box.IsCheckedAsync())
                {
                    await scene.ClickAsync(box, pauseAfter: 450);
                }
            }

            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search agents']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(600);
            var note = scene.Page.GetByText("tools are hidden").First;

            if (await note.CountAsync() > 0)
            {
                await ShowManyAsync(scene, 2800, note);
            }

            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-content -------------------------------------------------------------------------------------------

    private static async Task ContentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ct-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "ct-1", "Which articles are still drafts?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ct-2", async () =>
        {
            await AskAndWaitAsync(scene, "ct-2", "Write an article called Holiday hours: the Contoso Store closes at 15:00 on December 24 and is closed on December 25. Publish it.");
            await ReloadAsync(scene);
            await ShowManyAsync(scene, 2400, ListRow(scene, "Holiday hours"));
        });

        await scene.StepAsync("ct-3", async () =>
        {
            await AskAndWaitAsync(scene, "ct-3", "In the Opening hours article, add that we are open on Sundays from 10:00 to 16:00, and publish it.");
            await ClickCutAsync(scene, ListRow(scene, "Opening hours").Locator("a").First);
            await scene.PauseAsync(3200);
            await GoToCutAsync(scene, "Content Items", "Content");
        });

        await scene.StepAsync("ct-4", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    // ---- 05-types ---------------------------------------------------------------------------------------------

    private static async Task TypesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("typ-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "typ-1", "Add a Location text field and a Starts date and time field to the Event content type.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("typ-2", async () =>
        {
            await GoToCutAsync(scene, "Content Types", "Design", "Content Definition");
            await scene.PauseAsync(700);
            await ClickCutAsync(scene, ListRow(scene, "Event").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(900);
            var field = scene.Page.GetByText("Location").First;
            await field.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3200, scene.Page.GetByText("Location").First, scene.Page.GetByText("Starts").First);
        });
    }

    // ---- 06-structure -----------------------------------------------------------------------------------------

    private static async Task StructureAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("nav-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "nav-1", "Put Opening hours, Holiday hours and Returns policy in the Main Menu, in that order.");
            await GoToCutAsync(scene, "Menus", "Content");
            await scene.PauseAsync(700);
            await ClickCutAsync(scene, ListRow(scene, "Main Menu").Locator("a").First);
            await scene.PauseAsync(2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit][name='submit.Publish']").First);
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("nav-2", async () =>
        {
            await AskAndWaitAsync(scene, "nav-2", "Make the Spring Open House event the home page.");
            await ShowSiteAsync(scene, "/", 3800);
        });

        await scene.StepAsync("nav-3", async () =>
        {
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentItems"));
            await scene.PauseAsync(3200);
        });
    }

    // ---- 07-media ---------------------------------------------------------------------------------------------

    private static async Task MediaAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("med-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "med-1", "What is in the banners folder of the media library?");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("med-2", async () =>
        {
            await AskAndWaitAsync(scene, "med-2", "Rename banners/spring-banner.png to banners/open-house-banner.png.");
            await GoToCutAsync(scene, "Library", "Media");
            await scene.PauseAsync(900);
            var folder = scene.Page.Locator(".folder-name").Filter(new() { HasTextString = "banners" }).First;
            await scene.ClickAsync(folder, pauseAfter: 1200);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("med-3", async () =>
        {
            await AskAndWaitAsync(scene, "med-3", "Delete banners/logo-old.png.");
            await ReloadAsync(scene);
            var folder = scene.Page.Locator(".folder-name").Filter(new() { HasTextString = "banners" }).First;
            await scene.ClickAsync(folder, pauseAfter: 1200);
            await scene.PauseAsync(2400);
        });
    }

    // ---- 08-seo-search ----------------------------------------------------------------------------------------

    private static async Task SeoSearchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("seo-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(800);
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "seo-1", "Add a permanent redirect from /hours to /opening-hours.");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("seo-2", async () =>
        {
            await GoToCutAsync(scene, "URL Rewriting", "Tools");
            await scene.PauseAsync(3000);
            await ShowSiteAsync(scene, "/hours", 3000);
        });

        await scene.StepAsync("src-1", async () =>
        {
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/Contents/ContentItems"));
            await BlurToolResultsAsync(scene);
            await OpenWidgetAsync(scene, newChat: true);
            await AskAndWaitAsync(scene, "src-1", "Create a Lucene index named SiteSearch for the Article and Event content types.");
            await GoToCutAsync(scene, "Indexes", "Search");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("src-2", async () =>
        {
            await AskAndWaitAsync(scene, "src-2", "Search the SiteSearch index for returns.");
            await scene.PauseAsync(1800);
        });
    }

    // ---- 09-permissions ---------------------------------------------------------------------------------------

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Editor").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(600);
            await SearchPermissionsAsync(scene, "Access AI agent");
            await ShowManyAsync(scene, 1800, PermissionRow(scene, "Access AI agent - Content Agent"));
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Content Agent").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
            await scene.ClickAsync(PermissionRow(scene, "Access AI agent - Media Agent").Locator("input[type=checkbox]:not([disabled])").First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await scene.PauseAsync(3500);
        });
    }
}
