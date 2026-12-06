using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03-when marks the December return ready and reopens
/// it, 04-file to 06-accept work on the November return (file it, a rejection, a second submission, an acceptance), so
/// record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/taxation/returns";
    private const string Washington = "Washington sales and use tax";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-when", WhenAsync),
        ("04-file", FileAsync),
        ("05-reject", RejectAsync),
        ("06-accept", AcceptAsync),
        ("07-deploy", DeployAsync),
    ];

    // Nothing to prepare: the admin sign-in is saved by setup.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    // Opens the menu groups that are closed, then the link.
    private static async Task GoMenuAsync(Scene scene, string[] groups, string href)
    {
        foreach (var group in groups)
        {
            var button = NavButton(scene, group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 500);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(700);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static ILocator Period(Scene scene, string registration, string period)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = registration + " · " + period }).First;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator Panel(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextString = title }) }).First;

    private static ILocator Value(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextString = label }).First.Locator("xpath=following-sibling::dd[1]");

    private static ILocator Badge(Scene scene, string text)
        => scene.Page.Locator(".card-header .badge").Filter(new() { HasTextString = text }).First;

    private static ILocator Filing(Scene scene) => Panel(scene, "Electronic filing");

    // The form that records the answer of the last submission.
    private static ILocator Answer(Scene scene) => scene.Page.Locator("form[action$='/answer']").Last;

    private static async Task OpenFromListAsync(Scene scene, string period)
    {
        var row = Period(scene, Washington, period);
        await ScrollToAsync(row, "center");
        await scene.PauseAsync(900);
        await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }));
        await scene.PauseAsync(1200);
    }

    // Opens a period of the list that has a return, before the camera runs.
    private static async Task OpenReturnAsync(Scene scene, string period)
    {
        await scene.OpenAsync(List);
        await Period(scene, Washington, period).GetByRole(AriaRole.Link, new() { Name = "Open", Exact = true }).ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(600);
    }

    private static async Task TopAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
        await scene.PauseAsync(900);
    }

    private static async Task SetAsync(Scene scene, ILocator box, string value)
    {
        await scene.ClickAsync(box, pauseAfter: 200);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: 70);
        await scene.PauseAsync(500);
    }

    private static async Task WhenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("when-1", async () =>
        {
            await GoMenuAsync(scene, ["Commerce", "Taxation"], List);
            await scene.PauseAsync(900);
            await OpenFromListAsync(scene, "2026-12");
            await ShowAsync(scene, Badge(scene, "Draft"), "Draft", 2200);
            await ScrollToAsync(Filing(scene), "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Filing(scene).Locator("p.hint"), "Mark the return ready to file first", 3400);
        });

        await scene.StepAsync("when-2", async () =>
        {
            await ScrollToAsync(Button(scene, "Mark Ready to File"), "center");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Mark Ready to File"));
            await scene.PauseAsync(1500);
            await ScrollToAsync(Filing(scene), "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Filing(scene).Locator("p.hint"), "The period ends on 12/31/2026", 4200);
        });

        await scene.StepAsync("when-3", async () =>
        {
            await ScrollToAsync(Button(scene, "Reopen"), "center");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Reopen"));
            await scene.PauseAsync(1500);
            await TopAsync(scene);
            await ShowAsync(scene, Badge(scene, "Draft"), "Draft again", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.cancel").First);
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await OpenFromListAsync(scene, "2026-11");
            await ShowAsync(scene, Badge(scene, "Ready to file"), "Ready to file", 2000);
            await ScrollToAsync(Filing(scene), "center");
            await scene.PauseAsync(1000);
            var option = scene.Page.Locator("[id='EFileSubmissionRequest_Option']");
            await OpenListAsync(scene, option, rows: 2, pauseAfter: 2600);
            await CloseListAsync(scene, option);
            await ShowAsync(scene, Wrap(option), "File as", 4000);
        });

        await scene.StepAsync("file-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "File Electronically"));
            await scene.PauseAsync(1600);
            await TopAsync(scene);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("file-3", async () =>
        {
            await ScrollToAsync(Filing(scene), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Filing(scene).Locator("thead").First, "Submitted, channel, status", 2600);
            await ShowAsync(scene, Filing(scene).Locator("tbody tr").First, "Waiting for the agency's answer", 3400);
            await scene.ClickAsync(Filing(scene).GetByRole(AriaRole.Link, new() { Name = "Download" }).First, pauseAfter: 2500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task RejectAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenReturnAsync(scene, "2026-11");
        await ScrollToAsync(Filing(scene), "start");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rej-1", async () =>
        {
            var form = Answer(scene);
            await ScrollToAsync(form, "center");
            await scene.PauseAsync(1000);
            var agency = form.Locator("select[name=accepted]");
            await OpenListAsync(scene, agency, rows: 2, pauseAfter: 1800);
            await CloseListAsync(scene, agency);
            await PickAsync(scene, agency, "Rejected", pauseAfter: 900);
            await ShowAsync(scene, Wrap(agency), "The agency", 2200);
            await ShowAsync(scene, Wrap(form.Locator("input[name=filedOn]")), "Filed on", 1800);
            await SetAsync(scene, form.Locator("input[name=message]"), "Line Taxable sales does not match the deductions reported.");
            await ShowAsync(scene, Wrap(form.Locator("input[name=message]")), "Message", 2400);
        });

        await scene.StepAsync("rej-2", async () =>
        {
            await ScrollToAsync(Button(scene, "Record the Answer"), "center");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Record the Answer"));
            await scene.PauseAsync(1600);
            await ScrollToAsync(Filing(scene), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Filing(scene).Locator("tbody tr").First, "Rejected", 3200);
            await TopAsync(scene);
            await ShowAsync(scene, Badge(scene, "Ready to file"), "Still ready to file", 2400);
        });

        await scene.StepAsync("rej-3", async () =>
        {
            await ScrollToAsync(Button(scene, "File Electronically"), "center");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "File Electronically"));
            await scene.PauseAsync(1600);
            await ScrollToAsync(Filing(scene), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Filing(scene).Locator("tbody"), "Two submissions", 3600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task AcceptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenReturnAsync(scene, "2026-11");
        await ScrollToAsync(Filing(scene), "start");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            var form = Answer(scene);
            await ScrollToAsync(form, "center");
            await scene.PauseAsync(1000);
            var agency = form.Locator("select[name=accepted]");
            await OpenListAsync(scene, agency, rows: 2, pauseAfter: 1600);
            await CloseListAsync(scene, agency);
            await PickAsync(scene, agency, "Accepted", pauseAfter: 900);
            await ShowAsync(scene, Wrap(form.Locator("input[name=filedOn]")), "Filed on", 1800);
            await SetAsync(scene, form.Locator("input[name=confirmationNumber]"), "WA-2611-9031");
            await ShowAsync(scene, Wrap(form.Locator("input[name=confirmationNumber]")), "Confirmation number", 2400);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await ScrollToAsync(Button(scene, "Record the Answer"), "center");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Record the Answer"));
            await scene.PauseAsync(1600);
            await TopAsync(scene);
            await ShowAsync(scene, Badge(scene, "Filed"), "Filed", 2000);
            await ShowAsync(scene, Value(scene, "Filed on"), "Filed on", 2600);
            await ScrollToAsync(Filing(scene), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Filing(scene).Locator("tbody"), "Both submissions", 3600);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await ScrollToAsync(Panel(scene, "Payments"), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Panel(scene, "Payments"), "Payments", 2600);
            await ShowAsync(scene, Button(scene, "Amend"), "Amend", 3000);
        });

        await scene.HoldAsync(2);
    }

    private const string PlanName = "Taxes to another site";

    private static ILocator StepCard(Scene scene, string title)
        => scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextString = title }) }).First;

    // Opens the Add Step dialog on the Taxation tab.
    private static async Task OpenStepsAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalSteps']"), pauseAfter: 1400);
        await scene.ClickAsync(scene.Page.Locator("#modalSteps a.nav-link[href='#taxation']"), pauseAfter: 1400);
    }

    // Adds a step of the Taxation tab: its card, then Add, then Create.
    private static async Task AddStepAsync(Scene scene, string title, int hold = 2600)
    {
        await OpenStepsAsync(scene);
        var card = StepCard(scene, title);
        await ShowAsync(scene, card, title, hold);
        await scene.ClickAndWaitForNavigationAsync(card.Locator("a.btn"));
        await scene.PauseAsync(1200);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
        await scene.PauseAsync(1500);
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await GoMenuAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(900);
            var name = scene.Page.Locator("#Name");
            await scene.ClickAsync(name, pauseAfter: 300);
            await scene.TypeAsync(name, PlanName, delay: 60);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
            await scene.PauseAsync(1400);
            await AddStepAsync(scene, "Tax registrations", 3200);
            await ShowAsync(scene, scene.Page.Locator("li, tr").Filter(new() { HasTextString = "Tax registrations" }).Last, "The step in the plan", 2800);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await AddStepAsync(scene, "Tax returns", 3200);
            await AddStepAsync(scene, "E-file submissions", 3200);
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("dep-3", async () =>
        {
            await OpenStepsAsync(scene);
            await ShowAsync(scene, StepCard(scene, "Exemption certificates"), "Exemption certificates", 4200);
            await scene.ClickAsync(scene.Page.Locator("#modalSteps .modal-footer button").First, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalTargets']"), pauseAfter: 2000);
            await scene.ClickAsync(scene.Page.Locator("#modalTargets a.btn", new() { HasTextString = "Select" }).First, pauseAfter: 3000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(800);
            await GoMenuAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Import/Index");
            await scene.PauseAsync(3200);
        });

        await scene.HoldAsync(2);
    }
}
