using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string EmailsDirectory = "C:/cavideo/r4/L4/sites/mailing/App_Data/Sites/Default/Emails";

    // A visitor who is not signed in: there is no stored sign-in to load.
    private static Task<Scene> NewAnonymousSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, Path.Combine(Root, "no-sign-in.json"), Path.GetDirectoryName(directory), durations);

    // The confirmation link of the newest e-mail sent to an address, read from the pickup directory outside the capture.
    private static async Task<string> ConfirmationLinkAsync(string address)
    {
        for (var attempt = 0; attempt < 40; attempt++)
        {
            var mails = Directory.GetFiles(EmailsDirectory, "*.eml")
                .Select(File.ReadAllText)
                .Where(text => Regex.IsMatch(text, "^To: " + Regex.Escape(address), RegexOptions.Multiline | RegexOptions.IgnoreCase))
                .Select(text => (Date: DateTimeOffset.Parse(Regex.Match(text, "^Date: (.*)$", RegexOptions.Multiline).Groups[1].Value.Trim()), Link: System.Net.WebUtility.HtmlDecode(Regex.Match(text, "href=\"([^\"]+)\"").Groups[1].Value)))
                .OrderBy(mail => mail.Date)
                .ToList();

            if (mails.Count > 0 && mails.Last().Date > DateTimeOffset.UtcNow.AddMinutes(-3))
            {
                return mails.Last().Link;
            }

            await Task.Delay(500);
        }

        throw new InvalidOperationException("No confirmation e-mail for " + address);
    }

    private static async Task ScrollToBottomAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' })");
        await scene.PauseAsync(1400);
    }

    private static ILocator Term(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextRegex = Exact(label) }).First;

    private static ILocator Described(Scene scene, string label)
        => Term(scene, label).Locator("xpath=following-sibling::dd[1]");

    private static async Task ShowTermsAsync(Scene scene, int milliseconds, params string[] labels)
    {
        var targets = new List<ILocator>();

        foreach (var label in labels)
        {
            if (await Term(scene, label).CountAsync() > 0)
            {
                targets.Add(Term(scene, label));
                targets.Add(Described(scene, label));
            }
        }

        await ShowManyAsync(scene, milliseconds, targets.ToArray());
    }

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    // A select that is drawn by the browser, outside the page, does not show in the recording: it is opened as a list instead.
    private static async Task OpenAsListAsync(Scene scene, ILocator select, int size)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await scene.PauseAsync(500);
        await scene.HighlightAsync(select, padding: 3);
        await scene.PauseAsync(1800);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CloseListAsync(ILocator select)
        => await select.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");

    // ---- 03-coupon --------------------------------------------------------------------------------------------

    private static async Task CouponAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cpn-1", async () =>
        {
            await GoToCutAsync(scene, "Coupons", "Commerce");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ListRow(scene, "Welcome 15").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 3500, Block(scene, "Code"), Block(scene, "Percentage"));
        });

        await scene.StepAsync("cpn-2", async () =>
        {
            await TickAsync(scene, "OnlyGeneratedCodes");
            await ShowManyAsync(scene, 3000, Block(scene, "OnlyGeneratedCodes"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2500);
        });
    }

    // ---- 04-card ----------------------------------------------------------------------------------------------

    private static async Task CardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("card-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Welcome Coupon").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await TickAsync(scene, "WelcomeCoupon_IsEnabled");
            await ShowManyAsync(scene, 4500, Block(scene, "WelcomeCoupon_IsEnabled"));
        });

        var coupon = scene.Page.Locator("#WelcomeCoupon_CouponId");

        await scene.StepAsync("card-2", async () =>
        {
            await OpenAsListAsync(scene, coupon, 2);
            await scene.ClickAsync(coupon.Locator("option").Nth(1), pauseAfter: 800);
            await CloseListAsync(coupon);
            await SetAsync(scene, scene.Page.Locator("#WelcomeCoupon_Prefix"), "WELCOME-");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("card-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#WelcomeCoupon_ValidForDays"), "30");
            await ShowManyAsync(scene, 4500, Block(scene, "WelcomeCoupon_ValidForDays"));
        });

        var timing = scene.Page.Locator("#WelcomeCoupon_Timing");

        await scene.StepAsync("card-4", async () =>
        {
            await OpenAsListAsync(scene, timing, 2);
            await scene.ClickAsync(timing.Locator("option").Nth(0), pauseAfter: 800);
            await CloseListAsync(timing);
            await ShowManyAsync(scene, 4500, Block(scene, "WelcomeCoupon_Timing"));
        });

        var delivery = scene.Page.Locator("#WelcomeCoupon_Delivery");

        await scene.StepAsync("card-5", async () =>
        {
            await OpenAsListAsync(scene, delivery, 2);
            await scene.ClickAsync(delivery.Locator("option").Nth(0), pauseAfter: 800);
            await CloseListAsync(delivery);
            await ShowManyAsync(scene, 2500, Block(scene, "WelcomeCoupon_Delivery"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(3000);
        });
    }

    // ---- 05-subscriber ----------------------------------------------------------------------------------------

    private static async Task SubscriberAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewAnonymousSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/");
        await scene.StartCaptureAsync();
        var form = scene.Page.Locator("form").Filter(new() { HasTextString = "Choose what you want to receive" }).First;
        var offer = scene.Page.Locator(".card, .alert, section, div").Filter(new() { HasTextString = "Your welcome offer" }).Last;

        await scene.StepAsync("sub-1", async () =>
        {
            await scene.PauseAsync(1000);
            await ScrollToBottomAsync(scene);
            await SetAsync(scene, form.Locator("input[name=name]"), "Priya Patel");
            await SetAsync(scene, form.Locator("input[type=email]"), "priya.patel@example.com");
            await scene.ClickAsync(form.Locator("label").Filter(new() { HasTextString = "Weekly News" }).First, pauseAfter: 700);
            await scene.ClickAsync(form.Locator("button:has-text('Sign up')"), pauseAfter: 3000);

            var link = await ConfirmationLinkAsync("priya.patel@example.com");
            await scene.NavigateAsync(new Uri(link).PathAndQuery);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button:has-text('Confirm')").First, pauseAfter: 1500);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 4000, offer);
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await ShowManyAsync(scene, 2500, scene.Page.Locator("text=/Good until/").First);
            var use = scene.Page.Locator("a:has-text('Use My Offer'), button:has-text('Use My Offer')").First;
            await ShowManyAsync(scene, 2500, use);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("text=/also sent it/").First);
            await scene.ClickAndWaitForNavigationAsync(use);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await scene.PauseAsync(5000);
        });
    }

    // ---- 06-codes ---------------------------------------------------------------------------------------------

    private static async Task CodesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("code-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "priya.patel@example.com").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await ShowTermsAsync(scene, 4500, "Welcome code", "Welcome code end");
        });

        await scene.StepAsync("code-2", async () =>
        {
            await GoToCutAsync(scene, "Coupons", "Commerce");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Welcome 15").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(800);
            var line = scene.Page.Locator("text=/unique codes generated/").First;
            await line.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, line, scene.Page.Locator("a:has-text('Download them')").First);
        });
    }
}
