using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Workforce: Scheduling Agent", one method per clip of storyboard.json. The clips run in order on one
/// copy of the site (restore agent), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agent", AgentAsync),
        ("04-draft", DraftAsync),
        ("05-publish", PublishAsync),
        ("06-cover", CoverAsync),
        ("07-open", OpenAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
