using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. The profile "Help center assistant" is seeded before the clips
/// (instructions only, no tools): 03 ticks its tools, 04 asks it in the admin chat, and 05 puts it on the website for signed-in customers (the Knowledge Base tools refuse a caller who is not signed in).
/// Record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Profile = "Help center assistant";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-tools", ToolsAsync),
        ("04-ask", AskAsync),
        ("05-public", PublicAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    private static ILocator ToolRow(Scene scene, string tool)
        => scene.Page.Locator("label.form-check-label").Filter(new() { HasTextString = tool }).First.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]");

    // The model calls a tool and writes the answer: the clip waits, off camera, until the text stops changing.
    private static async Task WaitForAnswerAsync(Scene scene, ILocator bodies)
    {
        await scene.OffCameraAsync(async () =>
        {
            var previous = string.Empty;
            var stable = 0;

            for (var i = 0; i < 90 && stable < 3; i++)
            {
                await Task.Delay(2000);
                var current = await bodies.CountAsync() > 0 ? await bodies.Last.InnerTextAsync() : string.Empty;
                stable = current.Length > 20 && current == previous ? stable + 1 : 0;
                previous = current;
            }
        });
    }

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tl-1", async () =>
        {
            await GoMenuAsync(scene, "Artificial Intelligence", "/Admin/ai/profiles");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, Profile).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);

            var card = Field(scene, "System instructions");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, card, "The instructions", 4200);
        });

        await scene.StepAsync("tl-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a.nav-link").Filter(new() { HasTextString = "Capabilities" }).First, pauseAfter: 1000);
            var search = scene.Page.GetByPlaceholder("Search tools...").First;
            await ScrollToAsync(search, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, search, "knowledge", 70);
            await scene.PauseAsync(1200);

            foreach (var tool in new[] { "Search knowledge base", "Get knowledge article" })
            {
                await ShowAsync(scene, ToolRow(scene, tool), tool, 2600);
            }
        });

        await scene.StepAsync("tl-3", async () =>
        {
            foreach (var tool in new[] { "Search knowledge base", "Get knowledge article" })
            {
                await scene.ClickAsync(ToolRow(scene, tool).Locator("input[type=checkbox]").First, pauseAfter: 700);
            }

            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        var bodies = scene.Page.Locator(".ai-chat-message-body");
        var chatUrl = string.Empty;

        await scene.StepAsync("ak-1", async () =>
        {
            await GoMenuAsync(scene, "Artificial Intelligence", "/Admin/ai/profiles");
            var row = Item(scene, Profile);
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 1100);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "New Chat" }).First);
            await scene.PauseAsync(1200);
            chatUrl = scene.Page.Url;

            await TypeInAsync(scene, scene.Page.Locator("#AIChatSession_UserPrompt"), "How do I return an item?", 55);
            await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 600);
            await WaitForAnswerAsync(scene, bodies);
            await scene.PauseAsync(1500);
            await ScrollToAsync(bodies.Last, "start");
            await scene.PauseAsync(4200);
        });

        await scene.StepAsync("ak-2", async () =>
        {
            var link = bodies.Last.Locator("a[href*='return-an-item']").First;
            await ShowAsync(scene, link, "The article's link", 2200);
            await link.EvaluateAsync("a => a.target = '_self'");
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(3200);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("ak-3", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#AIChatSession_UserPrompt"), "When may support refund after the 30 days?", 55);
            await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 600);
            await WaitForAnswerAsync(scene, bodies);
            await scene.PauseAsync(1500);
            await ScrollToAsync(bodies.Last, "start");
            await scene.PauseAsync(4600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PublicAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pb-1", async () =>
        {
            await GoMenuAsync(scene, "Design", "/Admin/Layers");
            await scene.PauseAsync(1200);

            var zone = scene.Page.Locator("h3, h4, h5, .card-header, legend").Filter(new() { HasTextString = "KnowledgeBaseTop" }).First;
            await ScrollToAsync(zone, "center");
            await scene.PauseAsync(800);

            var add = zone.Locator("xpath=ancestor::*[self::div or self::fieldset][1]").Locator("a.dropdown-toggle, button.dropdown-toggle").Filter(new() { HasTextString = "Add Widget" }).First;
            await scene.ClickAsync(add, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Artificial Intelligence Chat" }).First);
            await scene.PauseAsync(1000);

            await TypeInAsync(scene, scene.Page.Locator("input[name='LayerMetadata.Title']"), "Ask the help center", 55);
            await PickAsync(scene, scene.Page.Locator("select[name='LayerMetadata.LayerMetadata.Layer']"), "Help center");
            await PickAsync(scene, scene.Page.Locator("select[name='AIProfilePart.ProfileId']"), Profile);
            await ShowAsync(scene, Field(scene, "Profile"), "The profile to ask", 2600);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("pb-2", async () =>
        {
            await GoMenuAsync(scene, "Access Control", "/Admin/Roles/Index");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Authenticated", Exact = true }) }).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);

            var search = scene.Page.GetByPlaceholder("Search permissions").First;
            await TypeInAsync(scene, search, "help-center-assistant", 60);
            await scene.PauseAsync(1200);
            var row = scene.Page.Locator("tr").Filter(new() { HasTextString = "Query AI profile - help-center-assistant" }).First;
            await scene.ClickAsync(row.Locator("input[type=checkbox]").First, pauseAfter: 900);
            await ShowAsync(scene, row, "Only this profile", 2800);

            await TypeInAsync(scene, search, "Query any AI profile", 60);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Query any AI profile" }).First, "Leave this one off", 3000);

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1800);
        });

        var widget = scene.Page.Locator(".ai-chat-widget-container");
        var bodies = widget.Locator(".ai-chat-message-body");

        await scene.StepAsync("pb-3", async () =>
        {
            // The customer's browser: the admin's cookies are cleared and jamie signs in, off camera.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Context.ClearCookiesAsync();
                await scene.Page.GotoAsync(BaseUrl + "/Login");
                await scene.Page.Locator("#LoginForm_UserName").FillAsync("jamie");
                await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
                await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.GotoAsync(BaseUrl + "/help");
            });

            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator(".ai-chat-widget-toggle").First, pauseAfter: 1200);
            await TypeInAsync(scene, widget.Locator("textarea").First, "How do I reset my password?", 55);
            await scene.ClickAsync(widget.Locator("button[id$='_SendButton']").First, pauseAfter: 600);
            await WaitForAnswerAsync(scene, bodies);
            await scene.PauseAsync(1500);
            await ScrollToAsync(bodies.Last, "start");
            await scene.PauseAsync(4200);
        });

        await scene.StepAsync("pb-4", async () =>
        {
            await TypeInAsync(scene, widget.Locator("textarea").First, "When may support refund after the 30 days?", 55);
            await scene.ClickAsync(widget.Locator("button[id$='_SendButton']").First, pauseAfter: 600);
            await WaitForAnswerAsync(scene, bodies);
            await scene.PauseAsync(1500);
            await ScrollToAsync(bodies.Last, "start");
            await scene.PauseAsync(4600);
        });

        await scene.HoldAsync(2);
    }
}
