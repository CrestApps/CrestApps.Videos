using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Workforce: Requests Agent", one method per clip of storyboard.json. The clips run in order on one
/// copy of the site (restore agent2), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agent", AgentAsync),
        ("04-requests", RequestsAsync),
        ("05-balances", BalancesAsync),
        ("06-trades", TradesAsync),
        ("07-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
