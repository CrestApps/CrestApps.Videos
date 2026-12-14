using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Field Service Setup Agent" video, one method per "clip" of storyboard.json. The clips run in order
/// on one copy of the site (restore seeded), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-capabilities", CapabilitiesAsync),
        ("04-settings", SettingsAsync),
        ("05-agreements", AgreementsAsync),
        ("06-territories", TerritoriesAsync),
        ("07-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
