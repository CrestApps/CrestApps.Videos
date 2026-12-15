using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of "Contact Center Workforce AI Agent", one method per clip of storyboard.json. The answers are the
/// model's, live; 05-day and 06-adherence need the middle of the team's day (see the README).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agent", AgentAsync),
        ("04-forecasts", ForecastsAsync),
        ("05-day", DayAsync),
        ("06-adherence", AdherenceAsync),
        ("07-setup", SetupAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
