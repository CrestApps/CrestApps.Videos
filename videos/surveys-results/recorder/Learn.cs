using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>Helpers shared by the clips of the Learning videos of batch 2-13 (the site is described in README.md).</summary>
public static partial class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5503";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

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

    // ----- Clicking and waiting -----

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(600);
    }

    // Submits a form that comes back to the same address (the page reloads, so the flag set before the click is gone).
    private static async Task SubmitSameAsync(Scene scene, ILocator button)
    {
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 90000 }), 200);
        await scene.PauseAsync(700);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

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

    // A menu link, found by the end of its address.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$"), Visible = true }).First;

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$"), Visible = true }).First;

    private static ILocator PublishButton(Scene scene) => scene.Page.Locator("button[name='submit.Publish']:visible").First;

    // The field group (label, input and hint) that holds an input.
    private static ILocator GroupOf(ILocator input) => input.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'form-check') or contains(@class,'mb-3')][1]");

    // A card of an editor, found by its title.
    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator("fieldset, .card").Filter(new() { Has = scene.Page.Locator("legend, .card-header, h1, h2, h3, h4, h5, h6").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(title) + "\\s*$") }) }).Last;

    // A row of an admin list.
    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item, .list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    // Scrolls a target to the middle of the page, so the sticky bars do not cover it, then moves the cursor to it.
    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(500);
        await scene.MoveToAsync(target);
    }

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500, string caption = null)
    {
        await target.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
        await scene.PauseAsync(700);
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    // Highlights the targets together, holds, then clears.
    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await target.First.EvaluateAsync("e => e.scrollIntoView({ block: 'center' })");
                await scene.HighlightAsync(target.First, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    // Fills an input the way a person would: clicks it and types, replacing what it holds.
    private static async Task FillTypeAsync(Scene scene, ILocator input, string text)
    {
        await scene.ClickAsync(input, pauseAfter: 150);
        await input.FillAsync(string.Empty);
        await scene.TypeAsync(input, text, 45);
    }

    // Sets a date, time or date-time input (the browser's own pickers cannot be typed into): moves to it, clicks it, sets the value.
    private static async Task SetValueAsync(Scene scene, ILocator input, string value)
    {
        await scene.ClickAsync(input, pauseAfter: 150);
        await input.FillAsync(value);
        await input.DispatchEventAsync("change");
        await scene.PauseAsync(300);
    }

    // A bootstrap-select (a multiple list): opens it, ticks the entries, closes it.
    private static async Task PickManyAsync(Scene scene, string selectId, params string[] entries)
    {
        var holder = scene.Page.Locator("#" + selectId).Locator("xpath=..");
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle"), pauseAfter: 400);

        foreach (var entry in entries)
        {
            await scene.ClickAsync(holder.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = entry }).First, pauseAfter: 350);
        }

        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    // ----- Off camera: other people and other pages -----

    // Signs a user in on a page of a new context (the learners' side of the site) and returns it.
    private static async Task<IPage> SignedInPageAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1536, Height = 864 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        return page;
    }

    // Signs the page of the scene in as another person and opens a path; wrap it in OffCameraAsync, it is a cut.
    private static async Task SwitchUserAsync(Scene scene, string user, string path)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.GotoAsync(BaseUrl + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // The same, for the admin, who is already signed in through the saved state.
    private static async Task<IPage> AdminPageAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1536, Height = 864 }, StorageStatePath = StatePath });
        return await context.NewPageAsync();
    }

    private static async Task GoAsync(IPage page, string path)
        => await page.GotoAsync(BaseUrl + path, new() { WaitUntil = WaitUntilState.NetworkIdle });

    // The id of a content item listed on the admin page of its type, found by its title.
    private static async Task<string> ItemIdAsync(IPage page, string type, string title)
    {
        await GoAsync(page, "/Admin/Contents/ContentItems/" + type);
        var href = await page.Locator("li.list-group-item").Filter(new() { HasTextString = title }).First.Locator("a[href*='/Edit']").First.GetAttributeAsync("href");
        return Regex.Match(href, "ContentItems/([^/?]+)/Edit").Groups[1].Value;
    }

    private static string s_courseId;

    private static async Task<string> CourseIdAsync(IPage page) => s_courseId ??= await ItemIdAsync(page, "Course", "Workplace Safety Basics");

    // Puts an item of the course in a section of its outline (a new item is not in it until then).
    private static async Task PlaceInOutlineAsync(IBrowser browser, string title, string section)
    {
        var page = await AdminPageAsync(browser);
        try
        {
            await GoAsync(page, $"/Admin/Contents/ContentItems/{await CourseIdAsync(page)}/Edit");
            var rows = page.Locator("[name^='CourseOutlinePart.Items['][name$='.ContentItemId']");
            var count = await rows.CountAsync();

            for (var i = 0; i < count; i++)
            {
                var text = await rows.Nth(i).EvaluateAsync<string>("x => { const r = x.closest('fieldset'); return r ? r.innerText : ''; }");

                if (!text.Contains(title))
                {
                    continue;
                }

                await page.SelectOptionAsync($"[name='CourseOutlinePart.Items[{i}].SectionId']", new SelectOptionValue { Label = section });
                var order = await page.Locator($"[name='CourseOutlinePart.Items[{i}].Order']").InputValueAsync();

                if (string.IsNullOrEmpty(order) || order == "0")
                {
                    await page.FillAsync($"[name='CourseOutlinePart.Items[{i}].Order']", "9");
                }
            }

            await page.Locator("button[name='submit.Publish']:visible").First.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
        finally
        {
            await page.Context.CloseAsync();
        }
    }

    // The date of a weekday in the week after the recording (the clips never use a date that is past).
    private static string DateOf(DayOfWeek day, int plusWeeks = 1)
    {
        var date = DateTime.Today.AddDays(7 * plusWeeks);

        while (date.DayOfWeek != day)
        {
            date = date.AddDays(1);
        }

        return date.ToString("yyyy-MM-dd");
    }

    // ----- bootstrap-select lists (they are drawn in the page, so they can be filmed open) -----

    private static ILocator BsWrap(Scene scene, string name)
        => scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[name='{name}']") }).First;

    // Opens the list, holds on it, and closes it again without a change.
    private static async Task BsPeekAsync(Scene scene, string name, int holdMs)
    {
        var wrap = BsWrap(scene, name);
        await scene.ClickAsync(wrap.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await HoldAsync(scene, wrap.Locator(".dropdown-menu.show").First, holdMs);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(500);
    }

    // Opens the list and picks one entry by its text. When the choice reloads the page, waits for it off camera.
    private static async Task BsPickAsync(Scene scene, string name, string label, bool reloads, int openMs = 1500)
    {
        var wrap = BsWrap(scene, name);
        await scene.ClickAsync(wrap.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.PauseAsync(openMs);
        await scene.Page.EvaluateAsync("() => { window.__beforeSave = true; }");
        var item = wrap.Locator(".dropdown-menu.show li a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First;
        await scene.ClickAsync(item, pauseAfter: 400);
        if (reloads)
        {
            await scene.OffCameraAsync(async () => await scene.Page.WaitForFunctionAsync("() => !window.__beforeSave", null, new() { Timeout = 60000 }), 200);
        }

        await scene.PauseAsync(900);
    }
}
