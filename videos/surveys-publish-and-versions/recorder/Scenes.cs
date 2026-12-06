using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: publish and versions" video, one method per "clip" of storyboard.json. The site is the Surveys
/// site of batch 2-17 plus the seed of README.md. Everything is recorded as admin.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-first", FirstAsync),
        ("04-checks", ChecksAsync),
        ("05-changes", ChangesAsync),
        ("06-versions", VersionsAsync),
        ("07-restore", RestoreAsync),
        ("08-preview", PreviewAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private const string SurveyTitle = "Delivery feedback";

    // A row of an admin list.
    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item.item, li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).Filter(new() { Has = scene.Page.Locator("a.btn, button, a") }).First;

    // The survey's pages carry the same side menu; this opens one of its items.
    private static ILocator SideItem(Scene scene, string text) => scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    private static ILocator Header(Scene scene) => scene.Page.Locator("main").First;

    private static ILocator Badge(Scene scene, string text) => scene.Page.Locator(".badge").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    private static ILocator PublishCard(Scene scene, string title) => scene.Page.Locator(".card, fieldset").Filter(new() { Has = scene.Page.Locator(".card-header, legend, h1, h2, h3, h4, h5, h6").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).Last;

    private static async Task<string> SurveyIdAsync(IBrowser browser)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, "/Admin/surveys");
            var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = SurveyTitle }).First.Locator("a[href*='/design']").First.GetAttributeAsync("href");
            return Regex.Match(href, "surveys/([^/]+)/design").Groups[1].Value;
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // Opens the dialog that asks for a confirmation, holds it, and confirms it (the page reloads).
    private static async Task ConfirmAsync(Scene scene, int holdMs)
    {
        var modal = scene.Page.Locator(".modal.show");
        await HoldAsync(scene, modal, holdMs);
        await scene.PauseAsync(300);
        var before = scene.Page.Url;
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(modal.Locator("#modalOkButton"), pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 60000 }), 200);
        await scene.PauseAsync(900);
    }

    private static async Task FirstAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("first-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(700);
            await SubmitAsync(scene, Row(scene, SurveyTitle).Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Design\s*$") }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, Badge(scene, "Draft"), 2200);
            await ShowManyAsync(scene, 2800, page.GetByRole(AriaRole.Button, new() { Name = "Save Draft" }), page.Locator("button[name='submit.Publish']:visible").First, Exactly(page.Locator("body"), "a, button", "Back"));
            await SubmitAsync(scene, page.Locator("button[name='submit.Publish']:visible").First);
        });

        await scene.StepAsync("first-2", async () =>
        {
            await scene.PauseAsync(800);
            await HoldAsync(scene, page.GetByText("Publishing makes the first version").First, 3000);
            var notes = page.GetByLabel("Notes");
            await FillTypeAsync(scene, notes, "First version");
            await HoldAsync(scene, GroupOf(notes), 2200);
        });

        await scene.StepAsync("first-3", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Publish Version 1"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("Version 1 has been published").First, 2200);
            await ShowManyAsync(scene, 3500, Badge(scene, "Open"), page.GetByText("Version 1", new() { Exact = true }).First);
        });
    }

    private static async Task ChecksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("chk-1", async () =>
        {
            await scene.PauseAsync(1000);
            await OpenAsync(scene, "Surveys");
            await SubmitAsync(scene, Link(scene, "/Admin/surveys"));
            await scene.PauseAsync(700);
            var row = Row(scene, SurveyTitle);
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 600);
            await SubmitAsync(scene, row.Locator(".dropdown-menu.show a, .actions-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Versions\s*$") }).First);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3500, Badge(scene, "Open"), Badge(scene, "Unpublished changes"), Exactly(page.Locator("body"), "a, button", "Publish"));
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a, button", "Publish"));
        });

        await scene.StepAsync("chk-2", async () =>
        {
            await scene.PauseAsync(800);
            await HoldAsync(scene, PublishCard(scene, "Fix These Problems Before Publishing"), 5500);
        });

        await scene.StepAsync("chk-3", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Publish Version 2"), 2500);
            await SubmitAsync(scene, Exactly(page.Locator("body"), "a, button", "Back"));
            await scene.PauseAsync(1200);
            var question = page.Locator("[data-survey-edit-question]").Filter(new() { HasTextString = "How many days" }).First;
            await scene.ClickAsync(question, pauseAfter: 1000);
            await FillTypeAsync(scene, page.Locator("#SurveyQuestion_Settings_Max"), "30");
            await scene.ClickAsync(page.Locator("button:has-text('Save Question')").First, pauseAfter: 1200);
            await SubmitAsync(scene, page.Locator("button[name='submit.Publish']:visible").First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("chk-4", async () =>
        {
            await HoldAsync(scene, PublishCard(scene, "Check These Before Publishing"), 5500);
        });
    }

    private static async Task ChangesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/publish");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("chg-1", async () =>
        {
            await scene.PauseAsync(1000);
            var changes = PublishCard(scene, "Changes Since Version 1");
            await GoToAsync(scene, changes);
            await HoldAsync(scene, changes, 2500);
            var rows = changes.Locator("li, .list-group-item, tr");

            foreach (var text in new[] { "Removed", "How many days", "Anything else", "presentation" })
            {
                var row = rows.Filter(new() { HasTextString = text }).First;

                if (await row.CountAsync() > 0)
                {
                    await HoldAsync(scene, row, 1700);
                }
            }
        });

        await scene.StepAsync("chg-2", async () =>
        {
            var warning = page.Locator("[title*='Affects existing answers'], [aria-label*='Affects existing answers'], [data-bs-title*='Affects existing answers']").First;
            await GoToAsync(scene, warning);
            await scene.PauseAsync(2500);
            await ShowManyAsync(scene, 2500, warning);
        });

        await scene.StepAsync("chg-3", async () =>
        {
            var box = page.GetByLabel("I understand that some changes affect existing answers");
            await GoToAsync(scene, box);
            await scene.ClickAsync(box, pauseAfter: 900);
            await HoldAsync(scene, page.GetByText("Responses keep the version they started on").First, 3200);
        });

        await scene.StepAsync("chg-4", async () =>
        {
            var notes = page.GetByLabel("Notes");
            await FillTypeAsync(scene, notes, "Delivery days added, comment box removed");
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, Btn(scene, "Publish Version 2"));
            await scene.PauseAsync(1200);
            await HoldAsync(scene, page.GetByText("Version 2 has been published").First, 2200);
            await ShowManyAsync(scene, 3000, Badge(scene, "Open"), page.GetByText("Version 2", new() { Exact = true }).First);
        });
    }

    private static async Task VersionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/collectors");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ver-1", async () =>
        {
            await scene.PauseAsync(1000);
            await SubmitAsync(scene, SideItem(scene, "Versions"));
            await scene.PauseAsync(1000);

            foreach (var version in new[] { "Version 2", "Version 1" })
            {
                var row = Row(scene, version);
                await ShowManyAsync(scene, 3200, row.Locator(".badge"), row.Locator(".admin-list-secondary"));
            }
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await SubmitAsync(scene, Row(scene, "Version 1").Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*View\s*$") }).First);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 350);
            await scene.PauseAsync(2500);
            await scene.ScrollAsync(0, 450);
            await scene.PauseAsync(2500);
            await scene.OffCameraAsync(async () => await page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle }), 300);
        });

        await scene.StepAsync("ver-3", async () =>
        {
            await scene.PauseAsync(800);
            await SubmitAsync(scene, Row(scene, "Version 2").Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Compare With Draft\s*$") }).First);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, page.GetByText("Changed").First, 4500);
        });
    }

    private static async Task RestoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/versions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("res-1", async () =>
        {
            await scene.PauseAsync(1000);
            var restore = Row(scene, "Version 1").Locator("a.btn").Filter(new() { HasTextRegex = new Regex(@"^\s*Restore to Draft\s*$") }).First;
            await HoldAsync(scene, restore, 1500);
            await SubmitAsync(scene, restore);
            await HoldAsync(scene, page.GetByText("The version has been copied into the draft").First, 2800);
        });

        await scene.StepAsync("res-2", async () =>
        {
            await scene.PauseAsync(1500);
            var discard = Btn(scene, "Discard Draft");
            await HoldAsync(scene, discard, 2200);
            await scene.ClickAsync(discard, pauseAfter: 900);
            await ConfirmAsync(scene, 3500);
            await HoldAsync(scene, page.GetByText("The draft has been replaced with the published version").First, 2500);
        });

        await scene.StepAsync("res-3", async () =>
        {
            await scene.MoveToAsync(page.GetByText("The draft has been replaced with the published version").First);
            await scene.PauseAsync(4500);
        });

        await scene.StepAsync("res-4", async () =>
        {
            await HoldAsync(scene, page.Locator("button[name='submit.Publish']:visible").First, 4500);
        });
    }

    private static async Task PreviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await SurveyIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/surveys/{id}/versions");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("prev-1", async () =>
        {
            await scene.PauseAsync(1000);
            var preview = page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Preview\s*$"), Visible = true }).First;
            await HoldAsync(scene, preview, 2000);
            await SubmitAsync(scene, preview);
            await scene.PauseAsync(2000);
            var start = page.Locator("button[type=submit]:visible").First;

            if (await page.Locator("input[type=radio], textarea, input[type=text]").CountAsync() == 0)
            {
                await SubmitAsync(scene, start);
                await scene.PauseAsync(1500);
            }

            await scene.ClickAsync(page.Locator("label[for$='-4']").First, pauseAfter: 1200);
            await scene.PauseAsync(3000);
        });
    }
}
