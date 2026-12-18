using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Waivers and Consent Forms video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (see README.md): the users jamie, priya and marcus, the document Media consent, Priya's signature and Marcus's old one.
/// The clips run in order from one copy of the site, because each one builds on the data of the one before.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-add", AddAsync),
        ("04-self", SelfAsync),
        ("05-care", CareAsync),
        ("06-version", VersionAsync),
        ("07-who", WhoAsync),
        ("08-end", EndAsync),
    ];

    private const string LiabilityText = "I understand that sports and outdoor activities carry a risk of injury. I take part at my own risk and follow the instructions of the Contoso staff.";

    private static ILocator SaveBar(Scene scene) => scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last;

    private static ILocator Wrap(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'ocat-limited-wrapper')][1]");

    // Scrolls gently until the element is near the top of the window.
    private static async Task ScrollToAsync(Scene scene, ILocator target, int top = 110)
    {
        var y = await target.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await ScrollByAsync(scene, (int)(y - top), 6);
        await scene.PauseAsync(300);
    }

    private static ILocator ListItem(Scene scene, string text) => scene.Page.Locator("li.list-group-item, div.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string heading)
        => scene.Page.Locator("section.card").Filter(new() { HasTextString = heading }).First;

    private static ILocator ActionButton(ILocator within, string text) => within.Locator("a, button").Filter(new() { HasTextRegex = Exact(text) }).First;

    private static async Task FillSlowAsync(Scene scene, ILocator locator, string text, int delay = 22)
    {
        await scene.ClickAsync(locator, pauseAfter: 200);
        await locator.PressSequentiallyAsync(text, new LocatorPressSequentiallyOptions { Delay = delay });
        await scene.PauseAsync(300);
    }

    // The front end: opens the user menu and clicks an item, as a visitor does.
    private static async Task UserMenuAsync(Scene scene, string item)
    {
        var toggle = scene.Page.Locator("nav a.dropdown-toggle, nav button.dropdown-toggle").Filter(new() { HasTextRegex = new Regex("jamie|priya|marcus", RegexOptions.IgnoreCase) }).First;
        await scene.ClickAsync(toggle, pauseAfter: 700);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = Exact(item) }).First);
    }

    // ---- 03-add ---------------------------------------------------------------------------------------------------

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await GoToCutAsync(scene, "Waivers", "Content");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Add waiver") }).First);
            await scene.PauseAsync(600);
            await scene.TypeAsync(scene.Page.Locator("#WaiverDocument_Name"), "Liability waiver");
            await scene.TypeAsync(scene.Page.Locator("#WaiverDocument_Description"), "For everyone who takes part in a Contoso activity.", 30);
            await ShowManyAsync(scene, 2000, Wrap(scene.Page.Locator("#WaiverDocument_IsActive")));
        });

        await scene.StepAsync("add-2", async () =>
        {
            var ways = Wrap(scene.Page.Locator("#WaiverDocument_AllowTyped"));
            await ScrollToAsync(scene, ways, 110);
            await ShowManyAsync(scene, 2400, ways);
            var guardian = scene.Page.Locator("#WaiverDocument_AllowSigningOnBehalf");
            await scene.ClickAsync(guardian, pauseAfter: 600);
            await ShowManyAsync(scene, 2200, Wrap(guardian));
        });

        await scene.StepAsync("add-3", async () =>
        {
            var kind = scene.Page.Locator("#WaiverDocument_IntervalKind");
            await scene.SelectAsync(kind, "Season", 800);
            await ScrollToAsync(scene, Wrap(kind), 90);
            await scene.SelectAsync(scene.Page.Locator("#WaiverDocument_SeasonStartMonth"), "9", 800);
            await scene.ClickAsync(scene.Page.Locator("#WaiverDocument_SeasonStartDay"), pauseAfter: 300);
            await scene.Page.Locator("#WaiverDocument_SeasonStartDay").FillAsync("1");
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2600, Wrap(kind), Wrap(scene.Page.Locator("#WaiverDocument_SeasonStartMonth")), Wrap(scene.Page.Locator("#WaiverDocument_SeasonStartDay")));
        });

        await scene.StepAsync("add-4", async () =>
        {
            var body = scene.Page.Locator("#WaiverDocument_Body");
            await ScrollToAsync(scene, Wrap(body), 110);
            await FillSlowAsync(scene, body, LiabilityText, 14);
            await ShowManyAsync(scene, 2400, Wrap(body).Locator("span.hint"));
        });

        await scene.StepAsync("add-5", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveBar(scene));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3200, ListItem(scene, "Liability waiver"), ListItem(scene, "Media consent"));
        });
    }

    // ---- 04-self (the front end, as jamie) ---------------------------------------------------------------------------

    private static ILocator SignButton(Scene scene) => scene.Page.Locator("form button[type=submit].btn-primary").Filter(new() { HasTextRegex = Exact("Sign") }).First;

    private static ILocator RowButton(Scene scene, string row, string text) => ListItem(scene, row).Locator("a").Filter(new() { HasTextRegex = Exact(text) }).First;

    private static async Task SelfAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/waivers");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("self-1", async () =>
        {
            await UserMenuAsync(scene, "My waivers");
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 1800, scene.Page.Locator("h1").First);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("section.card").First);
        });

        await scene.StepAsync("self-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Liability waiver", "Sign"));
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 2400, scene.Page.Locator("div.border.rounded, .bg-body-tertiary, .bg-light").First);
            await ShowManyAsync(scene, 1800, scene.Page.Locator("#For"));
            await scene.TypeAsync(scene.Page.Locator("#SignerName"), "Jamie Chen", 70);
        });

        await scene.StepAsync("self-3", async () =>
        {
            await ShowManyAsync(scene, 1800, scene.Page.Locator("#method-typed").Locator("xpath=ancestor::div[contains(@class,'mb-3')][1]"));
            await scene.TypeAsync(scene.Page.Locator("#TypedSignature"), "Jamie Chen", 70);
            await scene.ClickAsync(scene.Page.Locator("#Agree"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(SignButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("self-4", async () =>
        {
            // The site goes straight on to the next document; leave it and look at the list.
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Cancel") }).First);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 4200, ListItem(scene, "Liability waiver"));
        });
    }

    // ---- 05-care --------------------------------------------------------------------------------------------------

    private static async Task DrawAsync(Scene scene)
    {
        var canvas = scene.Page.Locator("canvas").First;
        await canvas.ScrollIntoViewIfNeededAsync();
        var box = await canvas.BoundingBoxAsync();
        var x = box.X;
        var y = box.Y;
        var w = box.Width;
        var h = box.Height;
        var first = new List<(double, double)>();

        for (var i = 0; i <= 28; i++)
        {
            var t = i / 28.0;
            first.Add((0.14 + (0.42 * t), 0.50 - (0.30 * Math.Sin(t * Math.PI * 3.2) * (1 - (0.4 * t)))));
        }

        var second = new List<(double, double)>();

        for (var i = 0; i <= 16; i++)
        {
            var t = i / 16.0;
            second.Add((0.56 + (0.26 * t), 0.58 - (0.26 * Math.Sin(t * Math.PI * 1.6))));
        }

        (double, double)[][] strokes =
        [
            [.. first],
            [.. second],
            [(0.16, 0.80), (0.40, 0.72), (0.66, 0.74), (0.84, 0.70)],
        ];

        foreach (var stroke in strokes)
        {
            await scene.MoveToAsync(x + (w * stroke[0].Item1), y + (h * stroke[0].Item2), 20);
            await scene.Page.Mouse.DownAsync();

            foreach (var (px, py) in stroke.Skip(1))
            {
                await scene.MoveToAsync(x + (w * px), y + (h * py), 14);
            }

            await scene.Page.Mouse.UpAsync();
            await scene.PauseAsync(250);
        }
    }

    private static async Task CareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewUserSceneAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/waivers");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("care-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Sign for someone in my care") }).First);
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#SignedForName"), "Noah Chen", 70);
            await scene.SelectAsync(scene.Page.Locator("#Relationship"), "Parent", 900);
            await ShowManyAsync(scene, 2000, scene.Page.Locator("#SignedForName"), scene.Page.Locator("#Relationship"));
        });

        await scene.StepAsync("care-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#SignerName"), "Jamie Chen", 70);
            await scene.ClickAsync(scene.Page.Locator("#method-drawn"), pauseAfter: 700);
            await DrawAsync(scene);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("#Agree"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(SignButton(scene));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("care-3", async () =>
        {
            await ShowManyAsync(scene, 2600, scene.Page.Locator("h1").First, scene.Page.Locator("#SignedForName"));
            await scene.SelectAsync(scene.Page.Locator("#Relationship"), "Parent", 700);
            await scene.TypeAsync(scene.Page.Locator("#SignerName"), "Jamie Chen", 70);
            await scene.TypeAsync(scene.Page.Locator("#TypedSignature"), "Jamie Chen", 70);
            await scene.ClickAsync(scene.Page.Locator("#Agree"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(SignButton(scene));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("care-4", async () =>
        {
            await ShowManyAsync(scene, 3600, Card(scene, "Noah Chen"));
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Media consent", "Sign"));
            await scene.PauseAsync(800);
            var who = scene.Page.Locator("#For");
            await who.EvaluateAsync("e => { e.size = e.options.length; }");
            await ShowManyAsync(scene, 2800, who);
            await who.EvaluateAsync("e => { e.size = 1; }");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Cancel") }).First);
            await scene.PauseAsync(900);
        });
    }

    // ---- 06-version -----------------------------------------------------------------------------------------------

    private static async Task VersionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/waivers");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Liability waiver", "Edit"));
            await scene.PauseAsync(700);
            var body = scene.Page.Locator("#WaiverDocument_Body");
            await ScrollToAsync(scene, Wrap(body), 100);
            await scene.ClickAsync(body, pauseAfter: 300);
            await body.PressAsync("Control+End");
            await body.PressSequentiallyAsync(" I wear a helmet on every bike ride.", new LocatorPressSequentiallyOptions { Delay = 30 });
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 5000, Wrap(body).Locator("span.hint"));
        });

        await scene.StepAsync("ver-2", async () =>
        {
            var again = scene.Page.Locator("#WaiverDocument_RequiresResign");
            await ShowManyAsync(scene, 7000, Wrap(again));
        });

        await scene.StepAsync("ver-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#WaiverDocument_ChangeNote"), "Adds the helmet rule for bike rides.", 35);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveBar(scene));
            await scene.PauseAsync(1400);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Liability waiver", "Edit"));
            await scene.PauseAsync(600);
            var versions = scene.Page.Locator("fieldset.ocat-card-versions");
            await ScrollToAsync(scene, versions, 120);
            await ShowManyAsync(scene, 3600, versions);
        });

        await SwitchUserAsync(scene, browser, "jamie");

        await scene.StepAsync("ver-4", async () =>
        {
            await scene.NavigateAsync("/waivers");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("section.card").First, scene.Page.Locator("section.card").Nth(1));
            var noah = scene.Page.Locator("section.card").Filter(new() { HasTextString = "Noah Chen" }).First;
            await scene.ClickAndWaitForNavigationAsync(noah.Locator("a").Filter(new() { HasTextRegex = Exact("Sign again") }).First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 3400, scene.Page.Locator(".alert").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Cancel") }).First);
            await scene.PauseAsync(500);
        });
    }

    // ---- 07-who ---------------------------------------------------------------------------------------------------

    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await GoToCutAsync(scene, "Signed waivers", "Content");
            await scene.PauseAsync(1200);
            var row = ListItem(scene, "Noah Chen");
            await scene.MoveToAsync(row.Locator("a").First);
            await ShowManyAsync(scene, 2200, row);
            await ShowManyAsync(scene, 2800, ListItem(scene, "Priya Patel"));
        });

        await scene.StepAsync("who-2", async () =>
        {
            await ShowManyAsync(scene, 4200, scene.Page.Locator("span.badge, .badge").Filter(new() { HasTextRegex = new Regex("^(Counts|Older version|Expired)$") }));
        });

        await scene.StepAsync("who-3", async () =>
        {
            var filter = scene.Page.Locator("select[name='Options.DocumentId']");
            await scene.SelectAsync(filter, "Media consent", 1200);
            await scene.PauseAsync(1500);
            await scene.SelectAsync(scene.Page.Locator("select[name='Options.DocumentId']"), "All waivers", 1000);
            await scene.PauseAsync(1200);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Chen", 70);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1800);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1000);
            await GoToCutAsync(scene, "Waivers", "Content");
            await scene.PauseAsync(600);
            var signatures = RowButton(scene, "Liability waiver", "Signatures");
            await scene.MoveToAsync(signatures);
            await ShowManyAsync(scene, 2200, signatures);
            await GoToCutAsync(scene, "Signed waivers", "Content");
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("who-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ListItem(scene, "Liability waiver, version 1, signed by").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 330, 12);
            await scene.PauseAsync(2400);
        });
    }

    // ---- 08-end ---------------------------------------------------------------------------------------------------

    private static async Task EndAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/waivers/signatures");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("end-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(ListItem(scene, "Priya Patel").Locator("a").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1200);
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Priya asked us to stop using her photos.", 40);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit].btn-danger").First);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3200, scene.Page.Locator("dl, .card, form").Filter(new() { HasTextString = "Withdrawn" }).First);
        });

        await scene.StepAsync("end-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact("Back to signed waivers") }).First);
            await scene.PauseAsync(1500);
            await scene.SelectAsync(scene.Page.Locator("select[name='show']"), "Withdrawn too", 1200);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3000, ListItem(scene, "Priya Patel"));
        });

        await scene.StepAsync("end-3", async () =>
        {
            await GoToCutAsync(scene, "Waivers", "Content");
            await scene.PauseAsync(800);
            var row = ListItem(scene, "Media consent");
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").First, pauseAfter: 600);
            await scene.ClickAsync(row.Locator(".dropdown-menu a, .dropdown-menu button").Filter(new() { HasTextRegex = Exact("Delete") }).First, pauseAfter: 1500);
            await ShowManyAsync(scene, 2400, scene.Page.Locator(".modal.show .modal-content").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .btn-danger, .modal.show .btn-primary").Filter(new() { HasTextRegex = Exact("Delete") }).First);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3000, scene.Page.Locator(".message-warning, .alert-warning, .alert").First);
            await scene.ClickAndWaitForNavigationAsync(RowButton(scene, "Media consent", "Edit"));
            await scene.PauseAsync(800);
            var active = scene.Page.Locator("#WaiverDocument_IsActive");
            await ShowManyAsync(scene, 2000, Wrap(active));
            await scene.ClickAsync(active, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(SaveBar(scene));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3000, ListItem(scene, "Media consent"));
        });
    }
}
