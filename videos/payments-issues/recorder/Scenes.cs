using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Payment Issues video, one method per "clip" of storyboard.json. The four issues are seeded outside the
/// capture with the recipe of the package (a payment issue is recorded only when a provider refuses an operation); see README.md.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-resolve", ResolveAsync),
    ];

    // Opens the groups of the admin menu that are closed, then clicks the item.
    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").First);
    }

    private static ILocator Issue(Scene scene, string title)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = title }).First;

    private static async Task PickStatusAsync(Scene scene, string option)
    {
        var filter = scene.Page.Locator(".btn-group.filter").First;
        await scene.ClickAsync(filter.Locator("button.dropdown-toggle"), pauseAfter: 900);
        var item = filter.Locator(".dropdown-menu.show a.dropdown-item").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(option)}\s*$") }).First;
        await scene.ClickAndWaitForNavigationAsync(item);
        await scene.PauseAsync(900);
    }

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("lst-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/payment-issues");
            await scene.PauseAsync(700);
            await ShowAsync(scene, scene.Page.Locator("p.text-muted").First, "What the page is for", 2600);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item.item .badge.text-bg-warning").First, "Needs attention", 1800);
        });

        await scene.StepAsync("lst-2", async () =>
        {
            var row = Issue(scene, "A refund failed");
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, row.Locator(".me-2").First, "What failed, and how much", 2200);
            await ShowAsync(scene, row.Locator(".admin-list-secondary").First, "What to do", 2400);
            await ShowAsync(scene, row.Locator(".admin-list-secondary.text-danger").First, "Why it failed", 2400);
        });

        await scene.StepAsync("lst-3", async () =>
        {
            var row = Issue(scene, "A refund failed");
            await ShowAsync(scene, row.Locator(".metadata").First, "Recorded, method, the provider's reference and what it belongs to", 5200);
        });

        await scene.StepAsync("lst-4", async () =>
        {
            await PickStatusAsync(scene, "Resolved");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item.item").First, "A resolved issue, with its note", 2400);
            await PickStatusAsync(scene, "Any status");
        });
    }

    private static async Task ResolveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/payment-issues");
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            var row = Issue(scene, "A refund failed");
            await row.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, row.Locator(".metadata .badge").Filter(new() { HasTextString = "pay_demo_1042" }).First, "The provider's reference", 4000);
        });

        await scene.StepAsync("res-2", async () =>
        {
            var row = Issue(scene, "A refund failed");
            await scene.TypeAsync(row.Locator("input[name=note]"), "Refunded in the dashboard", delay: 70);
            await scene.PauseAsync(600);
            await scene.ClickAsync(row.Locator("button[type=submit]"), pauseAfter: 1500);
            await scene.WaitForNavigationAsync(() => scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Mark Resolved\s*$") }).First, pauseAfter: 100));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("res-3", async () =>
        {
            // The list shows the open issues until asked otherwise, so the resolved row has left it: show every status.
            await PickStatusAsync(scene, "Any status");
            var row = Issue(scene, "A refund failed");
            await row.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, row.Locator(".badge").Filter(new() { HasTextString = "Resolved" }).First, "Resolved", 1800);
            await ShowAsync(scene, row.Locator(".admin-list-secondary").Last, "Your note", 1800);
            await scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "A refund failed" }).First.Locator("[data-bs-original-title^='Resolved by']").First.HoverAsync();
            await scene.PauseAsync(2500);
        });
    }
}
