using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, h5, legend").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static async Task GoToFeedsAsync(Scene scene) => await GoToAsync(scene, "Agent Feeds", "Settings", "Commerce");

    // A native list in a headless browser draws no open list: the choices are shown by picking each in turn.
    private static async Task CycleAsync(Scene scene, string id, params string[] options)
    {
        var select = scene.Page.Locator("#" + id);
        await select.ScrollIntoViewIfNeededAsync();

        foreach (var option in options)
        {
            await scene.SelectAsync(select, option, 450);
        }
    }

    // Fills a field after a click, without typing it key by key, for a value the narration does not wait for.
    private static async Task FillAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator("#" + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 100);
        await field.FillAsync(value);
        await scene.PauseAsync(200);
    }

    private static async Task ProductsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("p-1", async () =>
        {
            await GoToAsync(scene, "Product Feeds", "Settings", "Commerce");
            await Heading(scene, "AI Agents").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, Field(scene, "ISite_ProductFeedSettings_ShowToAgentsByDefault"), 2500);
            await ShowAsync(scene, Field(scene, "ISite_ProductFeedSettings_AgentCheckoutByDefault"), 2500);
        });

        await scene.StepAsync("p-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems/Product");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Steel Water Bottle\\s*$") }).First);
            await Heading(scene, "Shopping feeds").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await CycleAsync(scene, "ProductFeedPart_ShowToAgents", "Yes", "No");
            await CycleAsync(scene, "ProductFeedPart_AgentCheckout", "Yes", "No", "The store's default");
            await CycleAsync(scene, "ProductFeedPart_ShowToAgents", "The store's default");
        });
    }

    private static async Task FeedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("f-1", async () =>
        {
            await GoToFeedsAsync(scene);
            await ShowAsync(scene, scene.Page.GetByText("JSON lines:").First.Locator("xpath=.."), 2500);
            await ShowAsync(scene, scene.Page.GetByText("CSV:").First.Locator("xpath=.."), 2500);
        });

        await scene.StepAsync("f-2", async () =>
        {
            var count = scene.Page.Locator("p, div, li").Filter(new() { HasTextString = "items are in the feed" }).Last;
            await ShowAsync(scene, count, 3500);
            await ShowAsync(scene, scene.Page.Locator("li, p").Filter(new() { HasTextString = "Gift Wrap (WRAP-400)" }).Last, 3500);
        });

        await scene.StepAsync("f-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ISite_AgentFeedSettings_TargetCountries"), "US, CA");
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_TargetCountries"), 2500);
        });
    }

    private static async Task SftpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/agent-feeds");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("s-1", async () =>
        {
            await Heading(scene, "Daily SFTP Push").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await TickAsync(scene, "ISite_AgentFeedSettings_SftpEnabled");
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpEnabled"), 2500);
        });

        await scene.StepAsync("s-2", async () =>
        {
            await FillAsync(scene, "ISite_AgentFeedSettings_SftpHost", "sftp.example.com");
            await FillAsync(scene, "ISite_AgentFeedSettings_SftpPort", "22");
            await FillAsync(scene, "ISite_AgentFeedSettings_SftpUsername", "contoso");
            await FillAsync(scene, "ISite_AgentFeedSettings_SftpPassword", "demo-password");
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpPrivateKey"), 600);
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpPrivateKeyPassphrase"), 600);
        });

        await scene.StepAsync("s-2b", async () =>
        {
            await SaveAsync(scene);
            await Heading(scene, "Daily SFTP Push").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpPassword"), 2000);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Remove the saved password" }).First, 2500);
        });

        await scene.StepAsync("s-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpHostKeyFingerprint"), 2000);
            await SetAsync(scene, scene.Page.Locator("#ISite_AgentFeedSettings_SftpRemoteFolder"), "/feeds");
            await CycleAsync(scene, "ISite_AgentFeedSettings_SftpFormat", "CSV, gzipped", "JSON lines, gzipped");
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpCurrency"), 2000);
        });

        await scene.StepAsync("s-4", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Not pushed yet.").First, 3500);
        });
    }

    private static async Task ApiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Settings/agent-feeds");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        const string api = "ISite_AgentFeedSettings_FeedApiTargets_0__";

        await scene.StepAsync("a-1", async () =>
        {
            await Heading(scene, "ACP Feed APIs").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#" + api + "Name"), "Northwind Assistant");
            await SetAsync(scene, scene.Page.Locator("#" + api + "BaseUrl"), "https://feeds.northwind-assistant.example.com/acp");
            await SetAsync(scene, scene.Page.Locator("#" + api + "BearerToken"), "demo-key-0000");
        });

        await scene.StepAsync("a-2", async () =>
        {
            await ShowAsync(scene, Field(scene, api + "FeedId"), 1500);
            await SetAsync(scene, scene.Page.Locator("#" + api + "TargetCountry"), "US");
            await ShowAsync(scene, Field(scene, api + "Currency"), 1200);
            await SaveAsync(scene);
            await Heading(scene, "ACP Feed APIs").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Field(scene, api + "Enabled"), 1800);
        });

        await scene.StepAsync("a-3", async () =>
        {
            await ShowAsync(scene, Card(scene, "ACP Feed APIs").Locator("p").First, 3000);
            await ShowAsync(scene, Card(scene, "ACP Feed APIs").Locator("p, small").Last, 2500);
        });
    }

    private static async Task AssistantAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        var storeTools = new[] { "Search store products", "Get store product", "Start store checkout", "Add to store cart", "Get store cart" };

        await scene.StepAsync("o-1", async () =>
        {
            await GoToAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.ClickAsync(scene.Page.Locator("a.btn, button").Filter(new() { HasTextString = "Add Profile" }).First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href$='/Admin/ai/profile/create']").First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 400);

            foreach (var tool in storeTools)
            {
                var item = scene.Page.Locator("#tab-capabilities .form-check, #tab-capabilities label").Filter(new() { HasTextString = tool }).First;
                await item.ScrollIntoViewIfNeededAsync();
                await item.Locator("input[type=checkbox]").First.CheckAsync();
                await scene.PauseAsync(300);
            }
        });

        await scene.StepAsync("o-2", async () =>
        {
            foreach (var tool in storeTools)
            {
                var item = scene.Page.Locator("#tab-capabilities .form-check, #tab-capabilities label").Filter(new() { HasTextString = tool }).First;
                await scene.MoveToAsync(item);
                await scene.PauseAsync(700);
            }
        });

        await scene.StepAsync("o-4", async () =>
        {
            var search = scene.Page.Locator("input[placeholder='Search agents...']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await SetAsync(scene, search, "shop");
            var agent = scene.Page.Locator("#agent_18");
            await ShowAsync(scene, agent.Locator("xpath=ancestor::*[contains(@class,'form-check') or self::label][1]"), 1500);

            foreach (var tool in storeTools)
            {
                var item = scene.Page.Locator("#tab-capabilities .form-check, #tab-capabilities label").Filter(new() { HasTextString = tool }).First;

                if (await item.IsVisibleAsync())
                {
                    await item.Locator("input[type=checkbox]").First.UncheckAsync();
                }
            }

            await agent.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(agent, pauseAfter: 1500);
        });

        await scene.StepAsync("o-3", async () =>
        {
            await GoToAsync(scene, "Artificial Intelligence", "Settings");
            await ShowAsync(scene, Field(scene, "ISite_WebMcpSettings_EnableStorefrontTools"), 2500);
            await TickAsync(scene, "ISite_WebMcpSettings_EnableStorefrontTools");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SetAsync(scene, scene.Page.Locator("input[type=search], #search-box").First, "Agent Product Feeds");
            await scene.PauseAsync(1500);
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href^='/Admin/Roles/Edit/Store']").First);
            await SetAsync(scene, scene.Page.Locator("#search-box"), "agent");
            await scene.PauseAsync(2500);
        });
    }
}
