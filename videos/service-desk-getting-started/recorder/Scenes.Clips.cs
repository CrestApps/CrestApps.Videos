using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ShowAsync(Scene scene, ILocator target, int pause = 900)
    {
        await scene.HighlightAsync(target);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item, .list-group-item.item, tr").Filter(new() { HasTextString = text }).First;

    private static ILocator SideLink(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator SideLinkLast(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button.nav-group-label").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).Last;

    // Clicks the entries of the admin menu in turn, such as Tools, Features.
    private static async Task MenuAsync(Scene scene, params string[] path)
    {
        for (var i = 0; i < path.Length; i++)
        {
            var link = i == 0 ? SideLink(scene, path[i]) : SideLinkLast(scene, path[i]);
            if (i < path.Length - 1)
            {
                // An open group stays open: clicking it again would close it.
                if (await link.GetAttributeAsync("aria-expanded") != "true")
                {
                    await scene.ClickAsync(link, pauseAfter: 700);
                }
            }
            else
            {
                await scene.ClickAndWaitForNavigationAsync(link);
                await scene.PauseAsync(700);
            }
        }
    }

    // Answers the question some actions ask in a dialog, if one is shown.
    private static async Task ConfirmAsync(Scene scene)
    {
        var ok = scene.Page.Locator(".modal.show").GetByRole(AriaRole.Button, new() { NameRegex = new Regex("^(Ok|OK|Yes|Run|Enable|Confirm)$") }).First;
        try
        {
            await ok.WaitForAsync(new() { Timeout = 4000 });
            await scene.ClickAsync(ok, pauseAfter: 600);
        }
        catch (TimeoutException)
        {
        }
    }

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Features");
            await scene.TypeAsync(Id(scene, "search-box"), "ticket", delay: 110);
            await scene.PauseAsync(1200);
            var tickets = scene.Page.Locator("li.list-group-item, .list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*Tickets\\b") }).First;
            await ShowAsync(scene, tickets, 2200);
            await scene.ClickAsync(scene.Page.Locator("#btn-enable-CrestApps_OrchardCore_Tickets"), pauseAfter: 800);
            await ConfirmAsync(scene);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("feat-2", async () =>
        {
            foreach (var term in new[] { "teams", "service levels", "timeline" })
            {
                await scene.Page.Locator("#search-box").FillAsync("");
                await scene.TypeAsync(Id(scene, "search-box"), term, delay: 90);
                await scene.PauseAsync(1700);
            }
        });
    }

    private static async Task MenuTourAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("menu-1", async () =>
        {
            await scene.ClickAsync(SideLink(scene, "Service Desk"), pauseAfter: 900);
            foreach (var name in new[] { "Tickets", "Boards", "Desks", "Statuses", "Priorities", "Views" })
            {
                await scene.MoveToAsync(SideLink(scene, name));
                await scene.PauseAsync(450);
            }

            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Tickets"));
            await scene.PauseAsync(1200);
            foreach (var pill in new[] { "Still being worked on", "My open tickets", "Unassigned", "Breaching soon", "Recently solved" })
            {
                await ShowAsync(scene, scene.Page.Locator("a, button, .nav-link").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(pill) + "\\b") }).First, 600);
            }
        });

        await scene.StepAsync("menu-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Boards"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Service desk"), 2200);
        });

        await scene.StepAsync("menu-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Desks"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, RowOf(scene, "Support"), 1500);
            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Statuses"));
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Priorities"));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("menu-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SideLink(scene, "Views"));
            await scene.PauseAsync(2000);
            await scene.ClickAsync(SideLink(scene, "Settings"), pauseAfter: 700);
            await scene.ClickAsync(SideLinkLast(scene, "Service Desk"), pauseAfter: 600);
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(3500);
        });
    }

    private static async Task RecipeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await MenuAsync(scene, "Tools", "Recipes");
            var row = RowOf(scene, "Help desk starter");
            await ShowAsync(scene, row, 2400);
            await scene.ClickAsync(row.Locator("a, button").Filter(new() { HasTextRegex = new Regex("^\\s*Run\\s*$") }).First, pauseAfter: 900);
            await ConfirmAsync(scene);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Desks");
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*IT\\b") }).First.Locator("a").First);
            await scene.PauseAsync(1000);
            var card = scene.Page.Locator(".card").Filter(new() { HasTextString = "Business Hours and Service Level" }).Last;
            await card.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await ShowAsync(scene, card, 2400);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Cancel"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Tickets");
            await scene.ClickAsync(Btn(scene, "New Ticket"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu a").Filter(new() { HasTextString = "IT request" }).First);
            await scene.PauseAsync(1200);
            var category = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Hardware" }).First;
            await scene.SelectAsync(category, "Hardware", pauseAfter: 900);
            var laptopSelect = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Laptop" });
            await scene.SelectAsync(laptopSelect.First, "Laptop", pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.GetByText("Laptop model").First, 1800);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Cancel"));
        });

        await scene.StepAsync("rec-4", async () =>
        {
            await MenuAsync(scene, "Design", "Workflows");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, scene.Page.GetByText("Escalate a ticket whose target is breached").First, 1500);
            await ShowAsync(scene, scene.Page.GetByText("Note a ticket reopened by its requester").First, 1500);
        });
    }

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        ILocator Perm(string text) => scene.Page.Locator($"tr[data-text='{text}']").First;
        ILocator Box(string text) => Perm(text).Locator("input[type=checkbox][id^='Checkbox']").First;

        await scene.StepAsync("role-1", async () =>
        {
            await MenuAsync(scene, "Access Control", "Roles");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "Support Agent").Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("input[type=search], input[placeholder*='earch']").First, "tickets", delay: 90);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("role-2", async () =>
        {
            await ShowAsync(scene, Perm("View all tickets"), 1200);
            await ShowAsync(scene, Perm("View the tickets of my teams"), 1200);
            await ShowAsync(scene, Perm("View the tickets assigned to me"), 1200);
            await scene.ClickAsync(Box("View the tickets of my teams"), pauseAfter: 900);
        });

        await scene.StepAsync("role-3", async () =>
        {
            foreach (var p in new[] { "Edit tickets", "Reply to tickets", "Add internal notes to tickets", "Assign tickets" })
            {
                await scene.ClickAsync(Box(p), pauseAfter: 700);
            }

            await ShowAsync(scene, Perm("Merge tickets"), 1100);
            await ShowAsync(scene, Perm("Delete tickets"), 1100);
        });

        await scene.StepAsync("role-4", async () =>
        {
            await Perm("View all tickets in Support").EvaluateAsync("e => e.scrollIntoView({ block: \'center\' })");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Perm("View the tickets of my teams in Support"), 2000);
        });

        await scene.StepAsync("role-5", async () =>
        {
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            var search = scene.Page.Locator("input[type=search], input[placeholder*='earch']").First;
            await search.ClickAsync();
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.TypeAsync("ticket", new() { Delay = 40 });
            await scene.PauseAsync(600);
            await Perm("Manage ticket settings").EvaluateAsync("e => e.scrollIntoView({ block: \'center\' })");
            await scene.PauseAsync(800);
            await ShowAsync(scene, Perm("Manage ticket settings"), 1100);
            await ShowAsync(scene, Perm("Manage shared ticket boards"), 1100);
            await ShowAsync(scene, Perm("Manage my own ticket boards"), 1100);
            await scene.ClickAsync(Box("Manage my own ticket boards"), pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(1500);
        });
    }

    private static async Task DeploymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await scene.ClickAsync(SideLink(scene, "Tools"), pauseAfter: 900);
            await scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = "Deployments" }).First.ClickAsync();
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href='/Admin/DeploymentPlan/Index']").First);
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Service desk setup" }).First);
            await scene.PauseAsync(900);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "ticket", delay: 100);
            await scene.PauseAsync(1700);
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "desks", delay: 100);
            await scene.PauseAsync(1700);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='type=TicketDesksDeploymentStep']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Create"));
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Btn(scene, "Add Step"), pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "statuses", delay: 100);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='type=TicketStatusesDeploymentStep']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Create"));
            await scene.PauseAsync(1500);
            await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(3000);
        });
    }
}
