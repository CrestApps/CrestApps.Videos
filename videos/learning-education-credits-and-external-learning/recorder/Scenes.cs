using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";
    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";
    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");
    public static string StatePath => Path.Combine(Root, "state.json");

    // The clips, in the order they are recorded: each one leaves what the next one uses.
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-types", TypesAsync),
        ("04-course", CourseAsync),
        ("05-learner", LearnerAsync),
        ("06-review", ReviewAsync),
        ("07-certifications", CertificationsAsync),
        ("08-automation", AutomationAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var scene = await Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);
        scene.Page.Dialog += (_, dialog) => _ = dialog.AcceptAsync();
        return scene;
    }

    // Signs the scene's browser in as another person, off camera.
    private static async Task SignInAsAsync(Scene scene, string userName)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName, input[name='LoginForm.UserName']").First.FillAsync(userName);
        await scene.Page.Locator("#LoginForm_Password, input[name='LoginForm.Password']").First.FillAsync("Password1!");
        await scene.Page.Locator("#LoginForm_Password, input[name='LoginForm.Password']").First.PressAsync("Enter");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
