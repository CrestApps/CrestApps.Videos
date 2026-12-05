using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Scheduling: resource groups and booking rules" video, one method per clip of storyboard.json.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-groups", GroupsAsync),
        ("04-shares", SharesAsync),
        ("05-book", BookAsync),
        ("06-limits", LimitsAsync),
        ("07-notice", NoticeAsync),
    ];

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static ILocator Picker(Scene scene, int group)
        => scene.Page.Locator($"button[data-id='AppointmentType_Requirements_{group}_ResourceIds']");

    private static ILocator Assignment(Scene scene, int group)
        => scene.Page.Locator($"#AppointmentType_Requirements_{group}_Assignment");

    private static ILocator SaveType(Scene scene) => scene.Page.Locator(".action-bar-bottom button[type=submit]").First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("legend").Filter(new() { HasTextString = title }).First;

    private static string NextTuesday()
    {
        var day = DateTime.Today;
        day = day.AddDays(((int)DayOfWeek.Monday - (int)day.DayOfWeek + 7) % 7);

        if (day.Date == DateTime.Today)
        {
            day = day.AddDays(7);
        }

        return day.AddDays(1).ToString("yyyy-MM-dd");
    }

    // Opens the list of appointment types from the menu and the editor of the first type.
    private static async Task OpenTypeAsync(Scene scene)
    {
        if (!await Menu(scene, "/Admin/scheduling/types").IsVisibleAsync())
        {
            await scene.ClickAsync(NavButton(scene, "Calendars"), pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/scheduling/types"));
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/scheduling/types/edit/']").Filter(new() { HasTextString = "Edit" }).First);
        await scene.PauseAsync(700);
    }

    // Ticks the resources of a group in its picker, with a visible click on the picker and on each choice.
    private static async Task ChooseAsync(Scene scene, int group, params string[] names)
    {
        await scene.ClickAsync(Picker(scene, group), pauseAfter: 700);

        foreach (var name in names)
        {
            var item = Picker(scene, group).Locator("xpath=ancestor::div[contains(@class,'bootstrap-select')][1]").Locator(".dropdown-menu a.dropdown-item").Filter(new() { HasTextString = name }).First;
            await scene.ClickAsync(item, pauseAfter: 600);
        }

        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    // Does the same as the clicks of ChooseAsync with no cursor, before a clip starts recording.
    private static async Task SetGroupAsync(Scene scene, int group, string name, params string[] resources)
    {
        await scene.Page.Locator($"#AppointmentType_Requirements_{group}_Name").FillAsync(name);
        await Picker(scene, group).ClickAsync();

        foreach (var resource in resources)
        {
            var item = Picker(scene, group).Locator("xpath=ancestor::div[contains(@class,'bootstrap-select')][1]").Locator(".dropdown-menu li").Filter(new() { HasTextString = resource }).First;

            if (!await item.EvaluateAsync<bool>("e => e.classList.contains('selected')"))
            {
                await item.Locator("a").ClickAsync();
            }
        }

        await scene.Page.Keyboard.PressAsync("Escape");
    }

    private static async Task GroupsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("grp-1", async () =>
        {
            await OpenTypeAsync(scene);
            await ScrollToAsync(Card(scene, "Who"), "start");
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#AppointmentType_Requirements_0_Name"), "Staff", delay: 110);
            await scene.PauseAsync(500);
            await ChooseAsync(scene, 0, "Lena Ortiz");
            await ShowAsync(scene, Picker(scene, 0), "Resources", 1400);
        });

        await scene.StepAsync("grp-2", async () =>
        {
            var pick = Assignment(scene, 0);
            await OpenListAsync(scene, pick, rows: 3, pauseAfter: 600);

            foreach (var option in new[] { "Any free resource", "Share out", "All resources together" })
            {
                var box = await pick.Locator("option").Filter(new() { HasTextString = option }).First.BoundingBoxAsync();

                if (box is not null)
                {
                    await scene.MoveToAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2));
                }

                await scene.PauseAsync(1700);
            }

            await CloseListAsync(scene, pick);
        });

        await scene.StepAsync("grp-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-add-requirement]").First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#AppointmentType_Requirements_1_Name"), "Room", delay: 110);
            await scene.PauseAsync(400);
            await ChooseAsync(scene, 1, "Treatment room 1", "Treatment room 2");
            await ShowAsync(scene, Picker(scene, 1), "Resources", 1400);
        });

        await scene.StepAsync("grp-4", async () =>
        {
            var pick = Assignment(scene, 1);
            await ScrollToAsync(pick, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, pick, rows: 3, pauseAfter: 600);
            var box = await pick.Locator("option").Filter(new() { HasTextString = "All resources together" }).First.BoundingBoxAsync();

            if (box is not null)
            {
                await scene.MoveToAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2));
            }

            await scene.PauseAsync(1800);
            await CloseListAsync(scene, pick);
            await ScrollToAsync(Card(scene, "Who"), "start");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".ocat-card-who .hint").First, "Groups", 2600);
        });
    }

    private static async Task SharesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The groups of the last clip, set before the recording starts.
        await scene.OpenAsync("/Admin/scheduling/types");
        await scene.Page.Locator("a[href*='/Admin/scheduling/types/edit/']").Filter(new() { HasTextString = "Edit" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await SetGroupAsync(scene, 0, "Staff", "Omar Hassan", "Lena Ortiz");
        await scene.Page.Locator("[data-add-requirement]").First.ClickAsync();
        await SetGroupAsync(scene, 1, "Room", "Treatment room 1", "Treatment room 2");
        await ScrollToAsync(Card(scene, "Who"), "start");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("shr-1", async () =>
        {
            await PickAsync(scene, Assignment(scene, 0), "Share out", pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("[data-requirement]").First.Locator("[data-weights]"), "Share of appointments", 3000);
        });

        await scene.StepAsync("shr-2", async () =>
        {
            var omar = scene.Page.Locator("[data-requirement]").First.Locator("[data-weights] .input-group").Filter(new() { HasTextString = "Omar Hassan" }).Locator("input");
            await scene.ClickAsync(omar, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Backspace");
            await scene.TypeAsync(omar, "2", delay: 200);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(SaveType(scene));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task OpenBookAsync(Scene scene)
    {
        if (!await Menu(scene, "/Admin/scheduling/types").IsVisibleAsync())
        {
            await scene.ClickAsync(NavButton(scene, "Calendars"), pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/scheduling/types"));
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/scheduling/appointments/new']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ShowTimesAsync(Scene scene)
    {
        var date = scene.Page.Locator("#Date");
        await scene.ClickAsync(date, pauseAfter: 300);
        await date.FillAsync(NextTuesday());
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Show Times" }).First);
        await scene.PauseAsync(700);
    }

    private static async Task BookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bok-1", async () =>
        {
            await OpenBookAsync(scene);
            await ShowTimesAsync(scene);
            await ShowAsync(scene, scene.Page.Locator(".ocat-card-open-times"), "Open times", 2600);
        });

        await scene.StepAsync("bok-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label.btn").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^10:00 AM$") }).First, pauseAfter: 700);
            await ScrollToAsync(scene.Page.Locator(".ocat-card-customer"), "center");
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#CustomerName"), "Priya Patel", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#CustomerEmail"), "priya.patel@example.com", delay: 40);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".action-bar-bottom button[type=submit]").First);
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("dt:text-is('With') + dd"), "What it took", 2800);
        });

        await scene.StepAsync("bok-3", async () =>
        {
            await OpenBookAsync(scene);
            await ShowTimesAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("label.btn").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^10:00 AM$") }).First, "Still open", 2600);
        });
    }

    private static async Task OpenRulesAsync(Scene scene)
    {
        await OpenTypeAsync(scene);
        await ScrollToAsync(Card(scene, "Booking Rules"), "start");
        await scene.PauseAsync(900);
    }

    private static async Task SetNumberAsync(Scene scene, string name, string value)
    {
        var box = Fld(scene, name);
        await scene.ClickAsync(box, pauseAfter: 300);
        await scene.Page.Keyboard.PressAsync("Control+A");
        await scene.Page.Keyboard.PressAsync("Backspace");
        await scene.TypeAsync(box, value, delay: 160);
        await scene.PauseAsync(500);
    }

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lim-1", async () =>
        {
            await OpenRulesAsync(scene);
            await ShowAsync(scene, Field(scene, "Most per resource per day"), "Per day", 1800);
            await ShowAsync(scene, Field(scene, "Most per resource per week"), "Per week", 2600);
            await SetNumberAsync(scene, "AppointmentType.MaxPerWeek", "20");
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ShowAsync(scene, Field(scene, "Most upcoming per customer"), "Per customer", 1800);
            await SetNumberAsync(scene, "AppointmentType.MaxUpcomingPerCustomer", "1");
        });

        await scene.StepAsync("lim-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "Most upcoming per customer"), "Matched by account, email or phone", 3600);
        });
    }

    // The address of the manage link that the appointment's page in the admin shows.
    private static async Task<string> ManageLinkAsync(Scene scene, string customer)
    {
        await scene.Page.GotoAsync(BaseUrl + "/Admin/scheduling/appointments", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("a").Filter(new() { HasTextString = customer }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var link = await scene.Page.Locator("code").Filter(new() { HasTextString = "/book/manage/" }).First.InnerTextAsync();
        return new Uri(link.Trim()).PathAndQuery;
    }

    private static async Task NoticeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The limits of the last clip, typed before the recording starts; the clip saves them with the notices.
        await scene.OpenAsync("/Admin/scheduling/types");
        await scene.Page.Locator("a[href*='/Admin/scheduling/types/edit/']").Filter(new() { HasTextString = "Edit" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Fld(scene, "AppointmentType.MaxPerWeek").FillAsync("20");
        await Fld(scene, "AppointmentType.MaxUpcomingPerCustomer").FillAsync("1");
        await ScrollToAsync(Card(scene, "Booking Rules"), "start");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        string jamie = null;
        string marcus = null;
        IReadOnlyList<BrowserContextCookiesResult> admin = null;

        await scene.StepAsync("not-1", async () =>
        {
            await ShowAsync(scene, Field(scene, "Customers can cancel up to (minutes before)"), "Cancel", 1600);
            await SetNumberAsync(scene, "AppointmentType.CancelNoticeMinutes", "1440");
            await SetNumberAsync(scene, "AppointmentType.RescheduleNoticeMinutes", "1440");
            await scene.ClickAndWaitForNavigationAsync(SaveType(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("not-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                jamie = await ManageLinkAsync(scene, "Jamie Chen");
                marcus = await ManageLinkAsync(scene, "Marcus Hill");
                admin = await scene.Context.CookiesAsync();
                await scene.Context.ClearCookiesAsync();
                await scene.Page.GotoAsync(BaseUrl + jamie, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            });
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("button, a").Filter(new() { HasTextString = "Cancel My Appointment" }).First, "Cancel", 2400);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Move to another time" }).First, "Move", 2800);
        });

        await scene.StepAsync("not-3", async () =>
        {
            await scene.NavigateAsync(marcus);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("too close to the start to cancel online").First, "Too close to cancel", 2800);
            await ShowAsync(scene, scene.Page.GetByText("too close to the start to move online").First, "Too close to move", 2800);
        });

        await scene.StepAsync("not-4", async () =>
        {
            await scene.NavigateAsync("/book/physiotherapy");
            await scene.PauseAsync(800);
            var date = scene.Page.Locator("#date");
            await scene.ClickAsync(date, pauseAfter: 300);
            await date.FillAsync(NextTuesday());
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Show Times" }).First);
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("label.btn").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("^11:00 AM$") }).First, pauseAfter: 600);
            await scene.TypeAsync(scene.Page.Locator("#CustomerName"), "Jamie Chen", delay: 80);
            await scene.TypeAsync(scene.Page.Locator("#CustomerEmail"), "jamie.chen@example.com", delay: 40);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Book" }).Last);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("not-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Context.AddCookiesAsync(admin.Select(c => new Cookie
                {
                    Name = c.Name,
                    Value = c.Value,
                    Domain = c.Domain,
                    Path = c.Path,
                    HttpOnly = c.HttpOnly,
                    Secure = c.Secure,
                }));
                await scene.Page.GotoAsync(BaseUrl + "/Admin/scheduling/appointments", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("a").Filter(new() { HasTextString = "Marcus Hill" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = "Move to another time" }).First, "Move", 2800);
            await ShowAsync(scene, scene.Page.Locator("button").Filter(new() { HasTextString = "Cancel Appointment" }).First, "Cancel Appointment", 2800);
        });
    }
}
