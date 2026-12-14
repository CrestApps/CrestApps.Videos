using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Store AI Agents: Orders, Payments, Fulfillment and Bookings" video, one method per "clip" of
/// storyboard.json. The clips run in order on one copy of the site (restore seeded2), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-orders", OrdersAsync),
        ("05-fulfillment", FulfillmentAsync),
        ("06-payments", PaymentsAsync),
        ("07-bookings", BookingsAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
