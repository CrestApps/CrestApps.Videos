using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Credential Awards, My Credentials and Verification video, one method per "clip" of storyboard.json. The site is seeded outside the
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
        ("03-list", ListAsync),
        ("04-hand", HandAsync),
        ("05-revoke", RevokeAsync),
        ("06-mine", MineAsync),
        ("07-verify", VerifyAsync),
        ("09-automate", AutomateAsync),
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


    // ----- Helpers of this video -----

    // Hides the card that prints the credential's text (never on screen), after the page loads.
    private static Task HideIssuedCardAsync(Scene scene)
        => scene.Page.EvaluateAsync("() => { for (const h of document.querySelectorAll('main .card-header')) { if (h.textContent.trim() === 'Credential as issued') { h.closest('.card').style.display = 'none'; } } }");

    // The row of the awards list that holds a text (a user name), found from the text up to the row that has a View link.
    private static ILocator AwardRow(Scene scene, string text)
        => scene.Page.Locator("main").GetByText(text).First.Locator("xpath=ancestor::*[.//a[normalize-space(.)='View']][1]");

    private static ILocator Detail(Scene scene, string term)
        => scene.Page.Locator("main dt").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(term) + "\\s*$") }).First.Locator("xpath=following-sibling::dd[1]");

    private static async Task HoldDetailAsync(Scene scene, string term, int ms = 1000)
        => await HoldAsync(scene, Detail(scene, term), ms);

    private static ILocator Picker(Scene scene, string title) => scene.Page.Locator($"button[title='{title}']").First;

    private static async Task ChoosePersonAsync(Scene scene, string query, string name, int delay = 40)
    {
        await scene.ClickAsync(scene.Page.Locator("button", new() { HasTextString = "Choose a person" }).First, pauseAfter: 300);
        await scene.TypeAsync(scene.Page.Locator("input[type=search], input[placeholder*='earch']").Locator("visible=true").First, query, delay);
        var result = scene.Page.Locator("span.text", new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.ClickAsync(result, pauseAfter: 300);
    }

    // The same, off camera (the second attempt of hand-3).
    private static async Task AwardQuietlyAsync(Scene scene, string credential, string query, string name, string reason)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/learning/credential-awards/new", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#DefinitionId").SelectOptionAsync(new SelectOptionValue { Label = credential });
        await scene.Page.Locator("button", new() { HasTextString = "Choose a person" }).First.ClickAsync();
        await scene.Page.Locator("input[type=search], input[placeholder*='earch']").Locator("visible=true").First.FillAsync(query);
        var result = scene.Page.Locator("span.text", new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await result.ClickAsync();
        await scene.Page.Locator("#Reason").FillAsync(reason);
        await scene.Page.GetByRole(AriaRole.Button, new() { Name = "Award" }).ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // The address of the verification page of a person's award, read from the admin (signed in as the administrator).
    private static async Task<string> VerifyLinkAsync(Scene scene, string userName)
    {
        await scene.Page.GotoAsync(scene.BaseUrl + AwardsHref, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await AwardRow(scene, userName).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return (await Detail(scene, "Verification page").InnerTextAsync()).Trim();
    }

    // ----- Clips -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, AwardsHref);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        var search = scene.Page.Locator("input[placeholder^='Search by the recipient']");

        await scene.StepAsync("list-1", async () =>
        {
            await OpenAsync(scene, "Learning");
            await GoAsync(scene, Link(scene, AwardsHref));
            await HoldAsync(scene, AwardRow(scene, "jamie.chen"), 3000);
            await HoldAsync(scene, AwardRow(scene, "daniel.okafor"), 2600);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.TypeAsync(search, "jamie.chen", 30);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(500);
            await GoAsync(scene, Btn(scene, "Clear"));
            await HoldAsync(scene, scene.Page.Locator("input[name='Options.From']"), 500);
            await HoldAsync(scene, scene.Page.Locator("input[name='Options.To']"), 500);
            await HoldAsync(scene, Btn(scene, "Filter"), 500);
            await scene.ClickAsync(Picker(scene, "Any credential"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Safety Basics Badge" }).First, pauseAfter: 200);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(600);
            await scene.ClickAsync(Picker(scene, "Any status"), pauseAfter: 1100);
            await scene.Page.Keyboard.PressAsync("Escape");
            await GoAsync(scene, Btn(scene, "Clear"));
        });

        await scene.StepAsync("list-3", async () =>
        {
            await GoAsync(scene, AwardRow(scene, "jamie.chen").Locator("a").Filter(new() { HasTextString = "View" }).First);
            await HideIssuedCardAsync(scene);

            foreach (var term in new[] { "Recipient", "Issued", "Valid until", "Awarded by", "Status list", "Check", "Verification page" })
            {
                await HoldDetailAsync(scene, term, 950);
            }
        });
    }

    private static async Task HandAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/learning/credential-awards/new", AwardsHref);
        await scene.OpenAsync(AwardsHref);
        await OpenQuietlyAsync(scene, "Learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("hand-1", async () =>
        {
            await GoAsync(scene, Btn(scene, "Award a Credential"));
            await scene.SelectAsync(scene.Page.Locator("#DefinitionId"), "Forklift Operator Certificate", 500);
            await ChoosePersonAsync(scene, "marcus", "Marcus Hill");
        });

        await scene.StepAsync("hand-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "The credential names the person"), 3000);
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Passed the practical test on site.", 25);
            await HoldAsync(scene, Text(scene, "Kept with the award for staff"), 2500);
        });

        await scene.StepAsync("hand-3", async () =>
        {
            await SubmitAsync(scene, Btn(scene, "Award"));
            await HideIssuedCardAsync(scene);
            await HoldAsync(scene, Text(scene, "The credential was awarded."), 1200);
            await HoldDetailAsync(scene, "Reason", 1000);
            await scene.OffCameraAsync(async () => await AwardQuietlyAsync(scene, "Forklift Operator Certificate", "marcus", "Marcus Hill", "Passed the practical test on site."), 200);
            await HideIssuedCardAsync(scene);
            await HoldAsync(scene, Text(scene, "The person already holds a valid award"), 2200);
        });
    }

    private static async Task RevokeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, AwardsHref);
        await scene.OpenAsync(AwardsHref);
        await OpenQuietlyAsync(scene, "Learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            var row = AwardRow(scene, "daniel.okafor");
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 500);
            await GoAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex("^\\s*Revoke\\s*$") }).First);
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "Awarded to the wrong person.", 25);
            await HoldAsync(scene, Text(scene, "Kept with the award for staff. The verification page"), 2000);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "A revocation cannot be undone."), 3500);
            await SubmitAsync(scene, Btn(scene, "Revoke"));
            await HideIssuedCardAsync(scene);
            await HoldAsync(scene, Text(scene, "The credential was revoked."), 1800);
            await HoldDetailAsync(scene, "Check", 1500);
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await HoldDetailAsync(scene, "Revoked", 2500);
            await HoldDetailAsync(scene, "Why", 2500);
        });
    }

    private static async Task MineAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await SignInQuietlyAsync(scene, "jamie.chen");
        await WarmAsync(scene, "/learning/credentials");
        await scene.OpenAsync("/learning");
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a.nav-link.dropdown-toggle").Filter(new() { HasTextString = "Jamie Chen" }).First, pauseAfter: 500);
            await GoAsync(scene, scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "My Credentials" }).First);
            await HoldAsync(scene, scene.Page.Locator("main p.text-muted").First, 1800);
            await HoldAsync(scene, scene.Page.Locator("main .card").First, 3200);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Download (JSON)"), 1800);
            await HoldAsync(scene, Btn(scene, "Download Signed (JWT)"), 1800);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            await HoldAsync(scene, Btn(scene, "Verification Page"), 1800);
            await scene.ClickAsync(scene.Page.Locator("main input.form-control").First, pauseAfter: 300);
            await scene.Page.Locator("main input.form-control").First.EvaluateAsync("e => e.select()");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mine-4", async () =>
        {
            await HoldAsync(scene, Text(scene, "Your name does not show on the verification page."), 2000);
            await ClickAndWaitAsync(scene, Btn(scene, "Show My Name"), 800);
            await HoldAsync(scene, Text(scene, "Your name shows on the verification page."), 1800);
        });
    }

    private static async Task VerifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The two addresses are read as the administrator; the capture then runs signed out.
        var jamie = await VerifyLinkAsync(scene, "jamie.chen");
        var daniel = await VerifyLinkAsync(scene, "daniel.okafor");
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(daniel, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.GotoAsync(jamie, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.OpenAsync(new Uri(jamie).PathAndQuery);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.Locator("main .card").First, 4000);
            await HoldAsync(scene, Text(scene, "The signature checks out"), 2500);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            foreach (var term in new[] { "Achievement", "Earned by", "Holder", "Issued by", "Issued on", "Valid until" })
            {
                await HoldAsync(scene, scene.Page.Locator("main dt").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(term) + "\\s*$") }).First.Locator("xpath=following-sibling::dd[1]"), 1500);
            }
        });

        await scene.StepAsync("ver-3", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(daniel, new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await HoldAsync(scene, scene.Page.Locator("main .card").First, 3000);
            await HoldAsync(scene, Btn(scene, "Credential (JSON-LD)"), 900);
            await HoldAsync(scene, Btn(scene, "Signed Credential (JWT)"), 900);
            await HoldAsync(scene, Btn(scene, "Issuer Keys"), 900);
            await HoldAsync(scene, Text(scene, "This page checked the credential"), 2000);
        });
    }

    private static ILocator Card2(Scene scene, string title) => scene.Page.Locator("button.wfd-toolbox-card").Filter(new() { HasTextString = title }).First;

    private static async Task AutomateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/DeploymentPlan/Display/44", "/Admin/reports/builder/create");
        await scene.OpenAsync("/Admin/Workflows/Types/Edit/43");
        await scene.Page.WaitForTimeoutAsync(1500);
        var learning = scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex("^[ ]*Learning[ ]*[0-9]+[ ]*$") }).First;
        await learning.ClickAsync();
        await scene.Page.WaitForTimeoutAsync(500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            await scene.ClickAsync(Card2(scene, "Credential Awarded"), pauseAfter: 400);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='CredentialAwardedEvent_DefinitionIds']"), pauseAfter: 300);
            await scene.Page.Keyboard.TypeAsync("Safety", new() { Delay = 30 });
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(150);
            await scene.Page.Keyboard.PressAsync("Escape");
            await HoldAsync(scene, Hint(scene.Page.Locator("#CredentialAwardedEvent_DefinitionIds")), 400);
            await ClickAndWaitAsync(scene, Btn(scene, "Apply"), 200);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            await scene.ClickAsync(Card2(scene, "Award Credential"), pauseAfter: 500);
            await HoldAsync(scene, scene.Page.Locator("#AwardCredentialTask_DefinitionId"), 600);
            await HoldAsync(scene, scene.Page.Locator("#AwardCredentialTask_UserId"), 600);
            var source = scene.Page.Locator("#AwardCredentialTask_SourceId");
            await HoldAsync(scene, source, 600);
            await HoldAsync(scene, Hint(source), 1400);
            await ClickAndWaitAsync(scene, Btn(scene, "Apply"), 300);
            await HoldAsync(scene, scene.Page.Locator(".wfd-node.is-task").First, 1800);
        });

        await scene.StepAsync("auto-3", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/DeploymentPlan/Display/44", new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator("input[placeholder='Filter']"), "credential", 20);
            await HoldAsync(scene, scene.Page.Locator("h4.card-title").Filter(new() { HasTextString = "Credential awards" }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), 400);
            await GoAsync(scene, scene.Page.Locator("a.btn[href*='LearningCredentialAwardsDeploymentStep']").First);
            await HoldAsync(scene, Text(scene, "Learner records hold personal data"), 1500);
            await SubmitAsync(scene, Btn(scene, "Create"));
            await HoldAsync(scene, Text(scene, "Credential awards (learner records)"), 700);
        });

        await scene.StepAsync("auto-4", async () =>
        {
            await scene.OffCameraAsync(async () => await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/reports/builder/create", new() { WaitUntil = WaitUntilState.NetworkIdle }), 200);
            await scene.Page.WaitForTimeoutAsync(1500);
            await scene.ClickAsync(Btn(scene, "Add data set"), pauseAfter: 300);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^[ ]*Digital credentials") }).First, pauseAfter: 200);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Credential awards" }).First;
            await HoldAsync(scene, card, 350);
            await scene.ClickAsync(card.Locator("button").Filter(new() { HasTextString = "Add" }).First, pauseAfter: 100);
            await scene.OffCameraAsync(async () => await Text(scene, "Revoked on").WaitForAsync(new() { Timeout = 20000 }), 300);
            try { await HoldAsync(scene, Text(scene, "Awarded by rule"), 600); } catch (PlaywrightException) { await scene.PauseAsync(600); }
        });
    }
}
