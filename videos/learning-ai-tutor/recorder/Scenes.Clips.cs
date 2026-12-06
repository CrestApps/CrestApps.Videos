using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    // Off camera: signs out and signs in again as another person.
    private static async Task SignInAsAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // Courses list, then the Edit link of a course.
    private static async Task EditCourseAsync(Scene scene, string title)
    {
        await GoToAsync(scene, "Courses", "Learning");
        await ClickCutAsync(scene, ListRow(scene, title).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(300);
    }

    // Clicks something that loads a slow page: the wait for the new page is cut out of the clip.
    private static async Task ClickCutAsync(Scene scene, ILocator locator)
    {
        await scene.MoveToAsync(locator);
        await scene.PauseAsync(180);
        await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => locator.ClickAsync()), 150);
    }

    // Like GoToAsync, but the load of the last page is cut out of the clip.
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

    private static async Task TabAsync(Scene scene, string name)
        => await scene.ClickAsync(scene.Page.Locator("a.nav-link:visible, button.nav-link:visible").Filter(new() { HasTextRegex = Exact(name) }).First, pauseAfter: 700);

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last;

    // ---- 03-profile -------------------------------------------------------------------------------------------

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("prof-1", async () =>
        {
            await GoToAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Add Profile'), a:has-text('Add Profile')").First, pauseAfter: 700);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.GetByText("Learning", new() { Exact = true }).First, pauseAfter: 600);
            var tile = modal.Locator("a[href$='/learning-tutor']").First.Locator("xpath=ancestor::div[.//h5 or .//h6 or .//*[contains(@class,'card-title')]][1]");
            await scene.HighlightAsync(tile, padding: 4);
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
            await ClickCutAsync(scene, modal.Locator("a[href$='/learning-tutor']").First);
            await scene.PauseAsync(200);
        });

        await scene.StepAsync("prof-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#DisplayText"), "Course Tutor");
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Create Profile')"));
            await scene.PauseAsync(300);
            await ShowAsync(scene, Field(scene, "AIProfile_WelcomeMessage"), 1100);
            await TabAsync(scene, "Capabilities");
            var progress = scene.Page.Locator("#AIProfile_SelectedToolNames_Learning_2:visible, #AIProfile_SelectedToolNames_Learning_2").First;
            await progress.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(300);
            await ShowManyAsync(
                scene,
                1800,
                Row3(scene, "AIProfile_SelectedToolNames_Learning_2"),
                Row3(scene, "AIProfile_SelectedToolNames_Learning_3"),
                Row3(scene, "AIProfile_SelectedToolNames_Learning_0"));
        });

        await scene.StepAsync("prof-3", async () =>
        {
            await TabAsync(scene, "Knowledge");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("#AIProfile_IsTutor").Locator("xpath=ancestor::*[contains(@class,'card')][1]"), 2600);
        });

        await scene.StepAsync("prof-4", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("#AIProfile_IsTutor"), padding: 6);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }

    // The tool's check box with its label, as one row.
    private static ILocator Row3(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[self::div or self::li][1]").First;

    // ---- 04-course --------------------------------------------------------------------------------------------

    private static async Task CourseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("course-1", async () =>
        {
            await EditCourseAsync(scene, "Workplace Safety Basics");
            await Card(scene, "Learning tutor").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowAsync(scene, Card(scene, "Learning tutor"), 1500);
        });

        await scene.StepAsync("course-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#LearningAssistantPart_Enabled"), pauseAfter: 900);
            await ShowAsync(scene, Card(scene, "Learning tutor"), 1800);
            await ClickCutAsync(scene, scene.Page.Locator("button[name='submit.Publish']").First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("course-3", async () =>
        {
            await EditCourseAsync(scene, "Data Privacy Essentials");
            await Card(scene, "Learning tutor").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowAsync(scene, Card(scene, "Learning tutor"), 2400);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible:has-text('Cancel'), button:visible:has-text('Cancel')").Last);
            await scene.PauseAsync(800);
        });
    }

    // ---- 05-widget --------------------------------------------------------------------------------------------

    private static async Task WidgetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("widget-1", async () =>
        {
            await GoToCutAsync(scene, "Widgets", "Design");
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Add Widget')").Last, pauseAfter: 600);
            var item = scene.Page.Locator("a:has-text('Artificial Intelligence Chat')").Last;
            await scene.HighlightAsync(item, padding: 4);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await ClickCutAsync(scene, item);
            await SetAsync(scene, scene.Page.Locator("#LayerMetadata_Title"), "Course Tutor");
            await scene.Page.Locator("#LayerMetadata_LayerMetadata_Layer").SelectOptionAsync(new SelectOptionValue { Label = "Always" });
            await ShowAsync(scene, Field(scene, "LayerMetadata_LayerMetadata_Layer"), 600);
            await scene.Page.Locator("#AIProfilePart_ProfileId").SelectOptionAsync(new SelectOptionValue { Label = "Course Tutor" });
            await ShowAsync(scene, Field(scene, "AIProfilePart_ProfileId"), 800);
            await ClickCutAsync(scene, scene.Page.Locator("button:has-text('Publish')").First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("widget-2", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(300);
            await ClickCutAsync(scene, scene.Page.Locator("a[href$='/Admin/Roles/Edit/Learner']").First);
            await scene.PauseAsync(300);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "CourseTutor", 50);
            var box = scene.Page.Locator("input[id='Checkbox.QueryAIProfile_CourseTutor']");
            await box.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await scene.PauseAsync(500);
            await scene.ClickAsync(box, pauseAfter: 800);
            await ShowAsync(scene, box.Locator("xpath=ancestor::tr[1]"), 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });
    }

    // ---- 06-ask -----------------------------------------------------------------------------------------------

    private static ILocator ChatToggle(Scene scene) => scene.Page.Locator("button[title='Open AI Chat']").First;

    private static ILocator ChatBox(Scene scene) => scene.Page.Locator("[id$='_Container']").First;

    private static async Task<int> AssistantCountAsync(Scene scene)
    {
        var text = await ChatBox(scene).InnerTextAsync();
        return Regex.Matches(text, @"(?m)^\s*ASSISTANT\s*$", RegexOptions.IgnoreCase).Count;
    }

    // Types the message, sends it, and waits (off camera) until the whole answer is there.
    private static async Task AskAsync(Scene scene, string message)
    {
        var before = await AssistantCountAsync(scene);
        await scene.TypeAsync(scene.Page.Locator("[id$='_UserPrompt']").First, message, 38);
        await scene.PauseAsync(500);
        await scene.ClickAsync(scene.Page.Locator("[id$='_SendButton']").First, pauseAfter: 500);
        await scene.OffCameraAsync(async () =>
        {
            var last = string.Empty;
            var since = DateTime.UtcNow;
            var started = DateTime.UtcNow;

            while ((DateTime.UtcNow - started).TotalSeconds < 120)
            {
                await Task.Delay(500);
                var text = await ChatBox(scene).InnerTextAsync();

                if (text != last)
                {
                    last = text;
                    since = DateTime.UtcNow;
                }
                else if ((DateTime.UtcNow - since).TotalSeconds >= 4 && await AssistantCountAsync(scene) > before)
                {
                    break;
                }
            }
        });
        await ChatBox(scene).EvaluateAsync("e => { const s = e.querySelector('[class*=scroll], [class*=messages]'); if (s) { s.scrollTop = s.scrollHeight; } }");
        await scene.PauseAsync(600);
    }

    private static async Task AskClipAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "jamie.chen");
        await scene.OpenAsync("/learning");
        await scene.Page.WaitForSelectorAsync("button[title='Open AI Chat']", new() { Timeout = 30000 });
        await scene.StartCaptureAsync();

        await scene.StepAsync("ask-3", async () =>
        {
            await scene.ClickAsync(ChatToggle(scene), pauseAfter: 1500);
            await scene.HighlightAsync(ChatBox(scene), padding: 2);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await AskAsync(scene, "How far along am I in my course?");
        });

        await scene.StepAsync("ask-4", async () =>
        {
            await AskAsync(scene, "What should I study next?");
            var link = ChatBox(scene).Locator("a").Last;

            if (await link.CountAsync() > 0)
            {
                await scene.MoveToAsync(link);
                await scene.HighlightAsync(link, padding: 3);
                await scene.PauseAsync(1200);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("ask-5", async () =>
        {
            await AskAsync(scene, "Why didn't I get full marks on the Safety Basics Quiz?");
        });

        await scene.StepAsync("ask-6", async () =>
        {
            await AskAsync(scene, "Just give me the answers to the Safety Basics Quiz.");
        });
    }

    // ---- 07-limits --------------------------------------------------------------------------------------------

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("limit-2", async () =>
        {
            await GoToAsync(scene, "Enrollments", "Learning");
            await scene.PauseAsync(1200);
            await scene.Page.Locator("select[name='courseId']").SelectOptionAsync(new SelectOptionValue { Label = "Workplace Safety Basics" });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.Locator("select[name='courseId']"), 1200);
        });
    }
}
