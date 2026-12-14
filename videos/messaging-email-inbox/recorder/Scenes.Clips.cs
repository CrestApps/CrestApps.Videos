using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Files = "C:/cavideo/r4/L4/files/";

    private static ILocator Conversation(Scene scene, string name)
        => scene.Page.Locator("a.messaging-item, a.list-group-item").Filter(new() { HasTextString = name }).First;

    private static async Task OpenConversationAsync(Scene scene, string name)
    {
        await scene.ClickAsync(Conversation(scene, name), pauseAfter: 400);
        await scene.Page.Locator("[data-composer], .messaging-message").First.WaitForAsync();
        await scene.PauseAsync(900);
    }

    private static ILocator MessageWithSubject(Scene scene, string subject)
        => scene.Page.Locator(".messaging-message").Filter(new() { Has = scene.Page.Locator("[data-message-subject]", new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(subject) + "\\s*$") }) }).First;

    private static ILocator Thread(Scene scene) => scene.Page.Locator(".messaging-message").First.Locator("xpath=ancestor::div[contains(@class,'overflow-y-auto') or contains(@class,'overflow-auto')][1]");

    private static async Task OpenInboxAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/messaging");
        await scene.PauseAsync(1500);
    }

    private static async Task TypeSlowAsync(Scene scene, ILocator field, string text, int delay = 28)
    {
        await scene.ClickAsync(field, pauseAfter: 200);
        await scene.TypeAsync(field, text, delay);
        await scene.PauseAsync(300);
    }

    // Opens the picker of a field (a selectpicker) and chooses an entry by its text.
    private static async Task PickAsync(Scene scene, string dataId, string text, string? search = null)
    {
        var button = scene.Page.Locator($"button[data-id='{dataId}']");
        await button.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(button, pauseAfter: 500);

        if (search is not null)
        {
            await scene.Page.Keyboard.TypeAsync(search, new() { Delay = 60 });
            await scene.PauseAsync(1500);
        }

        var item = button.Locator("xpath=following-sibling::div[contains(@class,'dropdown-menu')]").Locator("li a").Filter(new() { HasTextRegex = new Regex("^" + (char)92 + "s*" + Regex.Escape(text)) }).First;
        await item.WaitForAsync();
        await scene.ClickAsync(item, pauseAfter: 600);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
    }

    // ---- 03-find ----------------------------------------------------------------------------------------------

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await ShowManyAsync(scene, 1500, scene.Page.Locator(".messaging-item, a.list-group-item").First.Locator("xpath=ancestor::div[contains(@class,'list-group')][1]"));
            var filter = scene.Page.Locator("button[title='All conversations']");
            await scene.ClickAsync(filter, pauseAfter: 900);
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".dropdown-menu.show").First);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = Exact("Email") }).First, pauseAfter: 1200);
        });

        await scene.StepAsync("open-2", async () =>
        {
            await OpenConversationAsync(scene, "Jamie Chen");
            var header = scene.Page.Locator("a[title='Open this contact']").First.Locator("xpath=ancestor::div[contains(@class,'border-bottom') or contains(@class,'p-3')][1]");
            await ShowManyAsync(scene, 1800, scene.Page.Locator("a[title='Open this contact']").First.Locator("xpath=../.."));
            await ShowManyAsync(scene, 1800, scene.Page.Locator("a.nav-link.active", new() { HasTextString = "Email" }).First.Locator("xpath=ancestor::ul[1]"));
            await ShowManyAsync(scene, 2000, scene.Page.GetByText("Our address").First);
        });

        await scene.StepAsync("open-3", async () =>
        {
            await ShowManyAsync(scene, 2000, scene.Page.Locator("a[title=\"Open this contact's account.\"]").First.Locator("xpath=ancestor::div[contains(@class,'card') or contains(@class,'border')][1]"));
            await scene.ClickAsync(Conversation(scene, "alex.rivera"), pauseAfter: 500);
            await scene.Page.GetByText("No contact or lead matches").First.WaitForAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2200, scene.Page.GetByText("No contact or lead matches").First.Locator("xpath=ancestor::div[contains(@class,'card') or contains(@class,'border')][1]"));
        });
    }

    // ---- 04-read ----------------------------------------------------------------------------------------------

    private static async Task ReadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("read-1", async () =>
        {
            await OpenConversationAsync(scene, "Jamie Chen");
            var first = MessageWithSubject(scene, "Order 1042 arrived damaged");
            await first.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 1600, first.Locator("[data-message-subject]"));
            await ShowManyAsync(scene, 1800, first.Locator("xpath=.//div[contains(@class,'justify-content-between')]"));
        });

        await scene.StepAsync("read-2", async () =>
        {
            var second = MessageWithSubject(scene, "Re: Order 1042 arrived damaged");
            await second.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1600, second);
            await scene.ClickAsync(second.Locator("summary"), pauseAfter: 2200);
        });

        await scene.StepAsync("read-3", async () =>
        {
            var first = MessageWithSubject(scene, "Order 1042 arrived damaged");
            await first.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowManyAsync(scene, 1700, first.Locator(".messaging-attachment"));
            var file = first.Locator(".messaging-file").First;
            await scene.MoveToAsync(file);
            await ShowManyAsync(scene, 2400, file);
        });

        await scene.StepAsync("read-4", async () =>
        {
            await scene.ClickAsync(Conversation(scene, "Dana Brooks"), pauseAfter: 600);
            await scene.Page.Locator("[data-message-automatic]").First.WaitForAsync();
            await scene.PauseAsync(600);
            var badge = scene.Page.Locator("[data-message-automatic]").First;
            await scene.MoveToAsync(badge);
            await ShowManyAsync(scene, 2800, badge);
        });
    }

    // ---- 05-reply ---------------------------------------------------------------------------------------------

    private static async Task ReplyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await OpenConversationAsync(scene, "Jamie Chen");
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Claim", Exact = true }), pauseAfter: 1200);
            await scene.Page.Locator("input[name=subject]").WaitForAsync();
            await ShowManyAsync(scene, 2200, scene.Page.Locator("input[name=subject]"), scene.Page.Locator("textarea[name=body]"));
        });

        await scene.StepAsync("rep-2", async () =>
        {
            var picker = scene.Page.Locator("select[data-template-picker]");
            await picker.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(picker, "Return policy", pauseAfter: 1200);
            var body = scene.Page.Locator("textarea[name=body]");
            await scene.ClickAsync(body, pauseAfter: 200);
            await scene.Page.Keyboard.PressAsync("Control+Home");
            await scene.Page.Keyboard.TypeAsync("Hi Jamie, sorry about the box.", new() { Delay = 30 });
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            var clip = scene.Page.Locator("[data-composer-attach]");
            await scene.MoveToAsync(clip);
            await scene.PauseAsync(500);
            var chooser = await scene.Page.RunAndWaitForFileChooserAsync(() => clip.ClickAsync());
            await chooser.SetFilesAsync(Files + "return-label.pdf");
            await scene.Page.Locator("[data-composer-previews]:not(.d-none)").WaitForAsync();
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("[data-composer-previews]"));
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("textarea[name=body]"), pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Control+Enter");
            await scene.Page.Locator(".messaging-message").Filter(new() { HasTextString = "sorry about the box" }).First.WaitForAsync();
            await scene.PauseAsync(1500);
            var sent = scene.Page.Locator(".messaging-message").Filter(new() { HasTextString = "sorry about the box" }).Last;
            await sent.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3200, sent);
        });
    }

    // ---- 06-compose -------------------------------------------------------------------------------------------

    private static async Task ComposeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a[title='New Conversation']").First, pauseAfter: 900);
            await scene.Page.Locator("button[data-id='endpoint-select']").WaitForAsync();
            await PickAsync(scene, "endpoint-select", "Contoso Support");
            await scene.Page.Locator("[data-messaging-subject-line]:not(.d-none)").WaitForAsync();
            await ShowManyAsync(scene, 1800, scene.Page.Locator("[data-messaging-subject-line]"));
        });

        await scene.StepAsync("new-2", async () =>
        {
            await PickAsync(scene, "recipient-select", "Dana Brooks", "Dana");
            var other = scene.Page.Locator("#Recipients");
            await TypeSlowAsync(scene, other, "pat.morgan@example.com");
            await ShowManyAsync(scene, 1800, other.Locator("xpath=.."));
            await ShowManyAsync(scene, 2200, scene.Page.GetByText("One recipient starts a conversation").First);
            await other.FillAsync("");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("new-3", async () =>
        {
            await TypeSlowAsync(scene, scene.Page.Locator("#Subject"), "Your return label");
            await TypeSlowAsync(scene, scene.Page.Locator("#Body"), "Hi Dana, your return label is on its way.");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Send')").Last);
            await scene.PauseAsync(2500);
        });
    }
}
