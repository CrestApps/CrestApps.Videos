using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, on the sample survey "Customer satisfaction" (with its default web link "Public link"), the content type
/// "Survey Page" and the draft item "Tell us how we did". The kiosk and the page are opened as a signed-out visitor (cookies cleared).
/// </summary>
public static partial class Scenes
{
    private const string Survey = "Customer satisfaction";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-collect", CollectAsync),
        ("04-weblink", WebLinkAsync),
        ("05-kiosk", KioskAsync),
        ("06-close", CloseAsync),
        ("07-embed", EmbedAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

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

    private static async Task OpenCollectorsAsync(Scene scene)
    {
        await scene.NavigateAsync("/Admin/surveys");
        await scene.PauseAsync(900);
        var row = Item(scene, Survey);
        await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Collect Responses" }).First);
        await scene.PauseAsync(1200);
    }

    private static async Task OpenCollectorsQuietAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var row = Item(scene, Survey);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 300);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Collect Responses" }).First);
        });
    }

    private static async Task CollectAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("col-1", async () =>
        {
            await OpenCollectorsAsync(scene);
        });

        await scene.StepAsync("col-2", async () =>
        {
            await ShowAsync(scene, Item(scene, "Public link"), "A web link", 5200);
        });

        await scene.StepAsync("col-3", async () =>
        {
            var copy = Item(scene, "Public link").Locator("[title='Copy the link'], button[title*='Copy']").First;
            await scene.ClickAsync(copy, pauseAfter: 2200);
        });

        await scene.StepAsync("col-4", async () =>
        {
            var qr = Item(scene, "Public link").GetByRole(AriaRole.Link, new() { Name = "QR Code" }).First;
            var href = await qr.GetAttributeAsync("href");
            await scene.ClickAsync(qr, pauseAfter: 200);
            // The browser saves the SVG as a file: show the picture it holds, full frame.
            await scene.Page.EvaluateAsync("async (url) => { const svg = await (await fetch(url)).text(); const box = document.createElement('div'); box.style.cssText = 'position:fixed;inset:0;z-index:99999;background:#fff;display:flex;align-items:center;justify-content:center'; box.innerHTML = svg; const el = box.querySelector('svg'); if (el) { el.style.width = '70vh'; el.style.height = '70vh'; } document.body.appendChild(box); }", href);
            await scene.PauseAsync(4200);
        });
    }

    private static async Task WebLinkAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenCollectorsQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("web-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Web Link" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("web-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#Name"), "Newsletter");
            var opens = scene.Page.Locator("#Opens");
            await scene.ClickAsync(opens, pauseAfter: 200);
            await opens.FillAsync("2026-12-06T08:00");
            await scene.PauseAsync(700);
            var closes = scene.Page.Locator("#Closes");
            await scene.ClickAsync(closes, pauseAfter: 200);
            await closes.FillAsync("2027-01-06T18:00");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("web-3", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#MaxResponses"), "200");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#MaxResponses")), "Most responses", 2500);
        });

        await scene.StepAsync("web-4", async () =>
        {
            var pw = scene.Page.Locator("#Password");
            await ScrollToAsync(pw, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, Wrap(pw), "Password", 3500);
        });

        await scene.StepAsync("web-5", async () =>
        {
            await ShowAsync(scene, Wrap(scene.Page.Locator("#Variables")), "Hidden variables", 5500);
        });

        await scene.StepAsync("web-6", async () =>
        {
            var culture = scene.Page.Locator("#Culture");
            await ScrollToAsync(culture, "center");
            await scene.PauseAsync(500);
            await ShowAsync(scene, Wrap(culture), "Language", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("web-7", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Newsletter").GetByRole(AriaRole.Link, new() { Name = "Edit" }).First);
            await scene.PauseAsync(3500);
        });
    }

    private static async Task KioskAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenCollectorsQuietAsync(scene);
        await scene.StartCaptureAsync();

        string kioskAddress = null;

        await scene.StepAsync("kio-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Kiosk" }).First);
            await scene.PauseAsync(1200);
            await TypeInAsync(scene, scene.Page.Locator("#Name"), "Front desk tablet");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("kio-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("#KioskResetSeconds"), "8");
            await ShowAsync(scene, Wrap(scene.Page.Locator("#KioskResetSeconds")), "Show the ending for", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(2000);
            await ShowAsync(scene, Item(scene, "Front desk tablet"), "A kiosk", 2200);
            await scene.OffCameraAsync(async () =>
            {
                var html = await Item(scene, "Front desk tablet").InnerHTMLAsync();
                var m = System.Text.RegularExpressions.Regex.Match(html, "/s/[A-Za-z0-9_-]{8,}");
                kioskAddress = m.Value;
                Console.WriteLine($"kiosk address {kioskAddress}");
            });
        });

        await scene.StepAsync("kio-3", async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.NavigateAsync(kioskAddress);
            await scene.PauseAsync(1500);
            var start = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start" });
            if (await start.CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(start.First);
            }

            await scene.PauseAsync(1000);
            var stars = scene.Page.Locator("input[type=radio]");
            Console.WriteLine($"radios: {await stars.CountAsync()}");
            await scene.ClickAsync(scene.Page.Locator("label:has(input[type=radio][value='5']), label[for$='5']").First, pauseAfter: 900);
            await TypeInAsync(scene, scene.Page.Locator("textarea").First, "Friendly staff");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).First, pauseAfter: 2500);
            await scene.PauseAsync(6500);
        });

        await scene.StepAsync("kio-4", async () =>
        {
            await scene.PauseAsync(5500);
        });
    }

    private static async Task CloseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await OpenCollectorsQuietAsync(scene);
        await scene.OffCameraAsync(async () =>
        {
            var closed = Item(scene, "Newsletter");

            if (await closed.GetByText("Closed", new() { Exact = true }).CountAsync() > 0)
            {
                await scene.ClickAsync(closed.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 300);
                await scene.ClickAndWaitForNavigationAsync(closed.GetByRole(AriaRole.Link, new() { Name = "Open" }).First);
            }
        });
        await scene.StartCaptureAsync();

        await scene.StepAsync("clo-1", async () =>
        {
            var row = Item(scene, "Newsletter");
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Close" }).First);
            await scene.PauseAsync(2800);
        });

        await scene.StepAsync("clo-2", async () =>
        {
            var row = Item(scene, "Newsletter");
            await ShowAsync(scene, row, "Closed", 2000);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 3500);
        });
    }

    private static async Task EmbedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("emb-1", async () =>
        {
            await scene.NavigateAsync("/Admin/ContentTypes/Edit/SurveyPage");
            await scene.PauseAsync(1500);
            var part = scene.Page.Locator("li").Filter(new() { HasTextString = "Shows a survey in the page" }).Last;
            await ScrollToAsync(part, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, part, "Survey", 3500);
        });

        await scene.StepAsync("emb-2", async () =>
        {
            await scene.NavigateAsync("/Admin/Contents/ContentItems");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Tell us how we did" }).First);
            await scene.PauseAsync(1000);
            var survey = scene.Page.Locator("#SurveyPart_SurveyId");
            await ScrollToAsync(survey, "center");
            await scene.PauseAsync(800);
            await PickAsync(scene, survey, Survey, 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Tell us how we did" }).First);
            await scene.PauseAsync(1000);
            var link = scene.Page.Locator("#SurveyPart_CollectorId");
            await ScrollToAsync(link, "center");
            await scene.PauseAsync(800);
            await OpenListAsync(scene, link, 4, 2200);
            await CloseListAsync(scene, link);
            await PickAsync(scene, link, "Public link", 1200);
        });

        await scene.StepAsync("emb-3", async () =>
        {
            var show = scene.Page.Locator("#SurveyPart_Display");
            await ScrollToAsync(show, "center");
            await scene.PauseAsync(700);
            await OpenListAsync(scene, show, 3, 3200);
            await CloseListAsync(scene, show);
            await ShowAsync(scene, Wrap(scene.Page.Locator("#SurveyPart_Text")), "Button or link text", 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("emb-4", async () =>
        {
            await scene.Page.Context.ClearCookiesAsync();
            await scene.NavigateAsync("/Contents/ContentItems/4tellusdraft000000000000a1");
            await scene.PauseAsync(3500);
            var start = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Start" });
            var startButton = scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start" });
            if (await startButton.CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(startButton.First);
            }
            else if (await start.CountAsync() > 0)
            {
                await scene.ClickAndWaitForNavigationAsync(start.First);
            }

            await scene.PauseAsync(3500);
        });
    }
}
