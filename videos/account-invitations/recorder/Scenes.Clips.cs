using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string EmailsDirectory = "C:/cavideo/r4/L4/sites/inv/App_Data/Sites/Default/Emails";

    // The signed-in states of the seed's users (outside the repository).
    private static string StateOf(string user) => $"C:/cavideo/r4/L4/state-{user}.json";

    private static Task<Scene> NewSceneAsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations, string user)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, user == null ? Path.Combine(Root, "no-sign-in.json") : StateOf(user), Path.GetDirectoryName(directory), durations);

    // Another person in the same browser window, for a cut: the sign-in of that person replaces the current one.
    private static async Task SwitchToAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();

        if (user == null)
        {
            return;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(StateOf(user)));
        var cookies = new List<Cookie>();

        foreach (var cookie in document.RootElement.GetProperty("cookies").EnumerateArray())
        {
            cookies.Add(new Cookie
            {
                Name = cookie.GetProperty("name").GetString(),
                Value = cookie.GetProperty("value").GetString(),
                Domain = cookie.GetProperty("domain").GetString(),
                Path = cookie.GetProperty("path").GetString(),
                HttpOnly = cookie.GetProperty("httpOnly").GetBoolean(),
                Secure = cookie.GetProperty("secure").GetBoolean(),
                SameSite = SameSiteAttribute.Lax,
            });
        }

        await scene.Context.AddCookiesAsync(cookies);
    }

    // The invitation link of the newest e-mail to an address, read from the pickup directory outside the capture.
    private static string InvitationLink(string address)
    {
        var mails = Directory.GetFiles(EmailsDirectory, "*.eml")
            .Select(File.ReadAllText)
            .Where(text => Regex.IsMatch(text, "^To: .*" + Regex.Escape(address), RegexOptions.Multiline | RegexOptions.IgnoreCase))
            .Select(text => (Date: DateTimeOffset.Parse(Regex.Match(text, "^Date: (.*)$", RegexOptions.Multiline).Groups[1].Value.Trim()), Text: text.Replace("=\r\n", string.Empty).Replace("=\n", string.Empty).Replace("=3D", "=")))
            .OrderBy(mail => mail.Date)
            .ToList();

        var link = System.Net.WebUtility.HtmlDecode(Regex.Match(mails.Last().Text, "href=\"([^\"]*/account/invitations/[^\"]+)\"").Groups[1].Value);
        return link[BaseUrl.Length..];
    }

    // Jamie invites an address, in a window that is not recorded.
    private static async Task InviteOffCameraAsync(IBrowser browser, string address)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StateOf("jamie"), ViewportSize = new() { Width = 1536, Height = 864 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/account/members", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.GetByLabel("E-mail").FillAsync(address);
        await page.RunAndWaitForNavigationAsync(() => page.GetByRole(AriaRole.Button, new() { Name = "Send the Invitation" }).ClickAsync());
    }

    private static ILocator Words(Scene scene, string text)
        => scene.Page.GetByText(text).First;

    private static ILocator Button(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextRegex = Exact(text) }).First;

    private static async Task ScrollToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(900);
    }

    // A select that is drawn by the browser, outside the page, does not show in the recording: it is opened as a list instead.
    private static async Task OpenAsListAsync(Scene scene, ILocator select, int size, int pause = 1800)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await scene.PauseAsync(500);
        await scene.HighlightAsync(select, padding: 3);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CloseListAsync(ILocator select)
        => await select.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");

    // ---- 03-members -------------------------------------------------------------------------------------------

    private static async Task MembersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/account");
        await scene.StartCaptureAsync();

        var rows = scene.Page.Locator(".list-group-item");

        await scene.StepAsync("mem-1", async () =>
        {
            await scene.PauseAsync(1500);
            var entry = scene.Page.Locator("a[href='/account/members']:visible").First;
            await ShowManyAsync(scene, 3500, entry);
            await scene.ClickAndWaitForNavigationAsync(entry);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("mem-2", async () =>
        {
            await ShowManyAsync(scene, 3000, Words(scene, "Fabrikam Supply"));
            await ShowManyAsync(scene, 3500, rows.Nth(0));
            await ShowManyAsync(scene, 3000, rows.Nth(0).Locator(".badge"));
            await ShowManyAsync(scene, 3000, rows.Nth(1));
        });

        await scene.StepAsync("mem-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchToAsync(scene, "avery");
                await scene.NavigateAsync("/account/members");
            });
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 5000, rows.First, rows.Nth(1));
            await scene.PauseAsync(2500);
        });
    }

    // ---- 04-invite --------------------------------------------------------------------------------------------

    private static async Task InviteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsAsync(browser, directory, durations, "jamie");
        await scene.OpenAsync("/account/members");
        await scene.StartCaptureAsync();

        var email = scene.Page.GetByLabel("E-mail");
        var role = scene.Page.GetByLabel("Role");
        var message = scene.Page.GetByLabel("Message");

        await scene.StepAsync("inv-1", async () =>
        {
            await scene.PauseAsync(1200);
            await ScrollToAsync(scene, Words(scene, "Invite a Person"));
            await SetAsync(scene, email, "priya.patel@example.com");
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            await OpenAsListAsync(scene, role, 2, 5500);
            await CloseListAsync(role);
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await SetAsync(scene, message, "Welcome to the purchasing team. Jamie");
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("inv-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Send the Invitation"));
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 3000, Words(scene, "priya.patel@example.com is invited"));
        });

        await scene.StepAsync("inv-5", async () =>
        {
            var waiting = Words(scene, "Waiting Invitations");
            await ScrollToAsync(scene, waiting);
            await ShowManyAsync(scene, 3000, waiting);
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "priya.patel@example.com" }).Last);
            await ShowManyAsync(scene, 3500, Button(scene, "Take Back"));
        });
    }

    // ---- 06-accept --------------------------------------------------------------------------------------------

    private static async Task AcceptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsAsync(browser, directory, durations, null);
        await scene.OpenAsync(InvitationLink("priya.patel@example.com"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, Words(scene, "You are invited to join Fabrikam Supply"));
            await ShowManyAsync(scene, 3500, Words(scene, "Welcome to the purchasing team"));
            await ShowManyAsync(scene, 5000, Words(scene, "The invitation was sent to priya.patel@example.com"));
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await ShowManyAsync(scene, 3500, Button(scene, "Sign In to Accept"));
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Sign In to Accept"));
            await scene.PauseAsync(1000);
            await SetAsync(scene, scene.Page.Locator("#LoginForm_UserName"), "priya.patel");
            await SetAsync(scene, scene.Page.Locator("#LoginForm_Password"), "Password1!");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").First);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await ShowManyAsync(scene, 4500, Button(scene, "Accept the Invitation"));
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Accept the Invitation"));
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 3000, Words(scene, "you are now a member"));
        });

        await scene.StepAsync("acc-4", async () =>
        {
            await ShowManyAsync(scene, 5000, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "priya.patel" }).First);
            await scene.OffCameraAsync(async () =>
            {
                await SwitchToAsync(scene, "jamie");
                await scene.NavigateAsync("/account/members");
            });
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 5500, scene.Page.Locator(".list-group-item").First, scene.Page.Locator(".list-group-item").Nth(2));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 07-links ---------------------------------------------------------------------------------------------

    private static async Task LinksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        // Outside the capture: Jamie invites Marcus, and the link is read from the e-mail.
        await InviteOffCameraAsync(browser, "marcus.hill@example.com");
        var link = InvitationLink("marcus.hill@example.com");

        await using var scene = await NewSceneAsAsync(browser, directory, durations, "marcus");
        await scene.OpenAsync(link);
        await scene.StartCaptureAsync();

        await scene.StepAsync("link-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 5500, Words(scene, "Confirm your e-mail address before you accept"));
            await ShowManyAsync(scene, 5000, Button(scene, "Send the Confirmation E-mail Again"));
        });

        await scene.StepAsync("link-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchToAsync(scene, "jamie");
                await scene.NavigateAsync("/account/members");
            });
            await scene.PauseAsync(1200);
            var waiting = Words(scene, "Waiting Invitations");
            await ScrollToAsync(scene, waiting);
            await ShowManyAsync(scene, 3500, scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = "marcus.hill@example.com" }).Last);
            await scene.ClickAndWaitForNavigationAsync(Button(scene, "Take Back"));
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 3000, Words(scene, "has been taken back"));
        });

        await scene.StepAsync("link-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SwitchToAsync(scene, "marcus");
                await scene.NavigateAsync(link);
            });
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 7000, Words(scene, "This invitation is not valid any more"));
        });

        await scene.StepAsync("link-4", async () =>
        {
            await scene.PauseAsync(12000);
        });
    }

    // ---- 08-workflow ------------------------------------------------------------------------------------------

    private static ILocator Category(Scene scene, string name)
        => scene.Page.Locator($"[data-cy='toolbox-category-{name}']");

    private static ILocator Card(Scene scene, string activity)
        => scene.Page.Locator($"[data-cy='toolbox-activity-{activity}']");

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(500);
    }

    private static async Task WorkflowAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wf-1", async () =>
        {
            await GoToCutAsync(scene, "Workflows", "Design");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Welcome a member" }).Locator("a:has-text('Edit')").First);
            await CompactMenuAsync(scene);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Category(scene, "Accounts"), pauseAfter: 700);
            await Card(scene, "InviteToAccountTask").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4000, Card(scene, "InviteToAccountTask"));
            await scene.DragAsync(Card(scene, "InviteToAccountTask"), 780, 330);
            await Panel(scene).EvaluateAsync("e => { e.style.height = '560px'; }");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("wf-2", async () =>
        {
            await scene.Page.Locator("#InviteToAccountTask_AccountId").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("#InviteToAccountTask_AccountId").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"));
            await ShowManyAsync(scene, 3500, scene.Page.Locator("#InviteToAccountTask_Email").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]").Locator("label, input"));
            await ShowManyAsync(scene, 3000, scene.Page.Locator("#InviteToAccountTask_Role").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"));
            await ShowManyAsync(scene, 3500, scene.Page.Locator(".wfd-node").First.Locator(".wfd-port").First);
        });

        await scene.StepAsync("wf-3", async () =>
        {
            await scene.ClickAsync(Panel(scene).Locator("[data-cy='activity-panel-close']"), pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-events']"), pauseAfter: 700);
            await scene.ClickAsync(Category(scene, "Accounts"), pauseAfter: 700);
            await Card(scene, "AccountInvitationSentEvent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, Card(scene, "AccountInvitationSentEvent"));
            await ShowManyAsync(scene, 5000, Card(scene, "AccountInvitationAcceptedEvent"));
        });
    }
}
