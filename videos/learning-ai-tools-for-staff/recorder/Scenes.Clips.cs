using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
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

    private static async Task TabAsync(Scene scene, string name)
        => await scene.ClickAsync(scene.Page.Locator("a.nav-link:visible, button.nav-link:visible").Filter(new() { HasTextRegex = Exact(name) }).First, pauseAfter: 700);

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

    // The tool's check box with its label and line, as one row.
    private static ILocator ToolRow(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[self::div or self::li][1]").First;

    // The chat of the admin (a page of its own) or of the widget on the site.
    private static ILocator Chat(Scene scene) => scene.Page.Locator("#AIChatSession_ChatContainer, [id$='_Container']").First;

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#AIChatSession_UserPrompt, [id$='_UserPrompt']").First;

    private static ILocator SendButton(Scene scene) => scene.Page.Locator("#AIChatSession_SendButton, [id$='_SendButton']").First;

    private static async Task<int> AssistantCountAsync(Scene scene)
    {
        var text = await Chat(scene).InnerTextAsync();
        return Regex.Matches(text, @"(?m)^\s*ASSISTANT\s*$", RegexOptions.IgnoreCase).Count;
    }

    // Types the message, sends it, and waits (off camera) until the whole answer is there.
    private static async Task AskAsync(Scene scene, string message)
    {
        var before = await AssistantCountAsync(scene);
        await scene.TypeAsync(Prompt(scene), message, 38);
        await scene.PauseAsync(500);
        await scene.ClickAsync(SendButton(scene), pauseAfter: 500);
        await scene.OffCameraAsync(async () =>
        {
            var last = string.Empty;
            var since = DateTime.UtcNow;
            var started = DateTime.UtcNow;

            while ((DateTime.UtcNow - started).TotalSeconds < 120)
            {
                await Task.Delay(500);
                var text = await Chat(scene).InnerTextAsync();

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
        await scene.PauseAsync(400);
    }

    // Brings the start of the last answer to the top of the page, so the list can be read.
    private static async Task ShowLastAnswerAsync(Scene scene, int milliseconds)
    {
        var item = scene.Page.Locator(".ai-chat-message-item").Last;
        await item.EvaluateAsync("e => e.scrollIntoView({ block: 'start', behavior: 'smooth' })");
        await scene.PauseAsync(milliseconds);
    }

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
            await ClickCutAsync(scene, modal.Locator("a[href$='/Admin/ai/profile/create']").First);
            await scene.PauseAsync(300);
            await SetAsync(scene, scene.Page.Locator("#AIProfile_DisplayText"), "Training Desk");
            await ShowAsync(scene, Field(scene, "profileChatDeploymentSelect"), 1500);
        });

        await scene.StepAsync("prof-2", async () =>
        {
            await TabAsync(scene, "Capabilities");
            await scene.Page.Locator("#AIProfile_SelectedToolNames_Learning_0").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 1500, ToolRow(scene, "AIProfile_SelectedToolNames_Learning_4"), ToolRow(scene, "AIProfile_SelectedToolNames_Learning_1"));
            await TickAsync(scene, "AIProfile_SelectedToolNames_Learning_4");
            await TickAsync(scene, "AIProfile_SelectedToolNames_Learning_1");
            await ShowManyAsync(scene, 1500, ToolRow(scene, "AIProfile_SelectedToolNames_Learning_4"), ToolRow(scene, "AIProfile_SelectedToolNames_Learning_1"));
        });

        await scene.StepAsync("prof-3", async () =>
        {
            var search = scene.Page.Locator("input[placeholder^='Search agents']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "Learning", 45);
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator("#agent_13").Locator("xpath=ancestor::*[self::div or self::li][1]"), 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("prof-4", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(300);
            await EditRoleAsync(scene, "Training Manager");
            await GivePermissionAsync(scene);
            await GoToAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(300);
            await EditRoleAsync(scene, "Instructor");
            await GivePermissionAsync(scene);
        });
    }

    private static async Task EditRoleAsync(Scene scene, string role)
    {
        var row = scene.Page.Locator("li.item, li.list-group-item").Filter(new() { HasTextRegex = new Regex("(^|\\n)\\s*" + Regex.Escape(role) + "\\s*(\\n|$)") }).First;
        await ClickCutAsync(scene, row.Locator("a:has-text('Edit')").First);
        await scene.PauseAsync(300);
    }

    private static async Task GivePermissionAsync(Scene scene)
    {
        await scene.TypeAsync(scene.Page.Locator("#search-box"), "TrainingDesk", 40);
        var box = scene.Page.Locator("input[id='Checkbox.QueryAIProfile_TrainingDesk']");
        await box.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await scene.PauseAsync(400);
        await scene.ClickAsync(box, pauseAfter: 700);
        await ShowAsync(scene, box.Locator("xpath=ancestor::tr[1]"), 1000);
        await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
        await scene.PauseAsync(700);
    }

    // ---- 04-manager -------------------------------------------------------------------------------------------

    private static async Task ManagerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "elena.novak");
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mgr-1", async () =>
        {
            await GoToCutAsync(scene, "Training Desk", "Artificial Intelligence");
            await scene.Page.Locator("#AIChatSession_UserPrompt").WaitForAsync();
            await scene.PauseAsync(1200);
            await AskAsync(scene, "Which learners are overdue?");
        });

        await scene.StepAsync("mgr-2", async () =>
        {
            await ShowLastAnswerAsync(scene, 4500);
            await ScrollByAsync(scene, 300, 3);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("mgr-3", async () =>
        {
            await AskAsync(scene, "Whose access ends in the next two weeks?");
            await ShowLastAnswerAsync(scene, 3000);
        });

        await scene.StepAsync("mgr-4", async () =>
        {
            await scene.PauseAsync(3000);
            await ScrollByAsync(scene, 300, 3);
            await scene.PauseAsync(2500);
        });
    }

    // ---- 05-scope ---------------------------------------------------------------------------------------------

    private static async Task ScopeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("scope-1", async () =>
        {
            await GoToCutAsync(scene, "Roles", "Access Control");
            await scene.PauseAsync(300);
            await EditRoleAsync(scene, "Training Manager");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "learner records", 35);
            await scene.PauseAsync(1000);
            var rows = scene.Page.Locator("tr:visible").Filter(new() { HasTextString = "View learner records" });
            await ShowAsync(scene, rows.First, 2500);
        });

        await scene.StepAsync("scope-2", async () =>
        {
            await scene.OffCameraAsync(() => SignInAsAsync(scene, "priya.patel"));
            await scene.OpenAsync("/Admin");
            await scene.PauseAsync(500);
            await GoToCutAsync(scene, "Training Desk", "Artificial Intelligence");
            await scene.Page.Locator("#AIChatSession_UserPrompt").WaitForAsync();
            await scene.PauseAsync(600);
            await AskAsync(scene, "Which learners are overdue?");
            await ShowLastAnswerAsync(scene, 3500);
        });

        await scene.StepAsync("scope-3", async () =>
        {
            await scene.PauseAsync(4000);
        });

        await scene.StepAsync("scope-4", async () =>
        {
            await scene.OffCameraAsync(() => SignInAsAsync(scene, "jamie.chen"));
            await scene.OpenAsync("/learning");
            await scene.Page.WaitForSelectorAsync("button[title='Open AI Chat']", new() { Timeout = 30000 });
            await scene.ClickAsync(scene.Page.Locator("button[title='Open AI Chat']").First, pauseAfter: 1200);
            await AskAsync(scene, "Which learners are overdue?");
            await scene.PauseAsync(2500);
        });
    }
}
