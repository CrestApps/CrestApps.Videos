using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the AI chat video (tool cards, approvals, page context), one method per "clip" of storyboard.json.
/// The site is seeded outside the capture (pages, the profile Contoso admin assistant, the admin widget setting).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-cards", CardsAsync),
        ("04-approve", ApproveAsync),
        ("06-context", ContextAsync),
    ];

    private static ILocator Widget(Scene scene) => scene.Page.Locator("#AiAdminWidget_Container");

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#AiAdminWidget_Prompt");

    private static ILocator Toast(Scene scene, string text) => scene.Page.Locator("#AiAdminWidget_Container").GetByText(text).First;

    // The widget keeps its open state between pages: bring it to the state a clip starts from, before the capture.
    private static async Task OpenWidgetFreshAsync(Scene scene)
    {
        if (!await Prompt(scene).IsVisibleAsync())
        {
            await scene.Page.Locator("#AiAdminWidget_Toggle").ClickAsync();
            await scene.Page.WaitForTimeoutAsync(1000);
        }

        await scene.Page.Locator("#AiAdminWidget_NewChat").ClickAsync();
        await scene.Page.WaitForTimeoutAsync(800);
    }

    private static async Task CloseWidgetAsync(Scene scene)
    {
        if (await Prompt(scene).IsVisibleAsync())
        {
            await scene.Page.Locator("#AiAdminWidget_Close").ClickAsync();
            await scene.Page.WaitForTimeoutAsync(600);
        }
    }

    private static async Task AskAsync(Scene scene, string text)
    {
        await scene.TypeAsync(Prompt(scene), text, delay: 50);
        await scene.Page.Keyboard.PressAsync("Enter");
    }

    private static async Task CardsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems");
        await CloseWidgetAsync(scene);

        // The Result of a card is the raw answer of the tool: it is shown, but kept unreadable.
        await scene.Page.AddStyleTagAsync(new() { Content = ".ai-chat-agui-tool pre { filter: blur(5px); }" });
        await scene.StartCaptureAsync();

        await scene.StepAsync("crd-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1200);
            await AskAsync(scene, "List the draft pages.");
        });

        await scene.StepAsync("crd-2", async () =>
        {
            await scene.OffCameraAsync(async () => await Widget(scene).GetByText("Spring sale draft").First.WaitForAsync(new() { Timeout = 60000 }));
            await ShowAsync(scene, Widget(scene).Locator(".ai-chat-agui-tool").First, "Search Content Items", 2200);
        });

        await scene.StepAsync("crd-3", async () =>
        {
            var card = Widget(scene).Locator(".ai-chat-agui-tool summary").First;
            await scene.ClickAsync(card, pauseAfter: 2600);
            await scene.ClickAsync(card, pauseAfter: 500);
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.Page.AddStyleTagAsync(new() { Content = ".ai-chat-agui-tool pre { filter: blur(5px); }" });
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_ShowHistory"), pauseAfter: 1200);
            await scene.ClickAsync(Widget(scene).Locator("a.chat-session-history-item").Filter(new() { HasTextString = "List the draft pages" }).First, pauseAfter: 2500);
        });

        await scene.StepAsync("crd-4", async () =>
        {
            await scene.NavigateAsync("/Admin/ai/profiles");
            await CloseWidgetAsync(scene);
            var row = scene.Page.Locator("li, tr, .list-group-item").Filter(new() { HasTextString = "Contoso admin assistant" }).Last;
            await scene.ClickAsync(row.Locator("button, a").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextString = "New Chat" }).First);
            await scene.TypeAsync(scene.Page.Locator("#AIChatSession_UserPrompt"), "List the draft pages.", delay: 50);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Spring sale draft").First.WaitForAsync(new() { Timeout = 60000 }));
        });
    }

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems");
        await OpenWidgetFreshAsync(scene);
        await scene.StartCaptureAsync();

        var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" });
        var deny = Widget(scene).Locator("button").Filter(new() { HasTextString = "Deny" });

        await scene.StepAsync("apr-1", async () =>
        {
            await AskAsync(scene, "Delete the draft page named Old promo.");
            await scene.OffCameraAsync(async () => await allow.First.WaitForAsync(new() { Timeout = 60000 }));
            await scene.HighlightAsync(Widget(scene).GetByText("Allow this action?").First, "Allow this action?");
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("apr-2", async () =>
        {
            await scene.ClickAsync(deny.First, pauseAfter: 600);
            await scene.OffCameraAsync(async () => { await Widget(scene).GetByText("Denied").First.WaitForAsync(new() { Timeout = 60000 }); await Task.Delay(14000); });
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Old promo" }).First, "Old promo is still listed", 2000);
        });

        await scene.StepAsync("apr-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 600);
            await AskAsync(scene, "Delete the draft page named Old promo.");
            await scene.OffCameraAsync(async () => await allow.First.WaitForAsync(new() { Timeout = 60000 }));
            await scene.ClickAsync(allow.First, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await Widget(scene).GetByText("Allowed").First.WaitForAsync(new() { Timeout = 60000 }));
            await scene.PauseAsync(1500);
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
        });

        await scene.StepAsync("apr-4");
    }

    private static async Task ContextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Contents/ContentItems?Options.SelectedContentType=BlogPost");
        var editHref = await scene.Page.Locator("a[href*='/Admin/Contents/ContentItems/'][href$='/Edit']").First.GetAttributeAsync("href");
        var posts = scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Spring sale" }).Last.Locator("a").Filter(new() { HasTextString = "Edit" }).First;
        editHref = await posts.GetAttributeAsync("href");

        await scene.OpenAsync("/Admin/Settings/ai-settings");
        await CloseWidgetAsync(scene);
        await scene.Page.EvaluateAsync("() => document.getElementById('ISite_AIChatAdminWidgetSettings_ProfileId').scrollIntoView({ block: 'start' })");
        await scene.StartCaptureAsync();

        var box = scene.Page.Locator("#ISite_AIChatAdminWidgetSettings_SendPageContext");
        var boxBlock = box.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

        await scene.StepAsync("ctx-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ISite_AIChatAdminWidgetSettings_ProfileId"), "Chat profile", 2200);
            await scene.ScrollAsync(0, 250);
            await scene.HighlightAsync(boxBlock, "Tell the AI which page the user is on");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ctx-2", async () =>
        {
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("ctx-3", async () =>
        {
            await scene.NavigateAsync(editHref);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 600);
            await AskAsync(scene, "Summarize this item.");
            await scene.OffCameraAsync(async () => await Widget(scene).GetByText(new Regex("April|20 percent", RegexOptions.IgnoreCase)).Last.WaitForAsync(new() { Timeout = 60000 }));
            await scene.OffCameraAsync(async () => await Task.Delay(4000));
            await scene.MoveToAsync(Widget(scene).Locator(".ai-chat-agui-tool").Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ctx-4", async () =>
        {
            await scene.NavigateAsync("/Admin/Settings/ai-settings");
            await scene.Page.EvaluateAsync("() => document.getElementById('ISite_AIChatAdminWidgetSettings_ProfileId').scrollIntoView({ block: 'start' })");
            await scene.ScrollAsync(0, 250);
            await scene.ClickAsync(box, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });
    }
}
