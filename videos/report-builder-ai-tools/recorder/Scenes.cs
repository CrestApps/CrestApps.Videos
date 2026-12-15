using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Report AI tools" video, one method per "clip" of storyboard.json. The clips run in order on one
/// copy of the site (restore seeded), with live answers from the model: 06-build makes the report 08-share shares and
/// deletes.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-tools", ToolsAsync),
        ("04-run", RunAsync),
        ("05-query", QueryAsync),
        ("06-build", BuildAsync),
        ("07-views", ViewsAsync),
        ("08-share", ShareAsync),
        ("09-subscriptions", SubscriptionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
