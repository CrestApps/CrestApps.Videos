using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: translations" video, one method per "clip" of storyboard.json. The site is the Surveys site of
/// batch 2-17 (cultures en-US and fr-FR) plus the seed of README.md. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-open", OpenTranslationsAsync),
        ("04-translate", TranslateAsync),
        ("05-publish", PublishAsync),
        ("06-file", FileAsync),
        ("07-current", CurrentAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // A row of an admin list.
    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).Filter(new() { Has = scene.Page.Locator("a.btn, button, a") }).First;

    // The French texts, in the order of the page: title, introduction, page, two questions, the title and the text of the ending.
    private static readonly string[] s_french =
    [
        "Comment nous sommes-nous débrouillés ?",
        "<p>Deux questions rapides sur votre dernière visite.</p>",
        "Votre visite",
        "Êtes-vous satisfait de votre visite ?",
        "Que pourrions-nous améliorer ?",
        "Merci",
        "<p>Merci pour vos réponses.</p>",
    ];

    // The folder that holds the translated file of the clip 06-file (outside the workspace, never committed).
    private static string UploadFile => Path.Combine(Environment.GetEnvironmentVariable("VIDEO_UPLOAD_DIR") ?? Path.GetTempPath(), "net-promoter-score.fr-FR.json");

    private static async Task<string> SurveyIdAsync(IBrowser browser, string title)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, "/Admin/surveys");
            var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First.Locator("a[href*='/design']").First.GetAttributeAsync("href");
            return Regex.Match(href, "surveys/([^/]+)/design").Groups[1].Value;
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // Takes French out of the supported cultures of the site, or puts it back (off camera).
    private static async Task SetFrenchAsync(IBrowser browser, bool on)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, "/Admin/Settings/localization");
            var row = page.Locator("table tbody tr").Filter(new() { HasTextString = "fr-FR" });

            if (on && await row.CountAsync() == 0)
            {
                await page.Locator("select").Filter(new() { Has = page.Locator("option[value='fr-FR']") }).First.SelectOptionAsync(new SelectOptionValue { Value = "fr-FR" });
                await page.Locator("button, a").Filter(new() { HasTextString = "Add culture" }).First.ClickAsync();
            }
            else if (!on && await row.CountAsync() > 0)
            {
                await row.First.Locator("a[title='Remove culture']").ClickAsync();
            }
            else
            {
                return;
            }

            await page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.WaitForTimeoutAsync(3000);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // The survey's pages carry the same side menu; this opens one of its items.
    private static ILocator SideItem(Scene scene, string text) => scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    private static ILocator Culture(Scene scene) => scene.Page.Locator("#translation-culture");

    private static async Task OpenTranslationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await SetFrenchAsync(browser, false);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("open-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(700);
            await SubmitAsync(scene, Row(scene, "Customer satisfaction").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Design\s*$") }).First);
            await scene.PauseAsync(1200);
            await SubmitAsync(scene, SideItem(scene, "Translations"));
            await scene.PauseAsync(600);
            await HoldAsync(scene, page.GetByText("The site has only one culture").First, 4000);
        });

        await scene.OffCameraAsync(async () =>
        {
            await SetFrenchAsync(browser, true);
            await page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        }, 300);

        await scene.StepAsync("open-2", async () =>
        {
            await scene.PauseAsync(800);
            var select = Culture(scene);
            await HoldAsync(scene, CardOf(scene, "Culture"), 1500);
            var label = (await select.Locator("option").AllInnerTextsAsync()).Last().Trim();
            await scene.SelectAsync(select, label, 1000);
            await SubmitAsync(scene, Btn(scene, "Open"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await HoldAsync(scene, page.GetByText("texts are translated").First, 5000);
        });
    }

    private static async Task TranslateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, "Customer satisfaction");
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/translations?culture=fr-FR");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("tr-1", async () =>
        {
            await scene.PauseAsync(800);
            await HoldAsync(scene, CardOf(scene, "Survey"), 3000);
            await HoldAsync(scene, CardOf(scene, "Pages"), 3000);
        });

        await scene.StepAsync("tr-2", async () =>
        {
            await HoldAsync(scene, CardOf(scene, "Questions"), 3500);
            await HoldAsync(scene, CardOf(scene, "Endings"), 3500);
        });

        await scene.StepAsync("tr-3", async () =>
        {
            await GoToAsync(scene, page.Locator("#translation-0"));
            await FillTypeAsync(scene, page.Locator("#translation-0"), s_french[0]);
            await scene.PauseAsync(500);
            await FillTypeAsync(scene, page.Locator("#translation-2"), s_french[2]);
            await scene.PauseAsync(500);
            await FillTypeAsync(scene, page.Locator("#translation-3"), s_french[3]);
            await scene.PauseAsync(500);

            foreach (var i in new[] { 1, 4, 5, 6 })
            {
                await page.Locator($"#translation-{i}").FillAsync(s_french[i]);
            }

            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("tr-4", async () =>
        {
            await SubmitSameAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("The translation has been saved in the draft").First, 2500);
            await HoldAsync(scene, page.GetByText("texts are translated").First, 3000);
        });
    }

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, "Customer satisfaction");
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/translations?culture=fr-FR");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        string link = null;

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, Exactly(page.Locator("body"), "a, button", "Publish"), 1800);
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a, button", "Publish"));
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.GetByText("Changes Since Version 1").First, 2500);
            await SubmitAsync(scene, Btn(scene, "Publish Version 2"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("Version 2 has been published").First, 2000);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            if (!page.Url.EndsWith("/collectors", StringComparison.OrdinalIgnoreCase))
            {
                await SubmitAsync(scene, SideItem(scene, "Collectors"));
            }

            await scene.PauseAsync(1500);
            await SubmitAsync(scene, Row(scene, "Public link").Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(800);
            link = await page.Locator("#collector-link").InputValueAsync();
            await GoToAsync(scene, page.Locator("#Culture"));
            await FillTypeAsync(scene, page.Locator("#Culture"), "fr-FR");
            await HoldAsync(scene, GroupOf(page.Locator("#Culture")), 3500);
            await SubmitAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await scene.OffCameraAsync(async () => await page.GotoAsync(link, new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
            await scene.PauseAsync(2500);
            await SubmitAsync(scene, page.Locator("button[type=submit]:visible").First);
            await scene.PauseAsync(2500);
            await scene.ClickAsync(page.Locator("label[for$='-4']").First, pauseAfter: 900);
            await SubmitAsync(scene, page.Locator("button[name='direction'][value='finish']"));
            await scene.PauseAsync(3000);
        });
    }

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, "Net Promoter Score");
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/translations");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("file-1", async () =>
        {
            await scene.PauseAsync(1000);
            var select = Culture(scene);
            var label = (await select.Locator("option").AllInnerTextsAsync()).Last().Trim();
            await scene.SelectAsync(select, label, 800);
            await SubmitAsync(scene, Btn(scene, "Open"));
            await scene.PauseAsync(800);
            var file = page.Locator("#translation-file");
            await ShowManyAsync(scene, 3500, file, Btn(scene, "Import"), Btn(scene, "Export"));
            await scene.ClickAsync(Btn(scene, "Export"), pauseAfter: 1500);
        });

        await scene.StepAsync("file-2", async () =>
        {
            var file = page.Locator("#translation-file");
            await scene.MoveToAsync(file);
            await file.SetInputFilesAsync(UploadFile);
            await scene.PauseAsync(1500);
            await SubmitSameAsync(scene, Btn(scene, "Import"));
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("were imported into the draft").First, 3000);
        });

        await scene.StepAsync("file-3", async () =>
        {
            await HoldAsync(scene, page.GetByText("were left out because their original text has changed").First, 4500);
            var empty = page.Locator("#translation-2");
            await GoToAsync(scene, empty);
            await ShowManyAsync(scene, 3000, empty);
        });
    }

    private static async Task CurrentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser, "Customer satisfaction");
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/translations?culture=fr-FR");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("cur-1", async () =>
        {
            await scene.PauseAsync(1000);
            await HoldAsync(scene, page.GetByText("translations are out of date").First, 4000);
            var badge = page.Locator(".badge").Filter(new() { HasTextString = "Out of date" }).First;
            await GoToAsync(scene, badge);
            await ShowManyAsync(scene, 3500, badge);
        });

        await scene.StepAsync("cur-2", async () =>
        {
            var mark = page.GetByLabel("Mark current").First;
            await HoldAsync(scene, GroupOf(mark), 2500);
            await scene.ClickAsync(mark, pauseAfter: 1000);
            await SubmitSameAsync(scene, SaveButton(scene));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("The translation has been saved").First, 2500);
        });

        await scene.StepAsync("cur-3", async () =>
        {
            await GoToAsync(scene, page.Locator("#translation-0"));
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(page.Locator("#translation-2"));
            await scene.PauseAsync(1800);
            await scene.MoveToAsync(page.Locator("#translation-3"));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("cur-4", async () =>
        {
            await page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(800);
            await HoldAsync(scene, Exactly(page.Locator("body"), "a, button", "Publish"), 3500);
            await ShowManyAsync(scene, 2500, page.GetByText("Unpublished changes").First);
        });
    }
}
