using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "WebMCP" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-storefront", StorefrontAsync),
        ("05-content-item", ContentItemAsync),
        ("07-chat", ChatAsync),
        ("08-permissions", PermissionsAsync),
    ];

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static ILocator Setting(Scene scene, string name)
        => scene.Page.Locator($"[id='ISite_WebMcpSettings_{name}']");

    private static ILocator Block(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Tool(Scene scene, string name)
        => scene.Page.Locator($"input[name='ISite.WebMcpSettings.SelectedToolNames'][value='{name}']");

    private static ILocator ToolRow(ILocator tool) => tool.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    private static ILocator SearchTools(Scene scene) => scene.Page.Locator("input[placeholder='Search tools...']:visible").First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last;

    private static async Task OpenAiSettingsAsync(Scene scene)
    {
        await scene.ClickAsync(NavButton(scene, "Settings"), pauseAfter: 500);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Settings/ai-settings']").First);
        await scene.PauseAsync(1200);
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.Page.Locator("#search-box").FillAsync("WebMCP");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator(".list-group-item, li").Filter(new() { Has = scene.Page.Locator("[id='btn-disable-CrestApps_OrchardCore_AI_WebMcp']") }).Last, "WebMCP is on", 2200);
            await OpenAiSettingsAsync(scene);
            await ScrollToAsync(Card(scene, "Availability"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene, "Availability"), "Availability", 1600);
            await ShowAsync(scene, scene.Page.Locator(".ocat-card-availability .hint").First, "What WebMCP is", 2600);
            await ShowAsync(scene, Block(Setting(scene, "EnableOnAdminPages")), "Offer tools on admin pages", 2400);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await ShowAsync(scene, Block(Setting(scene, "EnableOnFrontEndPages")), "Offer tools on front-end pages", 2600);
            await ShowAsync(scene, Block(Setting(scene, "EnablePageTools")), "Add page tools", 2600);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ScrollToAsync(Card(scene, "Exposed Tools"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene, "Exposed Tools"), "Exposed Tools", 1800);
            await scene.TypeAsync(SearchTools(scene), "store product", delay: 90);
            await scene.PauseAsync(800);
            await ShowAsync(scene, ToolRow(Tool(scene, "searchStoreProducts")), "Search store products", 1600);
            await scene.ClickAsync(Tool(scene, "searchStoreProducts"), pauseAfter: 800);
            await scene.ClickAsync(Tool(scene, "getStoreProduct"), pauseAfter: 800);
            await SearchTools(scene).FillAsync("");
            await scene.PauseAsync(700);
            var instances = scene.Page.Locator("[id^='ISite_WebMcpSettings_SelectedToolInstanceIds'], input[name$='ToolInstanceIds'], input[name$='SelectedToolInstances']").First;
            var heading = scene.Page.Locator("h5, h6, label, span").Filter(new() { HasTextString = "Tool Instances" }).Last;
            await ScrollToAsync(heading, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".form-check").Filter(new() { HasTextString = "Contoso order lookup" }).First, "Contoso order lookup", 2600);
        });

        await scene.StepAsync("set-4", async () =>
        {
            var expose = Setting(scene, "ExposeAllTools");
            await ScrollToAsync(Card(scene, "Exposed Tools"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Block(expose), "Expose all tools", 2400);
            await scene.ClickAsync(expose, pauseAfter: 1500);
            await scene.ClickAsync(expose, pauseAfter: 1500);
            await scene.ClickAsync(SaveBtn(scene), pauseAfter: 400);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task StorefrontAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Settings/ai-settings");
        await ScrollToAsync(Card(scene, "Availability"), "start");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("shop-1", async () =>
        {
            var visitors = Setting(scene, "EnableStorefrontTools");
            await ShowAsync(scene, Block(visitors), "Offer storefront tools to visitors", 1800);
            await scene.ClickAsync(visitors, pauseAfter: 800);
            await ShowAsync(scene, Block(visitors), "On", 2200);
        });

        await scene.StepAsync("shop-2", async () =>
        {
            await ScrollToAsync(Card(scene, "Exposed Tools"), "start");
            await scene.PauseAsync(900);
            await ScrollToAsync(Tool(scene, "addToStoreCart"), "center");
            await scene.PauseAsync(1200);

            foreach (var (name, caption) in new[] { ("addToStoreCart", "Add to store cart"), ("getStoreCart", "Get store cart"), ("startStoreCheckout", "Start store checkout") })
            {
                await ShowAsync(scene, ToolRow(Tool(scene, name)), caption, 1200);
                await scene.ClickAsync(Tool(scene, name), pauseAfter: 600);
            }

            await ShowAsync(scene, ToolRow(Tool(scene, "searchStoreProducts")), "Already ticked", 1300);
            await ShowAsync(scene, ToolRow(Tool(scene, "getStoreProduct")), "Already ticked", 1300);
            await scene.ClickAsync(SaveBtn(scene), pauseAfter: 400);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1200);
            await ScrollToAsync(Card(scene, "Exposed Tools"), "start");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("shop-3", async () =>
        {
            await scene.NavigateAsync("/");
            await scene.PauseAsync(2500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Trail Runner Shoe", Visible = true }).First);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("shop-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Settings/ai-settings");
            await ScrollToAsync(Card(scene, "Availability"), "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Block(Setting(scene, "EnableStorefrontTools")), "Rate Limits", 2400);
            await scene.ClickAsync(NavButton(scene, "Tools"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Features"));
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Rate Limits", delay: 60);
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("[id='btn-enable-OrchardCore_RateLimits']"), pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                await Task.Delay(2500);
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Task.Delay(1000);
            });
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Rate Limits", delay: 60);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task ContentItemAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("item-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Design"), pauseAfter: 250);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = "Content Definition" }).First, pauseAfter: 250);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ContentTypes/List"));
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/Product']").First);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Parts" }).First);
            await scene.PauseAsync(600);
            var partRow = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "WebMCP tools" }).First;
            var part = partRow.Locator("input[type=checkbox]").First;
            await ScrollToAsync(partRow, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, partRow, "WebMCP tools", 1800);
            await scene.ClickAsync(part, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#add-selected-parts-button"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("item-2", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Content"), pauseAfter: 250);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Contents/ContentItems"));
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Trail Runner Shoe").Locator("a", new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(700);
            var heading = scene.Page.Locator("legend, h5, h4, h3").Filter(new() { HasTextString = "WebMCP tools" }).First;
            await ScrollToAsync(heading, "start");
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("fieldset, .card").Filter(new() { Has = heading }).Last.Locator(".hint").First, "Extra tools for this page", 2000);
            var cart = scene.Page.Locator("input[type=checkbox][value='addToStoreCart']").First;
            await ScrollToAsync(cart, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, ToolRow(cart), "Add to store cart", 1600);
            await scene.ClickAsync(cart, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.publish").First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("item-3", async () =>
        {
            await scene.NavigateAsync("/trail-runner-shoe");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task ChatAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("chat-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Artificial Intelligence"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/profiles"));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn[href*='/Admin/ai/profile/edit/']").First);
            var tab = scene.Page.Locator("a[href='#tab-capabilities']").First;
            await scene.ClickAsync(tab, pauseAfter: 400);

            if (!await scene.Page.Locator("#tab-capabilities").IsVisibleAsync())
            {
                await tab.ClickAsync();
            }

            await scene.PauseAsync(700);
            var card = scene.Page.Locator("legend").Filter(new() { HasTextString = "WebMCP" }).First;
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("chat-2", async () =>
        {
            var allow = scene.Page.Locator("input[type=checkbox][name$='AllowPageTools'], input[type=checkbox][id$='AllowPageTools']").First;
            var consequential = scene.Page.Locator("input[type=checkbox][name*='Consequential'], input[type=checkbox][id*='Consequential']").First;
            await ShowAsync(scene, Block(allow), "Allow page tools", 1800);
            await scene.ClickAsync(allow, pauseAfter: 900);
            await ShowAsync(scene, Block(consequential), "Allow consequential page tools", 2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("chat-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "Canvas Day Pack").Locator("a", new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(800);
            await scene.Page.WaitForSelectorAsync("#AiAdminWidget_Toggle", new() { Timeout = 30000 });
            await ShowAsync(scene, scene.Page.Locator("#AiAdminWidget_Toggle"), "Open AI Assistant", 1800);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator("#AiAdminWidget_Prompt"), "Change the title of this product to Canvas Day Pack, Large", delay: 25);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Send"), pauseAfter: 600);
            await scene.OffCameraAsync(async () =>
            {
                var title = scene.Page.Locator("[name='TitlePart.Title']").First;
                for (var i = 0; i < 80; i++)
                {
                    await Task.Delay(1500);

                    if ((await title.InputValueAsync()).Contains("Large"))
                    {
                        break;
                    }
                }

                await Task.Delay(4000);
            });
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("chat-4", async () =>
        {
            var box = await scene.Page.Locator("#AiAdminWidget_Container").BoundingBoxAsync();

            if (box is not null)
            {
                var x = box.X + (box.Width / 2) - 60;
                var y = box.Y + 28;
                await scene.Page.Mouse.MoveAsync(x, y);
                await scene.Page.Mouse.DownAsync();
                await scene.Page.Mouse.MoveAsync(x - 520, y + 260, new() { Steps = 25 });
                await scene.Page.Mouse.UpAsync();
                await scene.PauseAsync(700);
            }

            await ScrollToAsync(scene.Page.Locator("[name='TitlePart.Title']").First, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("[name='TitlePart.Title']").First.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3')][1]"), "The new title", 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.publish").First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Access Control"), pauseAfter: 400);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Roles/Index"));
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/Roles/Edit/Store%20staff']").First);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "WebMCP", delay: 110);
            var use = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.UseWebMcpTools']") }).First;
            await ShowAsync(scene, use, "Use WebMCP tools in the browser", 2400);
            await scene.ClickAsync(scene.Page.Locator("[id='Checkbox.UseWebMcpTools']"), pauseAfter: 1600);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            var manage = scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.ManageWebMcpSettings']") }).First;
            await ShowAsync(scene, manage, "Manage the WebMCP settings", 2600);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "AI tool", delay: 110);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.AccessAnyAITool']") }).First, "Access any AI tool", 2400);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { Has = scene.Page.Locator("[id='Checkbox.AccessAITool_findAdminPage']") }).First, "One tool", 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1800);
        });
    }
}
