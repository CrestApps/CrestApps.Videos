using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string EmailsDirectory = "C:/cavideo/r4/L4/sites/mailing/App_Data/Sites/Default/Emails";

    // A visitor who is not signed in: there is no stored sign-in to load.
    private static Task<Scene> NewAnonymousSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, Path.Combine(Root, "no-sign-in.json"), Path.GetDirectoryName(directory), durations);

    // The confirmation link of the first (or the last) e-mail sent to an address, read from the pickup directory outside the capture.
    private static string ConfirmationLink(string address, bool newest)
    {
        var mails = Directory.GetFiles(EmailsDirectory, "*.eml")
            .Select(File.ReadAllText)
            .Where(text => Regex.IsMatch(text, "^To: " + Regex.Escape(address), RegexOptions.Multiline | RegexOptions.IgnoreCase))
            .Select(text => (Date: DateTimeOffset.Parse(Regex.Match(text, "^Date: (.*)$", RegexOptions.Multiline).Groups[1].Value.Trim()), Link: System.Net.WebUtility.HtmlDecode(Regex.Match(text, "href=\"([^\"]+)\"").Groups[1].Value)))
            .OrderBy(mail => mail.Date)
            .ToList();

        return newest ? mails.Last().Link : mails.First().Link;
    }

    private static async Task ScrollToBottomAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' })");
        await scene.PauseAsync(1400);
    }

    private static async Task ScrollToTopAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
        await scene.PauseAsync(1200);
    }

    // ---- 03-widget --------------------------------------------------------------------------------------------

    private static async Task WidgetAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wid-1", async () =>
        {
            await GoToCutAsync(scene, "Widgets", "Design");
            await scene.PauseAsync(1200);
            var footer = scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator("div.card-header", new() { HasTextRegex = Exact("Footer") }) }).Last;
            await ShowManyAsync(scene, 900, footer.Locator(".card-header"));
            await scene.ClickAsync(footer.Locator("button:has-text('Add Widget')"), pauseAfter: 700);
            await ClickCutAsync(scene, footer.Locator("a.dropdown-item:has-text('Mailing List Sign-up')"));
            await scene.PauseAsync(700);
            await SetAsync(scene, scene.Page.Locator("#LayerMetadata_Title"), "Newsletter");
            await scene.SelectAsync(scene.Page.Locator("#LayerMetadata_LayerMetadata_Layer"), "Always", pauseAfter: 500);
            await ScrollByAsync(scene, 220, 4);
            await ShowManyAsync(scene, 2500, Heading(scene, "Sign-up form"), scene.Page.Locator(".alert").First);
        });

        await scene.StepAsync("wid-2", async () =>
        {
            await TickAsync(scene, "MailingListSignupPart_ListIds-4123gf0dpfk3kwhm77017340dg");
            await TickAsync(scene, "MailingListSignupPart_ListIds-4km7h9cesb3tqtf5zw14fy0q54");
            await ShowManyAsync(scene, 1800, scene.Page.Locator("label").Filter(new() { HasTextString = "Trade Fair Contacts (off)" }).First);
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".hint").Filter(new() { HasTextString = "One list is joined at once" }).First);
        });

        await scene.StepAsync("wid-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MailingListSignupPart_Heading"), "Get our news");
            await SetAsync(scene, scene.Page.Locator("#MailingListSignupPart_Text"), "Offers and stories from Contoso, in your inbox.");
            await ShowManyAsync(scene, 2200, Block(scene, "MailingListSignupPart_ButtonLabel"));
        });

        await scene.StepAsync("wid-4", async () =>
        {
            await TickAsync(scene, "MailingListSignupPart_AskForName");
            await ShowManyAsync(scene, 1500, Block(scene, "MailingListSignupPart_AskForName"));
        });

        await scene.StepAsync("wid-5", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MailingListSignupPart_SourceName"), "footer");
            await ShowManyAsync(scene, 2500, Block(scene, "MailingListSignupPart_SourceName"));
        });

        await scene.StepAsync("wid-6", async () =>
        {
            await ShowManyAsync(scene, 2500, Block(scene, "MailingListSignupPart_SuccessMessage"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish']").First);
            await scene.PauseAsync(2500);
        });
    }

    // ---- 04-form ----------------------------------------------------------------------------------------------

    private static async Task FormAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/");
        await scene.StartCaptureAsync();
        var form = scene.Page.Locator("form").Filter(new() { Has = scene.Page.Locator("input[name*='Name'], input[type=email]") }).Filter(new() { HasTextString = "Choose what you want to receive" }).First;

        await scene.StepAsync("form-1", async () =>
        {
            await scene.PauseAsync(1500);
            await ScrollToBottomAsync(scene);
            await ShowManyAsync(scene, 2500, form);
        });

        await scene.StepAsync("form-2", async () =>
        {
            await ShowManyAsync(scene, 3500, scene.Page.Locator("fieldset, .form-group, div").Filter(new() { HasTextString = "Choose what you want to receive" }).Last);
            await ScrollToTopAsync(scene);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("form").Filter(new() { HasTextString = "Weekly News" }).First);
            await ScrollToBottomAsync(scene);
        });

        await scene.StepAsync("form-3", async () =>
        {
            await SetAsync(scene, form.Locator("input[name=name]"), "Marcus Hill");
            await SetAsync(scene, form.Locator("input[type=email]"), "marcus.hill@example.com");
            await scene.ClickAsync(form.Locator("label").Filter(new() { HasTextString = "Weekly News" }).First, pauseAfter: 700);
            await scene.ClickAsync(form.Locator("button:has-text('Sign up')"), pauseAfter: 2500);
        });

        await scene.StepAsync("form-4", async () =>
        {
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("form-5", async () =>
        {
            await scene.NavigateAsync("/");
            await ScrollToBottomAsync(scene);
            var again = scene.Page.Locator("form").Filter(new() { HasTextString = "Choose what you want to receive" }).First;
            await SetAsync(scene, again.Locator("input[type=email]"), "marcus.hill@example.com");
            await scene.ClickAsync(again.Locator("button:has-text('Sign up')"), pauseAfter: 2500);
            await ShowManyAsync(scene, 1500, scene.Page.Locator(".alert-warning:not(.d-none)").First);
        });
    }

    // ---- 05-confirm -------------------------------------------------------------------------------------------

    private static async Task ConfirmAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var marcus = ConfirmationLink("marcus.hill@example.com", newest: true);
        var priya = ConfirmationLink("priya.patel@example.com", newest: false);
        await scene.OpenAsync("/Admin/mailing-lists");
        await scene.StartCaptureAsync();

        var members = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Weekly News" }).First;

        await scene.StepAsync("cnf-1", async () =>
        {
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, members.Locator("a:has-text('Members')").First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "marcus.hill@example.com" }).First);
            await scene.NavigateAsync(new Uri(marcus).PathAndQuery);
            await scene.PauseAsync(2000);
            await ShowManyAsync(scene, 1500, scene.Page.Locator("button:has-text('Confirm')").First);
        });

        await scene.StepAsync("cnf-2", async () =>
        {
            await scene.PauseAsync(2500);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Confirm')").First, pauseAfter: 1200);
        });

        await scene.StepAsync("cnf-3", async () =>
        {
            await scene.PauseAsync(2500);
            await scene.NavigateAsync("/Admin/mailing-lists");
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Weekly News" }).First.Locator("a:has-text('Members')").First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2800, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "marcus.hill@example.com" }).First);
        });

        await scene.StepAsync("cnf-4", async () =>
        {
            await scene.NavigateAsync(new Uri(priya).PathAndQuery);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("a:has-text('Send Me a New Link'), button:has-text('Send Me a New Link')").First);
        });
    }
}
