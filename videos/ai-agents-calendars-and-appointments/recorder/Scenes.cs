using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Calendar AI Agents: Meetings, Appointments and Visitor Booking" video, one method per "clip" of
/// storyboard.json. The clips run in order on one copy of the site (restore seeded4), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-meetings", MeetingsAsync),
        ("05-appointments", AppointmentsAsync),
        ("06-setup", SetupAsync),
        ("07-visitors", VisitorsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
