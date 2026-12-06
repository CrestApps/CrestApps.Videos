using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json. 04 adds two categories and 05 an article, which 06 to 08
/// open, so record them in order on one site.
/// </summary>
public static partial class Scenes
{
    private const string Items = "/Admin/Contents/ContentItems";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-start", StartAsync),
        ("04-categories", CategoriesAsync),
        ("05-write", WriteAsync),
        ("06-readers", ReadersAsync),
        ("07-drafts", DraftsAsync),
        ("08-permissions", PermissionsAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task GoMenuAsync(Scene scene, string group, string href)
    {
        var button = NavButton(scene, group);

        if (await button.GetAttributeAsync("aria-expanded") != "true")
        {
            await scene.ClickAsync(button, pauseAfter: 400);
        }

        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"#left-nav a[href$='{href}']").First);
        await scene.PauseAsync(600);
    }

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    private static ILocator Wrap(ILocator inner)
        => inner.Locator("xpath=ancestor::div[contains(@class,'mb-2') or contains(@class,'mb-3') or contains(@class,'form-check')][1]");

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card-header").Filter(new() { HasTextString = title }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]");

    private static ILocator Item(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task TypeInAsync(Scene scene, ILocator box, string value, int delay = 45)
    {
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, value, delay: delay);
        await scene.PauseAsync(300);
    }

    // The confirmation dialog of the page: Cancel is the first button, the action the last.
    private static async Task ConfirmAsync(Scene scene, int before = 1400, int after = 1200)
    {
        await scene.PauseAsync(before);
        await scene.ClickAsync(scene.Page.Locator(".modal.show .modal-footer button").Last, pauseAfter: after);
        await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }



    private static ILocator Holder(Scene scene, string name)
        => scene.Page.Locator("div.bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[name='{name}']") }).First;

    private static async Task ChooseAsync(Scene scene, string name, string option, int pauseOpen = 1200, int pauseAfter = 800)
    {
        var holder = Holder(scene, name);
        await scene.ClickAsync(holder.Locator("button.dropdown-toggle").First, pauseAfter: pauseOpen);
        await scene.ClickAsync(holder.Locator(".dropdown-menu.show .dropdown-item, .dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: pauseAfter);
    }



    private static ILocator Picker(Scene scene) => Field(scene, "Which roles can see this content");

    private static async Task OpenListAsync(Scene scene)
    {
        await GoMenuAsync(scene, "Content", Items);
        await scene.PauseAsync(700);
    }

    private static async Task EditAsync(Scene scene, string title)
    {
        await scene.ClickAndWaitForNavigationAsync(Item(scene, title).Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
        await scene.PauseAsync(1000);
    }

    private static async Task StartAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("st-1", async () =>
        {
            await GoMenuAsync(scene, "Tools", "/Admin/Recipes");
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Turns on the Knowledge Base with its help center" }).First;
            await ScrollToAsync(row, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, row.Locator(".admin-list-secondary").First, "What it does", 3200);
            await scene.ClickAsync(row.Locator("a, button").Filter(new() { HasTextString = "Run" }).First, pauseAfter: 600);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("st-2", async () =>
        {
            await GoMenuAsync(scene, "Tools", "/Admin/Features");
            var search = scene.Page.Locator("input[type=search], input[placeholder*='earch']").First;
            await TypeInAsync(scene, search, "Knowledge Base", 70);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item, tr").Filter(new() { HasTextString = "Knowledge Base" }).First, "Knowledge Base", 3200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task CategoriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cat-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.Page.GotoAsync(BaseUrl + Items + "?Options.SelectedContentType=Taxonomy");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Knowledge Base Categories" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("div.menu-item-title").First.Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'sortable') or self::ol or self::ul][1]"), "The categories", 2800);
        });

        await scene.StepAsync("cat-2", async () =>
        {
            foreach (var title in new[] { "Accounts", "Passwords" })
            {
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Knowledge category" }).First);
                await scene.PauseAsync(700);
                await TypeInAsync(scene, scene.Page.Locator("#TitlePart_Title"), title, 70);
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.save").First);
                await scene.PauseAsync(1200);
            }
        });

        await scene.StepAsync("cat-3", async () =>
        {
            // A term moves in by a drag to the right: its depth goes from 0 to 1.
            var passwords = scene.Page.Locator("li.menu-item").Filter(new() { HasTextString = "Passwords" }).First;
            await ScrollToAsync(passwords, "center");
            await scene.PauseAsync(800);
            var box = await passwords.BoundingBoxAsync();
            await scene.DragAsync(passwords, box!.X + box.Width / 2 + 130, box.Y + box.Height / 2);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button[name='submit.Publish']").First, pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task WriteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wr-1", async () =>
        {
            await OpenListAsync(scene);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex(@"^\s*New\s*$") }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Knowledge Article" }).First);
            await scene.PauseAsync(1000);
            await TypeInAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Reset your password", 60);
        });

        await scene.StepAsync("wr-2", async () =>
        {
            var summary = scene.Page.Locator("#KnowledgeArticlePart_Summary");
            await TypeInAsync(scene, summary, "Get back into your account when you forgot your password.", 35);
            await ShowAsync(scene, Wrap(summary), "Summary", 3000);
        });

        await scene.StepAsync("wr-3", async () =>
        {
            var category = Field(scene, "Category");
            await ScrollToAsync(category, "center");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("label.form-check-label").Filter(new() { HasTextString = "Passwords" }).First, pauseAfter: 900);
            await ShowAsync(scene, category, "Category", 2600);
        });

        await scene.StepAsync("wr-4", async () =>
        {
            var editor = scene.Page.Locator(".CodeMirror").First;
            await ScrollToAsync(editor, "start");
            await scene.PauseAsync(700);
            await scene.ClickAsync(editor.Locator("xpath=..").Locator("button.heading").First, pauseAfter: 400);
            await scene.Page.Keyboard.TypeAsync("Reset it yourself", new() { Delay = 45 });
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.ClickAsync(editor.Locator("xpath=..").Locator("button.ordered-list").First, pauseAfter: 400);

            var steps = new[] { "Open the sign-in page.", "Click Forgot password.", "Follow the link in the message we send you." };

            for (var i = 0; i < steps.Length; i++)
            {
                await scene.Page.Keyboard.TypeAsync(steps[i], new() { Delay = 40 });

                if (i < steps.Length - 1)
                {
                    await scene.Page.Keyboard.PressAsync("Enter");
                }
            }

            await scene.ClickAsync(editor.Locator("xpath=..").Locator("button.preview").First, pauseAfter: 2200);
            await scene.ClickAsync(editor.Locator("xpath=..").Locator("button.preview").First, pauseAfter: 900);
        });

        await scene.StepAsync("wr-5", async () =>
        {
            var path = scene.Page.Locator("#AutoroutePart_Path");
            await ScrollToAsync(path, "center");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Wrap(path), "Permalink", 3000);
            await scene.ClickAndWaitForNavigationAsync(Publish(scene));
            await scene.PauseAsync(1800);
        });

        await scene.HoldAsync(2);
    }

    private static async Task ReadersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rd-1", async () =>
        {
            await OpenListAsync(scene);
            await EditAsync(scene, "Reset your password");
            var picker = Picker(scene);
            await ScrollToAsync(picker, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, picker, "Which roles can see this content", 3600);
        });

        await scene.StepAsync("rd-2", async () =>
        {
            await OpenListAsync(scene);
            await EditAsync(scene, "Member discounts");
            var picker = Picker(scene);
            await ScrollToAsync(picker, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, picker, "Authenticated", 3000);
        });

        await scene.StepAsync("rd-3", async () =>
        {
            await OpenListAsync(scene);
            await EditAsync(scene, "Refund exceptions");
            var picker = Picker(scene);
            await ScrollToAsync(picker, "center");
            await scene.PauseAsync(700);
            await ShowAsync(scene, picker, "Editor", 1800);
            await scene.ClickAsync(picker.Locator("button.dropdown-toggle").First, pauseAfter: 2600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rd-4", async () =>
        {
            // A signed-out visitor: the same browser without its cookies, between two steps.
            await scene.Context.ClearCookiesAsync();
            await scene.NavigateAsync("/help/refund-exceptions");
            await scene.PauseAsync(3500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task DraftsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("dr-1", async () =>
        {
            await OpenListAsync(scene);
            await EditAsync(scene, "Reset your password");
            var editor = scene.Page.Locator(".CodeMirror").First;
            await ScrollToAsync(editor, "center");
            await scene.PauseAsync(700);
            await scene.ClickAsync(editor, pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Control+End");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.TypeAsync("Links expire after one hour.", new() { Delay = 45 });
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Save']").First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("dr-2", async () =>
        {
            await OpenListAsync(scene);
            await ChooseAsync(scene, "Options.SelectedContentType", "Knowledge Article", 1200, 2800);
        });

        await scene.StepAsync("dr-3", async () =>
        {
            var row = Item(scene, "Reset your password");
            await scene.ClickAsync(row.Locator("button.dropdown-toggle").Last, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(row.Locator(".dropdown-item").Filter(new() { HasTextString = "Publish" }).First);
            await scene.PauseAsync(2200);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("pm-1", async () =>
        {
            await GoMenuAsync(scene, "Access Control", "/Admin/Roles/Index");
            await scene.ClickAndWaitForNavigationAsync(Item(scene, "Editor").Locator("a.btn").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await TypeInAsync(scene, scene.Page.GetByPlaceholder("Search permissions").First, "Knowledge Article", 60);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Knowledge Article" }).First, "Knowledge Article", 3000);
        });

        await scene.StepAsync("pm-2", async () =>
        {
            await TypeInAsync(scene, scene.Page.GetByPlaceholder("Search permissions").First, "knowledge base", 60);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "View knowledge base feedback" }).First, "View knowledge base feedback", 3000);
        });

        await scene.HoldAsync(2);
    }
}
