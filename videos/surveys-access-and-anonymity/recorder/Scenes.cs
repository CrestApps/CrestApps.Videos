using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video: the Access and Settings page of the sample survey "Customer satisfaction" (no responses yet), then
/// Settings, Surveys. The site has Surveys, User Audiences, the samples recipe, the audiences "Front desk staff" and "Night shift".
/// </summary>
public static partial class Scenes
{
    private const string Survey = "Customer satisfaction";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-survey", SurveyAsync),
        ("04-audience", AudienceAsync),
        ("05-anonymity", AnonymityAsync),
        ("06-when", WhenAsync),
        ("07-limits", LimitsAsync),
        ("08-retention", RetentionAsync),
        ("09-settings", SettingsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 22)
    {
        await scene.ClickAsync(box, pauseAfter: 100);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(150);
    }

    private static ILocator Wrap(ILocator input)
        => input.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper') or contains(@class,'mb-3') or contains(@class,'form-check') or contains(@class,'form-group')][1]");

    private static async Task OpenAccessAsync(Scene scene)
    {
        await scene.NavigateAsync("/Admin/surveys");
        await scene.PauseAsync(900);
        var row = Item(scene, Survey);
        await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Access and Settings" }).First);
        await scene.PauseAsync(1200);
    }

    // The page without the narrated walk: used off camera to reach the card a clip starts at.
    private static async Task OpenAccessQuietAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.NavigateAsync("/Admin/surveys");
            var row = Item(scene, Survey);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 300);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Access and Settings" }).First);
        });
    }

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextString = title }) }).First;

    private static async Task SurveyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sur-1", async () =>
        {
            await OpenAccessAsync(scene);
        });

        await scene.StepAsync("sur-2", async () =>
        {
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_Title")), "Title", 1600);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_Name")), "Technical name", 1600);
            await TypeInAsync(scene, scene.Page.Locator("#Survey_Description"), "Sent after every visit.");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_Description")), "Notes", 1400);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_Tags")), "Tags", 1800);
        });
    }

    private static async Task AudienceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccessQuietAsync(scene);
        await scene.StartCaptureAsync();

        var audience = scene.Page.Locator("#Survey_Audience");

        await scene.StepAsync("aud-1", async () =>
        {
            await ScrollToAsync(audience, "center");
            await scene.PauseAsync(1000);
            await OpenListAsync(scene, audience, 5, 4200);
            await CloseListAsync(scene, audience);
        });

        await scene.StepAsync("aud-2", async () =>
        {
            await PickAsync(scene, audience, "Members of chosen audiences", 1200);
            var first = scene.Page.Locator("#Survey_AudienceIds_0");
            await ScrollToAsync(first, "center");
            await scene.PauseAsync(700);
            await scene.ClickAsync(first, pauseAfter: 1500);
            await scene.ClickAsync(first, pauseAfter: 600);
            await PickAsync(scene, audience, "Anyone with the link", 1500);
        });

        await scene.StepAsync("aud-3", async () =>
        {
            var captcha = scene.Page.Locator("#Survey_RequireCaptcha");
            await ScrollToAsync(captcha, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, Wrap(captcha), "CAPTCHA", 3600);
        });

        await scene.StepAsync("aud-4", async () =>
        {
            var statement = scene.Page.Locator("#Survey_Statement");
            await ScrollToAsync(statement, "center");
            await scene.PauseAsync(500);
            await TypeInAsync(scene, statement, "I agree that my answers are used to improve the service.", 20);
            await scene.PauseAsync(2000);
        });
    }

    private static async Task AnonymityAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccessQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ano-1", async () =>
        {
            var anon = scene.Page.Locator("#Survey_Anonymity");
            await ScrollToAsync(anon, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, anon, 3, 3500);
            await CloseListAsync(scene, anon);
            await ShowAsync(scene, Wrap(anon), "Anonymity", 3200);
        });

        await scene.StepAsync("ano-2", async () =>
        {
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_CollectIpAddress")), "IP address", 4000);
        });

        await scene.StepAsync("ano-3", async () =>
        {
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_MinimumGroupSize")), "Minimum group size", 4500);
        });
    }

    private static async Task WhenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccessQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("whe-1", async () =>
        {
            var opens = scene.Page.Locator("#Survey_Opens");
            await ScrollToAsync(opens, "center");
            await scene.PauseAsync(800);
            await scene.ClickAsync(opens, pauseAfter: 200);
            await opens.FillAsync("2026-12-06T08:00");
            await scene.PauseAsync(900);
            var closes = scene.Page.Locator("#Survey_Closes");
            await scene.ClickAsync(closes, pauseAfter: 200);
            await closes.FillAsync("2027-01-31T18:00");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("whe-2", async () =>
        {
            var use = scene.Page.Locator("#Survey_UseSchedule");
            await ScrollToAsync(use, "center");
            await scene.PauseAsync(600);
            await scene.ClickAsync(use, pauseAfter: 1400);
            await ScrollToAsync(scene.Page.Locator("#Survey_Days_1__Mode"), "center");
            await scene.PauseAsync(1200);
            await PickAsync(scene, scene.Page.Locator("#Survey_Days_6__Mode"), "Closed", 700);
            await PickAsync(scene, scene.Page.Locator("#Survey_Days_0__Mode"), "Closed", 700);
            await PickAsync(scene, scene.Page.Locator("#Survey_Days_1__Mode"), "Between", 700);
            await scene.Page.Locator("#Survey_Days_1__From").FillAsync("08:00");
            await scene.Page.Locator("#Survey_Days_1__To").FillAsync("18:00");
            await scene.PauseAsync(2500);
            await scene.ClickAsync(use, pauseAfter: 900);
        });

        await scene.StepAsync("whe-3", async () =>
        {
            var idle = scene.Page.Locator("#Survey_IncompleteExpiryHours");
            await ScrollToAsync(idle, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(idle), "Abandon after", 4200);
        });
    }

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccessQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lim-1", async () =>
        {
            var count = scene.Page.Locator("#Survey_LimitCounts");
            await ScrollToAsync(count, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, count, 2, 2200);
            await CloseListAsync(scene, count);
            await TypeInAsync(scene, scene.Page.Locator("#Survey_LimitTotal"), "1");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_LimitPerDay")), "A day, a week, a month", 3200);
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Survey_CooldownMinutes")), "Wait between responses", 4500);
        });

        await scene.StepAsync("lim-3", async () =>
        {
            var uniq = scene.Page.Locator("#Survey_Uniqueness");
            await ScrollToAsync(uniq, "center");
            await scene.PauseAsync(700);
            await OpenListAsync(scene, uniq, 4, 4500);
            await CloseListAsync(scene, uniq);
            await ShowAsync(scene, Wrap(uniq), "Recognize respondents by", 2500);
        });

        await scene.StepAsync("lim-4", async () =>
        {
            var max = scene.Page.Locator("#Survey_MaxResponses");
            await ScrollToAsync(max, "center");
            await scene.PauseAsync(500);
            await TypeInAsync(scene, max, "500");
            await ShowAsync(scene, Wrap(max), "Most responses", 3500);
        });
    }

    private static async Task RetentionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenAccessQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ret-1", async () =>
        {
            var days = scene.Page.Locator("#Survey_RetentionDays");
            await ScrollToAsync(days, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, days, "365");
            await ShowAsync(scene, Wrap(days), "Keep responses for", 3200);
        });

        await scene.StepAsync("ret-2", async () =>
        {
            var action = scene.Page.Locator("#Survey_RetentionAction");
            await OpenListAsync(scene, action, 2, 3800);
            await CloseListAsync(scene, action);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(3200);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await scene.NavigateAsync("/Admin/Settings/surveys");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var min = scene.Page.Locator("#ISite_SurveySettings_MinimumGroupSizeFloor");
            await ScrollToAsync(min, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(min), "Smallest group size allowed", 4200);
        });

        await scene.StepAsync("set-3", async () =>
        {
            var card = scene.Page.Locator("#ISite_SurveySettings_MaxUploadMegabytes").Locator("xpath=ancestor::div[contains(@class,'card')][1]");
            await ScrollToAsync(card, "start");
            await scene.PauseAsync(800);
            await ShowAsync(scene, card, "Responding", 5000);
        });
    }
}
