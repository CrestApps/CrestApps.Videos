using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Surveys: AI help" video. The site has Surveys, the sample surveys, eight answers to Customer
/// satisfaction, the quiz Onboarding quiz with Jamie's response, the profile Survey assistant and a second culture;
/// Surveys AI is off when the video starts (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5330";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    // A throwaway local site: see references/recording.md.
    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private const string SurveyTitle = "Customer satisfaction";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-enable", EnableAsync),
        ("04-summarize", SummarizeAsync),
        ("05-translate", TranslateAsync),
        ("06-score", ScoreAsync),
        ("07-assistant", AssistantAsync),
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

    private static ILocator Card(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static async Task CenterAsync(Scene scene, ILocator locator)
    {
        await locator.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(250);
        await scene.NudgeAsync();
    }

    private static ILocator ButtonOrLink(Scene scene, string name)
        => scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }).Filter(new() { Visible = true }).First;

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

    private static ILocator Feature(Scene scene)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("CrestApps\\.OrchardCore\\.Surveys\\.AI(?![A-Za-z])") }).Filter(new() { Visible = true }).First;

    // Waits, off camera, for the assistant's answer to a prompt just sent: the conversation changes, then stops changing.
    private static async Task WaitForAnswerAsync(Scene scene, string before)
    {
        var page = scene.Page;
        await scene.OffCameraAsync(async () =>
        {
            var last = before;

            for (var i = 0; i < 120 && last == before; i++)
            {
                await Task.Delay(1000);
                last = await page.Locator(".ai-chat-messages").First.InnerTextAsync();
            }

            var stable = 0;

            for (var i = 0; i < 120 && stable < 5; i++)
            {
                await Task.Delay(1000);
                var text = await page.Locator(".ai-chat-messages").First.InnerTextAsync();
                stable = text == last && !text.Contains("Running") ? stable + 1 : 0;
                last = text;
            }
        }, 200);
    }

    private static async Task AskAsync(Scene scene, string prompt)
    {
        var box = scene.Page.Locator("#AIChatSession_UserPrompt");
        var before = await scene.Page.Locator(".ai-chat-messages").First.InnerTextAsync();
        await scene.ClickAsync(box, pauseAfter: 50);
        await scene.TypeAsync(box, prompt, 8);
        await scene.PauseAsync(100);
        await scene.ClickAsync(scene.Page.Locator("#AIChatSession_SendButton"), pauseAfter: 50);
        await WaitForAnswerAsync(scene, before);
    }

    private static async Task<bool> DraftExistsAsync(Scene scene)
    {
        var response = await scene.Page.Context.APIRequest.GetAsync(BaseUrl + "/Admin/surveys");
        return (await response.TextAsync()).Contains("Delivery feedback");
    }

    // ----- 03-enable -----

    private static async Task EnableAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("on-1", async () =>
        {
            await ClickMenuAsync(scene, ["Tools"], "Features", 150);
            var box = page.Locator("#search-box");
            await scene.ClickAsync(box, pauseAfter: 100);
            await scene.TypeAsync(box, "Surveys AI", 12);
            await scene.PauseAsync(150);
            var feature = Feature(scene);
            await ShowAsync(scene, feature, 450);
            var enable = feature.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*Enable\\s*$") }).First;
            await scene.ClickAsync(enable, pauseAfter: 50);
            await scene.OffCameraAsync(async () =>
            {
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Feature(scene).Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*Disable\\s*$") }).First.WaitForAsync(new() { Timeout = 90000 });
            }, 200);
            });

        await scene.StepAsync("on-2", async () =>
        {
            await ClickMenuAsync(scene, ["Surveys"], "Surveys");
            await OpenRowMenuAsync(scene, SurveyTitle);
            var summarize = MenuItem(scene, SurveyTitle, "Summarize Answers With AI");
            await summarize.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, summarize, 1800);
            await ShowAsync(scene, MenuItem(scene, SurveyTitle, "Translate With AI"), 1800);
        });
    }

    // ----- 04-summarize -----

    private static async Task SummarizeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/surveys");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sum-1", async () =>
        {
            await OpenRowMenuAsync(scene, SurveyTitle);
            var summarize = MenuItem(scene, SurveyTitle, "Summarize Answers With AI");
            await summarize.ScrollIntoViewIfNeededAsync();
            await SubmitAsync(scene, summarize);
            await ShowAsync(scene, Card(scene, "Written question"), 1000);
            var question = page.Locator("select[name='questionId']");
            await scene.SelectAsync(question, "What could we do better?", 500);
        });

        await scene.StepAsync("sum-2", async () =>
        {
            await ShowAsync(scene, page.GetByText("The summary reads the latest 200 answers").First, 1800);
            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Summarize", Exact = true }), pauseAfter: 200);
            await scene.OffCameraAsync(async () => await page.GetByText("Summary of 8 answers").First.WaitForAsync(new() { Timeout = 180000 }), 200);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("sum-3", async () =>
        {
            var card = Card(scene, "Summary of 8 answers");
            await CenterAsync(scene, card);
            await ShowAsync(scene, card.Locator(".card-header").First, 1500);
            await scene.ScrollAsync(0, 160);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, page.GetByText("Written by AI from the answers").First, 2200);
        });

        await scene.StepAsync("sum-4", async () =>
        {
            await scene.MoveToAsync(ButtonOrLink(scene, "Back"));
            await scene.PauseAsync(2500);
        });
    }

    // ----- 05-translate -----

    private static async Task TranslateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin/surveys");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("tr-1", async () =>
        {
            await OpenRowMenuAsync(scene, SurveyTitle);
            var translate = MenuItem(scene, SurveyTitle, "Translate With AI");
            await translate.ScrollIntoViewIfNeededAsync();
            await SubmitAsync(scene, translate);
            await ShowAsync(scene, Card(scene, "Translate into"), 1800);
        });

        await scene.StepAsync("tr-2", async () =>
        {
            var culture = page.Locator("select[name='Culture']");
            await scene.SelectAsync(culture, "French (France)", 500);
            await ShowAsync(scene, page.GetByText("AI translates the draft's texts into this culture").First, 1800);
            var overwrite = page.Locator("input[type=checkbox][name='Overwrite']");
            await scene.MoveToAsync(overwrite);
            await ShowAsync(scene, page.GetByText("Leave this off to translate only the texts that have no translation yet").First, 2500);
        });

        await scene.StepAsync("tr-3", async () =>
        {
            var translate = page.GetByRole(AriaRole.Button, new() { Name = "Translate", Exact = true });
            await scene.ClickAsync(translate, pauseAfter: 200);
            await scene.OffCameraAsync(async () =>
            {
                await page.WaitForURLAsync(url => url.Contains("/translations", StringComparison.OrdinalIgnoreCase), new() { Timeout = 180000 });
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 200);
            await scene.PauseAsync(500);
            await ShowAsync(scene, page.Locator(".alert").First, 3500);
        });

        await scene.StepAsync("tr-4", async () =>
        {
            var first = page.Locator("[name='Entries[2].Translation']");
            await CenterAsync(scene, first);
            await scene.ScrollAsync(0, 200);
            await scene.PauseAsync(800);
            var field = page.Locator("[name='Entries[4].Translation']");
            await scene.ClickAsync(field, pauseAfter: 600);
            await scene.ScrollAsync(0, -500);
            await scene.PauseAsync(600);
            await scene.MoveToAsync(ButtonOrLink(scene, "Publish"));
            await scene.PauseAsync(1800);
        });
    }

    // ----- 06-score -----

    private static async Task ScoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("sc-1", async () =>
        {
            await ClickMenuAsync(scene, ["Surveys"], "Grading");
            await SubmitAsync(scene, page.GetByRole(AriaRole.Link, new() { Name = "Grade", Exact = true }).First);
            var section = page.Locator("[name^='Points[']").Last;
            await CenterAsync(scene, section);
            var answer = page.GetByText("We lock it so that stock is not stolen").First;
            await ShowAsync(scene, answer, 1300);
            await ShowAsync(scene, page.GetByText("Mentions theft or safety").First, 1300);
            await ShowAsync(scene, section, 1000);
            await ShowAsync(scene, page.Locator("[name^='Comments[']").Last, 1000);
        });

        await scene.StepAsync("sc-2", async () =>
        {
            var suggest = page.GetByRole(AriaRole.Button, new() { Name = "Suggest a Score With AI" });
            await scene.ClickAsync(suggest, pauseAfter: 700);
            await scene.OffCameraAsync(async () =>
            {
                for (var i = 0; i < 120; i++)
                {
                    if (!string.IsNullOrEmpty(await page.Locator("[name^='Comments[']").Last.InputValueAsync()))
                    {
                        break;
                    }

                    await Task.Delay(1000);
                }

                await Task.Delay(500);
            }, 200);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("sc-3", async () =>
        {
            var points = page.Locator("[name^='Points[']").Last;
            await scene.ClickAsync(points, pauseAfter: 100);
            await page.Keyboard.PressAsync("Control+A");
            await points.PressSequentiallyAsync("4", new() { Delay = 80 });
            var comment = page.Locator("[name^='Comments[']").Last;
            await scene.ClickAsync(comment, pauseAfter: 100);
            await page.Keyboard.PressAsync("Control+Home");
            await comment.PressSequentiallyAsync("Good answer. ", new() { Delay = 40 });
            await scene.PauseAsync(400);
            await ShowAsync(scene, page.Locator("label").Filter(new() { HasTextString = "I used AI help to grade this answer" }).Last, 2200);
        });

        await scene.StepAsync("sc-4", async () =>
        {
            await SubmitAsync(scene, page.GetByRole(AriaRole.Button, new() { Name = "Save Grades" }), 1500);
        });
    }

    // ----- 07-assistant -----

    private static async Task AssistantAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await StartAtAsync(browser, directory, durations, "/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("as-1", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles");
            await SubmitAsync(scene, Row(scene, "Survey assistant").GetByRole(AriaRole.Link, new() { Name = "Edit", Exact = true }));
            await scene.ClickAsync(page.Locator("[href='#tab-capabilities']"), pauseAfter: 700);
        });

        await scene.StepAsync("as-2", async () =>
        {
            var search = page.Locator(".tool-search-input");
            await CenterAsync(scene, search);
            await scene.ClickAsync(search, pauseAfter: 200);
            await scene.TypeAsync(search, "survey", 25);
            await scene.PauseAsync(400);

            foreach (var tool in new[] { "List surveys", "Get survey results", "Create survey draft" })
            {
                var item = page.Locator($".tool-item[data-tool-name='{tool}']");
                await scene.ClickAsync(item.Locator("label").First, pauseAfter: 300);
            }

            await scene.PauseAsync(200);
            await SubmitAsync(scene, page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).Filter(new() { Visible = true }).First, 800);
        });

        await scene.StepAsync("as-3", async () =>
        {
            await OpenRowMenuAsync(scene, "Survey assistant");
            await SubmitAsync(scene, MenuItem(scene, "Survey assistant", "New Chat"), 100);
            await AskAsync(scene, "Which surveys do I have?");
            await AskAsync(scene, "Sum up the results of the Customer satisfaction survey.");
        });

        await scene.StepAsync("as-4", async () =>
        {
            await AskAsync(scene, "Create a draft survey called Delivery feedback with five questions about how a delivery went.");

            // The assistant is a live AI: when it asks to confirm or has not saved the draft yet, tell it to go on.
            for (var attempt = 0; attempt < 2 && !await DraftExistsAsync(scene); attempt++)
            {
                await AskAsync(scene, "Yes, create it now.");
            }

            var allow = page.GetByRole(AriaRole.Button, new() { Name = "Allow" }).First;

            if (await allow.IsVisibleAsync())
            {
                await scene.ClickAsync(allow, pauseAfter: 300);
                await WaitForAnswerAsync(scene, await page.Locator(".ai-chat-messages").First.InnerTextAsync());
            }

            await ClickMenuAsync(scene, ["Surveys"], "Surveys", 150);
            var row = Row(scene, "Delivery feedback");
            await CenterAsync(scene, row);
            await ShowAsync(scene, row.Locator(".badge").First, 400);
            await SubmitAsync(scene, row.GetByRole(AriaRole.Link, new() { Name = "Design", Exact = true }), 150);

            if (await page.Locator("button[data-survey-edit-question]").CountAsync() == 0)
            {
                throw new InvalidOperationException("The assistant saved an empty draft: record this clip again.");
            }
        });

        await scene.StepAsync("as-5", async () =>
        {
            await ClickMenuAsync(scene, ["Artificial Intelligence"], "Profiles", 150);
            await SubmitAsync(scene, Row(scene, "Survey assistant").GetByRole(AriaRole.Link, new() { Name = "Edit", Exact = true }), 150);
            await scene.ClickAsync(page.Locator("[href='#tab-capabilities']"), pauseAfter: 300);
            var agent = page.Locator("label").Filter(new() { HasTextRegex = new Regex("^\\s*Surveys Agent\\s*$") }).First;
            await CenterAsync(scene, agent);
            await ShowAsync(scene, agent.Locator("xpath=ancestor::*[contains(@class,'form-check')][1]"), 2500);
        });
    }
}
