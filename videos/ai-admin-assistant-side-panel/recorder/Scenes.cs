using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Admin assistant side panel" video, one method per "clip" of storyboard.json. The clips run in order
/// on one copy of the site (restore seeded), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-panel", PanelAsync),
        ("05-work", WorkAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
