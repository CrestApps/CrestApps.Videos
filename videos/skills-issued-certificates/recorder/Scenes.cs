using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Skills: Issued certificates" video, one method per "clip" of storyboard.json. The clips run in
/// order on one copy of the site (restore seeded): the template made in 04 is the one 05 and 06 show.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-numbering", NumberingAsync),
        ("04-template", TemplateAsync),
        ("05-list", ListAsync),
        ("06-verify", VerifyAsync),
        ("07-withdraw", WithdrawAsync),
        ("08-automation", AutomationAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;
}
