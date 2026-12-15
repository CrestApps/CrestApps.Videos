using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "AI agents for content and media" video, one method per "clip" of storyboard.json. The clips run in
/// order on one copy of the site (restore seeded), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-content", ContentAsync),
        ("05-types", TypesAsync),
        ("06-structure", StructureAsync),
        ("07-media", MediaAsync),
        ("08-seo-search", SeoSearchAsync),
        ("09-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
