using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Store AI Agents: Catalog, Inventory and Marketing" video, one method per "clip" of storyboard.json.
/// The clips run in order on one copy of the site (restore seeded1), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-catalog", CatalogAsync),
        ("05-stock", StockAsync),
        ("06-coupon", CouponAsync),
        ("07-shop", ShopAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
