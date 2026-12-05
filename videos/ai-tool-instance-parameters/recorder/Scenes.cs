using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Tool Instance Parameters" video, one method per "clip" of storyboard.json. Every clip is the tool instance
/// editor: no model is called. The site is seeded by seed.recipe.json (the workflow Book appointment and the tool instances
/// book_appointment and get_order_status). A clip opens its page and adds the parameters of the clips before it off camera, so the
/// clips need no state from each other.
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    // Optional: the preview script of a build that reads the request fields of the editor (see README.md, "Recording it again").
    public static string PreviewScript { get; } = Environment.GetEnvironmentVariable("VIDEO_PREVIEW_JS");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-model", ModelAsync),
        ("04-fixed", FixedAsync),
        ("05-context", ContextAsync),
        ("06-send-as", SendAsAsync),
        ("07-check", CheckAsync),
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

    private static async Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var scene = await Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

        if (!string.IsNullOrEmpty(PreviewScript))
        {
            await scene.Page.RouteAsync(new Regex(@"tool-instance-parameters.*\.js"), route => route.FulfillAsync(new() { Path = PreviewScript, ContentType = "application/javascript" }));
        }

        return scene;
    }

    // ----- helpers -----

    private static ILocator Row(Scene scene, int index) => scene.Page.Locator(".parameter-row").Nth(index);

    private static ILocator Description(ILocator row) => row.Locator("input[name$='].Description']");

    private static ILocator AllowedValues(ILocator row) => row.Locator("input[name$='].AllowedValues']");

    private static ILocator AddButton(Scene scene) => scene.Page.Locator("#addParameter");

    // The edit page of a tool instance, found from the list so that no id is typed.
    private static async Task OpenInstanceAsync(Scene scene, string name)
    {
        await scene.OpenAsync("/Admin/ai/tool-instances");
        var href = await scene.Page.Locator($"a:text-is('{name}')").First.GetAttributeAsync("href");
        await scene.OpenAsync(href);
    }

    private static async Task CenterAsync(ILocator locator)
        => await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");

    // A parameter added off camera: it is what an earlier clip left on the page.
    private static async Task PreAddAsync(Scene scene, string name, string fill, string description = null, string fixedValue = null, bool secret = false, bool required = false, string defaultValue = null, string allowed = null, string context = null)
    {
        var page = scene.Page;
        await page.Locator("#addParameter").ClickAsync();
        var row = page.Locator(".parameter-row").Last;
        await row.Locator(".param-name").FillAsync(name);
        await row.Locator(".param-fill").SelectOptionAsync(new SelectOptionValue { Label = fill });
        await row.Locator(".param-binding").SelectOptionAsync(new SelectOptionValue { Label = "Workflow argument" });

        if (description != null)
        {
            await Description(row).FillAsync(description);
        }

        if (required)
        {
            await row.Locator(".param-required").CheckAsync();
        }

        if (defaultValue != null)
        {
            await row.Locator(".param-default").FillAsync(defaultValue);
        }

        if (allowed != null)
        {
            await AllowedValues(row).FillAsync(allowed);
        }

        if (fixedValue != null)
        {
            await row.Locator(".param-fixed-value").FillAsync(fixedValue);
        }

        if (secret)
        {
            await row.Locator(".param-secret").CheckAsync();
        }

        if (context != null)
        {
            await row.Locator(".param-context").FillAsync(context);
        }
    }

    private static async Task PreAddModelRowsAsync(Scene scene)
    {
        await PreAddAsync(scene, "date", "AI model provides", "The date the customer wants, written as year, month, day.", required: true);
        await PreAddAsync(scene, "visit_type", "AI model provides", "The kind of visit.", defaultValue: "checkup", allowed: "checkup, cleaning, consultation");
    }

    private static async Task PreAddFixedRowsAsync(Scene scene)
    {
        await PreAddAsync(scene, "location", "Fixed value", fixedValue: "Downtown clinic");
        await PreAddAsync(scene, "booking_key", "Fixed value", fixedValue: "contoso-demo-key", secret: true);
    }

    // ----- 03: a parameter the AI fills in -----

    private static async Task ModelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/tool-instances");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mod-1", async () =>
        {
            var edit = scene.Page.Locator("li, tr, .list-group-item").Filter(new() { HasText = "book_appointment" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).First;
            await scene.ClickAndWaitForNavigationAsync(edit);
            await CenterAsync(AddButton(scene));
            await scene.PauseAsync(500);
            await scene.ClickAsync(AddButton(scene));
        });

        var row = Row(scene, 0);

        await scene.StepAsync("mod-2", async () =>
        {
            await scene.TypeAsync(row.Locator(".param-name"), "date", delay: 70);
            await scene.SelectAsync(row.Locator(".param-type"), "Integer", 700);
            await scene.SelectAsync(row.Locator(".param-type"), "Boolean", 700);
            await scene.SelectAsync(row.Locator(".param-type"), "String", 700);
        });

        await scene.StepAsync("mod-3", async () =>
        {
            await scene.HighlightAsync(row.Locator(".param-fill"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(row.Locator(".param-binding"), "Workflow argument", 600);
            await scene.TypeAsync(Description(row), "The date the customer wants, written as year, month, day.", delay: 30);
        });

        await scene.StepAsync("mod-4", async () =>
        {
            await scene.ClickAsync(row.Locator(".param-required"));
            await scene.ClickAsync(AddButton(scene));
            var second = Row(scene, 1);
            await scene.TypeAsync(second.Locator(".param-name"), "visit_type", delay: 40);
            await scene.SelectAsync(second.Locator(".param-binding"), "Workflow argument", 400);
            await Description(second).FillAsync("The kind of visit.");
            await scene.TypeAsync(second.Locator(".param-default"), "checkup", delay: 40);
            await scene.TypeAsync(AllowedValues(second), "checkup, cleaning, consultation", delay: 30);
            await CenterAsync(AllowedValues(second));
            await scene.HighlightAsync(AllowedValues(second));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 04: a fixed value, and a secret -----

    private static async Task FixedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInstanceAsync(scene, "book_appointment");
        await PreAddModelRowsAsync(scene);
        await CenterAsync(AddButton(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("fix-1", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 2);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "location", delay: 60);
            await scene.SelectAsync(row.Locator(".param-binding"), "Workflow argument", 500);
            await scene.SelectAsync(row.Locator(".param-fill"), "Fixed value", 900);
        });

        await scene.StepAsync("fix-2", async () =>
        {
            var row = Row(scene, 2);
            await scene.TypeAsync(row.Locator(".param-fixed-value"), "Downtown clinic", delay: 60);
        });

        await scene.StepAsync("fix-3", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 3);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "booking_key", delay: 50);
            await scene.SelectAsync(row.Locator(".param-binding"), "Workflow argument", 400);
            await scene.SelectAsync(row.Locator(".param-fill"), "Fixed value", 500);
            await scene.TypeAsync(row.Locator(".param-fixed-value"), "contoso-demo-key", delay: 50);
            await scene.ClickAsync(row.Locator(".param-secret"));
            await scene.HighlightAsync(row.Locator(".param-fixed-value"));
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 05: a value from the conversation -----

    private static async Task ContextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInstanceAsync(scene, "book_appointment");
        await PreAddModelRowsAsync(scene);
        await PreAddFixedRowsAsync(scene);
        await CenterAsync(AddButton(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("ctx-1", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 4);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "phone", delay: 60);
            await scene.SelectAsync(row.Locator(".param-binding"), "Workflow argument", 500);
            await scene.SelectAsync(row.Locator(".param-fill"), "From context", 800);
            await scene.ClickAsync(row.Locator(".param-context"));
            await scene.HighlightAsync(row.Locator(".param-context"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ctx-2", async () =>
        {
            var row = Row(scene, 4);
            await scene.TypeAsync(row.Locator(".param-context"), "conversation.customer_address", delay: 45);
            await scene.HighlightAsync(row.Locator(".param-context").Locator("xpath=.."));
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ctx-3", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 5);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "tier", delay: 60);
            await scene.SelectAsync(row.Locator(".param-binding"), "Workflow argument", 400);
            await scene.SelectAsync(row.Locator(".param-fill"), "From context", 500);
            await scene.TypeAsync(row.Locator(".param-context"), "variables.tier", delay: 55);
            var save = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true });
            await scene.ClickAndWaitForNavigationAsync(save);
        });
    }

    // ----- 06: where the value goes -----

    private static async Task SendAsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInstanceAsync(scene, "get_order_status");
        await CenterAsync(AddButton(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("send-1", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 0);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "orderNumber", delay: 60);
            await scene.HighlightAsync(row.Locator(".param-binding"));
            await scene.SelectAsync(row.Locator(".param-binding"), "Path segment", 1100);
            await scene.SelectAsync(row.Locator(".param-binding"), "Request body field", 1100);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(row.Locator(".param-binding"), "Query string parameter", 800);
        });

        await scene.StepAsync("send-2", async () =>
        {
            await scene.ClickAsync(AddButton(scene));
            var row = Row(scene, 1);
            await CenterAsync(row);
            await scene.TypeAsync(row.Locator(".param-name"), "x_api_key", delay: 50);
            await scene.SelectAsync(row.Locator(".param-fill"), "Fixed value", 600);
            await scene.SelectAsync(row.Locator(".param-binding"), "Request header", 1200);
            await scene.SelectAsync(row.Locator(".param-fill"), "AI model provides", 1500);
            await scene.SelectAsync(row.Locator(".param-fill"), "Fixed value", 700);
            await scene.SelectAsync(row.Locator(".param-binding"), "Request header", 500);
        });

        await scene.StepAsync("send-3", async () =>
        {
            var row = Row(scene, 1);
            await scene.ClickAsync(row.Locator(".toggle-advanced"));
            await scene.TypeAsync(row.Locator(".param-binding-name"), "X-Api-Key", delay: 60);
            await scene.HighlightAsync(row.Locator(".param-binding-name"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 07: check and save -----

    private static async Task CheckAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInstanceAsync(scene, "get_order_status");
        await CenterAsync(AddButton(scene));
        await scene.StartCaptureAsync();

        await scene.StepAsync("chk-1", async () =>
        {
            var query = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add a Query Parameter" });
            await scene.HighlightAsync(query);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(query, pauseAfter: 900);
        });

        await scene.StepAsync("chk-2", async () =>
        {
            var preview = scene.Page.Locator("#parameterPreviewRequest");
            await preview.EvaluateAsync("e => e.scrollIntoView({ block: 'end' })");
            await scene.PauseAsync(500);
            await scene.HighlightAsync(preview.Locator("xpath=.."));
            await scene.PauseAsync(2000);
            await scene.ClearHighlightsAsync();
            var name = Row(scene, 0).Locator(".param-name");
            await scene.ClickAsync(name, pauseAfter: 150);
            await name.PressAsync("Control+A");
            await name.PressAsync("Delete");
            await name.PressSequentiallyAsync("orderNumber", new() { Delay = 70 });
        });

        await scene.StepAsync("chk-3", async () =>
        {
            await scene.ClickAsync(AddButton(scene), pauseAfter: 700);
            var remove = Row(scene, 1).Locator("button.btn-outline-danger, button[title='Remove Parameter']").First;
            await scene.ClickAsync(remove, pauseAfter: 900);
            var save = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true });
            await scene.ClickAndWaitForNavigationAsync(save);
        });
    }
}
