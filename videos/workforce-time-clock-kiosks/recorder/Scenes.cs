using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Workforce time clock kiosks video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (users, the team Customer Support with its policy, four staff members, published shifts and the punches of the
/// last days); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-pin", PinAsync),
        ("04-kiosk", KioskAsync),
        ("05-punch", PunchAsync),
        ("06-manage", ManageAsync),
    ];

    // The block of a form field: its label, the box and its hint.
    private static ILocator Block(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper') or contains(@class,'mb-3')][1]");

    private static async Task ToAsync(Scene scene, ILocator target, int pause = 400)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(pause);
    }

    // Opens the groups of the admin menu that are closed, then clicks the item: what "Open Workforce, Time Management, Attendance" does.
    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(group)}\\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    // A number box starts with its default value: clear it first, so the typed value replaces it.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await scene.Page.Locator("#" + id).FillAsync("");
        await scene.TypeAsync(scene.Page.Locator("#" + id), value, delay: 120);
    }

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item.item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible): the cookies of that state file replace the current ones.
    private static async Task SwitchToAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

    private static string AddressFile => Path.Combine(Path.GetTempPath(), "wf-kiosk-address.txt");

    private static async Task ActionsAsync(Scene scene, string worker, string action)
    {
        var row = RowOf(scene, worker);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 800);
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a.dropdown-item").Filter(new() { HasTextString = action }).First);
    }

    private static async Task PinAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/workforce/time-clock-policies");
        await scene.StartCaptureAsync();
        string danielPath = null;

        await scene.StepAsync("pin-1", async () =>
        {
            await MenuPathAsync(scene, ["Staff"], "/Admin/staff");
            await ActionsAsync(scene, "Daniel Kim", "Time Clock");
            danielPath = new Uri(scene.Page.Url).AbsolutePath;
            await ShowAsync(scene, scene.Page.GetByText("Time clock policy").First.Locator("xpath=ancestor::*[self::div or self::section][2]"), "Now and policy", 2200);
            await ShowAsync(scene, scene.Page.GetByText("Kiosk PIN").First.Locator("xpath=ancestor::*[self::div or self::section][2]"), "Kiosk PIN", 2600);
        });

        await scene.StepAsync("pin-2", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await ActionsAsync(scene, "Sofia Garcia", "Time Clock");
            await ShowAsync(scene, scene.Page.GetByText("Give Sofia Garcia an employee number first").First, "Employee number first", 2200);
            await ShowAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Edit the staff member" }).First, "Edit the staff member", 1500);
            await scene.NavigateAsync(danielPath);
            var box = scene.Page.Locator("input[placeholder*='4 to 8']");
            await scene.TypeAsync(box, "4821", delay: 140);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Set PIN" }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("pin-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Change PIN" }).First, "Change PIN", 1800);
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Remove PIN" }).First, "Remove PIN", 1800);
        });

        await scene.StepAsync("pin-4", async () =>
        {
            await scene.NavigateAsync("/Admin/staff");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Daniel Kim").Locator("a").Filter(new() { HasTextString = "Daniel Kim" }).First);
            await scene.ClickAsync(scene.Page.Locator("#staff-work-nav"), pauseAfter: 900);
            await ToAsync(scene, scene.Page.Locator("#staff-work a[href$='/time-clock']"));
            await ShowAsync(scene, scene.Page.Locator("#staff-work a[href$='/time-clock']"), "Time clock", 2200);
            await ShowAsync(scene, scene.Page.Locator("#staff-work a[href*='/timesheets/worker/']"), "Timesheets", 2200);
        });
    }

    private static async Task KioskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("kiosk-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/time-clock-kiosks");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Link(scene, "Add Kiosk"));
            await scene.TypeAsync(scene.Page.Locator("#Name"), "Warehouse back door", delay: 70);
            await ShowAsync(scene, Block(scene, "Name"), "Where it stands", 1800);
        });

        await scene.StepAsync("kiosk-2", async () =>
        {
            var team = scene.Page.Locator("#TeamId");
            await scene.ClickAsync(team, pauseAfter: 600);
            await team.SelectOptionAsync(new SelectOptionValue { Label = "Warehouse" });
            await scene.PauseAsync(500);
            await ShowAsync(scene, Block(scene, "TeamId"), "For", 2000);
            await ShowAsync(scene, scene.Page.Locator("label[for='Enabled']"), "In use", 1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        });

        await scene.StepAsync("kiosk-3", async () =>
        {
            var address = scene.Page.Locator(".alert-success").First;
            await ShowAsync(scene, address, "Shown only once", 2200);
            File.WriteAllText(AddressFile, await scene.Page.Locator("#kiosk-address").InputValueAsync());
            await scene.ClickAsync(address.Locator("button"), pauseAfter: 1500);
        });
    }

    private static async Task<string> NewKioskAsync(IBrowser browser, string name)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1280, Height = 800 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/workforce/time-clock-kiosks/edit", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("#Name").FillAsync(name);
        await page.Locator("form button[type=submit]").Filter(new() { HasTextString = "Save" }).Last.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return await page.Locator("#kiosk-address").InputValueAsync();
    }

    private static async Task SignInAsync(Scene scene, string badge, string pin, string expected, int hold = 1800)
    {
        await scene.TypeAsync(scene.Page.Locator("#badge"), badge, delay: 130);
        await scene.TypeAsync(scene.Page.Locator("#pin"), pin, delay: 130);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Next" }).First);
        await scene.Page.GetByText(expected).First.WaitForAsync();
        await scene.PauseAsync(hold);
    }

    private static async Task PunchAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var kiosk = File.ReadAllText(AddressFile).Trim();
        var other = await NewKioskAsync(browser, "Front desk");

        await using var scene = await NewGuestSceneAsync(browser, directory, durations);
        await scene.OpenAsync(kiosk);
        await scene.StartCaptureAsync();

        await scene.StepAsync("punch-1", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#badge"), "1004", delay: 140);
            await scene.TypeAsync(scene.Page.Locator("#pin"), "4821", delay: 140);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Next" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("punch-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Hi, Daniel Kim").First, "Greeting", 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Clock In\s*$") }).First);
            await scene.Page.GetByText("Clocked in at").First.WaitForAsync();
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("punch-3", async () =>
        {
            // The confirmation resets itself after six seconds, so Done may already be gone.
            var done = scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Done\s*$") }).First;
            if (await done.IsVisibleAsync())
            {
                await scene.ClickAndWaitForNavigationAsync(done);
            }

            await SignInAsync(scene, "1004", "4821", "clocked in", 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, a").Filter(new() { HasTextString = "Not You" }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("punch-4", async () =>
        {
            await SignInAsync(scene, "1002", "3902", "another team", 2600);
            await scene.NavigateAsync(other);
            await SignInAsync(scene, "1003", "7150", "doesn't clock time", 2600);
        });
    }

    // Off camera: the timesheet made by a kiosk punch is not listed until the period's timesheets are made.
    private static async Task MakeTimesheetsAsync(IBrowser browser)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1280, Height = 800 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/workforce/timesheets", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("Make This Period") }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await MakeTimesheetsAsync(browser);

        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/time-clock-kiosks");
            await ShowAsync(scene, RowOf(scene, "Warehouse back door"), "Last used", 2400);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Warehouse back door").Locator("a").Filter(new() { HasTextString = "Edit" }).First);
            await ToAsync(scene, scene.Page.GetByText("Give It a New Address").First);
        });

        await scene.StepAsync("man-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("Give the kiosk a new address when").First, "When to give a new address", 2000);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Give It a New Address" }).First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, "New Address", 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Give It a New Address" }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".alert-success").First, "The fresh address, shown once", 2200);
        });

        await scene.StepAsync("man-3", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("label[for='Enabled']"), "In use", 1800);
            await scene.NavigateAsync("/Admin/workforce/time-clock-kiosks");
            var row = RowOf(scene, "Warehouse back door");
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 900);
            await scene.ClickAsync(row.Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 600);
            await MenuPathAsync(scene, ["Workforce", "Time Management"], "/Admin/workforce/timesheets");
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Daniel Kim").Locator("a").Filter(new() { HasTextString = "Open" }).Last);
            var punch = scene.Page.Locator("span.badge[title*='from the kiosk']").First;
            await ToAsync(scene, punch);
            await ShowAsync(scene, punch, "Clocked in, from the kiosk", 2600);
        });
    }
}
