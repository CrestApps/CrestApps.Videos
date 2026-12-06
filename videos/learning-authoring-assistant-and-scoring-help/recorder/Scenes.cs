using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Learning: The Authoring Assistant and Scoring Help" video, one method per "clip" of storyboard.json.
/// The site is the Learning site with the seed of README.md (the AI features on, no tutor profile yet).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-outline", OutlineAsync),
        ("04-questions", QuestionsAsync),
        ("05-rubric", RubricAsync),
        ("06-scoring", ScoringAsync),
        ("07-access", AccessAsync),
    ];

    // Everything is seeded through the pages before recording (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await target.ScrollIntoViewIfNeededAsync();
                await scene.HighlightAsync(target, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(Exact(text)).First;

}
