using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Service Desk Reports video, one method per "clip" of storyboard.json. They start from the Contoso
/// help desk with the seed described in README.md. admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-volume", VolumeAsync),
        ("04-speed", SpeedAsync),
        ("05-people", PeopleAsync),
        ("06-builder", BuilderAsync),
    ];

    private const string ViewPrefix = "/Admin/Reports/view/";

    // The admin menu: Reports, the category, then the report.
    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").Last);
    }

    private static Task OpenReportAsync(Scene scene, string category, string slug)
        => MenuPathAsync(scene, ["Reports", category], ViewPrefix + slug);

    // A summary tile by its label.
    private static ILocator Tile(Scene scene, string label)
        => scene.Page.Locator(".card.h-100").Filter(new() { Has = scene.Page.Locator(".text-uppercase").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(label)}\s*$", RegexOptions.IgnoreCase) }) }).First;

    // A section of the report by its heading.
    private static ILocator Section(Scene scene, string heading)
        => scene.Page.Locator("section.report-section").Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(heading)}\s*$") }) }).First;

    private static ILocator Summary(Scene scene)
        => scene.Page.Locator("div.row.g-3").Filter(new() { Has = scene.Page.Locator(".card.h-100") }).First;

    // Points at each tile in turn.
    private static async Task TilesAsync(Scene scene, int hold, params string[] labels)
    {
        foreach (var label in labels)
        {
            await ShowAsync(scene, Tile(scene, label), null, hold);
        }
    }

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // Goes to a section of the report and points at it.
    private static async Task SectionAsync(Scene scene, string heading, int hold, double margin = 140)
    {
        var section = Section(scene, heading);
        await ScrollToAsync(scene, section, margin);
        await ShowAsync(scene, section, null, hold);
    }

    // ----- 03-volume -----

    private static async Task VolumeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("vol-1", async () =>
        {
            await OpenReportAsync(scene, "Operations", "tickets-volume-backlog");
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("[data-drp-toggle]").First, "The days to count", 1800);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }).First, null, 1500);
        });

        await scene.StepAsync("vol-2", async () =>
        {
            await TilesAsync(scene, 1300, "Created", "Solved", "Open now", "Overdue now", "Unassigned now");
        });

        await scene.StepAsync("vol-3", async () =>
        {
            await SectionAsync(scene, "Created and solved by day", 1800);
            await SectionAsync(scene, "Age of open tickets", 2400);
            await ScrollAsync(scene, 0, 700);
            await SectionAsync(scene, "Backlog at the start of each day", 2400, 260);
        });

        await scene.StepAsync("vol-4", async () =>
        {
            await OpenReportAsync(scene, "Operations", "tickets-distribution");
            await scene.PauseAsync(700);

            foreach (var heading in new[] { "By channel", "By desk", "By ticket type", "By priority", "By where they stand now" })
            {
                await SectionAsync(scene, heading, 900, 200);
            }
        });
    }

    // ----- 04-speed -----

    private static async Task SpeedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("spd-1", async () =>
        {
            await OpenReportAsync(scene, "Operations", "tickets-response-times");
            await scene.PauseAsync(700);
            await TilesAsync(scene, 800, "Created", "Responded", "Median first response (calendar time)", "Median time to solve (calendar time)", "Solved on first contact");
        });

        await scene.StepAsync("spd-2", async () =>
        {
            var section = Section(scene, "By priority");
            await ScrollToAsync(scene, section, 160);
            await ShowAsync(scene, section.Locator("table").First, null, 1800);
            await ShowAsync(scene, scene.Page.GetByText("Times are calendar time from when the ticket was created.").First, null, 2200);
        });

        await scene.StepAsync("spd-3", async () =>
        {
            await OpenReportAsync(scene, "Operations", "tickets-service-levels");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Summary(scene), null, 2200);
            await SectionAsync(scene, "By target", 2200, 200);
            await SectionAsync(scene, "By account", 2400, 200);
        });
    }

    // ----- 05-people -----

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await OpenReportAsync(scene, "Agent Performance", "tickets-agent-team-performance");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Summary(scene), null, 1800);
            await SectionAsync(scene, "By assignee", 2000, 200);
            await SectionAsync(scene, "By team", 2400, 200);
        });

        await scene.StepAsync("ppl-2", async () =>
        {
            await OpenReportAsync(scene, "Agent Performance", "tickets-time");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Summary(scene), null, 1400);

            foreach (var heading in new[] { "By person", "By account", "By desk", "By ticket type", "Tickets with the most time" })
            {
                await SectionAsync(scene, heading, 500, 200);
            }
        });

        await scene.StepAsync("ppl-3", async () =>
        {
            await OpenReportAsync(scene, "Agent Performance", "tickets-resolution-work-time");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Summary(scene), null, 2400);
            await ShowAsync(scene, Tile(scene, "Touch ratio"), null, 1400);
            await SectionAsync(scene, "Tickets that took the most effort", 1800, 200);
        });

        await scene.StepAsync("ppl-4", async () =>
        {
            await OpenReportAsync(scene, "Executive", "tickets-account-health");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Summary(scene), null, 2800);
            await SectionAsync(scene, "By account", 2800, 200);
            await ShowAsync(scene, scene.Page.Locator("tbody tr").Filter(new() { HasTextString = "Contoso" }).First, null, 1400);
        });
    }

    // ----- 06-builder -----

    private static ILocator DesignerField(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    // Drags a field onto Columns; if the drop did not take, tries once more.
    private static async Task DragColumnAsync(Scene scene, string key)
    {
        var pills = Shelf(scene, "columns").Locator(".report-designer-pill");
        var before = await pills.CountAsync();

        for (var attempt = 0; attempt < 3; attempt++)
        {
            await scene.DragToAsync(DesignerField(scene, key), Shelf(scene, "columns"));
            await scene.PauseAsync(1200);

            if (await pills.CountAsync() > before)
            {
                return;
            }

            Console.WriteLine($"  (the drop of {key} did not take, attempt {attempt + 1})");
        }
    }

    private static async Task BuilderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bld-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports"], "/Admin/reports/designs");
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "New Report" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator(".modal.show nav .nav-link").Filter(new() { HasTextRegex = new Regex(@"^\s*Tickets") }).First, pauseAfter: 700);
        });

        await scene.StepAsync("bld-2", async () =>
        {
            foreach (var title in new[] { "Tickets", "Ticket replies and notes", "Ticket changes", "Ticket links", "Ticket backlog", "Ticket categories" })
            {
                var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).First;
                await ShowAsync(scene, card, null, 1900);
            }
        });

        await scene.StepAsync("bld-3", async () =>
        {
            var tickets = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title").Filter(new() { HasTextRegex = new Regex(@"^\s*Tickets\s*$") }) }).First;
            await scene.ClickAsync(tickets.Locator(".card-footer button").First, pauseAfter: 600);
            await scene.Page.GetByText("Draft saved").First.WaitForAsync(new() { Timeout = 20_000 });
            await scene.PauseAsync(1200);
            await DragColumnAsync(scene, "Tickets.Desk");
            await DragColumnAsync(scene, "Tickets.Status");
            await scene.TypeAsync(scene.Page.Locator(".report-designer-data input").First, "rows", delay: 60);
            await scene.PauseAsync(400);
            await DragColumnAsync(scene, "$count");
            await scene.MoveToAsync(scene.Page.GetByText("result rows").First);
            await scene.ScrollAsync(0, 600);
            await scene.PauseAsync(1600);
            await scene.PauseAsync(2200);
        });
    }
}
