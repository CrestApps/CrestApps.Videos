using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, on the sample survey "Customer satisfaction" (web links "Public link" and "Website"), the content type
/// "Page", the published pages "Tell us how we did" and "Our stores", and the layer "Always" with the zones Content and Footer.
/// </summary>
public static partial class Scenes
{
    private const string Survey = "Customer satisfaction";

    private static string s_token;

    private const string TellUsEdit = "/Admin/Contents/ContentItems/4tellusdone0000000000000p1/Edit";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-part", PartAsync),
        ("04-pick", PickSurveyAsync),
        ("05-show", ShowAsAsync),
        ("06-widget", WidgetAsync),
        ("07-shortcode", ShortcodeAsync),
        ("08-closed", ClosedAsync),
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

    private static ILocator Save(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    // Clicks Save Draft or Publish; the wait for the server (publishing is slow on this machine) is cut out of the clip.
    private static async Task SaveAsync(Scene scene, string name)
    {
        var navigation = scene.Page.WaitForNavigationAsync(new() { Timeout = 90_000 });
        await scene.ClickAsync(Save(scene, name), pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await navigation;
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
        });
    }

    // Opens the editor of a page from Content > Content Items.
    private static async Task OpenPageAsync(Scene scene, string title)
    {
        await scene.NavigateAsync("/Admin/Contents/ContentItems");
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = title, Exact = true }).First);
        await scene.PauseAsync(900);
    }

    private static async Task OpenCollectorsAsync(Scene scene, bool quiet = false)
    {
        async Task Go()
        {
            await scene.NavigateAsync("/Admin/surveys");
            await scene.PauseAsync(quiet ? 100 : 700);
            var row = Item(scene, Survey);
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: quiet ? 200 : 800);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Collect Responses" }).First);
            await scene.PauseAsync(quiet ? 100 : 1000);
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

    // The page as a visitor sees it.
    private static async Task ViewAsync(Scene scene, string path, int pause = 3000)
    {
        await scene.NavigateAsync(path);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(pause);
    }

    private static async Task PartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("par-1", async () =>
        {
            await scene.NavigateAsync("/Admin/ContentTypes/List");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[role='btn-edit-Page']").First);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Parts" }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("par-2", async () =>
        {
            var tick = scene.Page.GetByLabel("Survey", new() { Exact = true }).First;
            await ScrollToAsync(tick, "center");
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("label.form-check-label").Filter(new() { HasTextString = "Survey" }).First, pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#add-selected-parts-button"));
            await scene.PauseAsync(300);
            var part = scene.Page.Locator("li").Filter(new() { HasTextString = "Shows a survey in the page" }).Last;
            await ScrollToAsync(part, "center");
            await scene.PauseAsync(300);
            await ShowAsync(scene, part, "Survey", 3500);
        });
    }

    private static async Task PickSurveyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pic-1", async () =>
        {
            await OpenPageAsync(scene, "Tell us how we did");
            var survey = scene.Page.Locator("#SurveyPart_SurveyId");
            await ScrollToAsync(survey, "center");
            await scene.PauseAsync(1000);
            var card = survey.Locator("xpath=ancestor::div[contains(@class,'card')][1]");
            await ShowAsync(scene, card, "Survey", 3500);
        });

        await scene.StepAsync("pic-2", async () =>
        {
            var survey = scene.Page.Locator("#SurveyPart_SurveyId");
            await OpenListAsync(scene, survey, 4, 2400);
            await CloseListAsync(scene, survey);
            await PickAsync(scene, survey, Survey, 1200);
            await ScrollToAsync(survey, "center");
            await ShowAsync(scene, Wrap(survey), "Open surveys only", 2000);
            await SaveAsync(scene, "Save Draft");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("pic-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Tell us how we did", Exact = true }).First);
            await scene.PauseAsync(1000);
            var link = scene.Page.Locator("#SurveyPart_CollectorId");
            await ScrollToAsync(link, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, link, 4, 2800);
            await CloseListAsync(scene, link);
            await PickAsync(scene, link, "Website", 1500);
        });

        await scene.StepAsync("pic-4", async () =>
        {
            var link = scene.Page.Locator("#SurveyPart_CollectorId");
            await OpenListAsync(scene, link, 4, 3200);
            await CloseListAsync(scene, link);
            await ShowAsync(scene, Wrap(link), "Link", 2500);
            await SaveAsync(scene, "Save Draft");
            await scene.PauseAsync(1200);
        });
    }

    private static async Task ShowAsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sho-1", async () =>
        {
            await OpenPageAsync(scene, "Tell us how we did");
            var show = scene.Page.Locator("#SurveyPart_Display");
            await ScrollToAsync(show, "center");
            await scene.PauseAsync(900);
            await OpenListAsync(scene, show, 3, 3800);
            await CloseListAsync(scene, show);
            await ShowAsync(scene, Wrap(show), "Show as", 1800);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("sho-2", async () =>
        {
            await ViewAsync(scene, "/tell-us-how-we-did", 2800);
            var start = scene.Page.GetByRole(AriaRole.Link, new() { Name = "Start" }).Or(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Start" })).First;
            await ScrollToAsync(start, "center");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(start);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("sho-3", async () =>
        {
            await scene.NavigateAsync(TellUsEdit);
            await scene.PauseAsync(300);
            var show = scene.Page.Locator("#SurveyPart_Display");
            await ScrollToAsync(show, "center");
            await scene.PauseAsync(300);
            await PickAsync(scene, show, "A button", 500);
            await TypeInAsync(scene, scene.Page.Locator("#SurveyPart_Text"), "Rate your visit");
            await scene.PauseAsync(600);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(200);
            await ViewAsync(scene, "/tell-us-how-we-did", 3800);
        });

        await scene.StepAsync("sho-4", async () =>
        {
            await scene.NavigateAsync(TellUsEdit);
            await scene.PauseAsync(300);
            var show = scene.Page.Locator("#SurveyPart_Display");
            await ScrollToAsync(show, "center");
            await scene.PauseAsync(300);
            await PickAsync(scene, show, "A link", 600);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(200);
            await ViewAsync(scene, "/tell-us-how-we-did", 3800);
        });
    }

    private static async Task WidgetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wid-1", async () =>
        {
            await scene.NavigateAsync("/Admin/Layers");
            await scene.PauseAsync(1500);
            var footer = scene.Page.Locator("[data-zone='Footer']").First;
            await ScrollToAsync(footer, "center");
            await scene.PauseAsync(1000);
            var add = footer.Locator("xpath=..").GetByRole(AriaRole.Button, new() { Name = "Add Widget" }).First;
            await scene.ClickAsync(add, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(footer.Locator("xpath=..").GetByRole(AriaRole.Link, new() { Name = "Survey", Exact = true }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("wid-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.Locator("form input[type='text']").First, "Rate your visit");
            var layer = scene.Page.Locator("form select").First;
            await PickAsync(scene, layer, "Always", 700);
            await ShowAsync(scene, Wrap(layer), "Layer", 1000);

            var survey = scene.Page.Locator("#SurveyPart_SurveyId");
            await ScrollToAsync(survey, "center");
            await scene.PauseAsync(400);
            await PickAsync(scene, survey, Survey, 900);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("wid-2b", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-zone='Footer']").GetByRole(AriaRole.Link, new() { Name = "Edit", Exact = true }).First, pauseAfter: 200);
            await scene.Page.WaitForURLAsync("**/Edit**");
            await scene.Page.WaitForLoadStateAsync(LoadState.Load);
            await scene.PauseAsync(500);
            var link = scene.Page.Locator("#SurveyPart_CollectorId");
            await ScrollToAsync(link, "center");
            await scene.PauseAsync(400);
            await PickAsync(scene, link, "Website", 900);
            await PickAsync(scene, scene.Page.Locator("#SurveyPart_Display"), "A button", 1100);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("wid-3", async () =>
        {
            await ViewAsync(scene, "/our-stores", 2000);
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' })");
            await scene.PauseAsync(4200);
        });
    }

    private static async Task ShortcodeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("sc-1", async () =>
        {
            await OpenCollectorsAsync(scene);
            var row = Item(scene, "Website");
            var text = await row.InnerTextAsync();
            var match = Regex.Match(text, "/s/([A-Za-z0-9_-]{8,})");
            s_token = match.Success ? match.Groups[1].Value : throw new InvalidOperationException("No web link address in the Website row: " + text);
            var address = row.GetByText(Regex.Escape("/s/" + s_token)).First;
            await ShowAsync(scene, await address.CountAsync() > 0 ? address : row, "Last part of the address", 4500);
        });

        await scene.StepAsync("sc-2", async () =>
        {
            await OpenPageAsync(scene, "Our stores");
            var editor = scene.Page.Locator(".trumbowyg-editor").First;
            await ScrollToAsync(editor, "center");
            await scene.PauseAsync(800);
            await scene.ClickAsync(editor.Locator("p").First, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("End");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("[survey " + s_token + "]", new() { Delay = 40 });
            await scene.PauseAsync(1800);
            await SaveAsync(scene, "Publish");
            await scene.PauseAsync(800);
            await ViewAsync(scene, "/our-stores", 4500);
        });
    }

    private static async Task ClosedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.OffCameraAsync(async () =>
        {
            await scene.NavigateAsync(TellUsEdit);
            var again = scene.Page.Locator("#SurveyPart_Display");
            await PickAsync(scene, again, "The survey in the page", 300);
            await scene.Page.Locator("#SurveyPart_Text").FillAsync(string.Empty);
            await scene.ClickAndWaitForNavigationAsync(Save(scene, "Publish"));
        });

        await scene.StartCaptureAsync();

        await scene.StepAsync("cls-1", async () =>
        {
            await OpenCollectorsAsync(scene, quiet: true);
            var row = Item(scene, "Website");
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Close" }).First);
            await scene.PauseAsync(900);
            await ViewAsync(scene, "/tell-us-how-we-did", 3800);
        });

        await scene.StepAsync("cls-2", async () =>
        {
            await OpenCollectorsAsync(scene, quiet: true);
            var row = Item(scene, "Website");
            await scene.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(row.GetByRole(AriaRole.Link, new() { Name = "Open" }).First);
            await scene.PauseAsync(900);
            await ViewAsync(scene, "/tell-us-how-we-did", 4000);
        });
    }
}
