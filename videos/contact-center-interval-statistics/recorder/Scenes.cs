using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Contact Center interval statistics video, one method per "clip" of storyboard.json.
/// The site is seeded outside the capture (queues, agents and history by seed-reports.py of contact-center-reports; the
/// Interval Statistics feature is off until the first clip turns it on: see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-feature", FeatureAsync),
        ("04-page", PageAsync),
        ("05-rebuild", RebuildAsync),
        ("06-reports", ReportsAsync),
    ];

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

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a button that submits a form; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(400);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // Opens the groups of the admin menu on the way, then clicks the link.
    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        await SubmitAsync(scene, Exactly(nav, "a", linkText));
        await scene.PauseAsync(400);
    }

    private static async Task ScrollToAsync(Scene scene, ILocator locator, double offset = 160)
    {
        await scene.MoveToAsync(640, 420);

        for (var pass = 0; pass < 3; pass++)
        {
            var top = await locator.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
            var delta = top - offset;

            if (Math.Abs(delta) < 30)
            {
                return;
            }

            await scene.ScrollAsync(0, delta, (int)Math.Clamp(Math.Abs(delta) / 90, 8, 70));
        }
    }

    private static ILocator ItemRow(Scene scene, string text) => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator EditLink(ILocator row) => row.Locator("a").Filter(new() { HasTextString = "Edit" }).First;

    // ----- Report Builder -----

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    private static ILocator ReportField(Scene scene, string label) => scene.Page.Locator(".report-designer-field").Filter(new() { Has = scene.Page.Locator("span.flex-grow-1").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).First;

    private static ILocator Pills(Scene scene) => scene.Page.Locator("[data-shelf=columns] .report-designer-pill");

    private static async Task OpenDataSetPickerAsync(Scene scene, string category)
    {
        await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add data set\\s*$") }).First, pauseAfter: 900);
        await scene.ClickAsync(Modal(scene).Locator("nav[aria-label='Data sources'] button").Filter(new() { HasTextRegex = new Regex("^\\s*" + category + "\\s*\\d*\\s*$") }).First, pauseAfter: 700);
    }

    private static ILocator DataSetCard(Scene scene, string title) => Modal(scene).Locator(".card").Filter(new() { Has = scene.Page.Locator("h5, h6, .card-title, strong").Filter(new() { HasTextRegex = new Regex("^\\s*" + title + "\\s*$") }) }).First;

    private static async Task AddDataSetAsync(Scene scene, int index)
    {
        await scene.ClickAsync(Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Add\\s*$") }).Nth(index), pauseAfter: 1500);
    }

    // Drags a field onto Columns; if the drop does not take, the field's own button does the same.
    private static async Task ToColumnsAsync(Scene scene, string label, bool drag = true)
    {
        var field = ReportField(scene, label);
        await field.ScrollIntoViewIfNeededAsync();
        var before = await Pills(scene).CountAsync();

        if (drag)
        {
            await scene.DragToAsync(field, scene.Page.Locator("[data-shelf=columns]"));
            await scene.PauseAsync(300);
        }

        if (await Pills(scene).CountAsync() == before)
        {
            await scene.MoveToAsync(field.Locator("button[aria-label^='Add to columns']"));
            await field.Locator("button[aria-label^='Add to columns']").ClickAsync();
        }

        await scene.PauseAsync(450);
    }

    // ----- Report Builder -----

    private static ILocator DataSetAddButton(Scene scene, string title) => DataSetCard(scene, title).Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First;

    private static async Task ToPreviewAsync(Scene scene)
    {
        await scene.Page.Locator(".report-designer-preview").First.EvaluateAsync("e => e.scrollIntoView({ behavior: 'smooth', block: 'start' })");
        await scene.PauseAsync(900);
    }

    private static async Task ShowFieldsAsync(Scene scene, params string[] labels)
    {
        foreach (var label in labels)
        {
            var field = ReportField(scene, label);
            await field.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(field);
            await scene.PauseAsync(420);
            await scene.ClearHighlightsAsync();
        }
    }

    // ----- Interval Statistics -----

    private static ILocator Card(Scene scene, string title) => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h2").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).First;

    private static async Task OpenPageAsync(Scene scene)
    {
        await ClickMenuAsync(scene, ["Interaction Center", "Management"], "Interval Statistics");
    }

    private static async Task FeatureAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Features");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("fea-1", async () =>
        {
            await scene.PauseAsync(500);
            await ClickMenuAsync(scene, ["Tools"], "Features");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Interval", 80);
            await scene.PauseAsync(700);
            var row = scene.Page.Locator("li.list-group-item[data-filter-value*='IntervalStatistics']").First;
            await scene.HighlightAsync(row.Locator(".title, .description, p").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("#btn-enable-CrestApps_OrchardCore_ContactCenter_IntervalStatistics"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("#btn-disable-CrestApps_OrchardCore_ContactCenter_IntervalStatistics").WaitForAsync(new() { Timeout = 120000 }), 200);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("fea-2", async () =>
        {
            await scene.PauseAsync(700);
            await OpenPageAsync(scene);
            await scene.HighlightAsync(scene.Page.Locator("main p.text-muted").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task PageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/contact-center/interval-statistics");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pag-1", async () =>
        {
            await scene.PauseAsync(500);
            await OpenPageAsync(scene);
            await scene.HighlightAsync(Card(scene, "Progress"));
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("pag-2", async () =>
        {
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("pag-3", async () =>
        {
            await scene.HighlightAsync(Card(scene, "Today So Far"));
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("pag-4", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("main p.text-muted").First);
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task RebuildAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/contact-center/interval-statistics");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("reb-1", async () =>
        {
            await scene.PauseAsync(500);
            await OpenPageAsync(scene);
            await scene.HighlightAsync(Card(scene, "Rebuild"));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("reb-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#RebuildFrom"), pauseAfter: 300);
            await scene.Page.Locator("#RebuildFrom").FillAsync("2026-11-28");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("#RebuildTo"), pauseAfter: 300);
            await scene.Page.Locator("#RebuildTo").FillAsync("2026-12-04");
            await scene.PauseAsync(700);
            await scene.ClickAsync(Card(scene, "Rebuild").Locator("button[type=submit]"), pauseAfter: 100);
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("Asked for by").First.WaitForAsync(new() { Timeout = 60000 }), 200);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("reb-3", async () =>
        {
            await scene.HighlightAsync(Card(scene, "Rebuild"));
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task ReportsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/reports/designs", "/Admin/reports/builder/create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await scene.NavigateAsync("/Admin/reports/builder/create");
            await scene.PauseAsync(300);
            await OpenDataSetPickerAsync(scene, "Contact Center");
            await scene.TypeAsync(Modal(scene).GetByPlaceholder("Filter"), "intervals", 60);
            await scene.PauseAsync(500);
            await scene.HighlightAsync(DataSetCard(scene, "Queue intervals"));
            await scene.HighlightAsync(DataSetCard(scene, "Agent intervals"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await scene.ClickAsync(DataSetAddButton(scene, "Queue intervals"), pauseAfter: 1500);
            await ShowFieldsAsync(scene, "Offered", "Answered", "Abandoned", "Short abandons", "Voicemail", "Callbacks", "Transferred", "Talk (seconds)", "Wrap-up (seconds)");
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await ToColumnsAsync(scene, "Hour", drag: false);
            await ToColumnsAsync(scene, "Offered", drag: false);
            await ToPreviewAsync(scene);
            await scene.PauseAsync(1500);
        });
    }
}
