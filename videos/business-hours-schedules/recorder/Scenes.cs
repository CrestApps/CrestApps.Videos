using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. They make the schedule "Support hours" (03 to 05),
/// copy and delete a schedule (06) and show where a schedule is used (07), so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string List = "/Admin/business-hours";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-create", CreateAsync),
        ("04-weekly", WeeklyAsync),
        ("05-special", SpecialAsync),
        ("06-manage", ManageAsync),
        ("07-uses", UsesAsync),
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

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    private static async Task SetTimeAsync(Scene scene, string id, string value)
    {
        var box = scene.Page.Locator("#" + id);
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(value);
        await scene.PauseAsync(300);
    }

    // The time zone box is a searchable drop-down: open it, search and pick.
    private static async Task PickZoneAsync(Scene scene, string search, string option)
    {
        var holder = scene.Page.Locator("div.bootstrap-select").Filter(new() { Has = scene.Page.Locator("#BusinessHoursSchedule_TimeZoneId") }).First;
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: 400);
        await scene.TypeAsync(holder.Locator(".bs-searchbox input").First, search, delay: 70);
        await scene.PauseAsync(500);
        await scene.ClickAsync(holder.Locator("li a, .dropdown-item").Filter(new() { HasTextString = option }).First, pauseAfter: 600);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    // The new-schedule editor with the General card filled, before the capture starts.
    private static async Task OpenNewAsync(Scene scene, bool weekly = false)
    {
        await scene.OpenAsync(List + "/Create");
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Locator("#BusinessHoursSchedule_Name").FillAsync("Support hours");
            await scene.Page.Locator("#BusinessHoursSchedule_Description").FillAsync("When the support team answers.");
            await scene.Page.EvaluateAsync("() => { const s = document.getElementById('BusinessHoursSchedule_TimeZoneId'); s.value = 'America/New_York'; s.dispatchEvent(new Event('change', { bubbles: true })); if (window.jQuery && window.jQuery.fn.selectpicker) { window.jQuery(s).selectpicker('refresh'); } }");

            if (weekly)
            {
                foreach (var d in new[] { 0, 1, 2, 3, 4 })
                {
                    await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__To").FillAsync("12:00");
                    await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__SecondFrom").FillAsync("13:00");
                    await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__SecondTo").FillAsync("17:30");
                }

                await scene.Page.Locator("#BusinessHoursSchedule_Days_5__Open").CheckAsync();
                await scene.Page.Locator("#BusinessHoursSchedule_Days_5__To").FillAsync("12:00");
            }
        });
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("c-1", async () =>
        {
            await GoMenuAsync(scene, "Content", List);
            await ShowAsync(scene, Item(scene, "Help desk hours"), "A schedule", 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.create").First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("c-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#BusinessHoursSchedule_Name"), "Support hours", 70);
            await TypeInAsync(scene, scene.Page.Locator("#BusinessHoursSchedule_Description"), "When the support team answers.", 40);
        });

        await scene.StepAsync("c-3", async () =>
        {
            await PickZoneAsync(scene, "New_York", "America/New_York");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#BusinessHoursSchedule_Enabled")), "Enabled", 2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task WeeklyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenNewAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("w-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Weekly Hours"), "start");
            await scene.PauseAsync(900);
            await ShowAsync(scene, CardOf(scene, "Weekly Hours").Locator("table, .table").First, "A row for each day", 1800);

            foreach (var d in new[] { 0, 1, 2, 3, 4 })
            {
                await SetTimeAsync(scene, $"BusinessHoursSchedule_Days_{d}__To", "17:30");
            }
        });

        await scene.StepAsync("w-2", async () =>
        {
            foreach (var d in new[] { 0, 1, 2, 3, 4 })
            {
                await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__To").FillAsync("12:00");
                await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__SecondFrom").FillAsync("13:00");
                await scene.Page.Locator($"#BusinessHoursSchedule_Days_{d}__SecondTo").FillAsync("17:30");
                await scene.PauseAsync(150);
            }

            await ShowAsync(scene, scene.Page.Locator("#BusinessHoursSchedule_Days_0__From, #BusinessHoursSchedule_Days_0__To").First.Locator("xpath=ancestor::tr[1]"), "Monday: a morning and an afternoon", 2600);
        });

        await scene.StepAsync("w-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#BusinessHoursSchedule_Days_5__Open"), pauseAfter: 400);
            await SetTimeAsync(scene, "BusinessHoursSchedule_Days_5__To", "12:00");
            await ShowAsync(scene, scene.Page.Locator("#BusinessHoursSchedule_Days_6__Open").Locator("xpath=ancestor::tr[1]"), "Sunday: closed", 2000);
        });

        await scene.StepAsync("w-4", async () =>
        {
            var hint = scene.Page.GetByText("Untick a day to close it").First;
            await ScrollToAsync(hint, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, hint, "Two rules for unusual hours", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task SpecialAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await OpenNewAsync(scene, weekly: true);
        await scene.StartCaptureAsync();

        var box = scene.Page.Locator("#BusinessHoursSchedule_SpecialDays");

        await scene.StepAsync("s-1", async () =>
        {
            await ScrollToAsync(CardOf(scene, "Holidays and Special Days"), "start");
            await scene.PauseAsync(900);
            await TypeInAsync(scene, box, "2027-12-25 Christmas Day", 50);
            await ShowAsync(scene, Wrap(box), "One date per line", 2000);
        });

        await scene.StepAsync("s-2", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.TypeAsync(box, "2027-12-24 09:00-13:00 Christmas Eve", delay: 40);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("s-3", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.TypeAsync(box, "New Year", delay: 60);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
            var error = scene.Page.Locator(".text-danger, .field-validation-error, .validation-summary-errors, .alert-danger").Filter(new() { HasTextString = "Line 3" }).First;
            await ScrollToAsync(error, "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, error, "Line 3 is not a date", 3000);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("#BusinessHoursSchedule_SpecialDays").FillAsync("2027-12-25 Christmas Day\n2027-12-24 09:00-13:00 Christmas Eve"));
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Item(scene, "Support hours"), "Support hours", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync(List);
        await scene.StartCaptureAsync();

        await scene.StepAsync("m-1", async () =>
        {
            var row = Item(scene, "Support hours");
            await scene.ClickAsync(row.Locator("button.actions, .dropdown-toggle").First, pauseAfter: 700);
            await scene.ClickAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Copy" }).First, pauseAfter: 200);
            await scene.Page.WaitForURLAsync(url => url.Contains("/Edit/", StringComparison.OrdinalIgnoreCase));
            await scene.PauseAsync(700);
            await TypeInAsync(scene, scene.Page.Locator("#BusinessHoursSchedule_Name"), "Weekend hours", 70);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("m-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Weekend hours").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, CardOf(scene, "General"), "General", 1400);
            await ShowAsync(scene, CardOf(scene, "Weekly Hours"), "Weekly Hours", 1600);
            await ScrollToAsync(CardOf(scene, "Holidays and Special Days"), "center");
            await scene.PauseAsync(600);
            await ShowAsync(scene, CardOf(scene, "Holidays and Special Days"), "Holidays and Special Days", 1600);
        });

        await scene.StepAsync("m-3", async () =>
        {
            await ScrollToAsync(CardOf(scene, "General"), "start");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("label[for='BusinessHoursSchedule_Enabled']").First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Save" }).Last);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Item(scene, "Weekend hours").Locator(".badge").Filter(new() { HasTextString = "Disabled" }).First, "Disabled", 1800);
            await scene.ClickAsync(Item(scene, "Weekend hours").Locator("a.btn-danger").First, pauseAfter: 200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task UsesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("u-1", async () =>
        {
            await GoMenuAsync(scene, "Content", "/Admin/service-levels");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Standard help desk").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var pick = scene.Page.Locator("select[name='ServiceLevelPolicy.HoursScheduleId']");
            await ScrollToAsync(pick, "center");
            await scene.PauseAsync(700);
            await OpenListAsync(scene, pick, rows: 4, pauseAfter: 2600);
            await CloseListAsync(scene, pick);
        });

        await scene.StepAsync("u-2", async () =>
        {
            await GoMenuAsync(scene, "Service Desk", "/Admin/tickets/desks");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Support").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            var card = CardOf(scene, "Business Hours and Service Level");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, card, "Business hours", 1400);
            var pick = scene.Page.Locator("select[name='TicketDesk.HoursScheduleId']");
            await OpenListAsync(scene, pick, rows: 4, pauseAfter: 2400);
            await CloseListAsync(scene, pick);
        });

        await scene.StepAsync("u-3", async () =>
        {
            await GoMenuAsync(scene, "Design", "/Admin/Workflows/Types");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Types/Edit/']").Filter(new() { HasTextString = "After-hours reply" }).First);
            await scene.Page.GetByPlaceholder("Search activities").First.WaitForAsync();
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Search activities").First, "business", delay: 80);
            await scene.PauseAsync(900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Check Business Hours" }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("u-3b", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Choose a schedule" }).First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show .dropdown-item").Filter(new() { HasTextString = "Support hours" }).First, pauseAfter: 900);
            var zone = scene.Page.Locator("label").Filter(new() { HasTextString = "Time zone" }).First.Locator("xpath=..");
            await ScrollToAsync(zone, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, zone, "Time zone", 2400);
            await scene.ClickAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Apply" }).Last, pauseAfter: 1500);
        });

        await scene.StepAsync("u-4", async () =>
        {
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("u-5", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Service desk setup").Locator("a.btn").Filter(new() { HasTextString = "Manage Steps" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("button[data-bs-target='#modalSteps']").First, pauseAfter: 1000);
            var step = scene.Page.Locator(".deployment-step-item").Filter(new() { Has = scene.Page.Locator("h4", new() { HasTextString = "Business hours schedules" }) }).First;
            await ScrollToAsync(step, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, step, "Business hours schedules", 2800);
        });

        await scene.StepAsync("u-6", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.Page.GotoAsync(BaseUrl + "/Admin/Roles/Index");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Editor").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.GetByPlaceholder("Search permissions").First, "business hours", 70);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("Manage business hours schedules").First, "The permission", 2800);
        });

        await scene.HoldAsync(2);
    }
}
