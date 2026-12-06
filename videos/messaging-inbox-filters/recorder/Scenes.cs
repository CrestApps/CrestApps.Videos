using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Messaging: Inbox Filters" video, one method per "clip" of storyboard.json. They run on the Contoso
/// site described in README.md (eight texts, Jamie Chen holding three Support conversations, Priya Patel one Sales
/// conversation). admin is the only user who signs in, and nothing is changed: the filters live in the page address.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-menu", MenuAsync),
        ("04-more", MoreAsync),
        ("05-clear", ClearAsync),
    ];

    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static ILocator FilterButton(Scene scene) => scene.Page.Locator("button:has(.fa-filter)").First;

    private static ILocator UnreadButton(Scene scene) => scene.Page.Locator("a[title^='Show']:has(.fa-envelope), a[title='Show unread conversations only'], a[title='Show all conversations']").First;

    private static ILocator FilterMenu(Scene scene) => scene.Page.Locator(".dropdown-menu.show").First;

    private static ILocator Pickers(Scene scene) => scene.Page.Locator("#messaging-filter-agent").Locator("xpath=ancestor::div[contains(@class,'row') or contains(@class,'d-flex') or contains(@class,'mb-')][1]");

    private static ILocator Picker(Scene scene, string id) => scene.Page.Locator("#messaging-filter-" + id);

    private static ILocator Chips(Scene scene) => scene.Page.Locator("[data-inbox-narrowing-chips]").First;

    private static ILocator Rows(Scene scene) => scene.Page.Locator("a.list-group-item");

    private static ILocator MenuItem(Scene scene, string text) => FilterMenu(scene).GetByText(text).First;

    private static async Task OpenInboxAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/messaging");
        await scene.Page.WaitForSelectorAsync("a.list-group-item", new() { Timeout = 30000 });
        await scene.PauseAsync(1200);
    }

    // A picker reloads the list by itself when its choice changes: wait until the new list is in.
    private static async Task PickAsync(Scene scene, string id, string label)
    {
        await scene.SelectAsync(Picker(scene, id), label, pauseAfter: 400);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.PauseAsync(1500);
    }

    private static async Task OpenMoreFiltersAsync(Scene scene)
    {
        await scene.ClickAsync(FilterButton(scene), pauseAfter: 600);
        await scene.ClickAsync(MenuItem(scene, "More Filters"), pauseAfter: 900);
    }

    // Applies the pickers without the camera, so a clip can start from a narrowed list.
    private static async Task NarrowQuietlyAsync(Scene scene, params (string Id, string Label)[] picks)
    {
        await FilterButton(scene).ClickAsync();
        await MenuItem(scene, "More Filters").ClickAsync();
        await scene.PauseAsync(500);

        foreach (var (id, label) in picks)
        {
            await Picker(scene, id).SelectOptionAsync(new SelectOptionValue { Label = label });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
        }
    }

    private static async Task MenuAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("menu-1", async () =>
        {
            await ShowAsync(scene, Menu(scene, "/Admin/messaging"), "Messaging > Inbox", 1800);
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 900);
            await scene.HighlightAsync(FilterMenu(scene), "Each view shows its count");
            await scene.PauseAsync(1800);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("menu-2", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
            await scene.HighlightAsync(UnreadButton(scene), "Unread only");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(UnreadButton(scene));
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(UnreadButton(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("menu-3", async () =>
        {
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 600);
            await scene.ClickAsync(MenuItem(scene, "More Filters"), pauseAfter: 900);
            await ShowAsync(scene, Pickers(scene), "Assigned to, Queue, Campaign", 2600);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task MoreAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("more-1", async () =>
        {
            await OpenMoreFiltersAsync(scene);
            await scene.HighlightAsync(Picker(scene, "agent"), "Assigned to");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await PickAsync(scene, "agent", "Jamie Chen");
        });

        await scene.StepAsync("more-2", async () =>
        {
            await ShowAsync(scene, Chips(scene), "A chip for each filter", 2000);
            await ShowAsync(scene, FilterButton(scene), "The button turns solid", 2000);
        });

        await scene.StepAsync("more-3", async () =>
        {
            await scene.HighlightAsync(Picker(scene, "queue"), "Queue");
            await scene.PauseAsync(1400);
            await scene.ClearHighlightsAsync();
            await PickAsync(scene, "queue", "Support");
            await ShowAsync(scene, Chips(scene), "Both filters apply", 2200);
        });

        await scene.StepAsync("more-4", async () =>
        {
            await scene.ClickAsync(Rows(scene).First, pauseAfter: 2200);
            await scene.HighlightAsync(Chips(scene), "The filters stay");
            await scene.PauseAsync(2200);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task ClearAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInboxAsync(scene);
        await NarrowQuietlyAsync(scene, ("agent", "Jamie Chen"), ("queue", "Support"));
        await scene.StartCaptureAsync();

        await scene.StepAsync("clear-1", async () =>
        {
            await scene.HighlightAsync(Chips(scene).Locator("a", new() { HasTextString = "Jamie Chen" }).First, "Remove this filter");
            await scene.PauseAsync(1600);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Chips(scene).Locator("a", new() { HasTextString = "Jamie Chen" }).First, pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("clear-2", async () =>
        {
            await PickAsync(scene, "campaign", "Spring Tune-Up");
            await ShowAsync(scene, scene.Page.GetByText("No conversations match these filters.").First, "Nothing matches", 2200);
        });

        await scene.StepAsync("clear-3", async () =>
        {
            await scene.HighlightAsync(scene.Page.GetByText("Clear the filters").First, "Clear the filters");
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.GetByText("Clear the filters").First, pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("clear-4", async () =>
        {
            await scene.ClickAsync(FilterButton(scene), pauseAfter: 600);
            await scene.ClickAsync(MenuItem(scene, "Unassigned"), pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
            await OpenMoreFiltersAsync(scene);
            await PickAsync(scene, "queue", "Support");
            await ShowAsync(scene, Chips(scene), "Unassigned, in Support", 2200);
        });

        await scene.ClearHighlightsAsync();
    }
}
