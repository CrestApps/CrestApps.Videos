using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "CRM AI Agents: Activities, Leads, Setup and Customer Service" video, one method per "clip" of
/// storyboard.json. The clips run in order on one copy of the site (restore seeded2), with live answers from the model.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-agents", AgentsAsync),
        ("04-crm", CrmAsync),
        ("05-setup", SetupAsync),
        ("06-service", ServiceAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
