using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "User Audiences" video, one method per "clip" of storyboard.json. The clips run in order on one copy
/// of the site (restore seeded): the audience made in 04 is the one 05 and 06 open.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-teams-skills", TeamsSkillsAsync),
        ("05-people", PeopleAsync),
        ("06-staff", StaffAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
