using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the voice providers video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (one Azure OpenAI text-to-speech deployment); the clips enable the two providers and add their deployments.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-features", FeaturesAsync),
        ("04-deployment", DeploymentAsync),
        ("05-library", LibraryAsync),
        ("07-clone", CloneAsync),
    ];

    private static string SamplePath => Path.Combine(Root, "jamie-chen-sample.wav");

    // The made-up key is typed in a field that shows dots, like a password box.
    private const string HideKeyStyle = "#AIDeployment_ApiKey { -webkit-text-security: disc; }";

    private static ILocator FeatureCard(Scene scene, string description)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = description });

    private static async Task EnableFeatureAsync(Scene scene, string name, string description)
    {
        await scene.TypeAsync(scene.Page.Locator("#search-box"), name, delay: 90);
        await scene.PauseAsync(500);
        var card = FeatureCard(scene, description);
        await scene.HighlightAsync(card, null);
        await scene.PauseAsync(1500);
        await scene.ClearHighlightsAsync();
        await scene.ClickAndWaitForNavigationAsync(card.Locator("a").Filter(new() { HasTextString = "Enable" }).First);
        await scene.PauseAsync(900);
    }

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Features");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fea-1", async () => await EnableFeatureAsync(scene, "ElevenLabs", "ElevenLabs voices"));
        await scene.StepAsync("fea-2", async () => await EnableFeatureAsync(scene, "Cartesia", "Cartesia voices"));
    }

    private static async Task TickAsync(Scene scene, string feature, bool wanted)
    {
        var box = scene.Page.Locator($"#SelectedFeatures_{feature}");

        if (await box.IsCheckedAsync() != wanted)
        {
            await scene.ClickAsync(scene.Page.Locator($"label[for='SelectedFeatures_{feature}']"), pauseAfter: 350);
        }
    }

    // Makes the Cartesia deployment in a second tab that is not recorded.
    private static async Task AddCartesiaOffCameraAsync(Scene scene)
    {
        var page = await scene.Context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/ai/deployment/create/Cartesia");
        await page.Locator("#AIDeployment_ModelName").FillAsync("sonic-2");
        await page.Locator("#AIDeployment_Name").FillAsync("contoso-cartesia");
        await page.Locator("#AIDeployment_ApiKey").FillAsync("demo-key-not-real");

        foreach (var feature in new[] { "streaming", "textGeneration", "toolCalling" })
        {
            await page.Locator($"#SelectedFeatures_{feature}").UncheckAsync(new() { Force = true });
        }

        await page.Locator("#SelectedFeatures_textToSpeech").CheckAsync(new() { Force = true });
        await page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last.ClickAsync();
        await page.WaitForURLAsync("**/Admin/ai/deployments");
        await page.CloseAsync();
    }

    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/deployments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.ClickAsync(Link(scene, "Add Deployment"), pauseAfter: 900);
            var modal = scene.Page.Locator(".modal.show");
            await scene.HighlightAsync(modal.GetByText("ElevenLabs", new() { Exact = true }).First, null);
            await scene.HighlightAsync(modal.GetByText("Cartesia", new() { Exact = true }).First, null);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(modal.Locator("a[href$='/create/ElevenLabs']"));
            await scene.Page.AddStyleTagAsync(new() { Content = HideKeyStyle });
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#AIDeployment_ModelName"), "eleven_flash_v2_5", delay: 70);
            await scene.Page.Locator("#AIDeployment_Name").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#AIDeployment_Name"), "contoso-elevenlabs", delay: 70);
            await scene.ScrollAsync(0, 700);
            await scene.PauseAsync(500);
            await TickAsync(scene, "textToSpeech", true);
            await TickAsync(scene, "textGeneration", false);
            await TickAsync(scene, "streaming", false);
            await TickAsync(scene, "toolCalling", false);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("#AIDeployment_ApiKey"), pauseAfter: 400);
            await scene.TypeAsync(scene.Page.Locator("#AIDeployment_ApiKey"), "demo-key-not-real", delay: 90);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("dep-4", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#AIDeployment_Endpoint"), "Endpoint", 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("dep-5", async () =>
        {
            await scene.OffCameraAsync(() => AddCartesiaOffCameraAsync(scene));
            await scene.NavigateAsync("/Admin/ai/deployments");
            await scene.ClickAndWaitForNavigationAsync(Row(scene, "contoso-cartesia").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await scene.Page.AddStyleTagAsync(new() { Content = HideKeyStyle });
            await ShowAsync(scene, scene.Page.Locator("#AIDeployment_Endpoint"), "Endpoint", 1500);
            await ShowAsync(scene, scene.Page.Locator("#AIDeployment_ApiKey"), "API key", 1500);
        });
    }

    private static async Task DismissToastAsync(Scene scene)
    {
        var close = scene.Page.Locator(".oc-notify-toast-container .btn-close, .oc-notify-toast-container button").First;

        if (await close.IsVisibleAsync())
        {
            await scene.ClickAsync(close, pauseAfter: 500);
        }
    }

    private static async Task LibraryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/deployments");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lib-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/ai/voices"));
            await scene.ClickAsync(scene.Page.Locator("#DeploymentName"), pauseAfter: 600);
            await ShowAsync(scene, scene.Page.Locator(".alert-info").First, "A provider without a library", 2500);
        });

        await scene.StepAsync("lib-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#DeploymentName"), pauseAfter: 400);
            await scene.WaitForNavigationAsync(() => scene.Page.Locator("#DeploymentName").SelectOptionAsync("contoso-elevenlabs"));
            await scene.PauseAsync(800);
            await DismissToastAsync(scene);
            await scene.TypeAsync(scene.Page.Locator("#Query"), "warm", delay: 100);
            await scene.TypeAsync(scene.Page.Locator("#Language"), "en", delay: 100);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[title='Search']"));
        });

        await scene.StepAsync("lib-3", async () =>
        {
            await scene.PauseAsync(800);
            await scene.HighlightAsync(scene.Page.Locator(".oc-notify-toast-container .toast").First, null);
            await scene.HighlightAsync(scene.Page.Locator(".alert-info").First, null);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task CloneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/ai/voices?DeploymentName=contoso-elevenlabs");
        await scene.Page.WaitForTimeoutAsync(1500);
        await scene.Page.Locator(".oc-notify-toast-container").EvaluateAsync("e => e.remove()");
        await scene.StartCaptureAsync();

        var form = scene.Page.Locator("form[action$='/voices/clone']");

        await scene.StepAsync("cln-1", async () =>
        {
            await form.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#clone-name"), "Jamie Chen", delay: 90);
            await scene.TypeAsync(scene.Page.Locator("#clone-language"), "en", delay: 90);
            await scene.ClickAsync(scene.Page.Locator("#clone-sample"), pauseAfter: 300);
            await scene.Page.Locator("#clone-sample").SetInputFilesAsync(SamplePath);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("cln-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("A clear recording of one speaker").First, "A clear recording of one speaker", 3500);
        });

        await scene.StepAsync("cln-3", async () =>
        {
            await scene.MoveToAsync(form.Locator("button[type=submit]"));
            await scene.HighlightAsync(form.Locator("button[type=submit]"), null);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });
    }
}
