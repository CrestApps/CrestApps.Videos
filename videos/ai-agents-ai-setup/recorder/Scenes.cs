using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI agents for AI setup" video, one method per "clip" of storyboard.json. The clips run in order on
/// one copy of the site (restore agents-seeded), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-profiles", ProfilesAsync),
        ("05-models", ModelsAsync),
        ("06-integrations", IntegrationsAsync),
        ("07-operations", OperationsAsync),
        ("09-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
