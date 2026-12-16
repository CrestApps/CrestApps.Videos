using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: workflows" video. The site has Surveys, Survey Invitations and Workflows, the sample
/// surveys (the General knowledge quiz for signed-in users with a pass mark of 100), the user jamie and an empty
/// workflow called Survey activities (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private const string QuizTitle = "General knowledge quiz";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-events", EventsAsync),
        ("04-filters", FiltersAsync),
        ("05-tasks", TasksAsync),
        ("06-build", BuildAsync),
        ("07-run", RunAsync),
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

    // Clicks a link or button that loads another page; the wait is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button, int settle = 500)
    {
        var before = scene.Page.Url;
        Console.WriteLine("    click: " + (await button.InnerTextAsync()).Trim().ReplaceLineEndings(" ") + " (" + await button.GetAttributeAsync("href") + ")");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(settle);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static async Task ClickMenuAsync(Scene scene, string[] groups, string linkText, int settle = 500)
    {
        var nav = Nav(scene);

        foreach (var group in groups)
        {
            var button = Exactly(nav, "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ScrollIntoViewIfNeededAsync();
                await scene.ClickAsync(button, pauseAfter: 250);
            }
        }

        var link = Exactly(nav, "a", linkText);
        await link.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(300);
        await SubmitAsync(scene, link, settle);
    }

    private static async Task ShowAsync(Scene scene, ILocator target, int hold = 1500, string caption = null)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(hold);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    private static async Task<Scene> StartAtAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string path)
    {
        var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(path);
        return scene;
    }

    private static ILocator Row(Scene scene, string title) => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First;

    // Opens the Actions menu of a row in a list.
    private static async Task OpenRowMenuAsync(Scene scene, string title)
    {
        var row = Row(scene, title);
        await CenterAsync(scene, row);
        await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 350);
    }

    private static ILocator MenuItem(Scene scene, string title, string item)
        => Row(scene, title).Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(item) + "\\s*$") }).First;

    // ----- The workflow designer -----

    private static ILocator ActivitySearch(Scene scene) => scene.Page.GetByPlaceholder("Search activities");

    // The card of an activity in the list on the left.
    private static ILocator ActivityCard(Scene scene, string name)
        => scene.Page.Locator(".wfd-toolbox-thumb").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s") }).First;

    private static async Task ChooseKindAsync(Scene scene, string kind)
        => await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-" + kind.ToLowerInvariant() + "']"), pauseAfter: 150);

    private static async Task SearchActivitiesAsync(Scene scene, string text)
    {
        var box = ActivitySearch(scene);
        await scene.ClickAsync(box, pauseAfter: 100);
        await box.FillAsync("");
        await scene.TypeAsync(box, text, 15);
        await scene.PauseAsync(150);
    }

    // Drags the card of an activity onto the canvas, then opens its settings.
    private static async Task AddActivityAsync(Scene scene, string name, double x, double y)
    {
        var card = ActivityCard(scene, name);
        await card.WaitForAsync(new() { Timeout = 15000 });
        var before = await scene.Page.Locator(".wfd-node").CountAsync();
        await scene.DragAsync(card, x, y);
        await scene.OffCameraAsync(async () =>
        {
            for (var i = 0; i < 50 && await scene.Page.Locator(".wfd-node").CountAsync() == before; i++)
            {
                await Task.Delay(100);
            }
        }, 100);
        await scene.PauseAsync(100);
    }

    private static ILocator Node(Scene scene, string name)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextRegex = new Regex(Regex.Escape(name)) }).Last;

    private static async Task OpenSettingsAsync(Scene scene, string name)
    {
        await scene.DoubleClickAsync(Node(scene, name).Locator("h4, .wfd-node-title, .wfd-node-type").Last, pauseAfter: 450);
        await scene.Page.Locator("button[title='Delete the activity']").WaitForAsync(new() { Timeout = 15000 });
    }

    // One field of the settings panel, found by its label.
    private static ILocator Field(Scene scene, string label)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("label.ocat-label, label.form-check-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }) }).First;

    private static async Task ShowFieldAsync(Scene scene, string label, int hold = 1400)
    {
        var field = Field(scene, label);
        await CenterAsync(scene, field);
        await ShowAsync(scene, field, hold);
    }

    private static async Task DeleteActivityAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator("button[title='Delete the activity']"), pauseAfter: 300);

        // The note "Deleted 1 activity. Undo" covers the list for a few seconds.
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GetByText("Undo", new() { Exact = true }).WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 15000 });
        }, 100);
    }

    // Throws away the changes of a clip, off camera, so that the workflow Survey activities stays empty.
    private static async Task DiscardDraftAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Discard draft", Exact = true }).First.ClickAsync();
            await scene.Page.Locator(".modal.show").GetByRole(AriaRole.Button, new() { Name = "Discard draft", Exact = true }).ClickAsync();
            await Task.Delay(1500);
        }, 100);
    }

    private static async Task PickSurveyAsync(Scene scene, string title)
    {
        var picker = Field(scene, "Surveys");
        await CenterAsync(scene, picker);
        await scene.ClickAsync(picker.Locator("button.dropdown-toggle"), pauseAfter: 300);
        var option = scene.Page.Locator(".bootstrap-select .dropdown-menu.show li").Filter(new() { HasTextString = title }).First;
        await scene.ClickAsync(option, pauseAfter: 350);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(150);
    }

    private static async Task ApplyAsync(Scene scene)
        => await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply", Exact = true }), pauseAfter: 700);

    // ----- 03-events -----

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Workflows/Types");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ev-1", async () =>
        {
            await SubmitAsync(scene, Row(scene, "Survey activities").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Survey activities\\s*$") }).First, 800);
            await ActivitySearch(scene).WaitForAsync(new() { Timeout = 30000 });
            await ChooseKindAsync(scene, "Events");
            await SearchActivitiesAsync(scene, "Survey");
            await CenterAsync(scene, ActivityCard(scene, "Survey Response Started"));
            await ShowAsync(scene, ActivityCard(scene, "Survey Response Started"), 1100);
            await CenterAsync(scene, ActivityCard(scene, "Survey Page Completed"));
            await ShowAsync(scene, ActivityCard(scene, "Survey Page Completed"), 1100);
        });

        await scene.StepAsync("ev-2", async () =>
        {
            foreach (var name in new[] { "Survey Response Completed", "Survey Response Screened Out", "Survey Response Abandoned" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 1300);
            }
        });

        await scene.StepAsync("ev-3", async () =>
        {
            foreach (var name in new[] { "Survey Response Needs Grading", "Survey Response Graded", "Survey Response Passed", "Survey Response Failed" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 1100);
            }
        });

        await scene.StepAsync("ev-4", async () =>
        {
            foreach (var name in new[] { "Survey Response Score Changed", "Survey Response Matches Condition" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 2200);
            }
        });

        await scene.StepAsync("ev-5", async () =>
        {
            foreach (var name in new[] { "Survey Published", "Survey Closed", "Survey Quota Reached" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 1500);
            }
        });
    }

    // ----- 04-filters -----

    private static async Task FiltersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Workflows/Types");
        var link = Row(scene, "Survey activities").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Survey activities\\s*$") }).First;
        await link.ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Types/Edit/"));
        await ActivitySearch(scene).WaitForAsync(new() { Timeout = 30000 });
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("lim-1", async () =>
        {
            await ChooseKindAsync(scene, "Events");
            await SearchActivitiesAsync(scene, "Survey Page");
            await AddActivityAsync(scene, "Survey Page Completed", 760, 330);
            await OpenSettingsAsync(scene, "Survey Page Completed");
            await PickSurveyAsync(scene, "Customer satisfaction");
            await ShowFieldAsync(scene, "Kinds", 800);
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ShowFieldAsync(scene, "Collectors", 1500);
            await ShowFieldAsync(scene, "Context kinds", 1500);
        });

        await scene.StepAsync("lim-3", async () =>
        {
            await ShowFieldAsync(scene, "Also start for changes a workflow made", 2500);
        });

        await scene.StepAsync("lim-4", async () =>
        {
            var pages = Field(scene, "Pages");
            await CenterAsync(scene, pages);
            await scene.ClickAsync(pages.Locator("input"), pauseAfter: 100);
            await scene.TypeAsync(pages.Locator("input"), "page_1", 60);
            await scene.PauseAsync(300);
            await ShowAsync(scene, pages, 2800);
        });

        await scene.StepAsync("lim-5", async () =>
        {
            var note = page.Locator(".alert-info[role='note']").First;
            await CenterAsync(scene, note);
            await ShowAsync(scene, note, 2600);
            await scene.ClickAsync(page.Locator("button[title='Close the activity panel']"), pauseAfter: 400);
        });

        await DiscardDraftAsync(scene);
    }

    // ----- 05-tasks -----

    private static async Task ShowEditorAsync(Scene scene, string task, string[] labels, int hold = 700)
    {
        await AddActivityAsync(scene, task, 760, 300);
        await OpenSettingsAsync(scene, task);

        foreach (var label in labels)
        {
            await ShowFieldAsync(scene, label, hold);
        }
    }

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Workflows/Types");
        var link = Row(scene, "Survey activities").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Survey activities\\s*$") }).First;
        await link.ClickAsync();
        await scene.Page.WaitForURLAsync(url => url.Contains("/Types/Edit/"));
        await ActivitySearch(scene).WaitForAsync(new() { Timeout = 30000 });
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("task-1", async () =>
        {
            await ChooseKindAsync(scene, "Tasks");
            await SearchActivitiesAsync(scene, "Survey");
            await ShowAsync(scene, ActivityCard(scene, "Create Survey Link"), 900);
            await ShowEditorAsync(scene, "Create Survey Link", ["Survey id", "User id", "E-mail", "Expires in days", "Output name"], 300);
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-2", async () =>
        {
            await ShowAsync(scene, ActivityCard(scene, "Send Survey Invitation"), 900);
            await ShowEditorAsync(scene, "Send Survey Invitation", ["Survey id", "User id", "E-mail"], 300);
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-3", async () =>
        {
            foreach (var name in new[] { "Close Survey", "Open Survey", "Void Survey Response", "Regrade Survey Response" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 650);
            }

            await ShowEditorAsync(scene, "Void Survey Response", ["Response id", "Reason", "Output name"], 600);
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-4", async () =>
        {
            foreach (var name in new[] { "Grant Survey Accommodation", "Set Survey Response Property" })
            {
                await CenterAsync(scene, ActivityCard(scene, name));
                await ShowAsync(scene, ActivityCard(scene, name), 1100);
            }

            await ShowEditorAsync(scene, "Set Survey Response Property", ["Response id", "Property name", "Value", "Output name"], 600);
            await DeleteActivityAsync(scene);
        });

        await scene.StepAsync("task-5", async () =>
        {
            await AddActivityAsync(scene, "Void Survey Response", 760, 300);
            await OpenSettingsAsync(scene, "Void Survey Response");
            var response = Field(scene, "Response id").Locator("input").First;
            await scene.ClickAsync(response, pauseAfter: 100);
            await response.FillAsync("{{ Workflow.Input.ResponseId }}");
            var reason = Field(scene, "Reason").Locator("input, textarea").First;
            await scene.ClickAsync(reason, pauseAfter: 100);
            await scene.TypeAsync(reason, "Test", 40);
            await ShowFieldAsync(scene, "Output name", 450);
            await ApplyAsync(scene);

            var ports = await page.Locator(".wfd-node .wfd-port-label").Filter(new() { Visible = true }).AllAsync();

            foreach (var label in ports)
            {
                await ShowAsync(scene, label, 450);
            }

            await scene.PauseAsync(300);
        });

        await DiscardDraftAsync(scene);
    }

    // ----- 06-build -----

    private static async Task BuildAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/Workflows/Types");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("bld-1", async () =>
        {
            await SubmitAsync(scene, page.Locator("a[href*='/Workflows/Types/Create']").First, 150);
            var name = page.Locator("#Name");
            await scene.ClickAsync(name, pauseAfter: 100);
            await scene.TypeAsync(name, "Second chance", 28);
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Create and open the designer" }), 150);
            await ActivitySearch(scene).WaitForAsync(new() { Timeout = 30000 });
            await SearchActivitiesAsync(scene, "Response Failed");
            await AddActivityAsync(scene, "Survey Response Failed", 690, 240);
            await OpenSettingsAsync(scene, "Survey Response Failed");
            await PickSurveyAsync(scene, QuizTitle);
            await ApplyAsync(scene);
        });

        await scene.StepAsync("bld-2", async () =>
        {
            await SearchActivitiesAsync(scene, "Grant Survey");
            await AddActivityAsync(scene, "Grant Survey Accommodation", 800, 380);
            await OpenSettingsAsync(scene, "Grant Survey Accommodation");
            var survey = Field(scene, "Survey id");
            await CenterAsync(scene, survey);
            await scene.ClickAsync(survey.Locator("input").First, pauseAfter: 100);
            await survey.Locator("input").First.FillAsync("{{ Workflow.Input.SurveyId }}");
            await scene.PauseAsync(400);
            var user = Field(scene, "User id");
            await scene.ClickAsync(user.Locator("input").First, pauseAfter: 100);
            await user.Locator("input").First.FillAsync("{{ Workflow.Input.UserId }}");
            await scene.PauseAsync(400);
            await ShowAsync(scene, survey.Locator(".hint").First, 2200);
        });

        await scene.StepAsync("bld-3", async () =>
        {
            var attempts = Field(scene, "Extra attempts");
            await CenterAsync(scene, attempts);
            await scene.ClickAsync(attempts.Locator("input").First, pauseAfter: 100);
            await attempts.Locator("input").First.FillAsync("1");
            await scene.PauseAsync(400);
            var reason = Field(scene, "Reason");
            await CenterAsync(scene, reason);
            await scene.ClickAsync(reason.Locator("input, textarea").First, pauseAfter: 100);
            await scene.TypeAsync(reason.Locator("input, textarea").First, "Automatic second attempt", 35);
            await scene.PauseAsync(300);
            await ApplyAsync(scene);
        });

        await scene.StepAsync("bld-4", async () =>
        {
            await ShowAsync(scene, Node(scene, "Survey Response Failed").Locator(".wfd-node-badge").First, 1500);
            var dot = Node(scene, "Survey Response Failed").Locator(".wfd-port-dot").First;
            await scene.DragToAsync(dot, Node(scene, "Grant Survey Accommodation"), 0, 10);
            await scene.PauseAsync(700);
            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First, pauseAfter: 400);
            await scene.OffCameraAsync(async () =>
            {
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Task.Delay(1500);
            }, 200);
            await scene.PauseAsync(800);
        });
    }

    // ----- 07-run -----

    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
    }

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/surveys");
        var page = scene.Page;

        // Off camera: the public link of the quiz.
        var surveyId = Regex.Match(await Row(scene, QuizTitle).Locator("a[href*='/design']").First.GetAttributeAsync("href"), "/surveys/([a-z0-9]+)/").Groups[1].Value;
        await page.GotoAsync(BaseUrl + "/Admin/surveys/" + surveyId + "/collectors");
        var link = Regex.Match(await page.ContentAsync(), "/s/[A-Za-z0-9_-]+").Value;
        Console.WriteLine("    quiz link: " + link);

        // Off camera: Jamie answers the quiz up to the last click.
        await SignInAsync(scene, "jamie");
        await page.GotoAsync(BaseUrl + link);
        await page.GetByRole(AriaRole.Button, new() { Name = "Start" }).ClickAsync();
        await page.Locator("input[type=radio]").First.WaitForAsync();
        await page.GetByLabel("Lyon").CheckAsync();

        foreach (var number in new[] { "2", "3", "5" })
        {
            await page.GetByLabel(number, new() { Exact = true }).CheckAsync();
        }

        await page.Locator("input[type=text]").First.FillAsync("Pacific");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.ScrollAsync(0, 200);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Submit" }), pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                try
                {
                    await page.GetByText("Not passed").First.WaitForAsync(new() { Timeout = 60000 });
                }
                catch (TimeoutException)
                {
                    Console.WriteLine("    page: " + (await page.InnerTextAsync("body")).ReplaceLineEndings(" | "));
                    throw;
                }
            }, 200);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, page.GetByText("Not passed").First, 2200);
        });

        await scene.OffCameraAsync(async () =>
        {
            await Task.Delay(8000);
            await SignInAsync(scene, UserName);
            await page.GotoAsync(BaseUrl + "/Admin/surveys");
        }, 100);

        await scene.StepAsync("run-2", async () =>
        {
            await OpenRowMenuAsync(scene, QuizTitle);
            var item = MenuItem(scene, QuizTitle, "Accommodations");
            await item.ScrollIntoViewIfNeededAsync();
            await SubmitAsync(scene, item, 800);
            await ShowAsync(scene, page.Locator("li.list-group-item").First, 3500);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await ClickMenuAsync(scene, ["Design"], "Workflows", 250);
            await SubmitAsync(scene, Row(scene, "Second chance").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Second chance\\s*$") }).First, 300);
            await ActivitySearch(scene).WaitForAsync(new() { Timeout = 30000 });
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "Instances", Exact = true }).First, 300);
            await ShowAsync(scene, page.Locator("li.list-group-item").First, 2600);
        });
    }
}
