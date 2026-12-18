using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Advanced SEO: the SEO Expert" video, one method per "clip" of storyboard.json. The site is the Blog
/// site with Advanced SEO, AI Chat and the AI Agent on, four audited blog posts and the AI profile created in 03-create.
/// The chats 05 to 07 are live answers of the site's Azure OpenAI chat deployment; the waits are cut out of the clips.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-create", CreateAsync),
        ("04-tools", ToolsAsync),
        ("05-ask", AskAsync_),
        ("06-improve", ImproveAsync),
        ("07-publish", PublishAsync),
        ("08-who", WhoAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    // Kept between the chat clips of one run: the id of the profile and of the conversation.
    private static string s_profileId;
    private static string s_sessionId;

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("textarea.chat-user-prompt-input");

    private static ILocator Messages(Scene scene) => scene.Page.Locator(".ai-chat-messages .ai-chat-message-item");

    // The text of the conversation's last message; used to tell when the model has finished writing.
    private static async Task<string> LastTextAsync(Scene scene)
        => await scene.Page.EvaluateAsync<string>("() => { const m = document.querySelectorAll('.ai-chat-messages .ai-chat-message-item'); return m.length ? m[m.length - 1].innerText : ''; }");

    // Types a prompt, sends it, and cuts the wait for the whole answer (tool calls included) out of the clip.
    private static async Task SendAsync(Scene scene, string prompt)
    {
        var page = scene.Page;
        var before = await Messages(scene).CountAsync();
        await scene.TypeAsync(Prompt(scene), prompt, 28);
        await scene.PauseAsync(500);
        await scene.ClickAsync(page.Locator("button[id$='_SendButton']").First, pauseAfter: 600);

        await scene.OffCameraAsync(async () =>
        {
            var deadline = DateTime.UtcNow.AddSeconds(180);
            var last = string.Empty;
            var stable = 0;

            while (DateTime.UtcNow < deadline)
            {
                await Task.Delay(1000);

                if (await Messages(scene).CountAsync() <= before + 1)
                {
                    continue;
                }

                var text = await LastTextAsync(scene);
                var running = await page.Locator(".ai-chat-agui-tool-running, .ai-chat-typing, .ai-chat-loading").CountAsync();
                stable = text.Length > 40 && text == last && running == 0 ? stable + 1 : 0;
                last = text;

                if (stable >= 4)
                {
                    return;
                }
            }
        });

        // The conversation keeps its id in the address once the first message is sent.
        var match = Regex.Match(page.Url, "/ai/chat/session/([^/]+)/([^/?#]+)");

        if (match.Success)
        {
            s_profileId = match.Groups[1].Value;
            s_sessionId = match.Groups[2].Value;
        }
    }

    private static async Task ScrollChatAsync(Scene scene, int steps, int pixels = 420, int pauseMs = 1100)
    {
        for (var i = 0; i < steps; i++)
        {
            await scene.Page.EvaluateAsync($"() => {{ const p = document.querySelector('.ai-chat-panel'); const t = (p && p.scrollHeight > p.clientHeight) ? p : document.scrollingElement; t.scrollBy({{ top: {pixels}, behavior: 'smooth' }}); }}");
            await scene.PauseAsync(pauseMs);
        }
    }

    private static async Task ScrollChatToEndAsync(Scene scene)
        => await scene.Page.EvaluateAsync("() => { const p = document.querySelector('.ai-chat-panel'); const t = (p && p.scrollHeight > p.clientHeight) ? p : document.scrollingElement; t.scrollTo({ top: t.scrollHeight }); }");

    private static async Task<string> ProfileIdAsync(IBrowser browser)
    {
        if (s_profileId is not null)
        {
            return s_profileId;
        }

        var page = await AdminPageAsync(browser);

        try
        {
            await GoAsync(page, "/Admin/ai/profiles");
            var href = await page.Locator("a[href*='/Admin/ai/profile/edit/']").First.GetAttributeAsync("href");
            return s_profileId = Regex.Match(href, "edit/([^/?]+)").Groups[1].Value;
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    private static ILocator Tool(Scene scene, string title)
        => scene.Page.Locator("#tab-capabilities label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\b"), Visible = true }).First;

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("cr-1", async () =>
        {
            await scene.PauseAsync(800);
            await scene.ClickAsync(page.GetByRole(AriaRole.Button, new() { Name = "Add profile" }).First, pauseAfter: 1500);
            await scene.TypeAsync(page.Locator(".modal.show input[type=search]").First, "SEO", 120);
            await scene.PauseAsync(700);
            await scene.ClickAsync(page.Locator(".modal.show button", new() { HasTextRegex = new Regex("^\\s*Site management\\s*$") }).First, pauseAfter: 700);
            await HoldAsync(scene, page.Locator(".modal.show .card").Filter(new() { HasTextString = "SEO Expert" }).First, 2500);
        });

        await scene.StepAsync("cr-2", async () =>
        {
            await SubmitAsync(scene, page.Locator(".modal.show a[href$='/ai/profile/new/seo-expert']").First);
            await scene.PauseAsync(900);
            await HoldAsync(scene, page.Locator("#DisplayText"), 1500);
            await page.Locator("#Name").FillAsync(string.Empty);
            await scene.TypeAsync(page.Locator("#Name"), "seo-expert", 70);
            await HoldAsync(scene, page.Locator("#ChatDeploymentName"), 1500);
            await SubmitAsync(scene, Btn(scene, "Create profile"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("cr-3", async () =>
        {
            var card = page.Locator("fieldset.ocat-card-instructions");
            await card.ScrollIntoViewIfNeededAsync();
            await page.EvaluateAsync("() => { const c = document.querySelector('fieldset.ocat-card-instructions'); c.scrollIntoView({ block: 'start', behavior: 'smooth' }); }");
            await scene.PauseAsync(1800);

            for (var i = 0; i < 3; i++)
            {
                await page.Mouse.WheelAsync(0, 300);
                await scene.PauseAsync(900);
            }

            ILocator Line(string text) => page.Locator("fieldset.ocat-card-instructions .CodeMirror-line").Filter(new() { HasTextString = text }).First;
            await HoldAsync(scene, Line("Ask before you change anything"), 2400);
            await HoldAsync(scene, Line("Never invent statistics"), 2400);
            await HoldAsync(scene, Line("Never change URLs or slugs"), 2400);
        });
    }

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        var id = await ProfileIdAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/ai/profile/edit/{id}");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var search = page.Locator("input[placeholder='Search tools...']").First;

        await scene.StepAsync("tl-1", async () =>
        {
            await scene.PauseAsync(700);
            await scene.ClickAsync(page.Locator("a[href='#tab-capabilities']").First, pauseAfter: 900);
            await scene.TypeAsync(search, "SEO", 120);
            await scene.PauseAsync(900);
            var group = page.Locator("#tab-capabilities h5").Filter(new() { HasTextRegex = new Regex("^\\s*Search engine optimization\\s*$"), Visible = true }).First;
            await group.ScrollIntoViewIfNeededAsync();
            await page.EvaluateAsync("() => window.scrollBy(0, -140)");
            await scene.PauseAsync(700);
            await HoldAsync(scene, group, 2500);
        });

        await scene.StepAsync("tl-2", async () =>
        {
            foreach (var title in new[] { "Get site SEO overview", "Find SEO pages", "Get page SEO report" })
            {
                await HoldAsync(scene, Tool(scene, title), 1700);
            }
        });

        await scene.StepAsync("tl-3", async () =>
        {
            await search.FillAsync(string.Empty);
            await scene.TypeAsync(search, "Markdown", 120);
            await scene.PauseAsync(800);
            await HoldAsync(scene, Tool(scene, "Get page Markdown"), 2200);
            await search.FillAsync(string.Empty);
            await scene.TypeAsync(search, "Search content", 90);
            await scene.PauseAsync(800);
            await HoldAsync(scene, Tool(scene, "Search content items"), 2200);
        });

        await scene.StepAsync("tl-4", async () =>
        {
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(700);

            foreach (var title in new[] { "Update SEO metadata", "Update search optimization", "Propose content edit" })
            {
                await HoldAsync(scene, Tool(scene, title), 2000);
            }
        });

        await scene.StepAsync("tl-5", async () =>
        {
            await page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1000);
            var agent = page.Locator("#tab-capabilities label").Filter(new() { HasTextRegex = new Regex("^\\s*SEO agent\\b"), Visible = true }).First;
            await agent.ScrollIntoViewIfNeededAsync();
            await page.EvaluateAsync("() => window.scrollBy(0, -200)");
            await scene.PauseAsync(600);
            await scene.ClickAsync(agent, pauseAfter: 1800);
            await scene.HighlightAsync(agent);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(agent, pauseAfter: 600);
        });
    }

    private static async Task AskAsync_(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profiles");
        await scene.StartCaptureAsync();
        var page = scene.Page;

        await scene.StepAsync("ask-1", async () =>
        {
            await scene.PauseAsync(800);
            var row = page.Locator("li.list-group-item").Filter(new() { HasTextString = "SEO Expert" }).First;
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle, button:has-text('Actions')").First, pauseAfter: 800);
            await SubmitAsync(scene, page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*New chat\\s*$") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ask-2", async () => await SendAsync(scene, "Which pages score worst, and why?"));

        await scene.StepAsync("ask-3", async () =>
        {
            await ScrollChatAsync(scene, 1, 260, 900);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("ask-4", async () => await SendAsync(scene, "Review Garden notes for me. What should I fix first?"));

        await scene.StepAsync("ask-5", async () =>
        {
            await ScrollChatAsync(scene, 5, 380, 1500);
        });
    }

    private static async Task ImproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/ai/chat/session/{s_profileId}/{s_sessionId}");
        await ScrollChatToEndAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("imp-1", async () =>
        {
            await SendAsync(scene, "For Garden notes, suggest a better page title and meta description, and a short answer under a question heading near the top of the body.");
            await ScrollChatAsync(scene, 3, 380, 1400);
        });

        await scene.StepAsync("imp-2", async () =>
        {
            await SendAsync(scene, "Yes, save all of that as a draft, and tell me where to review it.");

            // The model sometimes cannot match the passage of the body at the first try; the next prompts are the retries.
            foreach (var retry in new[] { "Add the heading and answer at the top of the body as a draft.", "Put the question heading and its answer at the very start of the body, before the first paragraph, and save the draft." })
            {
                if (await DraftHasHeadingAsync(scene))
                {
                    break;
                }

                await SendAsync(scene, retry);
            }

            await ScrollChatToEndAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("imp-3", async () =>
        {
            await SendAsync(scene, "Also set its focus keyphrase to vegetable garden, and save the questions the page answers.");

            if (!await HasDraftAddressAsync(scene))
            {
                await SendAsync(scene, "Give me the editor address of the draft.");
            }

            await ScrollChatToEndAsync(scene);
            await scene.PauseAsync(1500);
        });
    }

    // True when the draft of the page already holds the new question heading in its body (read off camera).
    private static async Task<bool> DraftHasHeadingAsync(Scene scene)
    {
        var all = await scene.Page.EvaluateAsync<string>("() => document.querySelector('.ai-chat-messages').innerText");
        var match = Regex.Match(all, "/Admin/Contents/ContentItems/[A-Za-z0-9]+/Edit");

        if (!match.Success)
        {
            return false;
        }

        var response = await scene.Context.APIRequest.GetAsync(BaseUrl + match.Value);
        var html = await response.TextAsync();

        return Regex.IsMatch(html, "(?i)(^|\\n|&#xA;)#+ [^\\n<]*\\?");
    }

    private static async Task<bool> HasDraftAddressAsync(Scene scene)
    {
        var all = await scene.Page.EvaluateAsync<string>("() => document.querySelector('.ai-chat-messages').innerText");

        return Regex.IsMatch(all, "/Admin/Contents/ContentItems/[A-Za-z0-9]+/Edit");
    }

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/ai/chat/session/{s_profileId}/{s_sessionId}");
        await ScrollChatToEndAsync(scene);
        var front = await scene.Context.NewPageAsync();
        await front.GotoAsync(BaseUrl + "/blog/garden-notes", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.StartCaptureAsync();
        var page = scene.Page;
        await page.BringToFrontAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            await scene.PauseAsync(800);
            // The model writes the editor address of the draft in its answer.
            var all = await page.EvaluateAsync<string>("() => document.querySelector('.ai-chat-messages').innerText");
            var matches = Regex.Matches(all, "/Admin/Contents/ContentItems/[A-Za-z0-9]+/Edit");

            if (matches.Count == 0)
            {
                throw new InvalidOperationException("The answers of the model do not give the address of the draft.");
            }

            var match = matches[^1];
            await ScrollChatToEndAsync(scene);
            await scene.PauseAsync(2800);
            await scene.NavigateAsync(match.Value);
            await scene.PauseAsync(1500);
            var body = page.Locator(".CodeMirror").First;
            await body.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await scene.ClickAsync(page.Locator("a.nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*SEO\\s*$"), Visible = true }).First, pauseAfter: 900);
            await scene.PauseAsync(2500);
            await HoldAsync(scene, page.Locator("[name='SeoMetaPart.PageTitle']"), 2200);
            await HoldAsync(scene, page.Locator("[name='SearchOptimizationPart.FocusKeyphrase']"), 2200);
        });

        await scene.StepAsync("pub-3", async () =>
        {
            await scene.SwitchToAsync(front);
            await scene.PauseAsync(3000);
            await scene.SwitchToAsync(page);
            await SubmitSameAsync(scene, page.Locator("button[name='submit.Publish']:visible").First);
            await scene.PauseAsync(1200);
            await scene.SwitchToAsync(front);
            await front.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("pub-4", async () =>
        {
            await scene.SwitchToAsync(page);
            await scene.NavigateAsync($"/Admin/ai/chat/session/{s_profileId}/{s_sessionId}");
            await ScrollChatToEndAsync(scene);
            await SendAsync(scene, "I published Garden notes. Check its scores again.");
            await ScrollChatToEndAsync(scene);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task WhoAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();
        var page = scene.Page;
        var filter = page.Locator("#search-box");

        async Task FilterAsync(string text)
        {
            await filter.FillAsync(string.Empty);
            await scene.TypeAsync(filter, text, 120);
            await scene.PauseAsync(800);
        }

        ILocator Perm(string text) => page.Locator("tr").Filter(new() { HasTextString = text, Visible = true }).First;

        await scene.StepAsync("who-1", async () =>
        {
            await scene.PauseAsync(600);
            await scene.ClickAsync(page.Locator("#left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*Access control\\s*$"), Visible = true }).First, pauseAfter: 900);
            await SubmitAsync(scene, page.Locator("a[href='/Admin/Roles/Index']:visible").First);
            await scene.PauseAsync(800);
            await SubmitAsync(scene, page.Locator("a[href='/Admin/Roles/Edit/Editor']:visible").First);
            await scene.PauseAsync(800);
            await FilterAsync("profile");
            var own = Perm("Query AI profile - seo-expert");
            await HoldAsync(scene, own, 1500);
            await scene.ClickAsync(own.Locator("input[type=checkbox]").First, pauseAfter: 900);
            await HoldAsync(scene, Perm("Query any AI profile"), 2200);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await FilterAsync("SEO");
            await HoldAsync(scene, Perm("View the SEO scores and reports of pages"), 3500);
        });

        await scene.StepAsync("who-3", async () =>
        {
            await FilterAsync("edit");
            await ShowManyAsync(scene, 4500, Perm("Edit content for others"), Perm("Edit own content"));
        });

        await scene.StepAsync("who-4", async () =>
        {
            await FilterAsync("SEO");
            await HoldAsync(scene, Perm("Ask AI to review pages and suggest SEO improvements"), 3500);
            await scene.ClickAsync(Btn(scene, "Save"), pauseAfter: 1500);
        });
    }
}
