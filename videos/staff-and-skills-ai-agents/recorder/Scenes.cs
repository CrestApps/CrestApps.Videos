using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Staff and Skills AI Agents" video, one method per "clip" of storyboard.json. The clips run in
/// order on one copy of the site (restore seeded), with live answers from the model: each chat answer is waited for off
/// camera and printed to the console, so the lane can match the narration to it.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-staff", StaffAsync),
        ("05-teams", TeamsAsync),
        ("06-skills", SkillsAsync),
        ("07-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
