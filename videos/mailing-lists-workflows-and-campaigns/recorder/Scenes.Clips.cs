using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Category(Scene scene, string name)
        => scene.Page.Locator($"[data-cy='toolbox-category-{name}']");

    private static ILocator Card(Scene scene, string activity)
        => scene.Page.Locator($"[data-cy='toolbox-activity-{activity}']");

    private static ILocator Node(Scene scene, string text)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextString = text }).First;

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    // The panel of an activity is low, so that a field and its hint are cut off: it is made taller, below the activities of the canvas.
    private static async Task TallPanelAsync(Scene scene)
    {
        await Panel(scene).EvaluateAsync("e => { e.style.height = '420px'; }");
        await scene.PauseAsync(400);
    }

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(500);
    }

    // The editor of a workflow, from the list of workflows.
    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await GoToCutAsync(scene, "Workflows", "Design");
        await scene.PauseAsync(1000);
        await ClickCutAsync(scene, ListRow(scene, name).Locator("a:has-text('Edit')").First);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1200);
    }

    // A select that is drawn by the browser, outside the page, does not show in the recording: it is opened as a list instead.
    private static async Task OpenAsListAsync(Scene scene, ILocator select, int size, int pause = 1500)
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

    private static ILocator FilterGroup(Scene scene, string header)
        => scene.Page.Locator("div.btn-group.filter").Filter(new() { Has = scene.Page.Locator($"select[aria-label='{header}']") }).First;

    private static async Task OpenFilterAsync(Scene scene, string header, int pause = 2000)
        => await scene.ClickAsync(FilterGroup(scene, header).Locator("button.dropdown-toggle"), pauseAfter: pause);

    private static async Task ChooseFilterAsync(Scene scene, string header, string text)
    {
        var item = FilterGroup(scene, header).Locator("ul.dropdown-menu a").Filter(new() { HasTextRegex = Exact(text) }).First;
        await scene.MoveToAsync(item);
        await scene.PauseAsync(400);
        await scene.WaitForNavigationAsync(() => item.ClickAsync());
        await scene.PauseAsync(1200);
    }

    private static ILocator Term(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextRegex = Exact(label) }).First;

    private static async Task ShowTermsAsync(Scene scene, int milliseconds, params string[] labels)
    {
        var targets = new List<ILocator>();

        foreach (var label in labels)
        {
            targets.Add(Term(scene, label));
            targets.Add(Term(scene, label).Locator("xpath=following-sibling::dd[1]"));
        }

        await ShowManyAsync(scene, milliseconds, targets.ToArray());
    }

    // ---- 03-subscribe -----------------------------------------------------------------------------------------

    private static async Task SubscribeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Contact form sign-up");
            await scene.ClickAsync(Category(scene, "Mailing Lists"), pauseAfter: 600);
            await Card(scene, "SubscribeToMailingListTask").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3500, Card(scene, "SubscribeToMailingListTask"), Card(scene, "UnsubscribeFromMailingListTask"));
            await scene.DragAsync(Card(scene, "SubscribeToMailingListTask"), 780, 330);
            await TallPanelAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#SubscribeToMailingListTask_List"), "product-updates");
            await SetAsync(scene, scene.Page.Locator("#SubscribeToMailingListTask_Email"), "{{ Request.Form.email }}");
            await SetAsync(scene, scene.Page.Locator("#SubscribeToMailingListTask_PersonName"), "{{ Request.Form.name }}");
        });

        await scene.StepAsync("sub-3", async () =>
        {
            var place = scene.Page.Locator("#SubscribeToMailingListTask_SourceName");
            await SetAsync(scene, place, "contact-form");
            await ShowManyAsync(scene, 4000, place.Locator("xpath=following-sibling::*[1]"));
            await scene.ClickAsync(Panel(scene).Locator("button:has-text('Apply'), button:has-text('Saved')").Last, pauseAfter: 1200);
            await scene.ClickAsync(Panel(scene).Locator("[data-cy='activity-panel-close']"), pauseAfter: 1200);
        });

        await scene.StepAsync("sub-4", async () =>
        {
            var from = Node(scene, "Http Request Event").Locator(".wfd-port").First;
            var to = Node(scene, "Subscribe to Mailing List");
            await scene.DragToAsync(from, to.Locator(".wfd-node-title, .wfd-node-body, h4, span").First);
            await scene.PauseAsync(3500);
        });

        await scene.StepAsync("sub-5", async () =>
        {
            var node = Node(scene, "Subscribe to Mailing List");
            await ShowManyAsync(scene, 3000, node.Locator(".wfd-port").First);
            await ShowManyAsync(scene, 3500, node.Locator(".wfd-port").Last);
        });

        await scene.StepAsync("sub-6", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, ListRow(scene, "Product Updates").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(800);
            await OpenFilterAsync(scene, "Joined through");
            await ChooseFilterAsync(scene, "Joined through", "Workflow");
            await ShowManyAsync(scene, 3500, ListRow(scene, "alex.rivera@example.com"));
            await ClickCutAsync(scene, ListRow(scene, "alex.rivera@example.com").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await ShowTermsAsync(scene, 3500, "Joined through");
            await Heading(scene, "Evidence of consent").ScrollIntoViewIfNeededAsync();
            await ShowTermsAsync(scene, 3500, "Where");
        });
    }

    // ---- 04-unsubscribe ---------------------------------------------------------------------------------------

    private static async Task UnsubscribeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("unsub-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Account closed");
            var node = Node(scene, "Unsubscribe from Mailing List");
            await scene.MoveToAsync(node);
            await scene.PauseAsync(500);
            await node.DblClickAsync();
            await TallPanelAsync(scene);
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4500, scene.Page.Locator("#UnsubscribeFromMailingListTask_List").Locator("xpath=.."));
            await ShowManyAsync(scene, 3500, scene.Page.Locator("#UnsubscribeFromMailingListTask_Email").Locator("xpath=.."));
        });

        await scene.StepAsync("unsub-2", async () =>
        {
            await scene.ClickAsync(Panel(scene).Locator("[data-cy='activity-panel-close']"), pauseAfter: 1000);
            var node = Node(scene, "Unsubscribe from Mailing List");
            await ShowManyAsync(scene, 3000, node.Locator(".wfd-port").First);
            await ShowManyAsync(scene, 3500, node.Locator(".wfd-port").Last);
        });
    }

    // ---- 05-events --------------------------------------------------------------------------------------------

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ev-1", async () =>
        {
            await OpenWorkflowAsync(scene, "Tell sales about subscribers");
            await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-events']"), pauseAfter: 600);
            await scene.ClickAsync(Category(scene, "Mailing Lists"), pauseAfter: 600);
            await Card(scene, "MailingListMemberSubscribedEvent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, Card(scene, "MailingListMemberSubscribedEvent"));
        });

        await scene.StepAsync("ev-2", async () =>
        {
            await ShowManyAsync(scene, 3500, Card(scene, "MailingListMemberVerifiedEvent"));
            await ShowManyAsync(scene, 3500, Card(scene, "MailingListMemberUnsubscribedEvent"));
            await scene.ClickAsync(Category(scene, "Mailing Lists"), pauseAfter: 800);
        });

        await scene.StepAsync("ev-3", async () =>
        {
            await ShowManyAsync(scene, 4500, Node(scene, "Mailing List Member Subscribed"), Node(scene, "Log Task"));
        });
    }

    // ---- 06-campaign ------------------------------------------------------------------------------------------

    private static async Task CampaignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        var kind = scene.Page.Locator("#AudienceKind");
        var list = scene.Page.Locator("#MailingListId");

        await scene.StepAsync("camp-1", async () =>
        {
            await GoToCutAsync(scene, "Campaigns", "Commerce");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, scene.Page.Locator("main a:has-text('Add Campaign')").First);
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#Name"), "Trade fair follow-up");
            await OpenAsListAsync(scene, kind, 2, 3500);
        });

        await scene.StepAsync("camp-2", async () =>
        {
            await scene.ClickAsync(kind.Locator("option").Nth(1), pauseAfter: 1000);
            await CloseListAsync(kind);
            await scene.PauseAsync(800);
            await OpenAsListAsync(scene, list, 3, 3500);
            await scene.ClickAsync(list.Locator("option").Nth(1), pauseAfter: 1200);
            await CloseListAsync(list);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("camp-3", async () =>
        {
            await ShowManyAsync(scene, 7000, list.Locator("xpath=..").Locator(".hint"));
        });

        await scene.StepAsync("camp-4", async () =>
        {
            var subject = scene.Page.Locator("#Subject");
            await subject.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await SetAsync(scene, subject, "Thank you for visiting us");
            // The code editor closes tags and braces by itself: the closing tags are left to it.
            var code = scene.Page.Locator(".monaco-editor").First;
            await scene.ClickAsync(code, pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Delete");
            await scene.Page.Keyboard.TypeAsync("<p>Hello {{ Recipient.Name }},", new() { Delay = 28 });
            await scene.Page.Keyboard.PressAsync("End");
            await scene.Page.Keyboard.TypeAsync("<p>Thank you for stopping by.", new() { Delay = 28 });
            await scene.Page.Keyboard.PressAsync("End");
            await scene.PauseAsync(800);
            var preview = scene.Page.Locator("#PreviewAs");
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".hint").Filter(new() { HasTextString = "Recipient.Name" }).First);
            await OpenAsListAsync(scene, preview, 2, 1500);
            await scene.ClickAsync(preview.Locator("option").Nth(1), pauseAfter: 2000);
            await CloseListAsync(preview);
            await scene.PauseAsync(800);
            await scene.Page.Locator(".email-html-editor-code-pane").First.ScrollIntoViewIfNeededAsync();
            await scene.Page.EvaluateAsync("() => window.scrollBy({ top: -120, behavior: 'smooth' })");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("camp-5", async () =>
        {
            await scene.PauseAsync(3000);
            await ScrollByAsync(scene, 2000, 10);
            await ShowManyAsync(scene, 3000, scene.Page.Locator("button:has-text('Send')").First, scene.Page.Locator("button:has-text('Save Draft')").First, scene.Page.Locator("a:has-text('Back to Campaigns')").Last);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Back to Campaigns')").Last);
            await scene.PauseAsync(1500);
        });
    }
}
