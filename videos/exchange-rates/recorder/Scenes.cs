using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Exchange rates" video, one method per "clip" of storyboard.json. The clips run in order on one copy of
/// the site (restore seed1): each one builds on the rates the one before left.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-add", AddAsync),
        ("05-list", ListAsync),
        ("06-used", UsedAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
