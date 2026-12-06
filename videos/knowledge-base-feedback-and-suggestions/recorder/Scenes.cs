using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 03 and 04 read as a signed-out visitor, 05 and 07 work as the admin,
/// 06 as the customer jamie. 03 gives the one answer of the recorder's own browser on "Return an item", so record on a site that has not
/// had it, and keep the clips in order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-answer", AnswerAsync),
        ("04-order", OrderAsync),
        ("05-report", ReportAsync),
        ("06-request", RequestAsync),
        ("07-reply", ReplyAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    private static ILocator Section(Scene scene, string heading)
        => scene.Page.Locator("section").Filter(new() { Has = scene.Page.Locator("h2 a", new() { HasTextString = heading }) }).First;

    private static ILocator Feedback(Scene scene) => scene.Page.Locator("#kb-feedback").First;

    private static ILocator HeadingBlock(Scene scene, string heading)
        => scene.Page.Locator("h2, h3").Filter(new() { HasTextString = heading }).First;

    private static async Task AnswerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/help/return-an-item");
        await scene.StartCaptureAsync();

        await scene.StepAsync("an-1", async () =>
        {
            await scene.PauseAsync(800);
            await ScrollToAsync(Feedback(scene), "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Feedback(scene), "Was this helpful?", 3200);
        });

        await scene.StepAsync("an-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Feedback(scene).Locator("button[value=false]").First);
            await scene.PauseAsync(900);
            await ScrollToAsync(Feedback(scene), "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, Feedback(scene).Locator("span.hint").First, "Optional, and nobody replies", 2600);
            await TypeInAsync(scene, scene.Page.Locator("#kb-feedback-comment"), "How long does the refund take?", 60);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("an-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Feedback(scene).Locator("button[type=submit]").Last);
            await scene.PauseAsync(900);
            await ScrollToAsync(Feedback(scene), "center");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Feedback(scene), "One answer per browser and article", 3600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/");
        await scene.StartCaptureAsync();

        await scene.StepAsync("or-1", async () =>
        {
            await scene.NavigateAsync("/help");
            await scene.PauseAsync(1200);
            await ScrollToAsync(Section(scene, "Orders"), "start");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Section(scene, "Orders"), "Track your order has the most Yes answers", 3600);
            await ScrollToAsync(Section(scene, "Passwords"), "center");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Section(scene, "Passwords"), "Unlock your account is above Reset your password", 3600);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rp-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Reports"), pauseAfter: 700);
            await scene.ClickAsync(NavButton(scene, "General"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Reports/view/knowledge-base-feedback']").First);
            await scene.Page.WaitForSelectorAsync("text=Summary");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Last 30 Days" }).First, "The days to report", 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Show" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, HeadingBlock(scene, "Summary").Locator("xpath=.."), "Summary", 3600);
        });

        await scene.StepAsync("rp-2", async () =>
        {
            await ScrollToAsync(HeadingBlock(scene, "By article"), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("table").First, "The least helpful first", 3600);
        });

        await scene.StepAsync("rp-3", async () =>
        {
            await ScrollToAsync(HeadingBlock(scene, "By category"), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("table").Nth(1), "By category", 3400);
        });

        await scene.StepAsync("rp-4", async () =>
        {
            await ScrollToAsync(HeadingBlock(scene, "What was missing"), "start");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("table").Nth(2), "What was missing, newest first", 4200);
        });

        await scene.StepAsync("rp-5", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Export CSV" }).First, "Export to a file", 2600);
            await GoMenuAsync(scene, "Reports", "/Admin/reports/designs");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First, pauseAfter: 1600);

            var modal = scene.Page.Locator(".modal.show").First;
            await scene.ClickAsync(modal.Locator("a, button").Filter(new() { HasTextString = "Knowledge Base" }).First, pauseAfter: 1200);
            var card = modal.Locator("div").Filter(new() { Has = scene.Page.Locator("h3, h4, h5, h6", new() { HasTextString = "Knowledge article feedback" }) }).Last;
            await ShowAsync(scene, card, "Knowledge article feedback", 3000);
            await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 3200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task RequestAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/");

        // jamie signs in before the capture starts.
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync("jamie");
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.GotoAsync(BaseUrl + "/account");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rq-1", async () =>
        {
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/account/requests']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/account/requests/new']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.card").Filter(new() { HasTextString = "A question or a problem with a product" }).First);
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Password", 70);
            await TypeInAsync(scene, scene.Page.Locator("#Body"), "I forgot my password and cannot sign in", 55);
            await scene.Page.WaitForSelectorAsync("#ticket-articles-Body:not([hidden])");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("#ticket-articles-Body"), "Help articles that may answer it", 3600);
        });

        await scene.StepAsync("rq-2", async () =>
        {
            var link = scene.Page.Locator("#ticket-articles-Body a").Filter(new() { HasTextString = "Reset your password" }).First;
            await link.EvaluateAsync("a => a.target = '_self'");
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(3200);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(1200);

            if (string.IsNullOrEmpty(await scene.Page.Locator("#Body").InputValueAsync()))
            {
                await scene.OffCameraAsync(async () =>
                {
                    await scene.Page.Locator("#TitlePart_Title").FillAsync("Password");
                    await scene.Page.Locator("#Body").PressSequentiallyAsync("I forgot my password and cannot sign in", new() { Delay = 20 });
                    await scene.Page.WaitForSelectorAsync("#ticket-articles-Body:not([hidden])");
                });
            }

            await scene.PauseAsync(2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReplyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ry-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Service Desk"), pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/tickets']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "How do I return a jacket?" }).First);
            await scene.PauseAsync(1000);
            var box = scene.Page.Locator("#ticket-reply-body");
            await ScrollToAsync(box, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, box, "You can return an item within 30 days", 55);
            await scene.Page.WaitForSelectorAsync("#ticket-articles-ticket-reply-body:not([hidden])");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("#ticket-articles-ticket-reply-body"), "Help articles that may answer it", 3400);
        });

        await scene.StepAsync("ry-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#ticket-articles-ticket-reply-body button").First, pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator("#ticket-reply-body"), "The title and the address are added", 3800);
        });

        await scene.StepAsync("ry-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/tickets']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Member discount not applied" }).First);
            await scene.PauseAsync(1000);
            var box = scene.Page.Locator("#ticket-reply-body");
            await ScrollToAsync(box, "center");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, box, "member discounts for your order", 55);
            await scene.Page.WaitForSelectorAsync("#ticket-articles-ticket-reply-body:not([hidden])");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("#ticket-articles-ticket-reply-body"), "Member discounts is not offered", 3400);
            await scene.ClickAsync(scene.Page.Locator("label[for=ticket-reply-note]").First, pauseAfter: 900);
            await TypeInAsync(scene, box, "member discounts for your order", 55);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("#ticket-articles-ticket-reply-body"), "Now it is offered", 3600);
        });

        await scene.HoldAsync(2);
    }
}
