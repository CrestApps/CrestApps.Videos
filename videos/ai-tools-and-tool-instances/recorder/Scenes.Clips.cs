using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static Task ClearAsync(Scene scene) => scene.ClearHighlightsAsync();

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption, int pause = 2400)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
        await ClearAsync(scene);
    }

    private static ILocator Exact(IPage page, string selector, string text) => page.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    // Opens the menu one level at a time, as a person does, and goes to the page of the last item.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        ILocator Item(string name) => Exact(scene.Page, "#left-nav a, #left-nav button", name);

        for (var i = 0; i < path.Length; i++)
        {
            if (i == path.Length - 1)
            {
                await scene.ClickAndWaitForNavigationAsync(Item(path[i]));
            }
            else if (!await Item(path[i + 1]).IsVisibleAsync())
            {
                await scene.ClickAsync(Item(path[i]), pauseAfter: 500);
            }
        }
    }

    // The agent label is not tied to its checkbox, so the box itself is clicked.
    private static ILocator AgentBox(IPage page, string name) => page.Locator($".agent-item[data-agent-name='{name}'] input[type=checkbox]");

    private static ILocator ToolBox(IPage page, string name) => page.Locator($".tool-item[data-tool-name='{name}'] input[type=checkbox]");

    private static ILocator Tab(IPage page, string name) => page.Locator("a[href='#tab-" + name + "']");

    private static ILocator ProfileRow(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    private static async Task OpenProfileCapabilitiesAsync(Scene scene, string title)
    {
        await MenuAsync(scene, "Artificial Intelligence", "Profiles");
        await scene.ClickAndWaitForNavigationAsync(ProfileRow(scene, title).GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
        await scene.ClickAsync(Tab(scene.Page, "capabilities"), pauseAfter: 800);
    }

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tol-1", async () =>
        {
            await OpenProfileCapabilitiesAsync(scene, "Contoso website assistant");
            var tools = scene.Page.Locator("input.tool-search-input");
            await tools.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".tool-group[data-group-name='Content Management'] h5"), "Content Management", 2600);
            await ShowAsync(scene, scene.Page.Locator(".tool-group[data-group-name='Users Management'] h5"), "Users Management", 2600);
        });

        await scene.StepAsync("tol-2", async () =>
        {
            var search = scene.Page.Locator("input.tool-search-input");
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "content", 90);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(ToolBox(scene.Page, "Search Content Items"), pauseAfter: 1200);
            await search.FillAsync("");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Exact(scene.Page, "label", "Select All Tools"), "Select All Tools", 2200);
            await ShowAsync(scene, Exact(scene.Page, "label", "Select All in Content Management"), "Select All in Content Management", 2400);
        });

        await scene.StepAsync("tol-3", async () =>
        {
            var agent = AgentBox(scene.Page, "Content Agent");
            await agent.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            await scene.ClickAsync(agent, pauseAfter: 1200);
            var note = scene.Page.Locator(".tool-agent-note");
            await ShowAsync(scene, note, "Tools the agent already has are hidden", 3800);
            await scene.ClickAsync(agent, pauseAfter: 1800);
        });

        await scene.StepAsync("tol-4", async () =>
        {
            var delete = scene.Page.Locator(".tool-item[data-tool-name='Delete Content Item']");
            await delete.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1000);
            await ShowAsync(scene, delete, "A tool really acts", 3800);

            if (!await ToolBox(scene.Page, "Search Content Items").IsCheckedAsync())
            {
                await scene.ClickAsync(ToolBox(scene.Page, "Search Content Items"), pauseAfter: 1000);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1800);
        });
    }

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rol-1", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='Roles/Edit/Editors']").Last);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "AI tool", 80);
            await scene.PauseAsync(1200);
            var any = scene.Page.Locator("tr, .permission-row, li").Filter(new() { HasTextString = "Access any AI tool", Visible = true }).Last;
            await ShowAsync(scene, any, "Access any AI tool: security critical", 3800);
        });

        await scene.StepAsync("rol-2", async () =>
        {
            var row = scene.Page.Locator("tr, .permission-row, li").Filter(new() { HasTextString = "Access AI tool - searchForContentItems", Visible = true }).Last;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1400);
            await ShowAsync(scene, row, "Access AI tool - searchForContentItems", 2200);
            var instance = scene.Page.Locator("tr, .permission-row, li").Filter(new() { HasTextString = "Access AI tool - tool_instance_order_lookup", Visible = true }).Last;
            await ShowAsync(scene, instance, "Every tool instance gets one too", 2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task InstanceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ins-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Tool Instances");
            await scene.PauseAsync(800);
            var add = Exact(scene.Page, "main a, main button, .ta-content a, .ta-content button", "Add Tool Instance");
            await ShowAsync(scene, add, "Add Tool Instance", 1400);
            await scene.ClickAsync(add, pauseAfter: 1600);
            var kinds = scene.Page.Locator(".modal.show a[href*='/Admin/ai/tool-instance/create/']");
            for (var i = 0; i < await kinds.CountAsync(); i++)
            {
                await ShowAsync(scene, kinds.Nth(i).Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'list-group-item') or contains(@class,'row')][1]"), "Kinds of tool instances", 1700);
            }
        });

        await scene.StepAsync("ins-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href$='/create/http-api-request']"));
            // The Headers box suggests a data format as its placeholder: leave it empty on screen.
            await scene.Page.Locator("#AIToolInstance_DefaultHeaders").EvaluateAsync("e => { e.placeholder = ''; }");
            await scene.ClickAsync(scene.Page.Locator("#AIToolInstance_Name"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("#AIToolInstance_Name"), "order_lookup", 70);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ins-3", async () =>
        {
            var description = scene.Page.Locator("#AIToolInstance_Description");
            await scene.ClickAsync(description, pauseAfter: 300);
            await scene.TypeAsync(description, "Looks up the status of a customer's order by order number.", 25);
            await ShowAsync(scene, description, "Say what it is for and when to use it", 3000);
        });

        await scene.StepAsync("ins-4", async () =>
        {
            var url = scene.Page.Locator("#AIToolInstance_BaseUrl");
            await url.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(url, pauseAfter: 300);
            await scene.TypeAsync(url, "https://orders.example.com/api/orders", 35);
            await scene.Page.Locator("#AIToolInstance_HttpMethod").SelectOptionAsync("GET");
            await scene.PauseAsync(700);
            var timeout = scene.Page.Locator("#AIToolInstance_TimeoutSeconds");
            await scene.ClickAsync(timeout, pauseAfter: 300);
            await scene.TypeAsync(timeout, "10", 90);
            // Jump past the Headers box, whose placeholder is a data format, instead of scrolling over it.
            await scene.Page.Locator("label[for='AIToolInstance_AllowModelProvidedPath']").EvaluateAsync("e => { e.scrollIntoView({ block: 'start', behavior: 'instant' }); window.scrollBy({ top: -60, behavior: 'instant' }); }");
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator("label[for='AIToolInstance_AllowModelProvidedPath']"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("label[for='AIToolInstance_AllowModelProvidedBody']"), pauseAfter: 700);
            await ShowAsync(scene, scene.Page.Locator("label[for='AIToolInstance_AllowModelProvidedQuery']").Locator("xpath=.."), "What the model may provide", 2600);
            await scene.ScrollAsync(0, 600);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ins-5", async () =>
        {
            var type = scene.Page.Locator("#AIToolInstance_AuthenticationType");
            await type.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await type.SelectOptionAsync("ApiKey");
            await scene.PauseAsync(1200);
            var header = scene.Page.Locator("#AIToolInstance_ApiKeyHeaderName");
            await header.FillAsync("");
            await scene.ClickAsync(header, pauseAfter: 300);
            await scene.TypeAsync(header, "X-Api-Key", 70);
            var key = scene.Page.Locator("#AIToolInstance_ApiKey");
            await scene.ClickAsync(key, pauseAfter: 300);
            await scene.TypeAsync(key, "contoso-demo-key", 60);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ins-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1200);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "order_lookup", Visible = true }).First;
            await ShowAsync(scene, row, "Its source and its function name", 4000);
        });
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("usi-1", async () =>
        {
            await OpenProfileCapabilitiesAsync(scene, "Contoso website assistant");
            
            var box = scene.Page.Locator("#tool-instance-0");
            await box.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("#tab-capabilities").GetByText("Tool Instances", new() { Exact = true }).First, "Tool Instances", 1800);
            await scene.ClickAsync(box, pauseAfter: 1400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1800);
        });
    }
}
