using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video: what a respondent sees. Customer satisfaction (two pages, a statement, a web link with a password),
/// the General knowledge quiz, the Lunch poll, a closed survey, a survey for signed-in users, and the user jamie.chen.
/// </summary>
public static partial class Scenes
{
    private const string Customer = "OIr8crjG_0sP_ieWEqzkzw";
    private const string Members = "WVg_LHf9rIYqH6YYUusYLq";
    private const string Quiz = "zNiT-c9XpcFXHY1jMp0HiQ";
    private const string Spring = "9bmISKLzRNuEDwRwRY2AQQ";
    private const string Pulse = "GqMuGE_bRC8Y3FY_2ffoaQ";
    private const string Poll = "NdUuUSTdRF7K2Ar4yUzMSQ";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-answer", AnswerAsync),
        ("05-resume", ResumeAsync),
        ("06-ending", EndingAsync),
        ("07-messages", MessagesAsync),
        ("08-my", MyAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    private static async Task SaveSignInAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State(user) });
        await context.CloseAsync();
    }

    public static async Task PrepareAsync(IBrowser browser)
    {
        await SaveSignInAsync(browser, "jamie.chen");
    }

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator ButtonOrLink(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).Or(scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true })).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 40)
    {
        await scene.ClickAsync(box, pauseAfter: 100);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(150);
    }

    // Clicks a button that sends the page to the server; the wait is cut out of the clip.
    private static async Task SubmitAsync(Scene scene, ILocator button, int pauseAfter = 300)
    {
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await scene.ClickAsync(button, pauseAfter: pauseAfter);
        await scene.OffCameraAsync(async () =>
        {
            await navigation;
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        });
    }

    private static ILocator Star(Scene scene, int value)
        => scene.Page.Locator($"input[type=radio][name^='q.'][value='{value}']").First.Locator("xpath=following-sibling::label[1]");

    // The start page: ticks the statement, if there is one, and clicks Start.
    private static async Task BeginAsync(Scene scene, string token)
    {
        await scene.NavigateAsync("/s/" + token);
        var accept = scene.Page.Locator("#survey-accept-statement");

        if (await accept.CountAsync() > 0)
        {
            await accept.CheckAsync();
        }

        var start = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start", Exact = true });

        if (await start.CountAsync() > 0)
        {
            var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
            await start.First.ClickAsync();
            await navigation;
        }

        await scene.Page.WaitForLoadStateAsync(LoadState.Load);
    }

    // Answers the two pages of Customer satisfaction off the camera, up to the moment before Submit.
    private static async Task FillCustomerAsync(Scene scene)
    {
        await Star(scene, 4).ClickAsync();
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await Button(scene, "Next").ClickAsync();
        await navigation;
        await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        var box = scene.Page.Locator("input[type=text][name^='q.']").First;
        await box.ClickAsync();
        await box.PressSequentiallyAsync("Main Street", new() { Delay = 30 });
        await scene.Page.EvaluateAsync("() => document.activeElement && document.activeElement.blur()");
        await scene.Page.WaitForTimeoutAsync(11500);
    }

    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/s/" + Customer);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sta-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator("#survey-accept-statement").Locator("xpath=ancestor::*[contains(@class,'form-check')][1]"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sta-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Start"), pauseAfter: 2200);
            await scene.ClickAsync(scene.Page.Locator("label[for='survey-accept-statement']"), pauseAfter: 900);
            await SubmitAsync(scene, Button(scene, "Start"));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("sta-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Context.ClearCookiesAsync();
                await scene.NavigateAsync("/s/" + Members);
                await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            });
            await scene.PauseAsync(1500);
            var password = scene.Page.Locator("input[type=password]").First;
            await TypeInAsync(scene, password, "not-the-password", 60);
            await scene.ClickAsync(scene.Page.Locator("label[for='survey-accept-statement']"), pauseAfter: 500);
            await SubmitAsync(scene, Button(scene, "Start"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("sta-4", async () =>
        {
            await scene.PauseAsync(3000);
        });
    }

    private static async Task AnswerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Login");
        await BeginAsync(scene, Customer);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ans-1", async () =>
        {
            await scene.PauseAsync(1800);
            await scene.ClickAsync(Star(scene, 4), pauseAfter: 900);
            await SubmitAsync(scene, Button(scene, "Next"));
            await scene.PauseAsync(800);
            await scene.HighlightAsync(Button(scene, "Back"), "Back");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ans-2", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator(".progress").First);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await SubmitAsync(scene, Button(scene, "Back"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ans-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.EvaluateAsync("() => document.querySelectorAll(\"input[type=radio][name^='q.']\").forEach(r => { r.checked = false; })");
            });
            await SubmitAsync(scene, Button(scene, "Next"));
            await scene.PauseAsync(3200);
            await scene.ClickAsync(Star(scene, 4), pauseAfter: 900);
        });

        await scene.StepAsync("ans-4", async () =>
        {
            await SubmitAsync(scene, Button(scene, "Next"));
            await TypeInAsync(scene, scene.Page.Locator("input[type=text][name^='q.']").First, "Main Street");
            await scene.MoveToAsync(Button(scene, "Submit"));
            await scene.PauseAsync(1800);
        });
    }

    private static async Task ResumeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Login");
        await BeginAsync(scene, Customer);
        await FillCustomerAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            await scene.PauseAsync(2200);
            await scene.HighlightAsync(scene.Page.Locator("input[type=text][name^='q.']").First, "Saved");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync("about:blank"), 0);
        });

        await scene.StepAsync("res-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.NavigateAsync("/s/" + Customer);
                await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            });
            await scene.PauseAsync(2500);
            var box = scene.Page.Locator("input[type=text][name^='q.']").First;

            if (await box.CountAsync() == 0)
            {
                await scene.ClickAsync(scene.Page.Locator("label[for='survey-accept-statement']"), pauseAfter: 700);
                await SubmitAsync(scene, Button(scene, "Start"));
                await scene.PauseAsync(1500);
            }

            await scene.HighlightAsync(scene.Page.Locator("input[type=text][name^='q.']").First, "Still there");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("res-3", async () =>
        {
            await SubmitAsync(scene, Button(scene, "Submit"));
            await scene.PauseAsync(3000);
        });
    }

    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.NavigateAsync("/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
    }

    private static async Task EndingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Login");
        await BeginAsync(scene, Customer);
        await FillCustomerAsync(scene);
        var done = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await Button(scene, "Submit").ClickAsync();
        await done;
        await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        await scene.StartCaptureAsync();

        await scene.StepAsync("end-1", async () =>
        {
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("end-2", async () =>
        {
            // Jamie answers the quiz off the camera, so the narration meets the score page.
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, "jamie.chen");
                await BeginAsync(scene, Quiz);

                async Task Tick(string text) => await scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First.ClickAsync();

                await Tick("Paris");
                await Tick("2");
                await Tick("3");
                await Tick("5");
                await scene.Page.Locator("input[type=text][name^='q.']").First.FillAsync("Pacific");
                var submitted = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
                await Button(scene, "Submit").ClickAsync();
                await submitted;
                await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            });
            await scene.PauseAsync(4500);
        });

        await scene.StepAsync("end-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Review Your Answers"));
            await scene.PauseAsync(4500);
            await scene.Page.GoBackAsync();
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("end-4", async () =>
        {
            // A signed-out visitor votes for Sushi off the camera.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Context.ClearCookiesAsync();
                await BeginAsync(scene, Poll);
                await scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex(@"^\s*Sushi\s*$") }).First.ClickAsync();
                var submitted = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
                await Button(scene, "Submit").ClickAsync();
                await submitted;
                await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            });
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(ButtonOrLink(scene, "Change Your Answers"));
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("end-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "See the Results"));
            await scene.PauseAsync(4000);
        });
    }

    private static async Task MessagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Login");

        // This browser has voted already.
        await BeginAsync(scene, Poll);
        await scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex(@"^\s*Salad\s*$") }).First.ClickAsync();
        var done = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await Button(scene, "Submit").ClickAsync();
        await done;
        await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        await scene.NavigateAsync("/Login");
        await scene.StartCaptureAsync();

        await scene.StepAsync("msg-1", async () =>
        {
            await scene.NavigateAsync("/s/" + Spring);
            await scene.PauseAsync(3800);
        });

        await scene.StepAsync("msg-2", async () =>
        {
            await scene.NavigateAsync("/s/" + Poll);
            await scene.PauseAsync(1200);
            var start = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start", Exact = true });

            if (await start.CountAsync() > 0)
            {
                await SubmitAsync(scene, start.First);
            }

            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("msg-3", async () =>
        {
            await scene.NavigateAsync("/s/" + Pulse);
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, Button(scene, "Start"));
            await scene.PauseAsync(3500);
        });
    }

    private static async Task MyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/surveys/my");
        await scene.StartCaptureAsync();

        await scene.StepAsync("my-1", async () =>
        {
            await scene.PauseAsync(4000);
        });

        await scene.StepAsync("my-2", async () =>
        {
            await scene.HighlightAsync(ButtonOrLink(scene, "Continue"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            var review = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Review" }).First;
            await scene.HighlightAsync(review);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(review);
            await scene.PauseAsync(3500);
        });
    }
}
