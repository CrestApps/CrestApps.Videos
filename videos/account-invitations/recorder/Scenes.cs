using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Inviting people to an account" video, one method per "clip" of storyboard.json. The clips run in
/// order on one copy of the seeded site (restore "seeded"): each one builds on what the one before changed.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-members", MembersAsync),
        ("04-invite", InviteAsync),
        ("06-accept", AcceptAsync),
        ("07-links", LinksAsync),
        ("08-workflow", WorkflowAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
