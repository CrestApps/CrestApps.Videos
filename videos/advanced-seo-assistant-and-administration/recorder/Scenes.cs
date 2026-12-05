using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Advanced SEO: assistant and administration" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-tools", ToolsAsync),
        ("04-ask", AskAsync),
        ("05-seo-part", SeoPartAsync),
        ("06-permissions", PermissionsAsync),
        ("07-deploy", DeployAsync),
    ];

    private const string SeoGroup = "Search-Engine-Optimization";

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // The row of a tool: its tick box with the title and description.
    private static ILocator Tool(Scene scene, int index)
        => scene.Page.Locator($"#AIProfile_SelectedToolNames_{SeoGroup}_{index}").Locator("xpath=ancestor::div[1]");

    private static ILocator ToolBox(Scene scene, int index) => scene.Page.Locator($"#AIProfile_SelectedToolNames_{SeoGroup}_{index}");

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("AI Agent");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tool-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group-item").Filter(new() { Has = scene.Page.Locator("[id='btn-disable-CrestApps_OrchardCore_AI_Agent']") }).First, "Orchard Core AI Agent is on", 1200);
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/profiles"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn[href*='/Admin/ai/profile/edit/']").First);
            await OpenCapabilitiesAsync(scene);
            await ScrollToAsync(scene.Page.Locator("h5", new() { HasTextString = "Search Engine Optimization" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("tool-2", async () =>
        {
            await ShowAsync(scene, Tool(scene, 4), "Get Schema.org Options", 1800);
            await scene.ClickAsync(ToolBox(scene, 4), pauseAfter: 500);
        });

        await scene.StepAsync("tool-3", async () =>
        {
            await ShowAsync(scene, Tool(scene, 0), "Configure Content Type Schema.org", 1800);
            await scene.ClickAsync(ToolBox(scene, 0), pauseAfter: 500);
            await ShowAsync(scene, Tool(scene, 1), "Configure Site Structured Data", 1800);
            await scene.ClickAsync(ToolBox(scene, 1), pauseAfter: 500);
        });

        await scene.StepAsync("tool-4", async () =>
        {
            await ShowAsync(scene, Tool(scene, 2), "Get Content Item Structured Data", 1800);
            await scene.ClickAsync(ToolBox(scene, 2), pauseAfter: 500);
        });

        await scene.StepAsync("tool-5", async () =>
        {
            var agents = scene.Page.Locator("input[placeholder='Search agents...']");
            await ScrollToAsync(agents, "center");
            await scene.PauseAsync(700);
            await scene.TypeAsync(agents, "SEO", delay: 90);
            var agent = scene.Page.Locator("input[name^='AIProfile.Agents'][type=checkbox]").Filter(new() { Visible = true }).First;
            await ShowAsync(scene, agent.Locator("xpath=ancestor::div[1]"), "SEO Agent", 1400);
            await scene.ClickAsync(agent, pauseAfter: 600);
            var note = scene.Page.GetByText("tools are hidden because an agent you ticked already has them.").First;
            await ScrollToAsync(note, "center");
            await ShowAsync(scene, note, "Its tools are hidden", 1400);
            await scene.ScrollAsync(0, 400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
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

    private static async Task AskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/profiles");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle.actions").First, pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextString = "New Chat" }).First);
            var prompt = scene.Page.Locator("#AIChatSession_UserPrompt");
            await scene.TypeAsync(prompt, "Set up the Article content type as a schema.org Article.", delay: 45);
            await scene.PauseAsync(400);
            await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 1500);
        });

        await scene.StepAsync("ask-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                var messages = scene.Page.Locator("body");
                var last = "";
                var stable = 0;

                for (var i = 0; i < 90 && stable < 3; i++)
                {
                    await Task.Delay(1500);
                    var text = await messages.InnerTextAsync();
                    stable = text.Contains("SEO Agent") && text == last ? stable + 1 : 0;
                    last = text;
                }

                if (stable >= 3)
                {
                    var response = await scene.Page.Context.APIRequest.GetAsync(BaseUrl + "/Admin/ContentTypes/Edit/Article");
                    stable = (await response.TextAsync()).Contains("SchemaOrgPart") ? stable : 0;
                }

                if (stable < 3)
                {
                    await scene.Page.ScreenshotAsync(new() { Path = Path.Combine(Root, "debug.png") });
                    throw new InvalidOperationException("The assistant did not call the tool: " + last[^Math.Min(600, last.Length)..]);
                }
            });
        });

        await scene.StepAsync("ask-3", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Design"), pauseAfter: 400);
            await scene.ClickAsync(NavButton(scene, "Content Definition"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ContentTypes/List"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Article']").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='ContentParts/SchemaOrgPart/Edit']").First);
        });

        await scene.StepAsync("ask-4", async () =>
        {
            await scene.PauseAsync(1500);
        });
    }

    private static async Task SeoPartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems");
        await scene.StartCaptureAsync();

        await scene.StepAsync("seo-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(EditLink(scene, "Spring Open House"));
            await scene.ClickAsync(SeoTab(scene), pauseAfter: 400);
        });

        await scene.StepAsync("seo-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Meta Description"), "Meta Description", 2200);
            await ShowAsync(scene, Field(scene, "Default social image"), "Default social image", 2200);
        });

        await scene.StepAsync("seo-3", async () =>
        {
            var card = scene.Page.Locator("legend").Filter(new() { HasTextString = "Google Schema" }).First;
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Field(scene, "Google Schema"), "Google Schema", 3000);
        });
    }

    private static ILocator SeoTab(Scene scene) => scene.Page.Locator("a[role=tab], .nav-link").Filter(new() { HasTextString = "SEO" }).First;

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Roles/Index");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/Content']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "SEO", delay: 90);
            var row = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.ManageAdvancedSeoSettings']") }).First;
            await ShowAsync(scene, row, "Manage the advanced SEO settings", 1800);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.ManageAdvancedSeoSettings']"), pauseAfter: 600);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "content types", delay: 70);
            var row = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.EditContentTypes']") }).First;
            await ShowAsync(scene, row, "Edit content types", 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).First);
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
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box"), "Structured", delay: 70);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a").Filter(new() { HasTextString = "Add", Visible = true }).First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box"), "Update Content", delay: 70);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a").Filter(new() { HasTextString = "Add", Visible = true }).First);
            await scene.ClickAsync(scene.Page.Locator("label[for='ContentDefinitionDeploymentStep_ContentTypes_Event']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("label[for='ContentDefinitionDeploymentStep_ContentTypes_Article']"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Create" }).Last);
        });
    }

    private static ILocator EditLink(Scene scene, string title) => Row(scene, title).Locator("a", new() { HasTextString = "Edit" }).First;
}
