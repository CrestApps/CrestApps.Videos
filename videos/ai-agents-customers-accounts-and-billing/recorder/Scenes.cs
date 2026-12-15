using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Back Office AI Agents: Customers, Accounts, Invoices and Balances" video, one method per "clip" of
/// storyboard.json. The clips run in order on one copy of the site (restore seeded3), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-customers", CustomersAsync),
        ("05-accounts", AccountsAsync),
        ("06-invoices", InvoicesAsync),
        ("07-balances", BalancesAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
