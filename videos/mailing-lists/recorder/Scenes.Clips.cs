using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Consent = "I agree to receive the Contoso weekly newsletter by e-mail. I can unsubscribe at any time.";

    // Fills the General card the way 03-general does, without the camera, so the next clip starts where the last ended.
    private static async Task FillGeneralAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/mailing-lists/create");
        await scene.Page.Locator("#MailingList_DisplayText").FillAsync("Weekly News");
        await scene.Page.Locator("#MailingList_Name").FillAsync("weekly-news");
        await scene.Page.Locator("#MailingList_Description").FillAsync("Our news and offers, every Friday");
        await scene.Page.Locator("#MailingList_ConsentText").FillAsync(Consent);
        await scene.Page.Locator("#MailingList_ShowOnPreferencesPage").CheckAsync();
        await scene.Page.Locator("#MailingList_SendWelcomeEmail").CheckAsync();
    }

    private static async Task GeneralAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("gen-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Add Mailing List") }).First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("gen-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MailingList_DisplayText"), "Weekly News");
            await ShowManyAsync(scene, 1200, Block(scene, "MailingList_DisplayText"));
            await SetAsync(scene, scene.Page.Locator("#MailingList_Name"), "weekly-news");
            await ShowManyAsync(scene, 1200, Block(scene, "MailingList_Name"));
        });

        await scene.StepAsync("gen-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MailingList_Description"), "Our news and offers, every Friday");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("gen-4", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#MailingList_ConsentText"), "I agree to receive the Contoso weekly newsletter by e-mail. I can unsubscribe at any time.");
            await ShowManyAsync(scene, 1800, Block(scene, "MailingList_ConsentText"));
        });

        await scene.StepAsync("gen-5", async () =>
        {
            await ShowManyAsync(scene, 2500, Block(scene, "MailingList_IsEnabled"));
        });

        await scene.StepAsync("gen-6", async () =>
        {
            await ShowManyAsync(scene, 1500, Block(scene, "MailingList_ShowOnPreferencesPage"));
            await TickAsync(scene, "MailingList_ShowOnPreferencesPage");
            await ShowManyAsync(scene, 1500, Block(scene, "MailingList_SendWelcomeEmail"));
            await TickAsync(scene, "MailingList_SendWelcomeEmail");
            await scene.PauseAsync(600);
        });
    }

    private static async Task ConfirmationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await FillGeneralAsync(scene);
        await scene.StartCaptureAsync();
        var confirm = scene.Page.Locator("#MailingList_Confirmation");

        // A drop-down list is drawn by the browser, outside the page, and does not show in the recording: the select is opened as a list of its three choices instead.
        var options = confirm.Locator("option");

        await scene.StepAsync("conf-1", async () =>
        {
            await confirm.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 700, Heading(scene, "Confirmation"));
            await confirm.EvaluateAsync("e => { e.size = 3; }");
            await scene.PauseAsync(600);
            await scene.HighlightAsync(confirm, padding: 3);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("conf-2", async () =>
        {
            await scene.HighlightAsync(Block(scene, "MailingList_Confirmation").Locator(".hint").First, padding: 3);
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();
            await scene.MoveToAsync(options.Nth(1));
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("conf-3", async () =>
        {
            await scene.MoveToAsync(options.Nth(2));
            await scene.PauseAsync(1800);
            await scene.ClickAsync(options.Nth(0), pauseAfter: 700);
            await confirm.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("conf-4", async () =>
        {
            await ShowManyAsync(scene, 2800, Block(scene, "MailingList_LinkLifetimeDays"));
        });

        await scene.StepAsync("conf-5", async () =>
        {
            await ShowManyAsync(scene, 3200, Block(scene, "MailingList_SkipConfirmationForVerifiedUsers"));
        });
    }

    private static async Task ProviderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await FillGeneralAsync(scene);
        await scene.Page.Locator("#MailingList_LinkLifetimeDays").ScrollIntoViewIfNeededAsync();
        await scene.StartCaptureAsync();

        await scene.StepAsync("prov-1", async () =>
        {
            await ShowManyAsync(scene, 600, Heading(scene, "Provider"));
            await ShowManyAsync(scene, 2800, Block(scene, "MailingList_ProviderName"));
        });

        await scene.StepAsync("prov-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2500);
        });
    }

    private static async Task ListsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/mailing-lists");
        await scene.StartCaptureAsync();
        var weekly = scene.Page.Locator("li.list-group-item, li.item").Filter(new() { HasTextString = "Weekly News" }).First;
        var product = scene.Page.Locator("li.list-group-item, li.item").Filter(new() { HasTextString = "Product Updates" }).First;
        var fair = scene.Page.Locator("li.list-group-item, li.item").Filter(new() { HasTextString = "Trade Fair Contacts" }).First;

        await scene.StepAsync("list-1", async () =>
        {
            await ShowManyAsync(scene, 1800, weekly);
            // The shared build of this round still fails on a search of the lists (fixed on main since 6 December), so the box is shown, not used.
            await ShowManyAsync(scene, 2400, scene.Page.Locator("#search-box").Locator("xpath=ancestor::*[contains(@class,'input-group')][1]"));
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowManyAsync(scene, 1800, weekly.Locator(".badge").First);
            await ShowManyAsync(scene, 1800, product.Locator(".badge").Nth(1));
            await ShowManyAsync(scene, 1800, fair.Locator(".badge").Last);
        });

        await scene.StepAsync("list-3", async () =>
        {
            await ShowManyAsync(scene, 2200, product.Locator(".badge").Filter(new() { HasTextString = "subscribed" }));
            await ShowManyAsync(scene, 2200, weekly.Locator(".badge").Filter(new() { HasTextString = "subscribed" }));
        });

        await scene.StepAsync("list-4", async () =>
        {
            await scene.MoveToAsync(weekly.Locator("a").First);
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(weekly.Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(weekly.Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("list-5", async () =>
        {
            await scene.ClickAsync(fair.Locator("button:has-text('Actions')").First, pauseAfter: 900);
            await scene.ClickAsync(fair.Locator("a:has-text('Delete'), button:has-text('Delete')").First, pauseAfter: 2500);
            var cancel = scene.Page.Locator(".modal.show button:has-text('Cancel'), .bootbox button:has-text('Cancel'), .modal.show a:has-text('Cancel')").First;
            await scene.ClickAsync(cancel, pauseAfter: 700);
        });
    }
}
