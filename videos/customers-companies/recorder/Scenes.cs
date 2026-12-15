using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Customers video, one method per "clip" of storyboard.json.
/// </summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5504";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-find", FindAsync),
        ("04-edit", EditAsync),
        ("05-addresses", AddressesAsync),
        ("06-settings", SettingsAsync),
        ("07-privacy", PrivacyAsync),
        ("08-account", AccountAsync),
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

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string state = null)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, state ?? StatePath, Path.GetDirectoryName(directory), durations);

    // Nothing to prepare: the site is restored from its seeded copy (see README.md).
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // Signs a fake buyer in and keeps the sign-in for the clip that shows their account.
    private static async Task<string> BuyerStateAsync(IBrowser browser, string user)
    {
        var path = Path.Combine(Root, $"state-{user}.json");
        var buyer = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await buyer.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await buyer.StorageStateAsync(new() { Path = path });
        await buyer.CloseAsync();
        return path;
    }
}
