using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Ticket Approvals video, one method per "clip" of storyboard.json. They start from the Contoso help
/// desk with the seed described in README.md and run in order. admin and priya are the two people who sign in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-setup", SetupAsync),
        ("04-wait", WaitAsync),
        ("05-approve", ApproveAsync),
        ("06-refuse", RefuseAsync),
    ];

    private const string Laptop = "Laptop for a new colleague";
    private const string Monitor = "Second monitor";
    private const string Finance = "Access to the finance system";

    // The pages of the requests opened off the camera, so that a clip can go to them directly.
    private static readonly Dictionary<string, string> s_tickets = [];

    private static string State(string user) => Path.Combine(Root, $"state-{user}.json");

    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync("priya");
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new() { Path = State("priya") });
        await context.CloseAsync();
    }

    // Signs the scene's browser in as another user, between two steps (the cut is invisible).
    private static async Task SwitchUserAsync(Scene scene, string statePath)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
        var cookies = new List<Cookie>();

        foreach (var c in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = c.GetProperty("name").GetString(),
                Value = c.GetProperty("value").GetString(),
                Domain = c.GetProperty("domain").GetString(),
                Path = c.GetProperty("path").GetString(),
                HttpOnly = c.GetProperty("httpOnly").GetBoolean(),
                Secure = c.GetProperty("secure").GetBoolean(),
            });
        }

        await scene.Context.ClearCookiesAsync();
        await scene.Context.AddCookiesAsync(cookies);
    }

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

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    private static ILocator RowOf(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item, tr");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.Last;
    }

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text).First;

    private static ILocator SaveBtn(Scene scene) => scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = new Regex(@"^\s*Save\s*$") }).Last;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("h1,h2,h3,h4,h5,h6,.card-header,legend").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\s*$") }) }).Last;

    private static ILocator CardButton(Scene scene, string card, string name)
        => CardOf(scene, card).Locator("button, a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$", RegexOptions.IgnoreCase) }).First;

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

    // The row's Open button: the subject wraps onto two lines, so the click goes on the button.
    private static async Task OpenTicketAsync(Scene scene, string title)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"xpath=//main//a[contains(normalize-space(.), '{title}')]/ancestor::*[.//a[contains(@class,'btn')]][1]//a[contains(@class,'btn')]").First);
        await scene.PauseAsync(900);
    }

    // The picker with a live search (bootstrap-select): open it, type, pick an option.
    private static async Task PickAsync(Scene scene, string buttonId, string search, string option)
    {
        await scene.ClickAsync(scene.Page.Locator($"button[data-id='{buttonId}']"), pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 110);
        await scene.PauseAsync(1600);
        await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = option }).First, pauseAfter: 800);
    }

    // The form of a new IT request, filled on the camera.
    private static async Task FillRequestAsync(Scene scene, string subject, string message)
    {
        await PickAsync(scene, "party-picker-Requester", "Marcus", "marcus (marcus");
        await scene.SelectAsync(scene.Page.Locator("main select:visible").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Hardware" }) }).First, "Hardware", pauseAfter: 700);
        await scene.SelectAsync(scene.Page.Locator("main select:visible").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Laptop" }) }).First, "Laptop", pauseAfter: 700);
        await scene.SelectAsync(scene.Page.Locator("#DeskId"), "IT", pauseAfter: 600);
        await scene.TypeAsync(scene.Page.Locator("#TitlePart_Title"), subject, delay: 55);
        await scene.TypeAsync(scene.Page.Locator("#ITRequest_LaptopModel_Text"), "14-inch laptop", delay: 55);
        await scene.TypeAsync(scene.Page.Locator("#Body"), message, delay: 30);
        await scene.PauseAsync(900);
    }

    // The same request, opened off the camera. Remembers the page of the new ticket.
    private static async Task OpenRequestOffCameraAsync(Scene scene, string subject, string message)
    {
        var page = scene.Page;
        await page.GotoAsync(BaseUrl + "/Admin/tickets/new/ITRequest");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("button[data-id='party-picker-Requester']").ClickAsync();
        await page.Locator(".dropdown-menu.show .bs-searchbox input").First.FillAsync("Marcus");
        await page.WaitForTimeoutAsync(1600);
        await page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "marcus (marcus" }).First.ClickAsync();
        await page.Locator("main select:visible").Filter(new() { Has = page.Locator("option", new() { HasTextString = "Hardware" }) }).First.SelectOptionAsync(new SelectOptionValue { Label = "Hardware" });
        await page.WaitForTimeoutAsync(500);
        await page.Locator("main select:visible").Filter(new() { Has = page.Locator("option", new() { HasTextString = "Laptop" }) }).First.SelectOptionAsync(new SelectOptionValue { Label = "Laptop" });
        await page.Locator("#DeskId").SelectOptionAsync(new SelectOptionValue { Label = "IT" });
        await page.Locator("#TitlePart_Title").FillAsync(subject);
        await page.Locator("#ITRequest_LaptopModel_Text").FillAsync("n/a");
        await page.Locator("#Body").FillAsync(message);
        await page.GetByRole(AriaRole.Button, new() { Name = "Create", Exact = true }).ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/Admin/ticket/", StringComparison.OrdinalIgnoreCase));
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        s_tickets[subject] = page.Url;
    }

    private static ILocator Bell(Scene scene) => scene.Page.Locator(".notification-navbar-container > button[aria-label='Notifications']").First;

    private static ILocator Notification(Scene scene, string subject)
        => scene.Page.Locator(".notification-navbar-container .dropdown-menu a").Filter(new() { HasTextString = subject }).First;

    // ----- 03-setup -----

    private static async Task SetupAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("setup-1", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets/statuses");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(RowOf(scene, "Waiting for approval"), "The status a waiting ticket takes");
            await scene.PauseAsync(3600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("setup-2", async () =>
        {
            await MenuPathAsync(scene, ["Design", "Content Definition"], "/Admin/ContentTypes/List");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/ContentTypes/Edit/ITRequest']").Filter(new() { HasTextRegex = new Regex(@"^\s*Edit\s*$") }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/ContentParts/TicketPart/Edit']").First);
            await scene.PauseAsync(1000);
            await ScrollToAsync(scene, CardOf(scene, "Approval"), 120);
            await ShowAsync(scene, Hint(scene, "A new ticket of this type waits for these steps"), "The rule: steps one after the other", 4800);
        });

        const string prefix = "ITRequest_TicketPart_TicketApprovalSettingsDisplayDriver_";

        await scene.StepAsync("setup-3", async () =>
        {
            await scene.SelectAsync(scene.Page.Locator("#" + prefix + "WaitingStatusId"), "Waiting for approval", pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#" + prefix + "Steps_0__Name"), "Manager", delay: 90);
            await scene.ClickAsync(scene.Page.Locator("#" + prefix + "Steps_0__RequesterManager"), pauseAfter: 700);
            await ShowAsync(scene, Hint(scene, "From the requester's staff record"), "The manager on the requester's staff record", 3600);
        });

        await scene.StepAsync("setup-4", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#" + prefix + "Steps_1__Name"), "Finance", delay: 90);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='user-picker-ITRequest-TicketPart-TicketApprovalSettingsDisplayDriver-Steps-1--ApproverIds']"), pauseAfter: 800);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, "admin", delay: 110);
            await scene.PauseAsync(1600);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "admin" }).First, pauseAfter: 800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(SaveBtn(scene));
            await scene.PauseAsync(2600);
        });
    }

    // ----- 04-wait -----

    private static async Task WaitAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wait-1", async () =>
        {
            await MenuPathAsync(scene, ["Service Desk"], "/Admin/tickets");
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "New Ticket" }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "IT request" }).First);
            await scene.PauseAsync(900);
            await FillRequestAsync(scene, Laptop, "Dana starts on the 1st and needs a 14-inch laptop.");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create", Exact = true }));
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("wait-2", async () =>
        {
            await scene.HighlightAsync(CardOf(scene, "Approval"), "Manager waits, Finance comes later");
            await scene.PauseAsync(4200);
            await scene.ClearHighlightsAsync();
            var history = scene.Page.GetByText("Waiting for approval: Manager.").First;
            await ScrollToAsync(scene, history, 240);
            await scene.HighlightAsync(history, "The history says who is asked");
            await scene.PauseAsync(3400);
            await scene.ClearHighlightsAsync();
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("wait-3", async () =>
        {
            await scene.TypeAsync(scene.Page.GetByPlaceholder("Write a reply or a note").First, "Ordering now.", delay: 70);
            await scene.SelectAsync(scene.Page.Locator("select").Filter(new() { Has = scene.Page.Locator("option", new() { HasTextString = "Keep it as it is" }) }).First, "Open", pauseAfter: 900);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Send", Exact = true }).First, pauseAfter: 2200);
            await scene.PauseAsync(2800);
        });
    }

    // ----- 05-approve -----

    private static async Task ApproveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("appr-1", async () =>
        {
            await SwitchUserAsync(scene, State("priya"));
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Bell(scene), pauseAfter: 1200);
            await ShowAsync(scene, Notification(scene, Laptop), "A request waits for your approval", 3600);
        });

        await scene.StepAsync("appr-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Notification(scene, Laptop));
            await scene.PauseAsync(1200);
            await scene.PauseAsync(4000);
        });

        await scene.StepAsync("appr-3", async () =>
        {
            await scene.TypeAsync(scene.Page.GetByLabel("Comment").First, "Agreed, Dana joins my team.", delay: 55);
            await ShowAsync(scene, Hint(scene, "Needed to refuse"), "A comment is optional for a yes", 3000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Approve", Exact = true }).First);
            await scene.PauseAsync(3600);
        });

        await scene.StepAsync("appr-4", async () =>
        {
            await SwitchUserAsync(scene, StatePath);
            await scene.NavigateAsync("/Admin/tickets");
            await scene.PauseAsync(1000);
            await OpenTicketAsync(scene, Laptop);
            await scene.ClickAndWaitForNavigationAsync(CardButton(scene, "Approval", "Approve"));
            await scene.PauseAsync(1400);
            var history = scene.Page.GetByText("The request can go ahead.").First;
            await ScrollToAsync(scene, history, 240);
            await scene.HighlightAsync(history, "The history keeps every decision");
            await scene.PauseAsync(3600);
            await scene.ClearHighlightsAsync();
        });
    }

    // ----- 06-refuse -----

    private static async Task RefuseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenRequestOffCameraAsync(scene, Monitor, "I would like a second monitor for my desk.");
        await OpenRequestOffCameraAsync(scene, Finance, "I need read access for the audit.");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ref-1", async () =>
        {
            await SwitchUserAsync(scene, State("priya"));
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Bell(scene), pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(Notification(scene, Monitor));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Refuse", Exact = true }).First, pauseAfter: 1000);
            await scene.PauseAsync(2000);
            await scene.TypeAsync(scene.Page.GetByLabel("Comment").First, "We have spare monitors in storage room B. Please take one of those.", delay: 35);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Refuse", Exact = true }).First);
            await scene.PauseAsync(3400);
        });

        await scene.StepAsync("ref-2", async () =>
        {
            await SwitchUserAsync(scene, StatePath);
            await scene.NavigateAsync(new Uri(s_tickets[Monitor]).AbsolutePath);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator("span.badge, .badge").Filter(new() { HasTextString = "Solved" }).First, "A refusal solves the ticket");
            await scene.PauseAsync(2600);
            await scene.ClearHighlightsAsync();
            var reply = scene.Page.GetByText("Your request wasn't approved:").First;
            await ScrollToAsync(scene, reply, 240);
            await scene.HighlightAsync(reply, "The requester reads the reason");
            await scene.PauseAsync(3800);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("ref-3", async () =>
        {
            await scene.NavigateAsync("/Admin/tickets");
            await scene.PauseAsync(900);
            await OpenTicketAsync(scene, Finance);
            await scene.ClickAsync(CardOf(scene, "Approval").Locator("summary").First, pauseAfter: 1200);
            await ScrollToAsync(scene, CardOf(scene, "Approval"), 120);
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("ref-4", async () =>
        {
            await scene.TypeAsync(scene.Page.GetByLabel("Why").First, "Priya is on leave; approved by phone.", delay: 45);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Cancel and Send It to Work" }).First);
            await scene.PauseAsync(1400);
            var history = scene.Page.GetByText("Approval canceled:").First;
            await ScrollToAsync(scene, history, 240);
            await scene.HighlightAsync(history, "The history keeps the reason");
            await scene.PauseAsync(3600);
            await scene.ClearHighlightsAsync();
        });
    }
}
