using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Contact Center AI Agents" video, one method per "clip" of storyboard.json. The clips run in order
/// on one copy of the site (restore seeded3), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-setup", SetupAsync),
        ("05-supervisor", SupervisorAsync),
        ("06-workspace", WorkspaceAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
