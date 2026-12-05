using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Agentic commerce for administrators" video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-features", FeaturesAsync),
        ("04-recipes", RecipesAsync),
        ("05-permissions", PermissionsAsync),
        ("06-linking", LinkingAsync),
        ("07-tasks", TasksAsync),
        ("08-deploy", DeployAsync),
        ("09-dashboard", DashboardAsync),
        ("09-tools", ToolsAsync),
    ];

    // Where the stage "agents" leaves the platform's API key, for the off-camera order (never committed).
    private static string KeyFile { get; } = Environment.GetEnvironmentVariable("VIDEO_KEY_FILE") ?? "C:/cavideo/r4/L4/agent-key.txt";

    /// <summary>
    /// Adds the demo store (a shipping zone, a product, the Store manager role and an empty deployment plan); with
    /// VIDEO_STAGE=agents, after the sample recipe has run, adds the platform Tailspin Shopper with a key (not recorded).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "agents")
        {
            await Seed.SubmitAsync(
                page,
                "/Admin/Roles/Edit/Store%20manager",
                new() { ["Checkbox.ManageAgentFeeds"] = "true", ["Checkbox.ManageAgenticCommerceSettings"] = "true", ["Checkbox.ManageAgentPlatforms"] = "true" },
                "css:button[name=submit][value=Save]");

            await page.GotoAsync(BaseUrl + "/Admin/commerce/ai-agents/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("#AgentPlatform_Name").FillAsync("Tailspin Shopper");
            await page.Locator("#AgentPlatform_Description").FillAsync("Tailspin's shopping agent (UCP and ACP).");
            await page.Locator("#protocol-ucp").CheckAsync();
            await page.Locator("#protocol-acp").CheckAsync();
            await page.Locator("#AgentPlatform_TestMode").CheckAsync();
            await page.Locator("#AgentPlatform_ProfileUrl").FillAsync("https://shopper.tailspin.example.com/.well-known/ucp");
            await page.RunAndWaitForNavigationAsync(() => page.Locator("button.btn-primary[type=submit]:not([formaction])").First.ClickAsync());

            await page.GotoAsync(BaseUrl + "/Admin/commerce/ai-agents");
            var edit = await page.Locator("li.item").Filter(new() { HasTextString = "Tailspin Shopper" }).Locator("a[href*='/ai-agents/edit/']").First.GetAttributeAsync("href");
            await page.GotoAsync(BaseUrl + edit, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.RunAndWaitForNavigationAsync(() => page.Locator("button").Filter(new() { HasTextString = "New API Key" }).First.ClickAsync());
            var text = await page.Locator(".toast, .alert").Filter(new() { HasTextString = "agk_" }).First.InnerTextAsync();
            File.WriteAllText(KeyFile, Regex.Match(text, @"agk_[A-Za-z0-9_\-]+").Value);
            Console.WriteLine("Created Tailspin Shopper with a key");
            await page.Context.CloseAsync();

            return;
        }

        // Stage "placement": places the editor of the Sales Summary widget's settings, which the product leaves out.
        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "placement")
        {
            await Seed.EnableAsync(page, "OrchardCore.Placements");
            await page.GotoAsync(BaseUrl + "/Admin/Placements/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("#ShapeType").FillAsync("SalesSummaryPart_Edit");
            await page.EvaluateAsync("() => document.querySelector('.CodeMirror').CodeMirror.setValue('[{\"place\":\"Content:5\"}]')");
            await page.RunAndWaitForNavigationAsync(() => page.Locator("button.btn-primary[name=submit][value=Save]").ClickAsync());
            await page.Context.CloseAsync();

            return;
        }

        // Stage "plan": the empty deployment plan (kept apart because the other seeds run only once).
        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "plan")
        {
            await Seed.SubmitAsync(page, "/Admin/DeploymentPlan/Create", new() { ["Name"] = "Agent platforms to staging" }, "css:button.btn-primary.create");
            await page.Context.CloseAsync();

            return;
        }

        await page.GotoAsync(BaseUrl + "/Admin/shipping/zones");

        if (await page.Locator("a[href*='/zones/edit/']").CountAsync() == 0)
        {
            await Seed.SubmitAsync(page, "/Admin/shipping/zones/create", new() { ["ShippingZone.Name"] = "Everywhere", ["ShippingZone.RestOfWorld"] = "true" }, "css:button.btn-primary[type=submit]");
            await page.GotoAsync(BaseUrl + "/Admin/shipping/zones");
        }

        var zone = (await page.Locator("a[href*='/zones/edit/']").First.GetAttributeAsync("href")).Split('/').Last();
        await page.GotoAsync(BaseUrl + $"/Admin/shipping/zones/edit/{zone}");

        if (!(await page.Locator("body").InnerTextAsync()).Contains("Standard shipping"))
        {
            await Seed.SubmitAsync(page, $"/Admin/shipping/zones/{zone}/methods/create/Flat", new() { ["ShippingMethod.Name"] = "Standard shipping", ["ShippingMethod.Amount"] = "6" }, "css:button.btn-primary[type=submit]");
        }

        await Seed.CreateAsync(page, "Product", new()
        {
            ["TitlePart.Title"] = "Steel Water Bottle",
            ["ProductPart.Price"] = "19",
            ["ProductPart.Sku"] = "BOTTLE-300",
            ["HtmlBodyPart.Html"] = "<p>Keeps drinks cold for a day and hot for twelve hours.</p>",
        });

        await Seed.SubmitAsync(page, "/Admin/Roles/Create", new() { ["RoleName"] = "Store manager" }, "css:form button.btn-primary[type=submit]");
        await page.Context.CloseAsync();
    }
}
