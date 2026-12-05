using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "NLWeb" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-ai", AiAsync),
        ("05-mcp", McpAsync),
        ("06-who", WhoAsync),
        ("07-deploy", DeployAsync),
    ];

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Legend(Scene scene, string text)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = text }).First;

    private static ILocator Box(Scene scene, string id) => scene.Page.Locator($"[id='{id}']");

    // The row of a settings checkbox: its box, label and hint.
    private static ILocator Setting(Scene scene, string id)
        => Box(scene, id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("NLWeb");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("[id='btn-disable-CrestApps_OrchardCore_NLWeb']") }).First, "NLWeb is on", 1500);
            await scene.ClickAsync(NavButton(scene, "Settings"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-settings-search").First, pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/nlweb"));
            await ShowAsync(scene, Legend(scene, "Search"), "The Search card", 1400);
            await ShowAsync(scene, scene.Page.GetByText("NLWeb lets people and AI agents ask the site questions").First, "Where the site answers", 2200);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await scene.ClickAsync(Box(scene, "ISite_NLWebSettings_IndexProfileNames_content"), pauseAfter: 600);
            await ShowAsync(scene, scene.Page.GetByText("The indexes questions are answered from.").First, "Search indexes", 1800);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ScrollAsync(scene, 0, 200);
            await scene.ClickAsync(Box(scene, "ISite_NLWebSettings_ContentTypes_Article"), pauseAfter: 600);
            await scene.ClickAsync(Box(scene, "ISite_NLWebSettings_ContentTypes_Event"), pauseAfter: 700);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var field = Box(scene, "ISite_NLWebSettings_MaxResults");
            await ScrollToAsync(field, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, field.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), "Number of results", 2200);
        });

        await scene.StepAsync("set-5", async () =>
        {
            var mode = Box(scene, "ISite_NLWebSettings_DefaultMode");
            await OpenListAsync(scene, mode, 3, 3200);
            await CloseListAsync(scene, mode);
        });

        await scene.StepAsync("set-6", async () =>
        {
            await ScrollToAsync(Legend(scene, "Protocol"), "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Legend(scene, "Protocol"), "The Protocol card", 1200);
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_AllowCrossOrigin"), "Allow calls from other sites", 2800);
        });

        await scene.StepAsync("set-7", async () =>
        {
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_AllowLegacyRequests"), "Accept the original protocol", 2200);
            await ScrollAsync(scene, 0, 1500);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await ScrollAsync(scene, 0, -300);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task AiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Settings/nlweb");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await ScrollToAsync(Legend(scene, "Artificial Intelligence"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("An AI model can improve the answers.").First, "An AI model can improve the answers", 1800);
            var list = Box(scene, "ISite_NLWebSettings_DeploymentName");
            await OpenListAsync(scene, list, 5, 2800);
            await CloseListAsync(scene, list);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_RewriteQueries"), "Understand follow-up questions", 2600);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_RankResults"), "Rank the results", 1800);
            await scene.ClickAsync(Box(scene, "ISite_NLWebSettings_RankResults"), pauseAfter: 1000);
        });

        await scene.StepAsync("ai-4", async () =>
        {
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_AllowSummarize"), "Allow summaries", 2000);
            await ShowAsync(scene, Setting(scene, "ISite_NLWebSettings_AllowGenerate"), "Allow answers", 2000);
            await ScrollAsync(scene, 0, 1500);
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("ai-5", async () =>
        {
            await ScrollToAsync(Legend(scene, "Data Source"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Legend(scene, "Data Source"), "The Data Source card", 1600);
            var list = Box(scene, "ISite_NLWebSettings_DataSourceId");
            await OpenListAsync(scene, list, 2, 1800);
            await CloseListAsync(scene, list);
            await ShowAsync(scene, scene.Page.GetByText("An AI data source of content items whose vector index is also searched").First, "AI data source", 2600);
        });
    }

    private static async Task OpenCapabilitiesAsync(Scene scene)
    {
        var tab = scene.Page.Locator("a[href='#tab-capabilities']").First;
        await scene.ClickAsync(tab, pauseAfter: 300);

        if (!await scene.Page.Locator("#tab-capabilities").IsVisibleAsync())
        {
            await tab.ClickAsync();
        }

        await scene.PauseAsync(600);
    }

    private static async Task McpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("Orchard Core AI Agent");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mcp-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("[id='btn-disable-CrestApps_OrchardCore_AI_Agent']") }).First, "Orchard Core AI Agent is on", 1500);
            await scene.ClickAsync(NavButton(scene, "Settings"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Settings/ai-settings"));
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, document.body.scrollHeight)");
            await ScrollToAsync(Legend(scene, "Exposed Tools"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Legend(scene, "Exposed Tools"), "The Exposed Tools card", 1500);
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Search tools...']").Filter(new() { Visible = true }).First, "ask", delay: 120);
            await scene.PauseAsync(600);
            await scene.ClickAsync(Box(scene, "ISite_McpServerSettings_SelectedToolNames_Content-Management_0"), pauseAfter: 700);
            await ScrollAsync(scene, 0, 3000);
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("mcp-2", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/profiles"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn[href*='/Admin/ai/profile/edit/']").First);
            await OpenCapabilitiesAsync(scene);
            var search = scene.Page.Locator("input[placeholder='Search tools...']").Filter(new() { Visible = true }).First;
            await ScrollToAsync(search, "center");
            await scene.PauseAsync(700);
            await scene.TypeAsync(search, "ask", delay: 120);
            await scene.PauseAsync(600);
            await ShowAsync(scene, Box(scene, "AIProfile_SelectedToolNames_Content-Management_0").Locator("xpath=ancestor::div[1]"), "Ask the Site (NLWeb)", 1800);
            await scene.ClickAsync(Box(scene, "AIProfile_SelectedToolNames_Content-Management_0"), pauseAfter: 700);
            await ScrollAsync(scene, 0, 3000);
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
        });

        await scene.StepAsync("mcp-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle.actions").First, pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextString = "New Chat" }).First);
            await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), "Which plans include phone support?", delay: 55);
            await scene.PauseAsync(400);
            await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 1500);
            await scene.OffCameraAsync(async () =>
            {
                var body = scene.Page.Locator("body");
                var last = "";
                var stable = 0;

                for (var i = 0; i < 90 && stable < 3; i++)
                {
                    await Task.Delay(1500);
                    var text = await body.InnerTextAsync();
                    stable = text.Contains("Premium") && text == last ? stable + 1 : 0;
                    last = text;
                }

                if (stable < 3)
                {
                    await scene.Page.ScreenshotAsync(new() { Path = Path.Combine(Root, "debug.png") });
                    throw new InvalidOperationException("The assistant did not answer from the plans: " + last[^Math.Min(600, last.Length)..]);
                }
            });
        });

        await scene.StepAsync("mcp-4", async () =>
        {
            await scene.PauseAsync(3500);
        });
    }

    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await ShowAsync(scene, Row(scene, "Anonymous"), "Anonymous", 2200);
            await ShowAsync(scene, Row(scene, "Authenticated"), "Authenticated", 2200);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/Roles/Edit/Anonymous']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "NLWeb", delay: 110);
            var row = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.QueryNLWeb']") }).First;
            await ShowAsync(scene, row, "Ask the site questions with NLWeb", 2600);
            await scene.NavigateAsync("/Admin/Roles/Index");
            await ShowAsync(scene, Row(scene, "Authenticated"), "Authenticated", 1800);
        });

        await scene.StepAsync("who-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/Roles/Edit/Editor']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "NLWeb", delay: 110);
            var row = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.ManageNLWebSettings']") }).First;
            await ShowAsync(scene, row, "Manage the NLWeb settings", 2600);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.QueryNLWeb']") }).First, "Ask the site questions with NLWeb", 1800);
        });

        await scene.StepAsync("who-4", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Tools"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Features"));
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Rate Limits", delay: 90);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("[id='btn-enable-OrchardCore_RateLimits']"));
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Rate Limits", delay: 90);
            await scene.PauseAsync(2000);
        });
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Tools"), pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-tools-deployments").First, pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/DeploymentPlan/Index"));
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Copy site settings"));
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box"), "NLWeb", delay: 90);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a").Filter(new() { HasTextString = "Add", Visible = true }).First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("What the NLWeb endpoint searches and returns").First, "What the step carries", 2600);
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextString = "Execute", Visible = true }).First, "Execute", 2200);
        });
    }
}
