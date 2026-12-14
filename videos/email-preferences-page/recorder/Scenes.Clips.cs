using System.Text.Json;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // The four links of the seed, read from the e-mails the site wrote (outside the repository); never shown on screen.
    private static string LinkPath(string name)
    {
        var links = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText("C:/cavideo/r4/L4/eprefs-links.json"));
        return links[name][BaseUrl.Length..];
    }

    // A visitor who is not signed in: there is no stored sign-in to load.
    private static Task<Scene> NewAnonymousSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, Path.Combine(Root, "no-sign-in.json"), Path.GetDirectoryName(directory), durations);

    private static ILocator PageHeading(Scene scene) => scene.Page.Locator("h1, h2").Filter(new() { HasNotTextString = "Your Subscriptions" }).First;

    private static ILocator Words(Scene scene, string text) => scene.Page.Locator("p, h1, h2, h3, label, .hint").Filter(new() { HasTextString = text }).First;

    private static ILocator PrimaryButton(Scene scene, string text) => scene.Page.GetByRole(AriaRole.Button, new() { Name = text, Exact = true }).First;

    private static async Task ScrollToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.Page.EvaluateAsync("() => window.scrollBy({ top: 80, behavior: 'smooth' })");
        await scene.PauseAsync(1200);
    }

    // ---- 03-list ----------------------------------------------------------------------------------------------

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync(LinkPath("A"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("one-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3000, PageHeading(scene));
            await ShowManyAsync(scene, 4500, Words(scene, "will stop getting Weekly News"));
        });

        await scene.StepAsync("one-2", async () =>
        {
            await ShowManyAsync(scene, 4500, PrimaryButton(scene, "Unsubscribe"));
            await ShowManyAsync(scene, 5500, PrimaryButton(scene, "Stop All Marketing E-mail"));
        });

        await scene.StepAsync("one-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(PrimaryButton(scene, "Unsubscribe"));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4500, PageHeading(scene), Words(scene, "won't get Weekly News any more"));
        });

        await scene.StepAsync("one-4", async () =>
        {
            await ShowManyAsync(scene, 4500, Words(scene, "Stop all our marketing e-mail too?"));
            await ShowManyAsync(scene, 5000, PrimaryButton(scene, "Stop All Marketing E-mail"));
        });
    }

    // ---- 04-subscriptions -------------------------------------------------------------------------------------

    private static async Task SubscriptionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync(LinkPath("A"));

        // The page of the clip before: Weekly News is switched off already, so the page is shown as that clip left it.
        await PrimaryButton(scene, "Unsubscribe").ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        var switches = scene.Page.Locator(".form-switch");

        await scene.StepAsync("sub-1", async () =>
        {
            await ScrollToAsync(scene, Words(scene, "Your Subscriptions"));
            await ShowManyAsync(scene, 3500, Words(scene, "Your Subscriptions"), Words(scene, "Choose what jamie.chen@example.com gets"));
            await ShowManyAsync(scene, 3000, switches.Nth(0));
            await ShowManyAsync(scene, 3000, switches.Nth(1));
            await ShowManyAsync(scene, 3000, switches.Nth(2));
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await scene.ClickAsync(switches.Nth(1).Locator("label"), pauseAfter: 1500);
            await scene.ClickAsync(switches.Nth(0).Locator("label"), pauseAfter: 1800);
            await scene.ClickAsync(PrimaryButton(scene, "Save Preferences"), pauseAfter: 600);
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(800);
            await ScrollToAsync(scene, Words(scene, "Your Subscriptions"));
            await ShowManyAsync(scene, 3500, Words(scene, "Your preferences are saved."));
            await ShowManyAsync(scene, 4500, Words(scene, "We sent an e-mail to"));
            await ShowManyAsync(scene, 4500, Words(scene, "Waiting for you to confirm"));
        });
    }

    // ---- 05-stopall -------------------------------------------------------------------------------------------

    private static async Task SignInAsync(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Login", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.FillAsync("#LoginForm_UserName", Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin");
        await scene.Page.FillAsync("#LoginForm_Password", Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!");
        await scene.Page.RunAndWaitForNavigationAsync(() => scene.Page.Locator("button[type=submit]:visible").First.ClickAsync());
    }

    private static async Task StopAllAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync(LinkPath("B"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("all-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, PageHeading(scene));
            await ShowManyAsync(scene, 5000, Words(scene, "will stop getting our news and offers"));
            await ShowManyAsync(scene, 3500, PrimaryButton(scene, "Unsubscribe"));
        });

        await scene.StepAsync("all-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(PrimaryButton(scene, "Unsubscribe"));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4000, PageHeading(scene));
            await ShowManyAsync(scene, 5500, Words(scene, "won't get our news and offers any more"));
        });

        await scene.StepAsync("all-3", async () =>
        {
            // The admin window: the person signs in off camera.
            await scene.OffCameraAsync(async () => await SignInAsync(scene));
            await scene.NavigateAsync("/Admin");
            await GoToCutAsync(scene, "Customers", "Commerce");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Priya Patel" }).Locator("a").First);
            await scene.PauseAsync(1500);
            await scene.Page.Locator("#AcceptsMarketing").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, scene.Page.Locator("#AcceptsMarketing"));
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Weekly News" }).Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 5000, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "priya.patel@example.com" }).First);
        });

        await scene.StepAsync("all-4", async () =>
        {
            await GoToCutAsync(scene, "Customers", "Commerce");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Priya Patel" }).Locator("a").First);
            await scene.PauseAsync(1200);
            var box = scene.Page.Locator("#AcceptsMarketing");
            await box.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 7000, box, scene.Page.Locator(".hint").Filter(new() { HasTextString = "The customer agreed to news and offers" }).First);
        });
    }

    // ---- 06-oldlink -------------------------------------------------------------------------------------------

    private static async Task OldLinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync(LinkPath("D"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("old-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 4000, PageHeading(scene));
            await ShowManyAsync(scene, 6000, Words(scene, "Use the unsubscribe link in a newer e-mail"));
        });

        await scene.StepAsync("old-2", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.NavigateAsync(LinkPath("C")));
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 4000, PageHeading(scene));
            await ShowManyAsync(scene, 4500, Words(scene, "no longer exists"));
            await ShowManyAsync(scene, 4500, PrimaryButton(scene, "Stop All Marketing E-mail"));
        });
    }
}
