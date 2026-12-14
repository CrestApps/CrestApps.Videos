using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string WeeklyNewsId = "4km7h9cesb3tqtf5zw14fy0q54";

    private static ILocator MemberRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    // The value of a row of a member's page (a term and its description), highlighted together.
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

    private static async Task<string> MemberUrlAsync(Scene scene, string address)
    {
        await scene.OpenAsync($"/Admin/mailing-lists/{WeeklyNewsId}/members");
        var href = await MemberRow(scene, address).Locator("a:has-text('View')").First.GetAttributeAsync("href");
        return href!;
    }

    // Opens a filter of the members page (a picker) and chooses a value; the page reloads with it.
    private static ILocator FilterGroup(Scene scene, string header)
        => scene.Page.Locator("div.btn-group.filter").Filter(new() { Has = scene.Page.Locator($"select[aria-label='{header}']") }).First;

    private static async Task OpenFilterAsync(Scene scene, string header, int pause = 2200)
    {
        await scene.ClickAsync(FilterGroup(scene, header).Locator("button.dropdown-toggle"), pauseAfter: pause);
    }

    private static async Task ChooseFilterAsync(Scene scene, string header, string text)
    {
        var item = FilterGroup(scene, header).Locator("ul.dropdown-menu a").Filter(new() { HasTextRegex = new Regex(Regex.Escape(text)) }).First;
        await scene.MoveToAsync(item);
        await scene.PauseAsync(400);
        await scene.WaitForNavigationAsync(() => item.ClickAsync());
        await scene.PauseAsync(1200);
    }

    private static async Task ConfirmDialogAsync(Scene scene, int showFor)
    {
        var ok = scene.Page.Locator(".modal.show button:has-text('Ok'), .modal.show .btn-danger").First;
        await ok.WaitForAsync();
        await scene.PauseAsync(showFor);
        await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(ok, pauseAfter: 200));
        await scene.PauseAsync(1500);
    }

    // ---- 03-find ----------------------------------------------------------------------------------------------

    private static async Task FindAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        var search = scene.Page.Locator("#search-box");

        await scene.StepAsync("find-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Weekly News" }).First.Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("find-2", async () =>
        {
            await ShowManyAsync(scene, 3500, MemberRow(scene, "marcus.hill@example.com"));
        });

        await scene.StepAsync("find-3", async () =>
        {
            await SetAsync(scene, search, "priya");
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(1600);
            await search.FillAsync("");
            await scene.WaitForNavigationAsync(() => scene.Page.Keyboard.PressAsync("Enter"));
            await scene.PauseAsync(800);
            await OpenFilterAsync(scene, "Show");
            await ChooseFilterAsync(scene, "Show", "Pending");
            await scene.PauseAsync(1500);
            await OpenFilterAsync(scene, "Show", 600);
            await ChooseFilterAsync(scene, "Show", "All members");
        });

        await scene.StepAsync("find-4", async () =>
        {
            await OpenFilterAsync(scene, "Joined through");
            await ChooseFilterAsync(scene, "Joined through", "Sign-up widget");
            await scene.PauseAsync(1000);
            await OpenFilterAsync(scene, "Signed up at", 1800);
            await ChooseFilterAsync(scene, "Signed up at", "footer");
            await scene.PauseAsync(1500);
            await OpenFilterAsync(scene, "Joined through", 400);
            await ChooseFilterAsync(scene, "Joined through", "All sources");
            await OpenFilterAsync(scene, "Signed up at", 400);
            await ChooseFilterAsync(scene, "Signed up at", "All sign-up places");
        });
    }

    // ---- 04-details -------------------------------------------------------------------------------------------

    private static async Task DetailsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/mailing-lists/{WeeklyNewsId}/members");
        await scene.StartCaptureAsync();

        await scene.StepAsync("det-1", async () =>
        {
            await ClickCutAsync(scene, MemberRow(scene, "marcus.hill@example.com").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await ShowTermsAsync(scene, 3500, "E-mail", "Name", "Status", "Status since", "Address verified", "Joined through", "Signed up at");
        });

        await scene.StepAsync("det-2", async () =>
        {
            await ShowTermsAsync(scene, 3000, "Tags", "Last subscribed", "Last unsubscribed", "Provider");
        });

        await scene.StepAsync("det-3", async () =>
        {
            await Heading(scene, "Evidence of consent").ScrollIntoViewIfNeededAsync();
            await ShowTermsAsync(scene, 3500, "Agreed", "Where", "Text agreed to", "Text version");
        });

        await scene.StepAsync("det-4", async () =>
        {
            await ShowTermsAsync(scene, 4000, "From address", "Browser");
        });

        await scene.StepAsync("det-5", async () =>
        {
            await ShowTermsAsync(scene, 3500, "Confirmation e-mail sent", "Confirmed", "Confirmed from address", "Confirmed with browser");
        });

        await scene.StepAsync("det-6", async () =>
        {
            await scene.Page.Locator(".card-header:has-text('History')").First.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 600, 6);
            await ShowManyAsync(scene, 2500, scene.Page.Locator("a:has-text('Download Proof of Consent')").First);
        });
    }

    // ---- 05-add -----------------------------------------------------------------------------------------------

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var marcus = await MemberUrlAsync(scene, "marcus.hill@example.com");
        await scene.OpenAsync(marcus);
        await scene.StartCaptureAsync();

        await scene.StepAsync("add-1", async () =>
        {
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Back')").Last);
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Add Member')").First);
            await scene.PauseAsync(700);
            await SetAsync(scene, scene.Page.Locator("#Email"), "morgan.diaz@example.com");
            await SetAsync(scene, scene.Page.Locator("#Name"), "Morgan Diaz");
        });

        await scene.StepAsync("add-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ConsentNote"), "Signed up on paper at the trade fair");
            await ShowManyAsync(scene, 2200, Block(scene, "ConsentNote"));
        });

        await scene.StepAsync("add-3", async () =>
        {
            await TickAsync(scene, "ConsentConfirmed");
            await ShowManyAsync(scene, 2000, Block(scene, "ConsentConfirmed"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Add')").First);
            await scene.PauseAsync(2500);
        });
    }

    // ---- 06-actions -------------------------------------------------------------------------------------------

    private static async Task ActionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var priya = await MemberUrlAsync(scene, "priya.patel@example.com");
        await scene.OpenAsync(priya);
        await scene.StartCaptureAsync();

        await scene.StepAsync("act-1", async () =>
        {
            var send = scene.Page.Locator("button:has-text('Send a New Link'), a:has-text('Send a New Link')").First;
            await ShowManyAsync(scene, 1800, send);
            await scene.ClickAsync(send, pauseAfter: 600);

            var ok = scene.Page.Locator(".modal.show button:has-text('Ok'), .modal.show .btn-danger").First;

            if (await ok.CountAsync() > 0)
            {
                await scene.PauseAsync(1200);
                await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(ok, pauseAfter: 200));
            }

            await scene.PauseAsync(1800);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("button:has-text('Unsubscribe'), a:has-text('Unsubscribe')").Last);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Back')").Last);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("act-2", async () =>
        {
            await scene.ClickAsync(MemberRow(scene, "dana.brooks@example.com").Locator("input[type=checkbox]"), pauseAfter: 500);
            await scene.ClickAsync(MemberRow(scene, "chris.wong@example.com").Locator("input[type=checkbox]"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#bulk-action-menu-button"), pauseAfter: 2800);
            await scene.ClickAsync(scene.Page.Locator("a[data-action=Unsubscribe]"), pauseAfter: 800);
            await ConfirmDialogAsync(scene, 1500);
            await scene.PauseAsync(2500);
        });
    }

    // ---- 07-erase ---------------------------------------------------------------------------------------------

    private static async Task EraseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync($"/Admin/mailing-lists/{WeeklyNewsId}/members");
        await scene.StartCaptureAsync();

        await scene.StepAsync("era-1", async () =>
        {
            var row = MemberRow(scene, "taylor.kim@example.com");
            await ShowManyAsync(scene, 1200, row);
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 900);
            await scene.ClickAsync(row.Locator("a.dropdown-item:has-text('Erase')"), pauseAfter: 600);
            await scene.Page.Locator(".modal.show").First.WaitForAsync();
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("era-2", async () =>
        {
            await ConfirmDialogAsync(scene, 1200);
            await scene.PauseAsync(3000);
        });
    }
}
