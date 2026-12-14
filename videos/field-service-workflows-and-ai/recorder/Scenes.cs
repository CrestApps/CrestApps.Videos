using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Field Service: Workflows and AI Tools" video, one method per "clip" of storyboard.json. No AI chat is
/// used: the workflow editor and the profile editor are shown. The seeded workflow "Visit follow-up" is opened in clip 04.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-work-order-events", WorkOrderEventsAsync),
        ("04-visit-events", VisitEventsAsync),
        ("05-ai-tools", AiToolsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
