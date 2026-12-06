using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    // Clicks something that loads a slow page: the wait for the new page is cut out of the clip.
    private static async Task ClickCutAsync(Scene scene, ILocator locator)
    {
        await scene.MoveToAsync(locator);
        await scene.PauseAsync(180);
        await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => locator.ClickAsync()), 150);
    }

    private static async Task GoToCutAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact(item) }).First;

        for (var i = 0; i < menus.Length; i++)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            var toggle = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact(menus[i]) }).First;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 500);
            }
        }

        await ClickCutAsync(scene, link);
    }

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last;

    private static async Task ScrollByAsync(Scene scene, int pixels, int steps = 6)
    {
        for (var i = 0; i < steps; i++)
        {
            await scene.Page.EvaluateAsync("p => window.scrollBy(0, p)", pixels / steps);
            await scene.PauseAsync(150);
        }
    }

    // Like SetAsync, with quicker typing for a long text.
    private static async Task SetFastAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 100);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 10);
        await scene.PauseAsync(250);
    }

    private static async Task OpenAuthoringAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Authoring Assistant", "Learning");
        await scene.PauseAsync(400);
    }

    // ---- 03-outline -------------------------------------------------------------------------------------------

    private static async Task OutlineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("out-1", async () =>
        {
            await OpenAuthoringAsync(scene);
            await ShowAsync(scene, scene.Page.GetByText("Each prompt asks the site's AI model").First, 2800);
            await ShowAsync(scene, Card(scene, "Draft a course outline"), 1500);
        });

        await scene.StepAsync("out-2", async () =>
        {
            await SetFastAsync(scene, scene.Page.Locator("#Topic"), "Fire safety in a warehouse: fire classes, extinguishers and evacuation.");
            await SetFastAsync(scene, scene.Page.Locator("#Audience"), "New warehouse staff at Contoso");
            await SetAsync(scene, scene.Page.Locator("#LessonCount"), "6");
            await ShowAsync(scene, Field(scene, "LessonCount"), 700);
            await scene.MoveToAsync(scene.Page.Locator("button:has-text('Draft the Outline')").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("out-3", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Draft the Outline')").First);
            await scene.PauseAsync(1800);
            var section = scene.Page.GetByText("Section 1", new() { Exact = true }).First;
            await section.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 450);
            await scene.PauseAsync(1800);
            await ScrollByAsync(scene, 450);
            await scene.PauseAsync(1800);
        });
    }

    // ---- 04-questions -----------------------------------------------------------------------------------------

    private static async Task QuestionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("q-1", async () =>
        {
            await OpenAuthoringAsync(scene);
            await Card(scene, "Draft questions from a lesson").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Draft questions from a lesson"), 1200);
            await scene.Page.Locator("#questions-lesson").SelectOptionAsync(new SelectOptionValue { Label = "Lifting Safely" });
            await ShowAsync(scene, Field(scene, "questions-lesson"), 900);
            await scene.Page.Locator("#BankId").SelectOptionAsync(new SelectOptionValue { Label = "Safety Basics" });
            await ShowAsync(scene, Field(scene, "BankId"), 900);
            await SetAsync(scene, scene.Page.Locator("#QuestionCount"), "3");
            await ShowAsync(scene, Field(scene, "QuestionCount"), 900);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Draft the Questions')").First);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Nth(1), 1800);
        });

        await scene.StepAsync("q-3", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item a:has-text('Edit')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("#SurveyQuestion_Required").Locator("xpath=ancestor::*[contains(@class,'card')][1]"), 1500);
            await ScrollByAsync(scene, 700);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible:has-text('Cancel'), button:visible:has-text('Cancel')").Last);
            await scene.PauseAsync(900);
        });
    }

    // ---- 05-rubric --------------------------------------------------------------------------------------------

    private static async Task RubricAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rub-1", async () =>
        {
            await OpenAuthoringAsync(scene);
            await Card(scene, "Draft a rubric").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await SetFastAsync(scene, scene.Page.Locator("#Task"), "A near-miss report: what happened, why, and how to prevent it.");
            await SetAsync(scene, scene.Page.Locator("#CriteriaCount"), "3");
            await ShowAsync(scene, Field(scene, "CriteriaCount"), 800);
            await scene.MoveToAsync(scene.Page.Locator("button:has-text('Draft the Rubric')").First);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rub-2", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Draft the Rubric')").First);
            await scene.PauseAsync(1800);
            await ScrollByAsync(scene, 380);
            await scene.PauseAsync(1800);
            await ScrollByAsync(scene, 380);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("tr-1", async () =>
        {
            await OpenAuthoringAsync(scene);
            await Card(scene, "Translate a lesson").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.Page.Locator("#translate-lesson").SelectOptionAsync(new SelectOptionValue { Label = "Welcome to the Course" });
            await ShowAsync(scene, Field(scene, "translate-lesson"), 900);
            await SetAsync(scene, scene.Page.Locator("#Language"), "French");
            await ShowAsync(scene, Field(scene, "Language"), 900);
            await scene.MoveToAsync(scene.Page.Locator("button:has-text('Draft the Translation')").First);
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("tr-2", async () =>
        {
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Draft the Translation')").First);
            await scene.PauseAsync(1800);
            await ShowAsync(scene, scene.Page.Locator("#TitlePart_Title"), 2200);
            await ShowAsync(scene, scene.Page.Locator(".trumbowyg-box").First, 2600);
        });
    }

    // ---- 06-scoring -------------------------------------------------------------------------------------------

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static async Task ScoringAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sc-1", async () =>
        {
            await GoToCutAsync(scene, "Grading", "Learning");
            await scene.PauseAsync(900);
            await ClickCutAsync(scene, ListRow(scene, "Hazard Walk Report").Locator("a:has-text('Grade')").First);
            await scene.PauseAsync(900);
            await ScrollByAsync(scene, 300);
            await scene.PauseAsync(500);
            var suggest = scene.Page.Locator("button:has-text('Suggest a Score')").First;
            await ShowAsync(scene, suggest.Locator("xpath=ancestor::*[self::div or self::form][1]"), 1800);
        });

        await scene.StepAsync("sc-2", async () =>
        {
            var suggest = scene.Page.Locator("button:has-text('Suggest a Score')").First;
            await scene.MoveToAsync(suggest);
            await scene.PauseAsync(300);
            await scene.OffCameraAsync(async () =>
            {
                await suggest.ClickAsync();
                await scene.Page.GetByText("A suggestion was filled in").First.WaitForAsync(new() { Timeout = 150000 });
            }, 150);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("A suggestion was filled in").First, 2200);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("input[type=radio]:checked").Nth(0), scene.Page.Locator("input[type=radio]:checked").Nth(1));
            await ShowAsync(scene, scene.Page.Locator("#Feedback"), 2200);
        });

        await scene.StepAsync("sc-3", async () =>
        {
            var feedback = scene.Page.Locator("#Feedback");
            await scene.ClickAsync(feedback, pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.TypeAsync(feedback, " Please add the bay numbers next time.", 35);
            await scene.PauseAsync(600);
            await ScrollByAsync(scene, 200, 3);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Grade')").Last);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("sc-4", async () =>
        {
            var badge = scene.Page.GetByText("AI-assisted").First;
            await badge.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, badge, 2600);
        });

        await scene.StepAsync("sc-5", async () =>
        {
            await GoToCutAsync(scene, "Grading", "Learning");
            await scene.PauseAsync(700);
            await ClickCutAsync(scene, ListRow(scene, "Site Photo").Locator("a:has-text('Grade')").First);
            await scene.PauseAsync(800);
            await ScrollByAsync(scene, 200, 3);
            await scene.Page.Locator("button:has-text('Suggest a Score')").First.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(scene.Page.Locator("button:has-text('Suggest a Score')").First);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("button:has-text('Suggest a Score')").First.ClickAsync();
                await scene.Page.GetByText("no text to read").First.WaitForAsync(new() { Timeout = 60000 });
            }, 150);
            await ShowAsync(scene, scene.Page.GetByText("no text to read").First, 2800);
        });
    }

    // ---- 07-access --------------------------------------------------------------------------------------------

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(400);
            await ClickCutAsync(scene, scene.Page.Locator("a[href*='/Admin/Roles/Edit/Course']").First);
            await scene.PauseAsync(300);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "authoring", 20);
            var box = scene.Page.Locator("input[id='Checkbox.UseLearningAuthoringAssistant']");
            await box.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(500);
            await scene.ClickAsync(box, pauseAfter: 800);
            await ShowAsync(scene, box.Locator("xpath=ancestor::tr[1]"), 1200);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "scoring", 20);
            var scoring = scene.Page.Locator("input[id='Checkbox.UseLearningScoringHelp']");
            await scoring.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(500);
            await ShowAsync(scene, scoring.Locator("xpath=ancestor::tr[1]"), 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await OpenAuthoringAsync(scene);
            await ScrollByAsync(scene, 500);
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 500);
            await scene.PauseAsync(1500);
        });
    }
}
