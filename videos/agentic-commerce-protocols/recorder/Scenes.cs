using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Agentic commerce protocols" video, one method per "clip" of storyboard.json. Nothing is saved
/// on camera, so the clips can be recorded in any order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-ucp", UcpAsync),
        ("04-acp", AcpAsync),
        ("05-ap2-feature", Ap2Async),
        ("07-feeds", FeedsAsync),
    ];

    // Searches the Features page, whose box filters the list as it is typed.
    private static async Task SearchFeaturesAsync(Scene scene, string text, bool first = false)
    {
        if (first)
        {
            await GoToAsync(scene, "Features", "Tools");
        }

        var box = scene.Page.Locator("input[type=search], #search-box").First;
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.PressAsync("End");
        for (var i = 0; i < 24; i++)
        {
            await box.PressAsync("Backspace", new() { Delay = 10 });
        }

        await scene.PauseAsync(500);
        await scene.TypeAsync(box, text, 28);
        await scene.PauseAsync(1300);
    }

    private static ILocator Feature(Scene scene, string name)
        => scene.Page.Locator("li, .list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*(Select\\s*)?" + Regex.Escape(name)), Visible = true }).First;

    private static async Task UcpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ucp-1", async () =>
        {
            await SearchFeaturesAsync(scene, "Commerce Protocol", first: true);
            await ShowAsync(scene, Feature(scene, "Universal Commerce Protocol"), 2500);
        });

        await scene.StepAsync("ucp-2", async () =>
        {
            await SearchFeaturesAsync(scene, "UCP");
            await ShowAsync(scene, Feature(scene, "UCP Catalog and Cart"), 2000);
            await ShowAsync(scene, Feature(scene, "UCP Account Linking"), 2000);
        });

        await scene.StepAsync("ucp-3", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await EditPlatformAsync(scene, "Tailspin Shopper");
            await ShowAsync(scene, Field(scene, "protocol-ucp"), 1800);
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "AgentPlatform_ProfileUrl"), 3000);
        });

        await scene.StepAsync("ucp-4", async () =>
        {
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.GetByText("UCP order updates are signed with the store's own keys instead.").First, 3500);
        });
    }

    private static async Task AcpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/commerce/ai-agents");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acp-1", async () =>
        {
            await EditPlatformAsync(scene, "Northwind Assistant");
            await ShowAsync(scene, Field(scene, "protocol-acp"), 1800);
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("label, div").Filter(new() { HasTextRegex = new Regex("^\\s*API key") }).Last, 3000);
        });

        await scene.StepAsync("acp-2", async () =>
        {
            await Heading(scene, "ACP Request Signatures").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AcpSignaturePublicKey"), 2500);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AcpRequireSignedRequests"), 2500);
        });

        await scene.StepAsync("acp-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#AgentPlatform_AcpSignatureAlgorithm"), pauseAfter: 1500);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AcpSignatureClockSkewSeconds"), 3000);
        });

        await scene.StepAsync("acp-4", async () =>
        {
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Field(scene, "AgentPlatform_WebhookUrl"), 2200);
            await ShowAsync(scene, scene.Page.Locator("div").Filter(new() { HasTextRegex = new Regex("^\\s*Signing secret") }).Last, 2200);
        });

        await scene.StepAsync("acp-5", async () =>
        {
            await ShowAsync(scene, Field(scene, "AgentPlatform_AcpOrderCreatedEvent"), 2500);
            await ShowAsync(scene, Field(scene, "AgentPlatform_AcpOrderUpdatedEvent"), 2500);
        });
    }

    private static async Task Ap2Async(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ap2-4", async () =>
        {
            await SearchFeaturesAsync(scene, "Agent Payments", first: true);
            var feature = Feature(scene, "Agent Payments Protocol (Preview)");
            await ShowAsync(scene, feature, 2000);
            await scene.MoveToAsync(feature.Locator("a, button").Filter(new() { HasTextString = "Enable" }).First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task FeedsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("feed-1", async () =>
        {
            await GoToAsync(scene, "Agent Feeds", "Settings", "Commerce");
            await ShowAsync(scene, scene.Page.GetByText("JSON lines:").First.Locator("xpath=.."), 1800);
            await ShowAsync(scene, scene.Page.GetByText("CSV:").First.Locator("xpath=.."), 1800);
            await ShowAsync(scene, scene.Page.Locator("p, div, li").Filter(new() { HasTextString = "items are in the feed" }).Last, 2200);
        });

        await scene.StepAsync("feed-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "ISite_AgentFeedSettings_SftpEnabled"), 2000);
            await ShowAsync(scene, scene.Page.GetByText("Not pushed yet.").First, 1800);
            await Heading(scene, "ACP Feed APIs").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { Has = Heading(scene, "ACP Feed APIs") }).Locator("p").First, 2500);
        });
    }
}
