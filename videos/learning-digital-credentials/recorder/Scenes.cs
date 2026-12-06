using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Digital Credentials video (turning the feature on, defining a credential, its award rules and alignments, and the first award), one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-ready", ReadyAsync),
        ("04-define", DefineAsync),
        ("05-rules", RulesAsync),
        ("06-align", AlignAsync),
        ("07-first", FirstAsync),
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

    // ----- Helpers of this video -----

    private const string CourseId = "4jwqwey8acsrjxswswakkatkd5";
    private const string SafetyPolicyId = "4cjyvqn9p870e2h9n9jk1jcvxr";
    private const string DefinitionsHref = "/Admin/Contents/ContentItems/CredentialDefinition";
    private const string AwardsHref = "/Admin/learning/credential-awards";

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Hint(ILocator field) => field.Locator("xpath=following::*[contains(@class,'hint')][1]");

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#CredentialDefinitionPart_" + id);

    private static ILocator RuleSelect(Scene scene, int index) => scene.Page.Locator($"select[name='CredentialDefinitionPart.Rules[{index}].Value']");

    private static ILocator Alignment(Scene scene, string field) => scene.Page.Locator($"input[name='CredentialDefinitionPart.Alignments[0].{field}']");

    private static ILocator RowOf(ILocator inner) => inner.Locator("xpath=ancestor::*[self::tr or self::li or contains(@class,'list-group-item')][1]");

    private static async Task GoAsync(Scene scene, ILocator link)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(link, pauseAfter: 50);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 150);
        await scene.PauseAsync(250);
    }

    // A click on a button whose form answers on the same page or reloads it: the wait is cut out of the video.
    private static async Task ClickAndWaitAsync(Scene scene, ILocator button, int ms = 500)
    {
        await scene.ClickAsync(button, pauseAfter: 200);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        await scene.PauseAsync(ms);
    }

    // A headless browser draws no open drop-down list, so the list is shown as a list box (a larger size), with its own groups and options.
    private static Task ShowListAsync(ILocator select, int size) => select.EvaluateAsync($"e => {{ e.size = {size}; }}");

    private static Task HideListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static ILocator OptionOf(ILocator select, string label) => select.Locator("option").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First;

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

    // Picks the media file in the Select Media dialog (on or off camera: the same clicks).
    private static async Task PickImageAsync(Scene scene, bool onCamera)
    {
        var add = Btn(scene, "Add media");

        if (onCamera)
        {
            await scene.ClickAsync(add, pauseAfter: 500);
        }
        else
        {
            await add.ClickAsync();
        }

        var dialog = scene.Page.Locator(".vfm").First;
        await dialog.WaitForAsync();
        var row = dialog.GetByText("safety-basics-badge.png").First.Locator("xpath=ancestor::*[.//input[@type='checkbox']][1]");
        await row.WaitForAsync();

        if (onCamera)
        {
            await scene.PauseAsync(700);
            await scene.ClickAsync(row.Locator("input[type='checkbox']").First, pauseAfter: 500);
            await scene.ClickAsync(dialog.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*OK\\s*$") }).First, pauseAfter: 600);
        }
        else
        {
            await row.Locator("input[type='checkbox']").First.ClickAsync();
            await dialog.Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*OK\\s*$") }).First.ClickAsync();
            await scene.PauseAsync(500);
        }
    }

    // Opens the new definition form and fills the earlier clips' fields off camera, up to the named part.
    private static async Task PrepareDefinitionAsync(Scene scene, bool rule, bool alignment)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/Contents/ContentTypes/CredentialDefinition/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#TitlePart_Title").FillAsync("Safety Basics Badge");
        await PickImageAsync(scene, onCamera: false);
        await Field(scene, "Description").FillAsync("Knows the basic rules of working safely on the warehouse floor.");
        await Field(scene, "Criteria").FillAsync("Completed the Workplace Safety Basics course.");
        await Field(scene, "Tags").FillAsync("safety, warehouse");
        await Field(scene, "ValidityMonths").FillAsync("24");

        if (rule)
        {
            await RuleSelect(scene, 0).SelectOptionAsync(new SelectOptionValue { Label = "Workplace Safety Basics" });
        }

        if (alignment)
        {
            await Field(scene, "SkillId").SelectOptionAsync(new SelectOptionValue { Label = "Workplace Safety" });
            await Alignment(scene, "TargetName").FillAsync("Follow workplace safety procedures");
            await Alignment(scene, "TargetUrl").FillAsync("https://example.com/frameworks/safety/ws-1");
            await Alignment(scene, "TargetFramework").FillAsync("Contoso Safety Framework");
            await Alignment(scene, "TargetCode").FillAsync("WS-1");
            await Alignment(scene, "TargetType").FillAsync("ceasn:Competency");
        }

        await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // ----- Clips -----

    private static async Task ReadyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/Features", "/Admin/Settings/general", "/Admin/Roles/Index");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Tools");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ready-1", async () =>
        {
            await GoAsync(scene, Link(scene, "/Admin/Features"));
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Digital Credentials", 22);
            var enable = scene.Page.Locator("a#btn-enable-CrestApps_OrchardCore_Learning_Credentials");
            await scene.ClickAsync(enable, pauseAfter: 200);

            try
            {
                await Modal(scene).First.WaitForAsync(new() { Timeout = 1200 });
                await scene.PauseAsync(1200);
                await scene.OffCameraAsync(async () =>
                {
                    await Modal(scene).Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*(Enable|Yes|OK)\\s*$") }).First.ClickAsync();
                    await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                }, 200);
            }
            catch (TimeoutException)
            {
                await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            }

            await scene.OffCameraAsync(async () => await scene.Page.Locator("#left-nav").WaitForAsync(), 300);
            await HoldAsync(scene, scene.Page.Locator("#left-nav a[href$='/Admin/Features']").First, 300);
        });

        await scene.StepAsync("ready-2", async () =>
        {
            await OpenAsync(scene, "Settings");
            await GoAsync(scene, Link(scene, "/Admin/Settings/general"));
            await scene.TypeAsync(scene.Page.Locator("#ISite_BaseUrl"), BaseUrl, 35);
            await ClickAndWaitAsync(scene, Btn(scene, "Save"), 1200);
        });

        await scene.StepAsync("ready-3", async () =>
        {
            await OpenAsync(scene, "Tools", "Security");
            await GoAsync(scene, Link(scene, "/Admin/Secrets/Index"));
            var row = RowOf(Text(scene, "SigningKeys.Learning.Credentials."));
            await HoldAsync(scene, row, 5000);
        });

        await scene.StepAsync("ready-4", async () =>
        {
            await scene.OffCameraAsync(async () => await OpenQuietlyAsync(scene, "Access Control"), 100);
            await GoAsync(scene, Link(scene, "/Admin/Roles/Index"));
            var edit = RowOf(Text(scene, "Learning Administrator")).Locator("a").Filter(new() { HasTextString = "Edit" }).First;
            await GoAsync(scene, edit);
            await scene.Page.Locator("#search-box").FillAsync("credential");
            await scene.PauseAsync(300);

            foreach (var id in new[] { "AwardCredentials", "ManageCredentialDefinitions", "ViewCredentialAwards" })
            {
                var box = scene.Page.Locator($"[id='Checkbox.{id}']");
                await scene.ClickAsync(box, pauseAfter: 150);
            }

            await ClickAndWaitAsync(scene, Btn(scene, "Save"), 800);
        });
    }

    private static async Task DefineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, DefinitionsHref, "/Admin/Contents/ContentTypes/CredentialDefinition/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("def-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, DefinitionsHref));
            await scene.PauseAsync(600);
            await GoAsync(scene, Btn(scene, "New Credential definition"));
            await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), "Safety Basics Badge", 40);
        });

        await scene.StepAsync("def-2", async () =>
        {
            await PickImageAsync(scene, onCamera: true);
            await HoldAsync(scene, Text(scene, "The badge image shown in wallets"), 3000);
        });

        await scene.StepAsync("def-3", async () =>
        {
            await scene.TypeAsync(Field(scene, "Description"), "Knows the basic rules of working safely on the warehouse floor.", 18);
            await HoldAsync(scene, Hint(Field(scene, "Description")), 1200);
            await scene.TypeAsync(Field(scene, "Criteria"), "Completed the Workplace Safety Basics course.", 18);
            await HoldAsync(scene, Hint(Field(scene, "Criteria")), 1200);
        });

        await scene.StepAsync("def-4", async () =>
        {
            var type = Field(scene, "AchievementType");
            await GoToAsync(scene, type);
            await ShowListAsync(type, 12);
            await scene.PauseAsync(500);

            foreach (var option in new[] { "Certificate", "Certification", "Course", "Micro-credential", "License", "Membership", "Badge" })
            {
                await scene.MoveToAsync(OptionOf(type, option));
                await scene.PauseAsync(350);
            }

            await HideListAsync(type);
            await scene.TypeAsync(Field(scene, "Tags"), "safety, warehouse", 40);
            await HoldAsync(scene, Hint(Field(scene, "Tags")), 1200);
        });

        await scene.StepAsync("def-5", async () =>
        {
            await scene.TypeAsync(Field(scene, "ValidityMonths"), "24", 80);
            await HoldAsync(scene, Hint(Field(scene, "ValidityMonths")), 3500);
        });
    }

    private static async Task RulesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin");
        await PrepareDefinitionAsync(scene, rule: false, alignment: false);
        await scene.StartCaptureAsync();
        await scene.Page.Mouse.MoveAsync(900, 500);

        var first = RuleSelect(scene, 0);

        await scene.StepAsync("rule-1", async () =>
        {
            await GoToAsync(scene, scene.Page.Locator("legend, .card-header").Filter(new() { HasTextString = "Award rules" }).First);
            await GoToAsync(scene, first);
            await scene.PauseAsync(400);
            await ShowListAsync(first, 13);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rule-2", async () =>
        {
            foreach (var option in new[] { "Data Privacy Essentials", "Forklift Operation", "Workplace Safety Basics", "Safety Basics Quiz", "Warehouse Onboarding", "Certified Forklift Operator" })
            {
                await first.EvaluateAsync("(e, l) => { for (const o of e.options) { if (o.text.trim() === l) { e.value = o.value; } } }", option);
                await scene.PauseAsync(1250);
            }
        });

        await scene.StepAsync("rule-3", async () =>
        {
            await scene.ClickAsync(OptionOf(first, "Workplace Safety Basics"), pauseAfter: 300);
            await HideListAsync(first);
            await scene.PauseAsync(700);
            await HoldAsync(scene, RuleSelect(scene, 1), 1500);
            await HoldAsync(scene, Hint(RuleSelect(scene, 1)), 2000);
        });

        await scene.StepAsync("rule-4", async () =>
        {
            await HoldAsync(scene, Hint(RuleSelect(scene, 1)), 6000);
        });
    }

    private static async Task AlignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, DefinitionsHref);
        await PrepareDefinitionAsync(scene, rule: true, alignment: false);
        await scene.StartCaptureAsync();
        await scene.Page.Mouse.MoveAsync(900, 500);

        await scene.StepAsync("align-1", async () =>
        {
            var skill = Field(scene, "SkillId");
            var certification = Field(scene, "CertificationId");
            await GoToAsync(scene, scene.Page.Locator("legend, .card-header").Filter(new() { HasTextString = "Alignments" }).First);
            await scene.SelectAsync(skill, "Workplace Safety", 500);
            await HoldAsync(scene, Hint(skill), 1500);
            await GoToAsync(scene, certification);
            await ShowListAsync(certification, 2);
            await scene.PauseAsync(1200);
            await HideListAsync(certification);
            await HoldAsync(scene, Hint(certification), 1500);
        });

        await scene.StepAsync("align-2", async () =>
        {
            await GoToAsync(scene, Alignment(scene, "TargetName"));
            await scene.ClickAsync(Alignment(scene, "TargetName"), pauseAfter: 100);

            var values = new[] { ("Follow workplace safety procedures", 22), ("https://example.com/frameworks/safety/ws-1", 12), ("Contoso Safety Framework", 22), ("WS-1", 50), ("ceasn:Competency", 30) };

            for (var i = 0; i < values.Length; i++)
            {
                await scene.Page.Keyboard.TypeAsync(values[i].Item1, new() { Delay = values[i].Item2 });

                if (i < values.Length - 1)
                {
                    await scene.Page.Keyboard.PressAsync("Tab");
                }
            }

            await scene.PauseAsync(200);
            await HoldAsync(scene, Hint(Alignment(scene, "TargetType")), 1200);
        });

        await scene.StepAsync("align-3", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Publish"));
            await scene.PauseAsync(1500);
            await GoAsync(scene, Link(scene, DefinitionsHref));
            await HoldAsync(scene, RowOf(Text(scene, "Safety Basics Badge")), 1200);
        });
    }

    private static async Task FirstAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // Warm the learner pages as Jamie, then come back as the administrator.
        await SignInQuietlyAsync(scene, "jamie.chen");
        await WarmAsync(scene, $"/learning/courses/{CourseId}/play/{SafetyPolicyId}", "/notifications");
        await SignInQuietlyAsync(scene, UserName);
        await WarmAsync(scene, AwardsHref);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("first-1", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, "jamie.chen");
                await scene.Page.GotoAsync($"{scene.BaseUrl}/learning/courses/{CourseId}/play/{SafetyPolicyId}", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 200);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("#learning-confirm"), pauseAfter: 600);
            await ClickAndWaitAsync(scene, Btn(scene, "Confirm"), 1500);
            await scene.PauseAsync(800);
            await HoldAsync(scene, Text(scene, "Your credential"), 3000);
        });

        await scene.StepAsync("first-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a.nav-link.dropdown-toggle").First, pauseAfter: 600);
            var note = scene.Page.Locator("a.notification-link").Filter(new() { HasTextString = "You earned the Safety Basics Badge credential" }).First;
            await scene.OffCameraAsync(async () => await note.WaitForAsync(new() { Timeout = 60000 }), 300);
            await HoldAsync(scene, note.Locator("xpath=ancestor::*[contains(@class,'dropdown-item') or self::li][1]"), 4500);
        });

        await scene.StepAsync("first-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInQuietlyAsync(scene, UserName);
                await scene.Page.GotoAsync(scene.BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await OpenQuietlyAsync(scene, "Learning");
            }, 200);
            await GoAsync(scene, Link(scene, AwardsHref));
            await scene.PauseAsync(800);
            await HoldAsync(scene, RowOf(Text(scene, "Safety Basics Badge")), 5000);
        });
    }
}
