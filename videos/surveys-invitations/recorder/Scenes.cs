using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, on the sample survey "General knowledge quiz" (identified, no responses yet), the users jamie.chen,
/// priya.patel and marcus.hill, and the user audience "Front desk staff" (Priya and Marcus). Jamie's session is a second browser context.
/// </summary>
public static partial class Scenes
{
    private const string Survey = "General knowledge quiz";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-create", CreateAsync),
        ("04-invite", InviteAsync),
        ("05-list", ListAsync),
        ("06-link", LinkAsync),
        ("07-remind", RemindAsync),
    ];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    // Signs a fake user in off the camera, and saves the session as state-<user>.json in the workspace.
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

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator ButtonOrLink(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).Or(scene.Page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true })).First;

    private static async Task OpenCollectorsAsync(Scene scene, bool quiet = false)
    {
        async Task Go()
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(quiet ? 100 : 700);
            var row = Item(scene, Survey);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: quiet ? 200 : 800);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Collect Responses" }).First);
            await scene.PauseAsync(quiet ? 100 : 900);
        }

        if (quiet)
        {
            await scene.OffCameraAsync(Go);
        }
        else
        {
            await Go();
        }
    }

    // The list of invitations, from the Collect Responses page.
    private static async Task OpenListAsync(Scene scene, bool quiet = true)
    {
        async Task Go()
        {
            var row = Item(scene, "First week quiz");
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Invitations", Exact = true }).First);
        }

        await OpenCollectorsAsync(scene, quiet);

        if (quiet)
        {
            await scene.OffCameraAsync(Go);
        }
        else
        {
            await Go();
        }
    }

    // Clicks Save, Invite or Yes; the wait for the server is cut out of the clip.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await scene.ClickAsync(button, pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await navigation;
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        });
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await OpenCollectorsAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Add Invitations"));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("new-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#Name"), "First week quiz");
            await ShowAsync(scene, scene.Page.Locator("#Name"), "Name", 1800);
        });

        await scene.StepAsync("new-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#Subject"), "Subject", 2600);
            await ShowAsync(scene, scene.Page.Locator("#Message"), "Message", 3200);
        });

        await scene.StepAsync("new-4", async () =>
        {
            var days = scene.Page.Locator("#ExpiresAfterDays");
            await ScrollToAsync(days, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, days, "Links expire after (days)", 3500);
        });

        await scene.StepAsync("new-5", async () =>
        {
            var count = scene.Page.Locator("#ReminderCount");
            await ScrollToAsync(count, "center");
            await scene.PauseAsync(500);
            await TypeInAsync(scene, count, "2");
            await TypeInAsync(scene, scene.Page.Locator("#ReminderEveryDays"), "3");
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, Button(scene, "Save"));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task InviteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenListAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Invite People"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            var users = scene.Page.GetByLabel("User names", new() { Exact = true }).First;
            await TypeInAsync(scene, users, "jamie.chen");
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("inv-3", async () =>
        {
            var audience = scene.Page.GetByLabel("Audience", new() { Exact = true }).First;
            await ScrollToAsync(audience, "center");
            await scene.PauseAsync(500);
            await PickAsync(scene, audience, "Front desk staff", 1800);
        });

        await scene.StepAsync("inv-4", async () =>
        {
            var emails = scene.Page.GetByLabel("E-mail addresses", new() { Exact = true }).First;
            await ScrollToAsync(emails, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Wrap(emails), "E-mail addresses", 4200);
        });

        await scene.StepAsync("inv-5", async () =>
        {
            var now = scene.Page.GetByLabel("Send the invitations now").First;
            await ScrollToAsync(now, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Wrap(now), "Send now", 4200);
        });

        await scene.StepAsync("inv-6", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Invite"));
            await scene.PauseAsync(2000);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Invite People"));
            await scene.PauseAsync(500);
            var emails = scene.Page.GetByLabel("E-mail addresses", new() { Exact = true }).First;
            await TypeInAsync(scene, emails, "Avery Stone, avery.stone@example.com\nlee.wong@example.com", 15);
            var now = scene.Page.GetByLabel("Send the invitations now").First;
            await scene.ClickAsync(now, pauseAfter: 700);
            await SubmitAsync(scene, ButtonOrLink(scene, "Invite"));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenListAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").First, "Invited", 1500);
            await ShowAsync(scene, Item(scene, "Avery Stone"), "Not sent", 2500);
        });

        await scene.StepAsync("lst-2", async () =>
        {
            var send = ButtonOrLink(scene, "Send Invitations Not Sent Yet");
            await scene.Page.Mouse.MoveAsync(10, 10);
            await ShowAsync(scene, send, "Not clicked here", 4500);
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await ShowAsync(scene, Item(scene, "jamie.chen"), "Sent", 4500);
        });

        await scene.StepAsync("lst-4", async () =>
        {
            await ShowAsync(scene, Item(scene, "lee.wong"), "Not sent", 4500);
        });

        await scene.StepAsync("lst-5", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.NavigateAsync("/Admin/surveys"));
            var row = Item(scene, Survey);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Collect Responses" }).First);
            await scene.PauseAsync(800);
            var quiz = Item(scene, "First week quiz");
            await scene.ClickAsync(quiz.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 4000);
        });
    }

    private static async Task LinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, State("jamie.chen"));
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lnk-1", async () =>
        {
            await scene.NavigateAsync("/our-stores");
            await scene.PauseAsync(1800);
            var bell = scene.Page.Locator("#UnreadNotificationBadge").Locator("xpath=ancestor::*[self::a or self::button][1]");
            await scene.ClickAsync(bell, pauseAfter: 1800);
            var note = scene.Page.Locator(".notification-navbar a.notification-subject").First;
            await ShowAsync(scene, note, "Notification", 1500);
            await scene.ClickAndWaitForNavigationAsync(note);
        });

        await scene.StepAsync("lnk-2", async () =>
        {
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            await scene.PauseAsync(4500);
        });

        await scene.StepAsync("lnk-3", async () =>
        {
            async Task Tick(string text) => await scene.ClickAsync(scene.Page.Locator("label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First, pauseAfter: 400);

            await Tick("Paris");
            await Tick("2");
            await Tick("3");
            await Tick("5");
            await TypeInAsync(scene, scene.Page.Locator("input[type=text][name^='q.']").First, "Pacific");
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Submit"));
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("lnk-4", async () =>
        {
            // Back as the administrator, off the camera.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Context.ClearCookiesAsync();
                await scene.NavigateAsync("/Login");
                await scene.Page.Locator("#LoginForm_UserName").FillAsync(UserName);
                await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
                await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
                await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
                await OpenCollectorsAsync(scene, false);
                await scene.ClickAndWaitForNavigationAsync(Item(scene, "First week quiz").GetByRole(AriaRole.Link, new() { Name = "Invitations", Exact = true }).First);
            });
            await scene.PauseAsync(2500);
            await ShowAsync(scene, Item(scene, "jamie.chen"), "Completed", 3000);
            await scene.OffCameraAsync(async () =>
            {
                await OpenCollectorsAsync(scene, false);
            });
            var access = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Access and Settings" }).First;
            await scene.ClickAndWaitForNavigationAsync(access);
            await scene.PauseAsync(800);
            var audience = scene.Page.Locator("#Survey_Audience");
            await ScrollToAsync(audience, "center");
            await scene.PauseAsync(600);
            await OpenListAsync(scene, audience, 5, 4200);
        });
    }

    private static async Task RemindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenListAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rem-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Settings\s*$") }).First);
            await scene.PauseAsync(800);
            var count = scene.Page.Locator("#ReminderCount");
            await ScrollToAsync(count, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Wrap(count), "Reminders", 2400);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#ReminderEveryDays")), "Days between", 2200);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Cancel"));
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("rem-2", async () =>
        {
            await SubmitAsync(scene, ButtonOrLink(scene, "Send Reminders Now"));
            await scene.PauseAsync(4500);
        });

        await scene.StepAsync("rem-3", async () =>
        {
            await ShowAsync(scene, Item(scene, "427pc5b5x03y83fcm3zn5qh14t"), "Reminders sent", 2800);
            await ShowAsync(scene, Item(scene, "4a73mqd42v9nq5njex7kr3x4xk"), "Reminders sent", 2500);
        });

        await scene.StepAsync("rem-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Settings\s*$") }).First);
            await scene.PauseAsync(3500);
            await scene.ClickAndWaitForNavigationAsync(ButtonOrLink(scene, "Cancel"));
            await scene.PauseAsync(800);
        });
    }
}
