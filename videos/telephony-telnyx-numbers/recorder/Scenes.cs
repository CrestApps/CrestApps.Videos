using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. The Telnyx Numbers page is recorded as the admin
/// of a site that has a made-up API key, so the list is empty and the page says why.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-buy", BuyAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-settings").First, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("#left-nav button.oc-navigation-admin-settings-communication").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/telnyx/numbers"));
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.Locator(".toast .btn-close").First, pauseAfter: 500);
            await ShowAsync(scene, scene.Page.Locator("span.text-muted").Filter(new() { HasTextString = "billed by Telnyx" }).First, "The numbers on the Telnyx account", 2600);
            await ShowAsync(scene, scene.Page.Locator("#layout-content a[href$='/telnyx/numbers/search'], main a[href$='/telnyx/numbers/search']").First, "Buy a Number", 1800);
        });

        await scene.StepAsync("lst-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Nothing here!").First.Locator("xpath=ancestor::*[self::div or self::li][1]"), "No numbers yet", 3800);
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/telnyx/numbers"));
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator(".message, .alert, .notification").Filter(new() { HasTextString = "Telnyx did not list" }).First, "The Telnyx message", 3800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task BuyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/telnyx/numbers");
        await scene.Page.WaitForSelectorAsync(".toast .btn-close");
        await scene.Page.Locator(".toast .btn-close").First.ClickAsync();
        await scene.PauseAsync(600);
        await scene.StartCaptureAsync();

        await scene.StepAsync("buy-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#layout-content a[href$='/telnyx/numbers/search'], main a[href$='/telnyx/numbers/search']").First);
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.GetByText("Search for a number to buy.").First, "The list starts empty", 1200);
            await ShowAsync(scene, Fld(scene, "CountryCode"), "Country", 1100);
            await ShowAsync(scene, Fld(scene, "AreaCode"), "Area code", 1100);
            await ShowAsync(scene, Fld(scene, "City"), "City", 1100);
            await ShowAsync(scene, Fld(scene, "Region"), "State", 1100);
            await ShowAsync(scene, Fld(scene, "Contains"), "Contains", 1300);
            await scene.ClickAsync(Fld(scene, "CountryCode"), pauseAfter: 300);
            await Fld(scene, "CountryCode").FillAsync("");
            await scene.TypeAsync(Fld(scene, "CountryCode"), "US", delay: 120);
            await scene.TypeAsync(Fld(scene, "AreaCode"), "555", delay: 120);
            await scene.TypeAsync(Fld(scene, "City"), "Springfield", delay: 90);
        });

        await scene.StepAsync("buy-2", async () =>
        {
            // Can text starts ticked: untick and tick it again so the choice is seen.
            await scene.ClickAsync(scene.Page.Locator("label[for=Sms]").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("label[for=Sms]").First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form[action$='/telnyx/numbers/search'] button[type=submit]").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("buy-3", async () =>
        {
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("buy-4", async () =>
        {
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }
}
