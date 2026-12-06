using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Timeline video, one method per "clip" of storyboard.json. They start from the Contoso site
/// described in README.md and run in order: 03-note and 04-files add entries to the notes of Fabrikam Dental,
/// 05-mention is told to Priya, 06-redact redacts the entry with the card number, 08-data only looks.
/// admin signs in; 05-mention switches to priya off camera and back.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-note", NoteAsync),
        ("04-files", FilesAsync),
        ("05-mention", MentionAsync),
        ("06-redact", RedactAsync),
        ("08-data", DataAsync),
    ];

    private const string Assets = "C:/cavideo/r4/L6/assets/";

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").Last);
    }

    private static ILocator Card(Scene scene) => scene.Page.Locator(".crestapps-timeline").First;

    private static ILocator Entry(Scene scene, string text)
        => scene.Page.Locator("li.timeline-entry").Filter(new() { HasTextString = text }).First;

    private static Task ConfirmAsync(Scene scene)
        => scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes)\s*$") }).First);

    // Opens the notes of Fabrikam Dental without the camera.
    private static async Task OpenAccountAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/Contents/ContentItems/Account");
        await scene.Page.Locator("a[href*='/Display']").Filter(new() { HasTextString = "Fabrikam Dental", Visible = true }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(600);
    }

    // Signs in as another user without the camera.
    private static async Task SignInAsync(Scene scene, string userName)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(userName);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // ----- 03-note -----

    private static async Task NoteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("note-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Menu(scene, "/Admin/Contents/ContentItems/Account"));
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Display']").Filter(new() { HasTextString = "Fabrikam Dental", Visible = true }).First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene).Locator(".card-header .badge"), null, 1500);
            await ShowAsync(scene, Card(scene).Locator("textarea"), null, 1500);
            await ShowAsync(scene, Card(scene).Locator(".file-drop-zone"), null, 1500);
            await ShowAsync(scene, Card(scene).GetByRole(AriaRole.Button, new() { Name = "Add note" }), null, 1500);
            await ShowAsync(scene, Card(scene).Locator("ul.list-unstyled"), null, 2400);
        });

        await scene.StepAsync("note-2", async () =>
        {
            await scene.TypeAsync(Card(scene).Locator("textarea"), "Spoke with Jamie Chen: they want a quote for a second site in Reno.", delay: 35);
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(Card(scene).GetByRole(AriaRole.Button, new() { Name = "Add note" }));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Entry(scene, "second site in Reno"), null, 2200);
        });

        await scene.StepAsync("note-3", async () =>
        {
            var entry = Entry(scene, "second site in Reno");
            await ShowAsync(scene, entry.Locator("div.small").First, null, 2400);
            await ShowAsync(scene, entry.Locator(".badge"), null, 3200);
            await scene.PauseAsync(800);
        });
    }

    // ----- 04-files -----

    private static async Task FilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenAccountAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await ShowAsync(scene, Card(scene).Locator(".file-drop-zone"), null, 2200);
            var chooser = await scene.Page.RunAndWaitForFileChooserAsync(async () => await scene.ClickAsync(Card(scene).Locator(".file-drop-browse"), pauseAfter: 600));
            await chooser.SetFilesAsync([Assets + "site-visit-report.pdf", Assets + "reception-floor-plan.png"]);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Card(scene).Locator(".file-drop"), null, 2400);
        });

        await scene.StepAsync("file-2", async () =>
        {
            await scene.TypeAsync(Card(scene).Locator("textarea"), "Report and floor plan from the site visit.", delay: 35);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(Card(scene).GetByRole(AriaRole.Button, new() { Name = "Add note" }));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Entry(scene, "Report and floor plan"), null, 2800);
        });

        await scene.StepAsync("file-3", async () =>
        {
            var main = scene.Page;
            var link = Entry(scene, "Report and floor plan").Locator("a").Filter(new() { HasTextString = "reception-floor-plan.png" });
            var opened = await scene.Context.RunAndWaitForPageAsync(async () => await scene.ClickAsync(link, pauseAfter: 400));
            await scene.SwitchToAsync(opened);

            for (var i = 0; i < 7; i++)
            {
                await scene.NudgeAsync();
                await scene.PauseAsync(400);
            }

            await scene.SwitchToAsync(main);
            await opened.CloseAsync();
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("file-4", async () =>
        {
            await ShowAsync(scene, Card(scene).Locator(".file-drop-zone"), null, 2600);
            await scene.PauseAsync(1200);
        });
    }

    // ----- 05-mention -----

    private static async Task MentionAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenAccountAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("men-1", async () =>
        {
            await scene.TypeAsync(Card(scene).Locator("textarea"), "@priya can you prepare the quote for the Reno site?", delay: 40);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Card(scene).GetByRole(AriaRole.Button, new() { Name = "Add note" }));
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Entry(scene, "@priya"), null, 2400);
        });

        await scene.StepAsync("men-2", async () =>
        {
            await scene.OffCameraAsync(() => SignInAsync(scene, "priya"));
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("i.fa-bell").First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator("a.notification-link").First, null, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.notification-link").First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Entry(scene, "@priya"), null, 2600);
        });

        await scene.StepAsync("men-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, Scenes.UserName);
                await scene.Page.GotoAsync(BaseUrl + "/Admin/Users/Index", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("li, tr").Filter(new() { HasTextString = "priya" }).Locator("a[href*='/Users/Edit/']").Filter(new() { HasTextString = "Edit" }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            var mentions = scene.Page.Locator("tr").Filter(new() { HasTextString = "When someone mentions you with @" }).First;
            await ScrollToAsync(scene, mentions, 260);
            await scene.PauseAsync(700);
            await ShowAsync(scene, mentions, null, 3200);
        });
    }

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // ----- 06-redact -----

    private static async Task RedactAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenAccountAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("red-1", async () =>
        {
            var entry = Entry(scene, "card number");
            await ShowAsync(scene, entry, null, 2200);
            await scene.ClickAsync(entry.GetByRole(AriaRole.Button, new() { Name = "Redact" }), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 3200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Entry(scene, "was redacted"), null, 2800);
        });

        await scene.StepAsync("red-2", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Roles/Edit/Editor']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(700);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "redact");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("table tr").Filter(new() { HasTextString = "Redact timeline entries" }).First, null, 3000);
        });
    }

    // ----- 08-data -----

    private static async Task DataAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("data-1", async () =>
        {
            await MenuPathAsync(scene, ["Reports"], "/Admin/reports/designs");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/reports/builder/create']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add data set" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Timeline\s*1\s*$") }).First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".modal.show").GetByText("One row per comment").First, null, 3000);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Add\s*$") }).First, pauseAfter: 1800);

            foreach (var field in new[] { "Written", "Author name", "Kind", "Internal", "Attachments", "Redacted" })
            {
                await scene.ClickAsync(scene.Page.Locator($"button[aria-label='Add to columns: {field}']").First, pauseAfter: 500);
            }

            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Refresh" }).First, pauseAfter: 3500);
            await ShowAsync(scene, scene.Page.GetByText("result rows").First, null, 1500);
            await scene.ClickAsync(scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".table-responsive").First, null, 3600);
        });

        await scene.StepAsync("data-2", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Notes to staging" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box").First, "timeline");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".modal.show a[href*='TimelineEntriesDeploymentStep']").Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), null, 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show a[href*='TimelineEntriesDeploymentStep']").First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("The kinds of records whose timelines are exported").First, null, 2600);
            await scene.TypeAsync(scene.Page.GetByLabel("Record kinds"), "ContentItem");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(1800);
        });
    }
}
