using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI agents, product feeds and your own assistant" video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-products", ProductsAsync),
        ("04-feed", FeedAsync),
        ("05-sftp", SftpAsync),
        ("06-api", ApiAsync),
        ("07-assistant", AssistantAsync),
        ("08-access", AccessAsync),
    ];

    /// <summary>
    /// Adds the Product Feed part to the Product type, the store's brand, a product without a photo, and the AI features (not recorded).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        // Stage "role": the Store manager role, with the three permissions of agentic commerce.
        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "role")
        {
            await Seed.SubmitAsync(page, "/Admin/Roles/Create", new() { ["RoleName"] = "Store manager" }, "css:form button.btn-primary[type=submit]");
            await Seed.SubmitAsync(
                page,
                "/Admin/Roles/Edit/Store%20manager",
                new() { ["Checkbox.ManageAgentFeeds"] = "true", ["Checkbox.ManageAgenticCommerceSettings"] = "true", ["Checkbox.ManageAgentPlatforms"] = "true" },
                "css:button[name=submit][value=Save]");
            await page.Context.CloseAsync();

            return;
        }

        await Seed.EnableAsync(page, "CrestApps.OrchardCore.AI", "CrestApps.OrchardCore.AI.WebMcp", "CrestApps.OrchardCore.AI.Agent");
        await Seed.SubmitAsync(page, "/Admin/ContentTypes/AddPartsTo/Product", new() { ["PartSelections[8].IsSelected"] = "true" }, "submit.Save");
        await Seed.SubmitAsync(page, "/Admin/Settings/product-feeds", new() { ["ISite.ProductFeedSettings.DefaultBrand"] = "Contoso" }, "css:button.btn-primary[type=submit]");
        await Seed.CreateAsync(page, "Product", new()
        {
            ["TitlePart.Title"] = "Gift Wrap",
            ["ProductPart.Price"] = "4",
            ["ProductPart.Sku"] = "WRAP-400",
            ["HtmlBodyPart.Html"] = "<p>Wraps one gift in recycled paper, with a ribbon.</p>",
        });

        await page.Context.CloseAsync();
    }
}
