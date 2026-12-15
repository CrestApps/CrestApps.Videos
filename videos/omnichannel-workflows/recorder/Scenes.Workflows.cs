using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string TextWorkflow = "Text customers the dialer could not reach";

    private const string RunsWorkflow = "Look up agent numbers";

    // ----- The workflow designer: a toolbox of activities, a canvas and a settings panel below it -----

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static ILocator Category(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-category").Filter(new() { Has = scene.Page.Locator(".wfd-toolbox-category-title").Filter(new() { HasTextString = title }) }).First;

    private static ILocator ToolboxCard(Scene scene, string title)
        => scene.Page.Locator(".wfd-toolbox-card").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}\b") }).First;

    private static ILocator Node(Scene scene, string title)
        => scene.Page.Locator(".wfd-node").Filter(new() { HasTextRegex = new Regex($@"{Regex.Escape(title)}") }).First;

    private static async Task HighlightForAsync(Scene scene, ILocator target, string caption, int ms)
    {
        await scene.HighlightAsync(target, caption);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task ToolboxTabAsync(Scene scene, string kind)
        => await scene.ClickAsync(scene.Page.Locator(".wfd-toolbox-filters label, .wfd-toolbox-filters button").Filter(new() { HasTextRegex = new Regex($@"^\s*{kind}\s*$") }).First, pauseAfter: 700);

    // Opens a category of the toolbox when it is closed.
    private static async Task OpenCategoryAsync(Scene scene, string category)
    {
        var box = Category(scene, category);

        if (!await box.Locator(".wfd-toolbox-card").First.IsVisibleAsync())
        {
            await scene.ClickAsync(box.Locator(".wfd-toolbox-category-title"), pauseAfter: 900);
        }

        await box.ScrollIntoViewIfNeededAsync();
    }

    private static async Task ShowToolboxAsync(Scene scene, string kind, string category)
    {
        await ToolboxTabAsync(scene, kind);
        await OpenCategoryAsync(scene, category);
    }

    // Clicks a card of the toolbox: the activity lands on the canvas and its settings open in the panel.
    private static async Task AddActivityAsync(Scene scene, string kind, string category, string title)
    {
        await ShowToolboxAsync(scene, kind, category);
        var card = ToolboxCard(scene, title);
        await card.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(card, pauseAfter: 1300);

        try
        {
            await Panel(scene).WaitForAsync(new() { Timeout = 3500 });
        }
        catch (TimeoutException)
        {
            // The toolbox was still moving under the pointer: click the card again.
            await card.ScrollIntoViewIfNeededAsync();
            await card.ClickAsync();
            await Panel(scene).WaitForAsync();
            await scene.PauseAsync(800);
        }
    }

    private static async Task ApplyAsync(Scene scene)
        => await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Apply" }).First, pauseAfter: 1300);

    // Takes the activity just added off the canvas again.
    private static async Task RemoveActivityAsync(Scene scene)
    {
        await scene.ClickAsync(scene.Page.Locator(".wfd-activity-panel-actions button").First, pauseAfter: 900);
        var confirm = scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Delete|Yes|Ok|Remove)\s*$") }).First;

        if (await confirm.CountAsync() > 0)
        {
            await scene.ClickAsync(confirm, pauseAfter: 900);
        }

        // The "Deleted 1 activity" notice sits over the toolbox; close it before the next click.
        await scene.Page.EvaluateAsync("() => { const n = [...document.querySelectorAll('*')].filter(e => e.children.length === 0 && e.textContent.trim() === 'Deleted 1 activity').pop(); const box = n && n.closest('div:has(button)'); const close = box && [...box.querySelectorAll('button')].pop(); if (close) close.click(); }");
        await scene.PauseAsync(400);
    }

    private static ILocator FieldBlock(Scene scene, string label)
        => Panel(scene).GetByLabel(label, new() { Exact = true }).First.Locator("xpath=..");

    // Scrolls the settings panel to a field and highlights it.
    private static async Task PanelFieldAsync(Scene scene, string label, string caption, int ms)
    {
        var block = FieldBlock(scene, label);
        await block.EvaluateAsync("e => { const b = document.querySelector('.wfd-activity-panel-body'); b.scrollTop += e.getBoundingClientRect().top - b.getBoundingClientRect().top - 24; }");
        await scene.PauseAsync(400);
        await HighlightForAsync(scene, block, caption, ms);
    }

    // A workflow of the list, opened in the designer.
    private static async Task OpenWorkflowAsync(Scene scene, string name)
    {
        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.RunAndWaitForNavigationAsync(() => scene.Page.Locator($"a:has-text('{name}')").First.ClickAsync());
        await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
        await scene.PauseAsync(1500);
    }

    // Makes a drop-down show its options as a list, since a headless browser cannot draw it open.
    private static async Task ShowOptionsAsync(Scene scene, string selector, int rows)
        => await scene.Page.EvaluateAsync($"() => {{ const s = document.querySelector(\"{selector}\"); s.size = {rows}; }}");

    // Moves a node by its title bar.
    private static async Task DragNodeAsync(Scene scene, ILocator node, double dx, double dy)
    {
        var box = await node.BoundingBoxAsync();
        await scene.MoveToAsync(box!.X + 50, box.Y + 14);
        await scene.Page.Mouse.DownAsync();
        await scene.Page.Mouse.MoveAsync((float)(box.X + 50 + dx / 4), (float)(box.Y + 14 + dy / 4), new() { Steps = 6 });
        await scene.Page.Mouse.MoveAsync((float)(box.X + 50 + dx), (float)(box.Y + 14 + dy), new() { Steps = 25 });
        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(700);
    }

    // Draws a line from an outcome of the first node to the second node.
    private static async Task ConnectAsync(Scene scene, ILocator from, string outcome, ILocator to)
    {
        var port = from.Locator(".wfd-port").Filter(new() { HasTextString = outcome }).Locator(".wfd-port-dot").First;
        var a = await port.BoundingBoxAsync();
        var t = await to.BoundingBoxAsync();
        await scene.MoveToAsync(a!.X + a.Width / 2, a.Y + a.Height / 2);
        await scene.Page.Mouse.DownAsync();
        await scene.Page.Mouse.MoveAsync((float)(t!.X + t.Width / 2), (float)(t.Y + t.Height / 2), new() { Steps = 35 });
        await scene.Page.Mouse.UpAsync();
        await scene.PauseAsync(1200);
    }

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cre-1", async () =>
        {
            await HighlightForAsync(scene, Menu(scene, "/Admin/Workflows/Types"), "Design > Workflows", 2500);
            var create = scene.Page.Locator("a:has-text('Create Workflow')").First;
            await HighlightForAsync(scene, create, "Create Workflow", 1500);
            await scene.ClickAndWaitForNavigationAsync(create);
        });

        await scene.StepAsync("cre-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Name"), TextWorkflow, delay: 50);
            await HighlightForAsync(scene, FieldBlockOf(scene, "#Name"), "Name", 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Create and open the designer')").First);
            await scene.Page.Locator(".wfd-toolbox-category").First.WaitForAsync();
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("cre-3", async () =>
        {
            await HighlightForAsync(scene, scene.Page.Locator(".wfd-toolbox-filters").First, "Events and tasks", 3000);
            await HighlightForAsync(scene, Category(scene, "Contact Center"), "Contact Center", 2200);
            await OpenCategoryAsync(scene, "Omnichannel CRM");
            await HighlightForAsync(scene, Category(scene, "Omnichannel CRM"), "Omnichannel CRM", 2200);
        });
    }

    // The designer checks a field on every keystroke and redraws it, which swallows typed characters, so long values are pasted in one go.
    private static async Task PasteAsync(Scene scene, ILocator field, string text)
    {
        await scene.ClickAsync(field, pauseAfter: 300);
        await field.FillAsync(text);
        await field.PressAsync("Tab");
        await scene.PauseAsync(1600);
    }

    private static ILocator FieldBlockOf(Scene scene, string selector) => scene.Page.Locator(selector).Locator("xpath=..");

    private static async Task EventAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenWorkflowAsync(scene, TextWorkflow);
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await ShowToolboxAsync(scene, "Events", "Contact Center");
            await HighlightForAsync(scene, ToolboxCard(scene, "Contact Center Event"), "Contact Center Event", 1500);
            await scene.ClickAsync(ToolboxCard(scene, "Contact Center Event"), pauseAfter: 1300);
            await Panel(scene).WaitForAsync();
            await PanelFieldAsync(scene, "Event type", "Event type", 2600);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await ShowOptionsAsync(scene, "select[name*=EventType]", 10);
            await FieldBlock(scene, "Event type").EvaluateAsync("e => { const b = document.querySelector('.wfd-activity-panel-body'); b.scrollTop += e.getBoundingClientRect().top - b.getBoundingClientRect().top - 24; }");
            await scene.PauseAsync(900);

            foreach (var group in new[] { "Interaction", "Activity", "Routing & queues", "Agent", "Offer", "Dialer", "Callback", "Call", "Shared voicemail", "Recording", "Supervision", "Secure capture" })
            {
                await scene.Page.EvaluateAsync($"() => {{ const s = document.querySelector(\"select[name*=EventType]\"); const g = [...s.querySelectorAll(\"optgroup\")].find(x => x.label === \"{group}\"); s.scrollTop = g.offsetTop - s.offsetTop - 4; }}");
                await scene.PauseAsync(850);
            }
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await scene.Page.Locator("select[name*=EventType]").SelectOptionAsync(new SelectOptionValue { Label = "Dialer attempt completed" });
            await scene.Page.EvaluateAsync("() => { const s = document.querySelector(\"select[name*=EventType]\"); const o = s.options[s.selectedIndex]; s.scrollTop = o.offsetTop - s.offsetTop - 60; }");
            await scene.PauseAsync(2500);
            await scene.Page.EvaluateAsync("() => { const s = document.querySelector(\"select[name*=EventType]\"); s.removeAttribute('size'); }");
            await ApplyAsync(scene);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("evt-4", async () =>
        {
            await DragNodeAsync(scene, Node(scene, "Contact Center Event"), -150, -170);
            await HighlightForAsync(scene, scene.Page.Locator(".wfd-node.is-start .wfd-port").Filter(new() { HasTextString = "Matched" }).First, "Matched", 2800);
            await HighlightForAsync(scene, scene.Page.Locator(".wfd-node.is-start .wfd-port").Filter(new() { HasTextString = "Ignored" }).First, "Ignored", 2800);
        });
    }

    private static async Task PickerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenWorkflowAsync(scene, TextWorkflow);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pick-1", async () =>
        {
            await ToolboxTabAsync(scene, "Tasks");
            await scene.PauseAsync(600);
            await OpenCategoryAsync(scene, "Contact Center");
            await HighlightForAsync(scene, Category(scene, "Contact Center").Locator(".wfd-toolbox-category-title"), "Contact Center: ten tasks", 3200);
        });

        await scene.StepAsync("pick-2", async () =>
        {
            foreach (var task in new[] { "Enqueue Activity", "Find Agent Numbers", "Schedule Callback", "Schedule Dialer Retry", "Send Text Message", "Set Agent Presence", "Start Call Recording", "Place Call or Send Message", "Stop Call Recording", "Hand Off to Live Agent" })
            {
                var card = ToolboxCard(scene, task);
                await card.ScrollIntoViewIfNeededAsync();
                await HighlightForAsync(scene, card, task, 850);
            }
        });
    }

    private static async Task SmsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenWorkflowAsync(scene, TextWorkflow);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sms-1", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Send Text Message");
            await PasteAsync(scene, scene.Page.Locator("#SendTextMessageTask_From"), "+14155550100");
            await PanelFieldAsync(scene, "From", "From", 600);
            await PasteAsync(scene, scene.Page.Locator("#SendTextMessageTask_To"), "{{ Workflow.Input.Data.PhoneNumber }}");
            await scene.PauseAsync(900);
            await PanelFieldAsync(scene, "To", "To", 900);
        });

        await scene.StepAsync("sms-2", async () =>
        {
            await PasteAsync(scene, scene.Page.Locator("#SendTextMessageTask_Body"), "Sorry we missed you. Reply to this text and we will call you back.");
            await scene.PauseAsync(1200);
            await PanelFieldAsync(scene, "Message", "Message", 1200);
            await scene.ClickAsync(scene.Page.Locator("#SendTextMessageTask_UserName"), pauseAfter: 400);
            await PanelFieldAsync(scene, "Agent", "Agent", 1500);
            await PanelFieldAsync(scene, "Campaign", "Campaign", 2200);
            await ApplyAsync(scene);
        });

        await scene.StepAsync("sms-3", async () =>
        {
            var task = Node(scene, "Send Text Message");
            await DragNodeAsync(scene, task, 60, 110);
            await ConnectAsync(scene, scene.Page.Locator(".wfd-node.is-start").First, "Matched", Node(scene, "Send Text Message"));
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish" }).First, pauseAfter: 2800);
        });
    }

    private static async Task FormsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenWorkflowAsync(scene, TextWorkflow);
        await scene.StartCaptureAsync();

        await scene.StepAsync("frm-1", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Place Call or Send Message");
            await PanelFieldAsync(scene, "Activity", "Activity", 3500);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-2", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Set Agent Presence");
            await FieldBlock(scene, "Status").EvaluateAsync("e => { const b = document.querySelector('.wfd-activity-panel-body'); b.scrollTop += e.getBoundingClientRect().top - b.getBoundingClientRect().top - 24; }");
            await ShowOptionsAsync(scene, "select[name*=Status]", 8);
            await PanelFieldAsync(scene, "Status", "Status", 3500);
            await PanelFieldAsync(scene, "Reason", "Reason", 1200);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-3", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Find Agent Numbers");
            await PanelFieldAsync(scene, "User name", "User name", 4000);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-4", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Enqueue Activity");
            await ShowOptionsAsync(scene, "select[name*=Priority]", 6);
            await PanelFieldAsync(scene, "Priority", "Priority", 4000);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-5", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Hand Off to Live Agent");
            await PanelFieldAsync(scene, "Reason", "Reason", 1800);
            await PanelFieldAsync(scene, "Summary", "Summary", 1800);
            await PanelFieldAsync(scene, "Queue", "Queue", 1500);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-6", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Schedule Callback");
            await PanelFieldAsync(scene, "Destination", "Destination", 1300);
            await PanelFieldAsync(scene, "Delay (minutes)", "Delay (minutes)", 1800);
            await PanelFieldAsync(scene, "Campaign", "Campaign, Queue, Contact", 1200);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-7", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Schedule Dialer Retry");
            await PanelFieldAsync(scene, "Delay in minutes", "Delay in minutes", 4000);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("frm-8", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Start Call Recording");
            await PanelFieldAsync(scene, "Interaction", "Interaction", 1500);
            await RemoveActivityAsync(scene);
            await AddActivityAsync(scene, "Tasks", "Contact Center", "Stop Call Recording");
            await PanelFieldAsync(scene, "Interaction", "Interaction", 1500);
            await RemoveActivityAsync(scene);
        });
    }

    private static async Task CrmAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenWorkflowAsync(scene, TextWorkflow);
        await scene.StartCaptureAsync();

        await scene.StepAsync("crm-1", async () =>
        {
            await ShowToolboxAsync(scene, "Events", "Omnichannel CRM");
            await HighlightForAsync(scene, ToolboxCard(scene, "Lead Converted"), "Lead Converted", 2400);
            await ShowToolboxAsync(scene, "Tasks", "Omnichannel CRM");
            await HighlightForAsync(scene, ToolboxCard(scene, "Convert Lead"), "Convert Lead", 1800);
            await HighlightForAsync(scene, ToolboxCard(scene, "Update Contact"), "Update Contact", 1800);
        });

        await scene.StepAsync("crm-2", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Omnichannel CRM", "Convert Lead");
            await PanelFieldAsync(scene, "Lead", "Lead", 1300);
            await ShowOptionsAsync(scene, "select[name*=AccountMode]", 3);
            await PanelFieldAsync(scene, "Account", "Account", 1400);
            await PanelFieldAsync(scene, "Create an opportunity", "Create an opportunity", 1000);
            await PanelFieldAsync(scene, "Opportunity type", "Opportunity type", 1000);
            await ShowOptionsAsync(scene, "select[name*=OpenActivities]", 2);
            await PanelFieldAsync(scene, "Other open activities", "Other open activities", 1500);
            await RemoveActivityAsync(scene);
        });

        await scene.StepAsync("crm-3", async () =>
        {
            await AddActivityAsync(scene, "Tasks", "Omnichannel CRM", "Update Contact");
            await PanelFieldAsync(scene, "Contact", "Contact", 1800);
            await PanelFieldAsync(scene, "Fields to set", "Fields to set", 1800);
            await PanelFieldAsync(scene, "Publish a draft", "Publish a draft", 1800);
            await Panel(scene).Locator(".wfd-activity-panel-body").EvaluateAsync("e => e.scrollTop = e.scrollHeight");
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, Panel(scene).Locator("p, .hint, .alert").Filter(new() { HasTextString = "required fields" }).First, "Does not check required fields", 3200);
            await RemoveActivityAsync(scene);
        });
    }

    private static async Task RunsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator($"a:has-text('{RunsWorkflow}')").First);
            await scene.Page.Locator(".wfd-node").First.WaitForAsync();
            await scene.PauseAsync(1200);
            await HighlightForAsync(scene, scene.Page.Locator(".wfd-node.is-start").First, "Agent presence changed", 1700);
            await HighlightForAsync(scene, Node(scene, "Find Agent Numbers"), "Find Agent Numbers", 1700);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.telephony-soft-phone__toggle").First, pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("[data-contact-center-presence-toggle]").First, pauseAfter: 800);
            await scene.ClickAsync(scene.Page.Locator("[data-presence-status='Available']").First, pauseAfter: 1500);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.telephony-soft-phone__toggle").First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Instances/Index']").First);
            await scene.PauseAsync(800);
            await HighlightForAsync(scene, scene.Page.Locator("span.badge:has-text('Finished')").First, "Status", 2500);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Workflow/Details/']").First);
            await scene.PauseAsync(1000);
            await HighlightForAsync(scene, scene.Page.Locator("a:has-text('Restart'), button:has-text('Restart')").First, "Restart", 1000);
            await HighlightForAsync(scene, scene.Page.Locator("a:has-text('Delete'), button:has-text('Delete')").First, "Delete", 1000);
            await scene.NavigateAsync("/Admin/Settings/WorkflowTrimmingSettings");
            await scene.PauseAsync(500);
            await HighlightForAsync(scene, scene.Page.Locator("xpath=//label[starts-with(normalize-space(),'Retention period')]/parent::*").First, "Retention period", 1800);
        });
    }
}
