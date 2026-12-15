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

    private static ILocator FeatureRow(IPage page, string title) => page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*Select\\s+" + Regex.Escape(title) + "\\s"), Visible = true }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static async Task OpenAddConnectionAsync(Scene scene, string provider)
    {
        var add = Exact(scene.Page, "main a, main button, .ta-content a, .ta-content button", "Add Connection");
        await scene.ClickAsync(add, pauseAfter: 1500);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($".modal.show a[href$='/create/{provider}']"));
        await scene.PauseAsync(600);
    }

    private static async Task LeaveAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Cancel", Exact = true }).Or(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Cancel", Exact = true })).First);
        await scene.PauseAsync(800);
    }

    private static async Task EnableFeatureAsync(Scene scene, string search, string title)
    {
        var box = scene.Page.Locator("#search-box");
        await box.FillAsync("");
        await scene.ClickAsync(box, pauseAfter: 300);
        await scene.TypeAsync(box, search, 90);
        await scene.PauseAsync(1200);
        var row = FeatureRow(scene.Page, title);
        await ShowAsync(scene, row, title, 1800);
        await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Enable", Exact = true }));
        await scene.PauseAsync(1200);
    }

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fea-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Features");
            await scene.PauseAsync(800);
            var box = scene.Page.Locator("#search-box");
            await scene.ClickAsync(box, pauseAfter: 300);
            await scene.TypeAsync(box, "chat", 90);
            await scene.PauseAsync(1200);

            foreach (var title in new[] { "OpenAI Chat", "Ollama AI Chat", "Azure AI Inference Chat" })
            {
                var row = FeatureRow(scene.Page, title);
                await ShowAsync(scene, row, title, 1500);
            }

            foreach (var title in new[] { "OpenAI Chat", "Ollama AI Chat", "Azure AI Inference Chat" })
            {
                var row = FeatureRow(scene.Page, title);
                await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Enable", Exact = true }));
                await scene.PauseAsync(1000);
                await scene.Page.Locator("#search-box").FillAsync("chat");
                await scene.PauseAsync(600);
            }
        });

        await scene.StepAsync("fea-2", async () =>
        {
            await EnableFeatureAsync(scene, "Custom LLM", "Custom LLM (WebSocket)");
            await scene.PauseAsync(1500);
        });
    }

    private static async Task OpenAiAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("oai-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Provider Connections");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Exact(scene.Page, "main a, main button, .ta-content a, .ta-content button", "Add Connection"), pauseAfter: 1500);
            foreach (var name in new[] { "Azure AI Inference", "Custom LLM (WebSocket)", "Ollama", "OpenAI" })
            {
                await ShowAsync(scene, scene.Page.Locator(".modal.show .card, .modal.show .list-group-item, .modal.show .col").Filter(new() { HasTextString = name, Visible = true }).Last, name, 1300);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href$='/create/OpenAI']"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("oai-2", async () =>
        {
            await scene.ClickAsync(Field(scene, "AIProviderConnection_DisplayText"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIProviderConnection_DisplayText"), "Contoso DeepSeek", 70);
            await scene.PauseAsync(800);
            await ShowAsync(scene, Field(scene, "AIProviderConnection_Name"), "The technical name cannot be changed later", 3200);
        });

        await scene.StepAsync("oai-3", async () =>
        {
            var endpoint = Field(scene, "AIProviderConnection_Endpoint");
            await endpoint.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(endpoint, pauseAfter: 300);
            await scene.TypeAsync(endpoint, "https://api.deepseek.example.com/v1", 35);
            await ShowAsync(scene, endpoint, "The base address of the service's API", 3000);
        });

        await scene.StepAsync("oai-4", async () =>
        {
            var key = Field(scene, "AIProviderConnection_ApiKey");
            await scene.ClickAsync(key, pauseAfter: 300);
            await scene.TypeAsync(key, "demo-key-not-real", 60);
            await scene.PauseAsync(1200);
            await scene.Page.Locator("#AIProviderConnection_ApiKey").EvaluateAsync("e => { e.type = 'password'; }");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Contoso DeepSeek", Visible = true }).First, "Contoso DeepSeek", 3000);
        });
    }

    private static async Task OllamaAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("oll-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Provider Connections");
            await scene.PauseAsync(800);
            await OpenAddConnectionAsync(scene, "Ollama");
            await scene.ClickAsync(Field(scene, "AIProviderConnection_DisplayText"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIProviderConnection_DisplayText"), "Contoso local models", 70);
            await ShowAsync(scene, Field(scene, "AIProviderConnection_Name"), "Only a title and a technical name", 3600);
            await LeaveAsync(scene);
        });

        await scene.StepAsync("oll-2", async () =>
        {
            await OpenAddConnectionAsync(scene, "CustomLlm");
            await scene.ClickAsync(Field(scene, "AIProviderConnection_DisplayText"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIProviderConnection_DisplayText"), "Contoso collections agent", 70);
            await ShowAsync(scene, Field(scene, "AIProviderConnection_Name"), "The same two fields", 3600);
            await LeaveAsync(scene);
        });
    }

    private static async Task InferenceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("inf-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Provider Connections");
            await scene.PauseAsync(800);
            await OpenAddConnectionAsync(scene, "AzureAIInference");
            await scene.ClickAsync(Field(scene, "AIProviderConnection_DisplayText"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIProviderConnection_DisplayText"), "Contoso Foundry", 70);
            var endpoint = Field(scene, "AIProviderConnection_Endpoint");
            await endpoint.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(endpoint, pauseAfter: 300);
            await scene.TypeAsync(endpoint, "https://contoso.inference.example.com", 35);
            await ShowAsync(scene, endpoint, "The Endpoint of the inference service", 2800);
        });

        await scene.StepAsync("inf-2", async () =>
        {
            var type = Field(scene, "AIProviderConnection_AuthenticationType");
            await type.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, type, "Authentication type", 2200);
            await type.SelectOptionAsync(new SelectOptionValue { Label = "Managed identity" });
            await scene.PauseAsync(2600);
            await type.SelectOptionAsync(new SelectOptionValue { Label = "API Key" });
            await scene.PauseAsync(1200);
            var key = scene.Page.Locator("input[id*='ApiKey']").First;
            await scene.ClickAsync(key, pauseAfter: 300);
            await scene.TypeAsync(key, "demo-key-not-real", 60);
            await key.EvaluateAsync("e => { e.type = 'password'; }");
            await scene.PauseAsync(2200);
            await LeaveAsync(scene);
        });
    }

    private static async Task DeploymentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dpl-1", async () =>
        {
            await MenuAsync(scene, "Artificial Intelligence", "Deployments");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Exact(scene.Page, "main a, main button, .ta-content a, .ta-content button", "Add Deployment"), pauseAfter: 1500);
            foreach (var name in new[] { "OpenAI", "Ollama", "Azure AI Inference", "Custom LLM (WebSocket)" })
            {
                await ShowAsync(scene, scene.Page.Locator(".modal.show .card, .modal.show .list-group-item, .modal.show .col").Filter(new() { HasTextString = name, Visible = true }).Last, name, 1500);
            }
        });

        await scene.StepAsync("dpl-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href$='/create/OpenAI']"));
            await scene.ClickAsync(Field(scene, "AIDeployment_ModelName"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIDeployment_ModelName"), "deepseek-chat", 70);
            await scene.Page.Locator("#AIDeployment_Name").FillAsync("");
            await scene.ClickAsync(Field(scene, "AIDeployment_Name"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "AIDeployment_Name"), "contoso-deepseek-chat", 50);
            var connection = scene.Page.GetByLabel("Connection name");
            await connection.SelectOptionAsync(new SelectOptionValue { Label = "Contoso DeepSeek" });
            await ShowAsync(scene, connection, "The connection you just added", 2800);
        });

        await scene.StepAsync("dpl-3", async () =>
        {
            var card = scene.Page.Locator("label[for='SelectedFeatures_textGeneration']");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            await ShowAsync(scene, card, "Text conversation: ticked", 2200);
            await ShowAsync(scene, scene.Page.Locator("label[for='SelectedFeatures_toolCalling']"), "Tool calling: ticked", 2200);
            await ShowAsync(scene, scene.Page.Locator("label[for='SelectedFeatures_imageInput']"), "Vision: not for this model", 2600);
            await ShowAsync(scene, scene.Page.GetByText("Anything not declared here").First, "Only what you declare is offered and sent", 3600);
        });

        await scene.StepAsync("dpl-4", async () =>
        {
            var pricing = scene.Page.GetByText("Pricing", new() { Exact = true }).Last;
            await ShowAsync(scene, pricing, "Pricing is optional", 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "deepseek-chat", Visible = true }).First, "The model, its provider and its connection", 4200);
        });
    }
}
