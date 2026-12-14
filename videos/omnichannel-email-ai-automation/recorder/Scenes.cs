using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Omnichannel AI Email Automation" video, one method per "clip" of storyboard.json.
/// The site is the one of README.md (restore ai-seeded).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-profile", ProfileAsync),
        ("04-entry-point", EntryPointAsync),
        ("05-load", LoadAsync),
    ];

    // Everything is seeded off camera before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await target.First.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(target.First, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }
}
