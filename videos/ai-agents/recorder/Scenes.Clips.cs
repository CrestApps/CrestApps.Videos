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

    private static ILocator Tab(IPage page, string name) => page.Locator("a[href='#tab-" + name + "']");

    private static ILocator ProfileRow(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    private static async Task OpenProfileCapabilitiesAsync(Scene scene, string title)
    {
        await MenuAsync(scene, "Artificial Intelligence", "Profiles");
        await scene.ClickAndWaitForNavigationAsync(ProfileRow(scene, title).GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
        await scene.ClickAsync(Tab(scene.Page, "capabilities"), pauseAfter: 800);
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ag-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Profiles");
            await scene.PauseAsync(800);
            var add = Exact(scene.Page, "main a, main button, .ta-content a, .ta-content button", "Add Profile");
            await ShowAsync(scene, add, "Add Profile", 1400);
            await scene.ClickAsync(add, pauseAfter: 1800);
            var blank = scene.Page.Locator(".modal.show a[href$='/Admin/ai/profile/create']").First;
            await ShowAsync(scene, blank.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), "Blank profile", 2200);
            await scene.ClickAndWaitForNavigationAsync(blank);
            await scene.ClickAsync(scene.Page.Locator("#AIProfile_DisplayText"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("#AIProfile_DisplayText"), "Research agent", 70);
            await scene.Page.Locator("#AIProfile_Name").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#AIProfile_Name"), "research-agent", 45);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ag-2", async () =>
        {
            await scene.Page.Locator("#AIProfile_ProfileType").SelectOptionAsync("Agent");
            await scene.PauseAsync(1200);
            var description = scene.Page.Locator("#AIProfile_Description");
            await scene.ClickAsync(description, pauseAfter: 300);
            await scene.TypeAsync(description, "Finds facts on a subject and returns them as a short list. Use it when the user asks for facts or background.", 22);
            await ShowAsync(scene, description, "Other assistants read this to decide when to call the agent", 3200);
        });

        await scene.StepAsync("ag-3", async () =>
        {
            var availability = scene.Page.Locator("#AIProfile_AgentAvailability");
            await ShowAsync(scene, availability, "On demand, or Always available", 2200);
            await availability.SelectOptionAsync("AlwaysAvailable");
            await scene.PauseAsync(2800);
            await availability.SelectOptionAsync(new SelectOptionValue { Index = 0 });
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ag-4", async () =>
        {
            var tools = scene.Page.Locator("#AIProfile_AgentAllowToolInvocation");
            await scene.ClickAsync(scene.Page.Locator("label[for='AIProfile_AgentAllowToolInvocation']"), pauseAfter: 600);
            await ShowAsync(scene, tools.Locator("xpath=ancestor::*[contains(@class,'form-check') or contains(@class,'form-switch') or contains(@class,'mb-3')][1]"), "Let this agent use its tools", 2600);
            await scene.Page.Locator("#AIProfile_SystemMessage").EvaluateAsync("e => { e.value = 'You are a researcher. Answer with a short numbered list of facts.'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); }");
            await scene.ClickAsync(Tab(scene.Page, "capabilities"), pauseAfter: 900);
            var search = scene.Page.Locator("input.tool-search-input");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "time", 90);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(Exact(scene.Page, "#tab-capabilities label", "List System Time Zones"), pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(2200);
        });
    }

    private static async Task UseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("use-1", async () =>
        {
            await OpenProfileCapabilitiesAsync(scene, "Support assistant");
            await ShowAsync(scene, scene.Page.Locator("#tab-capabilities").GetByText("Agents & Tools").First, "Agents & Tools", 1800);
            var agents = Exact(scene.Page, "#tab-capabilities label", "Content Agent");
            await ShowAsync(scene, agents, "Your agents and the site's own", 2200);
            await scene.ScrollAsync(0, 300);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("use-2", async () =>
        {
            var search = scene.Page.Locator("input[placeholder='Search agents...']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "research", 90);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(AgentBox(scene.Page, "Research agent"), pauseAfter: 1200);
            await search.FillAsync("");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1200);
            await OpenProfileCapabilitiesAsync(scene, "Support assistant");
            await ShowAsync(scene, Exact(scene.Page, "#tab-capabilities label", "Research agent"), "Research agent is ticked", 2800);
        });
    }

    private static async Task BuiltinAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("blt-1", async () =>
        {
            await OpenProfileCapabilitiesAsync(scene, "Support assistant");
            foreach (var name in new[] { "Content Agent", "Media Agent", "SEO Agent" })
            {
                await ShowAsync(scene, Exact(scene.Page, "#tab-capabilities label", name), name, 2600);
            }
        });

        await scene.StepAsync("blt-2", async () =>
        {
            await scene.ClickAsync(AgentBox(scene.Page, "Content Agent"), pauseAfter: 1200);
            var note = scene.Page.Locator("#tab-capabilities").GetByText("hidden because").First;
            await ShowAsync(scene, note, "Tools the agent already has are hidden", 4200);
        });

        await scene.StepAsync("blt-3", async () =>
        {
            var agent = AgentBox(scene.Page, "Content Agent");
            await agent.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await scene.ClickAsync(agent, pauseAfter: 1800);
            await scene.PauseAsync(2500);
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
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='Roles/Edit/Support']").Last);
            var search = scene.Page.Locator("#search-box");
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "AI agent", 80);
            await scene.PauseAsync(1200);
            var any = scene.Page.Locator("tr, .permission-row, li").Filter(new() { HasTextString = "Access any AI agent", Visible = true }).Last;
            await ShowAsync(scene, any, "Access any AI agent: security critical", 3800);
        });

        await scene.StepAsync("rol-2", async () =>
        {
            var row = scene.Page.Locator("tr, .permission-row, li").Filter(new() { HasTextString = "Access AI agent - Research agent", Visible = true }).Last;
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 1400);
            await ShowAsync(scene, row, "Access AI agent - Research agent", 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rol-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = "Anonymous", Visible = true }).First, "Anonymous: visitors who are not signed in", 3800);
        });
    }

    private static async Task InvokeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Profiles");
            var row = ProfileRow(scene, "Research agent");
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Invoke Profile" }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            var input = scene.Page.Locator("textarea:visible, input[type=text]:visible").Last;
            await scene.ClickAsync(input, pauseAfter: 300);
            await scene.TypeAsync(input, "Give me three facts about shipping boxes.", 50);
            await scene.PauseAsync(500);
            await scene.Page.Keyboard.PressAsync("Enter");
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await scene.PauseAsync(14000);
        });
    }
}
