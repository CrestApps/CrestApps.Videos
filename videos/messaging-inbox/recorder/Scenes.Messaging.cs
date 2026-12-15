using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // ----- Helpers of the messaging clips -----

    // A row of the list, found by a part of the name, number or text.
    private static ILocator Conversation(Scene scene, string text)
        => scene.Page.Locator("a.messaging-inbox-row").Filter(new() { HasTextString = text }).First;

    private static ILocator FilterButton(Scene scene) => scene.Page.Locator("button[data-bs-toggle='dropdown']:has(.fa-filter)").First;

    private static ILocator Envelope(Scene scene) => scene.Page.Locator("a[data-unread-toggle]").First;

    private static ILocator FavoritesStar(Scene scene) => scene.Page.Locator("a[data-favorites-toggle]").First;

    private static ILocator PencilButton(Scene scene) => scene.Page.Locator("a[title='New conversation' i]").First;

    private static ILocator Reply(Scene scene) => scene.Page.Locator("textarea[placeholder^='Reply']").First;

    private static ILocator ThreadButton(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex($@"^\s*{name}\s*$", RegexOptions.IgnoreCase) }).First;

    private static ILocator CustomerCard(Scene scene)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h5, h6").Filter(new() { HasTextString = "Customer" }) }).First;

    private static async Task OpenInboxAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.messaging-inbox-row", new() { Timeout = 30000 });
        await scene.PauseAsync(1500);
    }

    // Opens a conversation from the list: the page loads again with the thread beside the list.
    private static async Task OpenConversationAsync(Scene scene, string text, int pauseAfter = 1500)
    {
        await scene.ClickAndWaitForNavigationAsync(Conversation(scene, text));
        await scene.Page.Locator("[data-thread]").First.WaitForAsync();
        await scene.PauseAsync(pauseAfter);
    }

    // Simulates a text from a customer on the demo site (not recorded).
    private static void ReceiveText(string from, string text)
    {
        Process.Start(new ProcessStartInfo("python", $"C:/cavideo/r4/L6/post_sms.py {from} +14155550100 \"{text}\"") { CreateNoWindow = true, UseShellExecute = false });
    }

    // ----- Clips -----

    private static async Task OpenAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/messaging"), "Messaging > Inbox", 2200);
            await ShowAsync(scene, Conversation(scene, "Marcus Hill"), "Newest first, with the unread count", 2800);
            await scene.HighlightAsync(scene.Page.Locator("[data-inbox-rows]").First, "One row per customer");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("open-2", async () =>
        {
            var search = scene.Page.Locator("input[data-inbox-search]").First;
            await scene.TypeAsync(search, "0113", delay: 150);
            await scene.PauseAsync(2000);
            await search.FillAsync(string.Empty);
            await scene.PauseAsync(800);
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").First, "All, My, Favorites and Unassigned", 3600);

            var more = scene.Page.Locator(".dropdown-menu.show button").Filter(new() { HasTextString = "More Filters" }).First;

            if (await more.CountAsync() > 0)
            {
                await ShowAsync(scene, more, "More Filters", 2000);
            }

            await scene.HighlightAsync(scene.Page.Locator(".dropdown-menu.show").First);
            await scene.PauseAsync(800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("open-3", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("#messaging-available-toggle").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"), "Available", 3200);
        });

        await scene.StepAsync("open-4", async () =>
        {
            await scene.MoveToAsync(Envelope(scene));
            await scene.HighlightAsync(Envelope(scene), "Unread only");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(Envelope(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("[data-unread-filter-label]").First, "Unread", 2000);
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").First, "The counts follow the filter", 2600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(Envelope(scene));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("open-5", async () =>
        {
            await ShowAsync(scene, FavoritesStar(scene), "Favorites", 2600);
            await ShowAsync(scene, PencilButton(scene), "New conversation", 2600);
        });
    }

    private static async Task ReplyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rep-1", async () =>
        {
            await OpenConversationAsync(scene, "Marcus Hill", 1200);
            await ShowAsync(scene, scene.Page.Locator("a[data-linked-record]").First, "Name, a link to the record", 1800);
            await ShowAsync(scene, scene.Page.Locator("[data-linked-record-kind]").First, "Lead", 1500);
            await ShowAsync(scene, scene.Page.Locator("[data-customer-address]").First, "The customer's number", 1800);
            await OpenConversationAsync(scene, "Jamie Chen", 600);
            await ShowAsync(scene, scene.Page.Locator("[data-linked-record-kind]").First, "Contact", 1600);
            await OpenConversationAsync(scene, "Marcus Hill", 800);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("[data-conversation-owner]").First, "Where the conversation sits", 2600);
            await ShowAsync(scene, scene.Page.Locator("li.ms-auto").First, "Our number and the status", 2800);
        });

        await scene.StepAsync("rep-card", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*View Lead\s*$") }).First.Locator("xpath=ancestor::div[contains(@class,'card')][1]"), "Customer", 2600);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "View Lead" }).First, "View Lead", 1800);
            await OpenConversationAsync(scene, "Jamie Chen", 800);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Link, new() { Name = "View Account" }).First, "View Account", 1800);
            await OpenConversationAsync(scene, "Marcus Hill", 800);
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await ShowAsync(scene, ThreadButton(scene, "Claim"), "Claim", 1800);
            await scene.ClickAndWaitForNavigationAsync(ThreadButton(scene, "Claim"));
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("[data-conversation-owner]").First, "Assigned to you", 1800);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await scene.TypeAsync(Reply(scene), "Good news, your repair is ready.", delay: 40);
            await scene.Page.Keyboard.PressAsync("Shift+Enter");
            await scene.Page.Keyboard.TypeAsync("You can pick it up until 18:00.", new() { Delay = 40 });
            await scene.PauseAsync(1200);
            await scene.MoveToAsync(scene.Page.Locator("button.btn-dark.btn-sm").First);
            await scene.PauseAsync(500);
            await scene.WaitForNavigationAsync(() => scene.Page.Locator("button.btn-dark.btn-sm").First.ClickAsync());
        });

        await scene.StepAsync("rep-5", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("Good news, your repair is ready.").Last.Locator("xpath=ancestor::div[1]"), "Your message in the thread", 3000);
        });
    }

    private static async Task CloseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cls-1", async () =>
        {
            await OpenConversationAsync(scene, "555-0114", 1200);
            await ShowAsync(scene, ThreadButton(scene, "Close"), "Close", 1500);
            await scene.ClickAndWaitForNavigationAsync(ThreadButton(scene, "Close"));
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("cannot be replied to").First, "Closed", 2200);
        });

        await scene.StepAsync("cls-2", async () =>
        {
            await ShowAsync(scene, ThreadButton(scene, "Reopen"), "Reopen", 2400);
            await scene.ClickAndWaitForNavigationAsync(ThreadButton(scene, "Reopen"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("cls-3", async () =>
        {
            await ShowAsync(scene, ThreadButton(scene, "Mark Spam"), "Mark Spam", 3000);
        });
    }

    private static async Task FavoritesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fav-1", async () =>
        {
            await OpenConversationAsync(scene, "555-0113", 1200);
            await ShowAsync(scene, ThreadButton(scene, "Add to Favorites"), "Add to Favorites", 1800);
            await scene.ClickAndWaitForNavigationAsync(ThreadButton(scene, "Add to Favorites"));
            await scene.PauseAsync(900);
            await ShowAsync(scene, ThreadButton(scene, "Favorite"), "Favorite", 1500);
            await ShowAsync(scene, scene.Page.GetByRole(AriaRole.Button, new() { Name = "Remove From Favorites" }).First, "The same button on the Customer card", 2200);
        });

        await scene.StepAsync("fav-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(FavoritesStar(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("[data-inbox-rows], [data-inbox-favorites]").First, "Your favorites", 3000);
            await scene.ClickAndWaitForNavigationAsync(FavoritesStar(scene));
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("fav-3", async () =>
        {
            await OpenConversationAsync(scene, "555-0113", 1000);
            var attach = scene.Page.Locator("button[data-composer-attach]").First;
            await ShowAsync(scene, attach, "Attach pictures", 2400);
            await scene.MoveToAsync(attach);
            await scene.PauseAsync(2800);
        });
    }

    private static async Task NoticeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The inbox was opened before, so the account is tied to the queue.
        await scene.OpenAsync("/Admin/contact-center/queues");
        await scene.StartCaptureAsync();

        await scene.StepAsync("not-1", async () =>
        {
            var group = scene.Page.Locator("#left-nav button.messaging").First;
            await ShowAsync(scene, group, "Messaging, red while conversations wait", 2200);
            await scene.ClickAsync(group, pauseAfter: 900);
            await ShowAsync(scene, Menu(scene, "/Admin/messaging"), "Conversations waiting for you", 3000);
        });

        await scene.StepAsync("not-2", async () =>
        {
            ReceiveText("+14155550116", "Is the shop open on Sunday?");
            var open = scene.Page.Locator("a, button").Filter(new() { HasTextString = "Open conversation" }).First;
            await open.WaitForAsync(new() { Timeout = 25000 });
            await scene.PauseAsync(1200);
            await ShowAsync(scene, open.Locator("xpath=ancestor::*[contains(@class,'toast') or contains(@class,'alert') or contains(@class,'notification')][1]"), "A customer wrote", 2400);
            await scene.ClickAndWaitForNavigationAsync(open);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("not-3", async () =>
        {
            await scene.NavigateAsync("/Admin/messaging");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task NewConversationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(PencilButton(scene));
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".messaging-compose-line").First, "From: the number you send from", 3200);
        });

        await scene.StepAsync("new-2", async () =>
        {
            var to = scene.Page.Locator("button[data-id='recipient-select']").First;
            await scene.ClickAsync(to, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".bs-searchbox input:visible").First, "Jamie", delay: 90);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = "Jamie Chen" }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await ShowAsync(scene, scene.Page.Locator(".messaging-compose-line").Nth(1), "To", 1600);

            var toggle = scene.Page.Locator("#recipient-number-toggle");

            if (await toggle.IsVisibleAsync())
            {
                await scene.ClickAsync(toggle, pauseAfter: 700);
            }

            var other = scene.Page.Locator("input[placeholder^='Addresses not in your contacts']").First;
            await scene.TypeAsync(other, "+14155550120, +14155550121", delay: 60);
            await ShowAsync(scene, other.Locator("xpath=ancestor::div[contains(@class,'messaging-compose-line')][1]"), "Other", 1800);
        });

        await scene.StepAsync("new-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("textarea[placeholder^='Write your message']").First, "We close at noon on Friday.", delay: 40);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("One recipient starts a conversation").First, "Several recipients", 3600);
            await ShowAsync(scene, scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Send" }).Last, "Send", 1500);
        });
    }
}
