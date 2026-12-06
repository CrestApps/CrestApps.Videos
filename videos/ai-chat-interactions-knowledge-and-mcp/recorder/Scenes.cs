using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Chat interactions, knowledge and MCP video (the settings, a document, a data source and an MCP connection), one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-settings", SettingsAsync),
        ("04-documents", DocumentsAsync),
        ("05-files", FilesAsync),
        ("06-datasource", DataSourceAsync),
        ("07-mcp", McpAsync),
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

    // The first clip starts signed out: a state path that does not exist gives a context with no session.
    private static Task<Scene> NewSignedOutSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath + ".none", Path.GetDirectoryName(directory), durations);

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // A menu link, found by the end of its address, so that two items with one name (Templates, Profiles) stay apart.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    // Opens the groups of the admin menu, outermost first, unless they are open already.
    private static async Task OpenAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 350);
            }
        }
    }

    // Opens the groups off camera, for a clip that starts with part of the menu open.
    private static async Task OpenQuietlyAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ClickAsync();
                await scene.PauseAsync(400);
            }
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // Highlights a menu item for a moment and clears it.
    private static async Task PointAsync(Scene scene, ILocator target, int ms = 1100)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task PointAtAsync(Scene scene, int ms, params string[] hrefEnds)
    {
        foreach (var hrefEnd in hrefEnds)
        {
            await PointAsync(scene, Link(scene, hrefEnd), ms);
        }
    }

    private static ILocator UserMenu(Scene scene) => scene.Page.Locator("#navbarDropdown");

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // ----- Helpers of the invoice editor -----

    private static ILocator Card(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(legend) + @"\s*$") }) }).First;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator LineRow(Scene scene, int index) => scene.Page.Locator("tr[data-line-row]").Nth(index);

    private static ILocator Field(ILocator scope, string field) => scope.Locator($"[data-line-field='{field}']").First;

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    // Picks the customer with the search box of the Billed To card, on camera.
    private static async Task PickCustomerAsync(Scene scene, string query, string name)
    {
        var card = Card(scene, "Billed To");
        await scene.ClickAsync(card.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.TypeAsync(scene.Page.Locator(".bootstrap-select.show .bs-searchbox input, .bs-searchbox input").First, query);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.PauseAsync(500);
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    // The same, off camera, for a clip that starts with the customer chosen.
    private static async Task PickCustomerQuietlyAsync(IPage page, string query, string name)
    {
        await page.Locator("fieldset.card button.dropdown-toggle").First.ClickAsync();
        await page.Locator(".bs-searchbox input").First.FillAsync(query);
        var result = page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await result.ClickAsync();
    }

    // Two lines of the fit-out invoice, typed off camera for the clips that start with them in place.
    private static async Task FillLinesQuietlyAsync(IPage page)
    {
        var row0 = page.Locator("tr[data-line-row]").Nth(0);
        await row0.Locator("[data-line-field='kind']").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
        await row0.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
        await row0.Locator("[data-line-field='name']").FillAsync("Ergonomic workspace assessment");
        await row0.Locator("input[name$='.Quantity']").FillAsync("1");
        await row0.Locator("input[name$='.Unit']").FillAsync("project");
        await row0.Locator("[data-line-field='unitPrice']").FillAsync("1500");
        await page.Locator("[data-line-add]").ClickAsync();
        var row1 = page.Locator("tr[data-line-row]").Nth(1);
        await row1.Locator("[data-line-product]").ClickAsync();
        await row1.Locator("[data-line-product-query]").FillAsync("chair");
        await row1.Locator("[data-line-product-results] > *").Filter(new() { HasTextString = "Ergonomic Desk Chair" }).First.ClickAsync();
        await row1.Locator("[data-line-field='quantity']").FillAsync("4");
        await row1.Locator("[data-line-field='discountPercent']").FillAsync("10");
        await page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 300 } });
    }

    private static async Task OpenInvoicesAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/invoices");
    }

    // ----- Helpers of this video -----

    private static ILocator DCard(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = text }).First;

    // Opens an invoice from the list by a word in its row (a number, a customer), on camera.
    private static async Task ViewAsync(Scene scene, string text)
    {
        await SubmitAsync(scene, Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First);
        await scene.PauseAsync(700);
    }

    // The same, off camera.
    private static async Task ViewQuietlyAsync(Scene scene, string text)
    {
        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ConfirmAsync(Scene scene, string button)
    {
        await scene.HighlightAsync(Modal(scene).First);
        await scene.PauseAsync(1500);
        await scene.ClearHighlightsAsync();
        await scene.OffCameraAsync(async () =>
        {
            await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(button) + "\\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
        await scene.PauseAsync(800);
    }

    // Loads the Send and Print pages once, off camera, so that their first (slow) load is not in the video.
    private static async Task WarmInvoicePagesAsync(Scene scene)
    {
        var hrefs = new List<string>();

        foreach (var part in new[] { "Send", "Document" })
        {
            hrefs.Add(await scene.Page.Locator($"a[href*='/Admin/invoices/{part}/']").First.GetAttributeAsync("href"));
        }

        foreach (var href in hrefs)
        {
            await scene.Page.GotoAsync(scene.BaseUrl + href, new() { WaitUntil = WaitUntilState.NetworkIdle });
        }
    }

    private static async Task SignInQuietlyAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }


    // ----- Helpers of this video -----

    private static ILocator Form(Scene scene, string action) => scene.Page.Locator($"form[action*='{action}']").First;

    private static ILocator CardOf(ILocator inner) => inner.Locator("xpath=ancestor::*[contains(@class,'card')][1]");

    private static ILocator Hint(ILocator field) => field.Locator("xpath=following::*[contains(@class,'hint')][1]");

    // Clicks a button of a form; a dialog that asks to confirm is held for a moment and confirmed off camera.
    private static async Task ClickFormAsync(Scene scene, ILocator button, string confirm, int hold = 1200)
    {
        await scene.ClickAsync(button, pauseAfter: 400);

        var dialog = false;

        try
        {
            await Modal(scene).First.WaitForAsync(new() { Timeout = 900 });
            dialog = true;
        }
        catch (TimeoutException)
        {
        }

        if (dialog)
        {
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(hold);
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(confirm) + "\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 200);
        }
        else
        {
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        }

        await scene.PauseAsync(600);
    }

    // ----- Helpers of this video -----

    private static async Task PickPartyAsync(Scene scene, string selectId, string query, string name)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{selectId}']").First, pauseAfter: 300);
        await scene.TypeAsync(scene.Page.Locator(".bs-searchbox input").First, query, 35);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.ClickAsync(result, pauseAfter: 300);
    }

    // A click on a button whose form answers on the same page: the wait for the answer is cut out of the video.
    private static async Task ClickAndWaitAsync(Scene scene, ILocator button)
    {
        await scene.ClickAsync(button, pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        await scene.PauseAsync(500);
    }

    // A click on a link that loads a page, with the wait cut out and no long pauses around it.
    private static async Task GoAsync(Scene scene, ILocator link)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 50);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 150);
        await scene.PauseAsync(250);
    }

    // ----- Helpers of this video -----

    private static ILocator Setting(Scene scene, string name) => scene.Page.Locator($"[name$='{name}']").First;

    private static ILocator Section(ILocator field) => field.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]");

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#ChatInteraction_UserPrompt");

    private static ILocator Tab(Scene scene, string name) => scene.Page.Locator($"a[href='#tab-{name}']").First;

    private static ILocator Chat(Scene scene) => scene.Page.Locator("main").First;

    private static string FilePath(string file) => Path.Combine(Root, "seed", file);

    private static async Task OpenInteractionQuietlyAsync(Scene scene, string title, string tab = null)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/ai/chat-interactions", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("main a").Filter(new() { HasTextString = title }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (tab is not null)
        {
            await Tab(scene, tab).ClickAsync();
            await scene.PauseAsync(500);
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // Opens a new interaction, titled, off camera.
    private static async Task NewInteractionQuietlyAsync(Scene scene, string title, string tab = null)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/ai/chat-interactions", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*New Chat\s*$") }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.Locator("#ChatInteraction_Title").FillAsync(title);
        await scene.Page.Locator("#ChatInteraction_Title").BlurAsync();
        await scene.PauseAsync(800);

        if (tab is not null)
        {
            await Tab(scene, tab).ClickAsync();
            await scene.PauseAsync(500);
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    private static async Task AskAsync(Scene scene, string text)
    {
        await scene.ClickAsync(Prompt(scene), pauseAfter: 300);
        await scene.TypeAsync(Prompt(scene), text, 18);
        await scene.Page.Keyboard.PressAsync("Enter");
    }

    // Waits, off camera, for the answer: a text of it, and a few seconds for the rest to stream.
    private static async Task WaitForAnswerAsync(Scene scene, string text)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GetByText(text, new() { Exact = false }).Locator("visible=true").First.WaitForAsync(new() { Timeout = 90000 });
            await scene.Page.WaitForTimeoutAsync(5000);
        }, 300);
    }

    // ----- Clips -----

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Settings/ai-settings");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await OpenAsync(scene, "Settings");
            await SubmitAsync(scene, Link(scene, "/Admin/Settings/ai-settings"));
            await scene.PauseAsync(300);
            await GoToAsync(scene, scene.Page.Locator("fieldset.ocat-card-documents legend"));
            await HoldAsync(scene, scene.Page.Locator("fieldset.ocat-card-documents legend"), 1500);
            await HoldAsync(scene, Section(Setting(scene, "InteractionDocumentSettings.IndexProfileName")), 3000);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await HoldAsync(scene, Section(Setting(scene, "InteractionDocumentSettings.AllowDocumentUploads")), 5000);
        });
    }

    private static async Task DocumentsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/chat-interactions");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Artificial Intelligence");
        await scene.StartCaptureAsync();

        await scene.StepAsync("doc-1", async () =>
        {
            await GoAsync(scene, Link(scene, "/Admin/ai/chat-interactions"));
            await GoAsync(scene, Btn(scene, "New Chat"));
            await scene.TypeAsync(scene.Page.Locator("#ChatInteraction_Title"), "Return policy questions", 25);
            await scene.ClickAsync(Tab(scene, "knowledge"), pauseAfter: 500);
        });

        await scene.StepAsync("doc-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "Drag and drop files here"), 1500);
            await HoldAsync(scene, Text(scene, "Supported formats"), 1500);
            var browse = scene.Page.Locator("button[id^='browseBtn-']").First;
            var chooser = await scene.Page.RunAndWaitForFileChooserAsync(() => scene.ClickAsync(browse, pauseAfter: 300));
            await chooser.SetFilesAsync(FilePath("return-policy.md"));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("doc-3", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GetByText("return-policy.md").Locator("visible=true").First.WaitForAsync(new() { Timeout = 90000 }), 300);
            await scene.PauseAsync(1500);
            await HoldAsync(scene, Text(scene, "return-policy.md"), 2500);
        });

        await scene.StepAsync("doc-4", async () =>
        {
            await AskAsync(scene, "Can I return opened software?");
        });

        await scene.StepAsync("doc-5", async () =>
        {
            await WaitForAnswerAsync(scene, "cannot be returned");
            await HoldAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "return-policy.md" }).Last, 3000);
        });
    }

    private static ILocator Panel(Scene scene, string legend) => scene.Page.Locator("fieldset.ocat-card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(legend) + @"\s*$") }) }).First;

    private const string InteractionTitle = "Return policy questions";

    // Native confirmation boxes are not drawn in the recording: answer them without a pause.
    private static void AnswerDialogs(Scene scene, bool accept)
    {
        scene.Page.Dialog += async (_, dialog) =>
        {
            if (accept)
            {
                await dialog.AcceptAsync();
            }
            else
            {
                await dialog.DismissAsync();
            }
        };
    }

    private static async Task FilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/chat-interactions");
        await scene.OpenAsync("/Admin");
        await OpenInteractionQuietlyAsync(scene, InteractionTitle, "knowledge");
        AnswerDialogs(scene, accept: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            var download = scene.Page.Locator("button[title='Download File'], a[title='Download File']").First;
            var remove = scene.Page.Locator("button[title='Remove File']").First;
            await GoToAsync(scene, download);
            await scene.HighlightAsync(download);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await GoToAsync(scene, remove);
            await scene.HighlightAsync(remove);
            await scene.PauseAsync(1800);
            await scene.ClickAsync(remove, pauseAfter: 600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("file-2", async () =>
        {
            var mode = scene.Page.Locator("select#ChatInteraction_DocumentRetrievalMode");
            await GoToAsync(scene, mode);
            await HoldAsync(scene, mode, 3500);
            await HoldAsync(scene, Text(scene, "Overrides the site default when this"), 2200);
        });

        await scene.StepAsync("file-3", async () =>
        {
            var clear = scene.Page.Locator("#clearHistoryBtn");
            await GoToAsync(scene, clear);
            await HoldAsync(scene, clear, 1800);
            await scene.ClickAsync(clear, pauseAfter: 900);
            await HoldAsync(scene, Text(scene, "Your documents, parameters, and tools will be preserved"), 2200);
            await scene.ClickAsync(Btn(scene, "Cancel"), pauseAfter: 800);
        });
    }

    private static async Task DataSourceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/chat-interactions");
        await scene.OpenAsync("/Admin");
        await OpenInteractionQuietlyAsync(scene, InteractionTitle, "knowledge");

        // Off camera: take the file out, so the answer can only come from the data source.
        AnswerDialogs(scene, accept: true);
        await scene.Page.Locator("button[title='Remove File']").First.ClickAsync();
        await scene.Page.Locator(".document-item").First.WaitForAsync(new() { State = WaitForSelectorState.Detached, Timeout = 30000 });
        await scene.PauseAsync(800);
        await scene.Page.Mouse.MoveAsync(900, 500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ds-1", async () =>
        {
            var list = scene.Page.Locator("select#ChatInteraction_DataSourceId");
            await GoToAsync(scene, list);
            await HoldAsync(scene, list, 2500);
            await scene.SelectAsync(list, "Help articles", 900);
            await HoldAsync(scene, list, 2500);
        });

        await scene.StepAsync("ds-2", async () =>
        {
            var restrict = scene.Page.Locator("#ChatInteraction_IsInScope");
            await GoToAsync(scene, restrict);
            await scene.ClickAsync(restrict, pauseAfter: 900);
            await HoldAsync(scene, restrict.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 3000);
        });

        await scene.StepAsync("ds-3", async () =>
        {
            await AskAsync(scene, "How long does express shipping take?");
            await WaitForAnswerAsync(scene, "business days");
            await HoldAsync(scene, scene.Page.Locator("#ChatInteraction_Strictness"), 1800);
            await HoldAsync(scene, scene.Page.Locator("#ChatInteraction_TopNDocuments"), 1800);
        });
    }

    private static async Task McpAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/ai/chat-interactions");
        await scene.OpenAsync("/Admin");
        await NewInteractionQuietlyAsync(scene, "Tools test");
        await scene.StartCaptureAsync();

        var connection = scene.Page.Locator("input[id^='ChatInteraction_Connections_'][type='checkbox']").First;

        await scene.StepAsync("mcp-1", async () =>
        {
            await scene.ClickAsync(Tab(scene, "capabilities"), pauseAfter: 700);
            var card = Panel(scene, "MCP Connections");
            await GoToAsync(scene, card);
            await HoldAsync(scene, card.Locator("legend"), 2000);
            await HoldAsync(scene, connection.Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), 3000);
        });

        await scene.StepAsync("mcp-2", async () =>
        {
            await scene.ClickAsync(connection, pauseAfter: 1200);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("mcp-3", async () =>
        {
            await AskAsync(scene, "What is the date today? Use your tools.");
            await WaitForAnswerAsync(scene, "2026");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mcp-4", async () =>
        {
            await GoToAsync(scene, connection);
            await scene.ClickAsync(connection, pauseAfter: 1000);
            await scene.PauseAsync(2500);
        });
    }
}
