using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI agents for users, security and settings" video, one method per "clip" of storyboard.json.
/// The clips run in order on one copy of the site (restore seeded), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-users", UsersAsync),
        ("05-security", SecurityAsync),
        ("06-settings", SettingsAsync),
        ("07-design", DesignAsync),
        ("08-tenants", TenantsAsync),
        ("09-workflows", WorkflowsAsync),
        ("10-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
