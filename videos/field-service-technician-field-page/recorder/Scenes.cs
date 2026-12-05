using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Technician's Field page" video. The site is the one of the README (the day of the dispatch board
/// video, with Technician Mobile, an asset and the visits of Jamie Chen). The Field page is built for a phone, so it is
/// shown in a phone-sized frame inside the scene's screen: a page of the site's own address holds one frame, the
/// phone, and the Field page runs in it at 390 pixels wide. The admin parts (fin-3b, the board of loc-2) use the whole screen.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // The picture of a furnace data plate that the file chooser takes (a made-up one, no brand).
    private static string Photo => Environment.GetEnvironmentVariable("VIDEO_PHOTO") ?? throw new InvalidOperationException("Set VIDEO_PHOTO to the picture of the furnace data plate.");

    // Ids of the seeded records (see the README).
    private const string NoHeatVisit = "41s9zsxfmbc866pv033y4k2vx1";
    private const string NoHeatWorkOrder = "4rqck2ve4nfvy02v6w2jaacjwg";
    private const string BlowerVisit = "47bkcd8efjyftyywnw774fx9wk";
    private const string BurnerVisit = "44fchkhqqdewyypdzkdd5zyrdp";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("07-location", LocationAsync),
        ("03-visits", VisitsAsync),
        ("04-work", WorkAsync),
        ("05-finish", FinishAsync),
        ("06-offline", OfflineAsync),
    ];

    private static ICDPSession s_zone;

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    private static IFrameLocator Phone(Scene scene) => scene.Page.FrameLocator("#phone");

    private static ILocator PButton(Scene scene, string name) => Phone(scene).GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static ILocator PCard(Scene scene, string title) => Phone(scene).Locator(".card").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title)) }).First;

    private static ILocator PSync(Scene scene) => Phone(scene).Locator("[data-field-sync]");

    private static ILocator PVisit(Scene scene, string summary) => Phone(scene).Locator("a.field-visit-row").Filter(new() { HasText = summary }).First;

    private static ILocator PBadge(Scene scene, string text) => Phone(scene).Locator("h2 ~ .badge, .badge").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ShowAsync(Scene scene, ILocator locator, string caption = null, int pause = 1200)
    {
        await scene.HighlightAsync(locator, caption);
        await scene.PauseAsync(pause);
    }

    // Prepares a scene for the phone: the page that holds the phone, the time zone of the site (the Field page shows
    // times in the device's zone), and, unless the clip is about the location, a device without the location feature
    // so that its question doesn't show.
    private static async Task PreparePhoneAsync(Scene scene, bool location)
    {
        s_zone = await scene.Context.NewCDPSessionAsync(scene.Page);
        await s_zone.SendAsync("Emulation.setTimezoneOverride", new Dictionary<string, object> { ["timezoneId"] = "America/New_York" });

        if (location)
        {
            await scene.Context.GrantPermissionsAsync(["geolocation"], new() { Origin = BaseUrl });
            await scene.Context.SetGeolocationAsync(new Geolocation { Latitude = 42.3736f, Longitude = -71.1097f, Accuracy = 25 });
        }
        else
        {
            await scene.Context.AddInitScriptAsync("delete Navigator.prototype.geolocation;");
        }

        await scene.Page.RouteAsync("**/__phone*", async route =>
        {
            var query = new Uri(route.Request.Url).Query.TrimStart('?');
            var src = Uri.UnescapeDataString(query["src=".Length..]);
            var html = """
                <!doctype html><html><head><meta charset="utf-8"><title>Phone</title><style>
                html, body { margin: 0; height: 100%; overflow: hidden; background: radial-gradient(1100px 650px at 50% 45%, #1d4b66, #0a2030); }
                #bezel { position: absolute; left: 563px; top: 12px; width: 390px; height: 820px; border: 10px solid #0f1418; border-radius: 40px; overflow: hidden; background: #fff; box-shadow: 0 26px 70px rgba(0, 0, 0, .55); }
                iframe { display: block; width: 390px; height: 820px; border: 0; background: #fff; }
                #demo-cursor { display: none !important; }
                </style></head><body><div id="bezel"><iframe id="phone" src="__SRC__"></iframe></div></body></html>
                """.Replace("__SRC__", System.Net.WebUtility.HtmlEncode(src));
            await route.FulfillAsync(new() { Status = 200, ContentType = "text/html; charset=utf-8", Body = html });
        });
    }

    private static string PhoneUrl(string path) => "/__phone?src=" + Uri.EscapeDataString(path);

    // Shows a page of the site in the phone, before the capture starts, and waits for the Field page to have its visits.
    private static async Task OpenPhoneAsync(Scene scene, string path)
    {
        await scene.OpenAsync(PhoneUrl(path));
        await WaitForFieldAsync(scene, path);
    }

    // The same during the capture.
    private static async Task NavigatePhoneAsync(Scene scene, string path)
    {
        await scene.NavigateAsync(PhoneUrl(path));
        await WaitForFieldAsync(scene, path);
    }

    private static async Task WaitForFieldAsync(Scene scene, string path)
    {
        if (path.Contains("/my-work/field", StringComparison.OrdinalIgnoreCase))
        {
            await PSync(scene).Filter(new() { HasTextRegex = new Regex("^(?!Loading)") }).WaitForAsync(new() { Timeout = 30_000 });
            await scene.PauseAsync(500);
        }
        else
        {
            await Phone(scene).Locator("body").WaitForAsync();
            await scene.PauseAsync(600);
        }
    }

    private static async Task WaitSyncedAsync(Scene scene)
        => await PSync(scene).Filter(new() { HasText = "All changes sent" }).WaitForAsync(new() { Timeout = 30_000 });

    // Signs in with the form, before or between captured steps.
    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.RunAndWaitForNavigationAsync(() => scene.Page.Locator("#LoginForm_Password").PressAsync("Enter"), new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // Draws a signature in the box of the Customer signature card with the mouse.
    private static async Task SignAsync(Scene scene)
    {
        var canvas = Phone(scene).Locator("canvas.field-signature");
        await canvas.ScrollIntoViewIfNeededAsync();
        var box = await canvas.BoundingBoxAsync();
        var left = box.X + 28;
        var width = box.Width - 70;
        var midY = box.Y + box.Height * 0.55;

        await scene.MoveToAsync(left, midY, 18);
        await scene.Page.Mouse.DownAsync();

        for (var step = 0; step <= 70; step++)
        {
            var t = step / 70.0;
            var x = left + width * t;
            var y = midY + Math.Sin(t * 19) * box.Height * 0.26 * (1 - t * 0.55) - t * box.Height * 0.12;
            await scene.MoveToAsync(x, y, 1);
            await Task.Delay(16);
        }

        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(400);
    }

    // 07-location: the question, agreeing, the dot on the board, and stopping. Recorded first: the question shows only
    // while the technician has not answered.
    private static async Task LocationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene, location: true);
        await SignInAsync(scene, "jamie");
        await OpenPhoneAsync(scene, "/Admin/my-work/field");
        await scene.StartCaptureAsync();

        await scene.StepAsync("loc-1", async () =>
        {
            await ShowAsync(scene, Phone(scene).Locator(".card.border-info").First, pause: 2500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).Locator(".card.border-info p").First, pause: 3500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("loc-2", async () =>
        {
            await ShowAsync(scene, PButton(scene, "Not now"), pause: 700);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PButton(scene, "Share my location"), pauseAfter: 1600);
            await ShowAsync(scene, Phone(scene).GetByText("Location sharing is on while you work.").First, pause: 1200);
            await scene.ClearHighlightsAsync();

            // The first position is on its way to the server while the technician is shown as the admin sees it.
            await scene.OffCameraAsync(async () =>
            {
                await scene.PauseAsync(3500);
                await SignInAsync(scene, "admin");
                await scene.NavigateAsync("/Admin/dispatch/board");
                await scene.Page.Locator(".leaflet-overlay-pane path.leaflet-interactive").First.WaitForAsync(new() { Timeout = 30_000 });
            });

            await scene.Page.Locator("#dispatch-map").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            var dot = scene.Page.Locator(".leaflet-overlay-pane path.leaflet-interactive").First;
            await scene.ClickAsync(dot, pauseAfter: 400);
            await scene.MoveToAsync(dot, 2, 2);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("loc-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, "jamie");
                await NavigatePhoneAsync(scene, "/Admin/my-work/field");
            });

            await scene.ClickAsync(PButton(scene, "Stop sharing"), pauseAfter: 900);
        });
    }

    // 03-visits: the list of the day, the badge, a visit's top and its place.
    private static async Task VisitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene, location: false);
        await SignInAsync(scene, "jamie");
        await OpenPhoneAsync(scene, "/Admin/my-work");
        await scene.StartCaptureAsync();

        await scene.StepAsync("vis-1", async () =>
        {
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Phone(scene).GetByRole(AriaRole.Button, new() { Name = "Show / hide menu" }).First, pauseAfter: 1300);
            await scene.ClickAsync(Phone(scene).Locator("a[href='/Admin/my-work/field']").First, pauseAfter: 600);
            await WaitForFieldAsync(scene, "/Admin/my-work/field");
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Heading, new() { Name = "Today", Exact = true }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, PVisit(scene, "No heat upstairs"), pause: 1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Heading, new() { Name = "Tomorrow", Exact = true }).First, pause: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("vis-2", async () =>
        {
            await ShowAsync(scene, PSync(scene), pause: 2400);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PVisit(scene, "No heat upstairs"), pauseAfter: 1000);
        });

        await scene.StepAsync("vis-3", async () =>
        {
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Heading, new() { Name = "No heat upstairs" }).First, pause: 1500);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByText(new Regex("^Arrive ")).First, pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("vis-4", async () =>
        {
            await ShowAsync(scene, PCard(scene, "12 Alder Street"), pause: 1400);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Link, new() { Name = "Directions", Exact = true }).First, pause: 1100);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Link, new() { Name = "Call", Exact = true }).First, pause: 1100);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByRole(AriaRole.Link, new() { Name = "Text", Exact = true }).First, pause: 1100);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByText(new Regex("^Access:")).First, pause: 1500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 04-work: the status buttons, the equipment, the checklist, the parts and a note.
    private static async Task WorkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene, location: false);
        await SignInAsync(scene, "jamie");
        await OpenPhoneAsync(scene, "/Admin/my-work/field#visit/" + NoHeatVisit);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wrk-1", async () =>
        {
            await scene.PauseAsync(700);
            await scene.ClickAsync(PButton(scene, "On my way"), pauseAfter: 1600);
            await ShowAsync(scene, PBadge(scene, "En route"), pause: 1300);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PButton(scene, "Arrived"), pauseAfter: 1500);
            await ShowAsync(scene, PButton(scene, "Pause"), pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("wrk-2", async () =>
        {
            await ShowAsync(scene, PCard(scene, "Equipment"), pause: 2800);
            await scene.ClearHighlightsAsync();
            await ShowAsync(scene, Phone(scene).GetByText("Earlier work on it").First, pause: 2400);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("wrk-3", async () =>
        {
            var card = PCard(scene, "Furnace safety check");
            await scene.ScrollAsync(0, 0, 1);
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.ClickAsync(card.Locator("label.btn").Filter(new() { HasTextRegex = new Regex("^\\s*No\\s*$") }).First, pauseAfter: 900);
            var reading = card.Locator("input[type=number]").First;
            await scene.TypeAsync(reading, "12", delay: 150);
            await reading.PressAsync("Tab");
            await scene.PauseAsync(500);
            await scene.ClickAsync(card.Locator("label.btn").Filter(new() { HasTextRegex = new Regex("^\\s*Pass\\s*$") }).First, pauseAfter: 900);
        });

        await scene.StepAsync("wrk-4", async () =>
        {
            var card = PCard(scene, "Parts used");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1200);
            var how = card.Locator("input.field-quantity").First;
            await scene.ClickAsync(how, pauseAfter: 300);
            await how.PressAsync("Control+A");
            await how.PressSequentiallyAsync("1", new() { Delay = 120 });
            await scene.PauseAsync(500);
            await scene.ClickAsync(card.GetByRole(AriaRole.Button, new() { Name = "Use", Exact = true }).First, pauseAfter: 1400);
            await ShowAsync(scene, PCard(scene, "Parts used"), pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("wrk-5", async () =>
        {
            var card = PCard(scene, "Notes");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.TypeAsync(card.Locator("textarea").First, "Igniter cleaned, heat restored upstairs.", delay: 45);
            await scene.ClickAsync(card.GetByRole(AriaRole.Button, new() { Name = "Add the note", Exact = true }).First, pauseAfter: 1200);
        });
    }

    // 05-finish: photos, the signature, finishing, the admin's view, "Can't finish" and a follow-up.
    private static async Task FinishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene, location: false);
        await SignInAsync(scene, "jamie");
        await OpenPhoneAsync(scene, "/Admin/my-work/field#visit/" + NoHeatVisit);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fin-1", async () =>
        {
            var card = PCard(scene, "Photos");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, card, pause: 1800);
            await scene.ClearHighlightsAsync();

            for (var picture = 0; picture < 2; picture++)
            {
                var chooser = await scene.Page.RunAndWaitForFileChooserAsync(async () => await scene.ClickAsync(PCard(scene, "Photos").Locator("input[type=file]").First, pauseAfter: 200));
                await chooser.SetFilesAsync(Photo);
                await scene.PauseAsync(1400);
            }

            await ShowAsync(scene, PCard(scene, "Photos"), pause: 800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fin-2", async () =>
        {
            var card = PCard(scene, "Customer signature");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.TypeAsync(Phone(scene).Locator("#field-signer"), "Priya Patel", delay: 70);
            await SignAsync(scene);
            await scene.ClickAsync(PButton(scene, "Save the signature"), pauseAfter: 1200);
        });

        await scene.StepAsync("fin-3", async () =>
        {
            await scene.ScrollAsync(0, -4000, 16);
            await scene.PauseAsync(600);
            await scene.ClickAsync(PButton(scene, "Finish the visit"), pauseAfter: 1000);
            await ShowAsync(scene, PBadge(scene, "Completed"), pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fin-3b", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await WaitSyncedAsync(scene);
                await SignInAsync(scene, "admin");
                await scene.NavigateAsync("/Admin/work-orders/view/" + NoHeatWorkOrder);
            });

            var photos = scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2", new() { HasText = "Photos and Documents" }) }).Last;
            await photos.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, photos, pause: 2200);
            await scene.ClearHighlightsAsync();
            var signatures = scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2", new() { HasText = "Signatures" }) }).Last;
            await signatures.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, signatures, pause: 2200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fin-4", async () =>
        {
            // The visit of the Noisy blower is opened and sent on its way off camera: the step shows what comes next.
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, "jamie");
                await NavigatePhoneAsync(scene, "/Admin/my-work/field#visit/" + BlowerVisit);
                await PButton(scene, "On my way").ClickAsync();
                await WaitSyncedAsync(scene);
            });

            await scene.ClickAsync(PButton(scene, "Can't finish"), pauseAfter: 600);
            await scene.TypeAsync(Phone(scene).Locator("#field-incomplete-reason"), "Blower motor seized, part on order.", delay: 22);
            await scene.ClickAsync(PButton(scene, "Save"), pauseAfter: 1000);
            await ShowAsync(scene, PBadge(scene, "Couldn't finish"), pause: 1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fin-5", async () =>
        {
            var card = PCard(scene, "Follow-up");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ShowAsync(scene, card, pause: 1500);
            await scene.ClearHighlightsAsync();
            await scene.TypeAsync(card.Locator("input[type=text]").First, "Replace the blower motor", delay: 45);
            await scene.ClickAsync(card.GetByRole(AriaRole.Button, new() { Name = "Ask for a follow-up", Exact = true }).First, pauseAfter: 1500);
            var note = Phone(scene).GetByText(new Regex(@"Follow-up WO-\d+: Replace the blower motor")).First;
            await note.WaitForAsync(new() { Timeout = 15_000 });
            await scene.PauseAsync(500);
            await ShowAsync(scene, note, pause: 2500);
            await scene.ClearHighlightsAsync();
        });
    }

    // 06-offline: working without a connection, sending when it is back, and a visit given to someone else.
    private static async Task OfflineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await PreparePhoneAsync(scene, location: false);
        await SignInAsync(scene, "jamie");

        // The page is opened once online, so that the phone has it.
        await OpenPhoneAsync(scene, "/Admin/my-work/field");
        await scene.Page.WaitForTimeoutAsync(2500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("off-1", async () =>
        {
            await scene.ClickAsync(PVisit(scene, "Filter change"), pauseAfter: 1000);
            await scene.Context.SetOfflineAsync(true);
            await ShowAsync(scene, PSync(scene), pause: 1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(PButton(scene, "On my way"), pauseAfter: 800);
            var card = PCard(scene, "Notes");
            await card.ScrollIntoViewIfNeededAsync();
            await scene.TypeAsync(card.Locator("textarea").First, "Customer not home yet.", delay: 40);
            await scene.ClickAsync(card.GetByRole(AriaRole.Button, new() { Name = "Add the note", Exact = true }).First, pauseAfter: 600);
            await scene.ScrollAsync(0, -4000, 12);
            await ShowAsync(scene, PSync(scene), pause: 1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("off-2", async () =>
        {
            await scene.Context.SetOfflineAsync(false);
            await scene.PauseAsync(600);
            await WaitSyncedAsync(scene);
            await ShowAsync(scene, PSync(scene), pause: 1800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("off-3", async () =>
        {
            // Another visit is opened (the one of tomorrow, still to be done): a visit under way can't be given to someone else.
            await scene.ClickAsync(Phone(scene).GetByRole(AriaRole.Link, new() { Name = "‹ All visits" }).First, pauseAfter: 700);
            await scene.ClickAsync(PVisit(scene, "Burner inspection"), pauseAfter: 900);

            // Away from the camera: offline again with one more note, while the dispatcher gives the visit to Marcus Hill.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Context.SetOfflineAsync(true);
                var card = PCard(scene, "Notes");
                await card.ScrollIntoViewIfNeededAsync();
                await card.Locator("textarea").First.FillAsync("Called the customer, no answer.");
                await card.GetByRole(AriaRole.Button, new() { Name = "Add the note", Exact = true }).First.ClickAsync();
                await scene.ScrollAsync(0, -4000, 6);

                await using var admin = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1536, Height = 864 } });
                var page = await admin.NewPageAsync();
                await page.GotoAsync(BaseUrl + "/Admin/dispatch/visits/" + BurnerVisit, new() { WaitUntil = WaitUntilState.NetworkIdle });
                var form = page.Locator("form:has(#assign-workers)");
                await form.EvaluateAsync("f => { const s = f.querySelector('#assign-workers'); [...s.options].forEach(o => { o.selected = o.text.trim().startsWith('Marcus Hill'); }); }");
                await page.RunAndWaitForNavigationAsync(() => form.EvaluateAsync("f => f.requestSubmit()"), new() { WaitUntil = WaitUntilState.NetworkIdle });
            });

            await ShowAsync(scene, PSync(scene), pause: 1200);
            await scene.ClearHighlightsAsync();
            await scene.Context.SetOfflineAsync(false);
            var notice = Phone(scene).GetByText(new Regex("^Not kept: ")).First;
            await notice.WaitForAsync(new() { Timeout = 30_000 });
            await ShowAsync(scene, notice, pause: 2600);
            await scene.ClearHighlightsAsync();
            // The visit has left the list: the page is back on it.
            await ShowAsync(scene, Phone(scene).Locator(".list-group").First, pause: 2000);
            await scene.ClearHighlightsAsync();
        });
    }
}
