using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string WeeklyNewsId = "4km7h9cesb3tqtf5zw14fy0q54";
    private const string Feature = "CrestApps.OrchardCore.MailingLists.Mailchimp";

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator CardOf(Scene scene, string title)
        => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = Exact(title) }) }).First;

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

    // Turns the Mailchimp feature on or off, outside the capture.
    private static async Task SetFeatureAsync(bool on)
    {
        var start = new ProcessStartInfo("python", $"C:/cavideo/r4/site.py --url {BaseUrl} {(on ? "enable" : "disable")} {Feature}") { RedirectStandardOutput = true, UseShellExecute = false };
        using var process = Process.Start(start)!;
        await process.WaitForExitAsync();
        await Task.Delay(4000);

    }

    private static ILocator FilterGroup(Scene scene, string header)
        => scene.Page.Locator("div.btn-group.filter").Filter(new() { Has = scene.Page.Locator($"select[aria-label='{header}']") }).First;

    private static async Task OpenFilterAsync(Scene scene, string header, int pause = 2200)
        => await scene.ClickAsync(FilterGroup(scene, header).Locator("button.dropdown-toggle"), pauseAfter: pause);

    private static async Task ChooseFilterAsync(Scene scene, string header, string text)
    {
        var item = FilterGroup(scene, header).Locator("ul.dropdown-menu a").Filter(new() { HasTextRegex = new Regex(Regex.Escape(text)) }).First;
        await scene.MoveToAsync(item);
        await scene.PauseAsync(400);
        await scene.WaitForNavigationAsync(() => item.ClickAsync());
        await scene.PauseAsync(1200);
    }

    // ---- 03-connect -------------------------------------------------------------------------------------------

    private static async Task ConnectAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        var card = CardOf(scene, "Mailchimp");
        var secret = scene.Page.Locator("#ISite_MailchimpSettings_SecretName");

        await scene.StepAsync("con-1", async () =>
        {
            await GoToCutAsync(scene, "Mailing Lists", "Settings");
            await scene.PauseAsync(1000);
            await Heading(scene, "Mailchimp").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 7000, card.Locator("p").First);
        });

        await scene.StepAsync("con-2", async () =>
        {
            await OpenAsListAsync(scene, secret, 2);
            await scene.ClickAsync(secret.Locator("option").Nth(1), pauseAfter: 800);
            await CloseListAsync(secret);
            await ShowManyAsync(scene, 4500, Block(scene, "ISite_MailchimpSettings_SecretName"));
        });

        await scene.StepAsync("con-3", async () =>
        {
            await ShowManyAsync(scene, 5500, Block(scene, "ISite_MailchimpSettings_ServerPrefix"));
        });

        await scene.StepAsync("con-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2500);
            var test = scene.Page.Locator("button:has-text('Test the Connection'), a:has-text('Test the Connection')").First;
            await test.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1500, test);
            await ClickCutAsync(scene, test);
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".toast.message-error, .alert-danger, .text-danger:has-text('could not be reached')").First);
        });
    }

    // ---- 04-list ----------------------------------------------------------------------------------------------

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        var provider = scene.Page.Locator("#MailingList_ProviderName");

        await scene.StepAsync("lst-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Provider").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await OpenAsListAsync(scene, provider, 2);
            await scene.ClickAsync(provider.Locator("option").Nth(1), pauseAfter: 800);
            await CloseListAsync(provider);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1800);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Mailchimp").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1800, CardOf(scene, "Mailchimp").Locator("legend"));
        });

        await scene.StepAsync("lst-2", async () =>
        {
            await ShowManyAsync(scene, 4500, CardOf(scene, "Mailchimp").Locator(".alert, div[class*='alert']").First);
            await SetAsync(scene, scene.Page.Locator("#Mailchimp_AudienceId"), "a1b2c3d4e5");
            await ShowManyAsync(scene, 4500, Block(scene, "Mailchimp_AudienceId"));
        });

        await scene.StepAsync("lst-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#Mailchimp_Tags"), "website-signup");
            await ShowManyAsync(scene, 4000, Block(scene, "Mailchimp_Tags"));
        });

        await scene.StepAsync("lst-4", async () =>
        {
            await TickAsync(scene, "Mailchimp_SendNameMergeFields");
            await ShowManyAsync(scene, 4500, Block(scene, "Mailchimp_SendNameMergeFields"));
        });

        await scene.StepAsync("lst-5", async () =>
        {
            await ShowManyAsync(scene, 3500, Block(scene, "Mailchimp_MergeFields_0__Tag"), Block(scene, "Mailchimp_MergeFields_1__Tag"));
            await SetAsync(scene, scene.Page.Locator("#Mailchimp_MergeFields_0__Tag"), "WCODE");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("lst-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            await Heading(scene, "Mailchimp").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, Block(scene, "Mailchimp_MergeFields_0__Tag"), scene.Page.Locator("button:has-text('Create the Merge Field in Mailchimp'), a:has-text('Create the Merge Field in Mailchimp')").First);
        });
    }

    // ---- 05-webhook -------------------------------------------------------------------------------------------

    private static async Task WebhookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/mailing-lists/Edit/{WeeklyNewsId}");
        await scene.StartCaptureAsync();
        var card = CardOf(scene, "Mailchimp");
        var rows = card.Locator(".ocat-wrapper");

        await scene.StepAsync("hook-1", async () =>
        {
            await Heading(scene, "Mailchimp").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            var row = card.Locator("label:has-text('Confirmation e-mail')").First.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]");
            await row.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 7000, row);
        });

        await scene.StepAsync("hook-2", async () =>
        {
            var row = card.Locator("label:has-text('Webhook')").First.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]");
            await row.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 5000, row);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(700);
            var register = scene.Page.Locator("button:has-text('Register the Webhook'), a:has-text('Register the Webhook')").First;
            await register.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2500, register);
            await ClickCutAsync(scene, register);
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".toast.message-error").First);
        });

        await scene.StepAsync("hook-3", async () =>
        {
            var row = card.Locator("label:has-text('Webhook')").First.Locator("xpath=ancestor::*[contains(@class,'ocat-wrapper')][1]");
            await row.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 6500, row.Locator(".hint, span").Last);
        });
    }

    // ---- 06-sync ----------------------------------------------------------------------------------------------

    private static async Task SyncAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sync-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 5000, ListRow(scene, "Weekly News"));
        });

        await scene.StepAsync("sync-2", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3500, ListRow(scene, "morgan.diaz@example.com"), ListRow(scene, "marcus.hill@example.com"));
            await scene.MoveToAsync(ListRow(scene, "morgan.diaz@example.com").Locator(".badge, .ta-badge").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("sync-3", async () =>
        {
            // The site notices that the provider is off when its background work next runs, which takes a few minutes: this is waited for off camera.
            await scene.OffCameraAsync(async () =>
            {
                await SetFeatureAsync(false);

                for (var attempt = 0; attempt < 90; attempt++)
                {
                    await scene.Page.GotoAsync($"{BaseUrl}/Admin/mailing-lists/{WeeklyNewsId}/members");

                    if ((await scene.Page.ContentAsync()).Contains("Waiting for the provider"))
                    {
                        break;
                    }

                    await Task.Delay(5000);
                }
            });
            await scene.NavigateAsync("/Admin/mailing-lists");
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, ListRow(scene, "Weekly News"));
            await scene.NavigateAsync($"/Admin/mailing-lists/{WeeklyNewsId}/members");
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 4000, ListRow(scene, "morgan.diaz@example.com"));
            await scene.OffCameraAsync(() => SetFeatureAsync(true));
            await scene.NavigateAsync($"/Admin/mailing-lists/{WeeklyNewsId}/members");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sync-4", async () =>
        {
            await OpenFilterAsync(scene, "Show");
            await ChooseFilterAsync(scene, "Show", "Not synced");
            await scene.PauseAsync(1800);
            await OpenFilterAsync(scene, "Show", 500);
            await ChooseFilterAsync(scene, "Show", "All members");
            await scene.ClickAsync(ListRow(scene, "morgan.diaz@example.com").Locator("input[type=checkbox]"), pauseAfter: 500);
            await scene.ClickAsync(ListRow(scene, "marcus.hill@example.com").Locator("input[type=checkbox]"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#bulk-action-menu-button"), pauseAfter: 800);
            await ShowManyAsync(scene, 4500, scene.Page.Locator("a[data-action=RetrySync]").First);
        });
    }
}
