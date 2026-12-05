using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // Searches a list whose box filters it as it is typed (Features, Recipes, Background Tasks).
    private static async Task SearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("input[type=search], #search-box").First;
        await scene.ClickAsync(box, pauseAfter: 200);

        // The Features page filters 500 items at every key, so the text goes in at once, with the wait cut out.
        await scene.OffCameraAsync(async () =>
        {
            await box.FillAsync(text);
            await Task.Delay(1500);
        }, 300);
        await scene.PauseAsync(500);
    }

    // Searches a list that filters when Enter is pressed (Background Tasks).
    private static async Task SearchSubmitAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("input[type=search], #search-box").First;
        await box.FillAsync("");
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.TypeAsync(box, text, 40);
        await scene.WaitForNavigationAsync(() => box.PressAsync("Enter"));
        await scene.PauseAsync(600);
    }

    // A feature of the Features page by its name (the name is shown twice in the row, so it must be followed by itself).
    private static ILocator Feature(Scene scene, string name)
        => scene.Page.Locator("li, .list-group-item").Filter(new() { HasTextRegex = new Regex(@"^\s*(Select\s*)?" + Regex.Escape(name) + @"\s+" + Regex.Escape(name) + @"(\s|$)"), Visible = true }).First;

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SearchAsync(scene, "Agentic Commerce");
            var feature = Feature(scene, "Agentic Commerce");
            await ShowAsync(scene, feature, 1500);
            await scene.ClickAsync(feature.Locator("button.badge-show-more").First, pauseAfter: 1200);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("feat-2", async () =>
        {
            await SearchAsync(scene, "Commerce Protocol");
            await ShowAsync(scene, Feature(scene, "Universal Commerce Protocol"), 2200);
            await ShowAsync(scene, Feature(scene, "Agentic Commerce Protocol"), 2200);
        });

        await scene.StepAsync("feat-3", async () =>
        {
            await SearchAsync(scene, "UCP");
            await ShowAsync(scene, Feature(scene, "UCP Catalog and Cart"), 2400);
            await ShowAsync(scene, Feature(scene, "UCP Account Linking"), 2400);
        });

        await scene.StepAsync("feat-4", async () =>
        {
            await SearchAsync(scene, "UCP over");
            await ShowAsync(scene, Feature(scene, "UCP over MCP"), 1500);
            await ShowAsync(scene, Feature(scene, "UCP over A2A"), 1500);
            await SearchAsync(scene, "ACP over");
            await ShowAsync(scene, Feature(scene, "ACP over MCP"), 1500);
            await SearchAsync(scene, "Agent P");
            await ShowAsync(scene, Feature(scene, "Agent Product Feeds"), 2200);
            await ShowAsync(scene, Feature(scene, "Agent Payments Protocol (Preview)"), 2200);
        });
    }

    private static async Task RecipesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchAsync(scene, "agentic");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Agentic commerce: sample" }).First, 2200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "UCP account linking" }).First, 1800);
            await scene.ClickAsync(scene.Page.Locator("#btn-run-AgenticCommerceSample"), pauseAfter: 1200);
            var confirm = scene.Page.Locator(".modal.show .btn-primary, .modal.show .btn-danger, .modal.show button.btn-success").First;

            if (await confirm.IsVisibleAsync())
            {
                await scene.ClickAsync(confirm, pauseAfter: 300);
                await scene.OffCameraAsync(async () =>
                {
                    await Task.Delay(1500);
                    await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                }, 300);
            }

            await scene.PauseAsync(1500);
            await GoToAsync(scene, "AI Agents", "Commerce");
            await ShowAsync(scene, Row(scene, "Test agent platform"), 2500);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SearchAsync(scene, "Test payments");
            await ShowAsync(scene, Feature(scene, "Test payments"), 4000);
        });
    }

    // Puts a value in a field with a click and one fill (the typing of a long form would be minutes of video).
    private static async Task QuickSetAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.FillAsync(value);
        await scene.PauseAsync(300);
    }

    private static async Task QuickTickAsync(Scene scene, string id)
    {
        var box = scene.Page.Locator("#" + id);
        await box.ScrollIntoViewIfNeededAsync();

        if (!await box.IsCheckedAsync())
        {
            await scene.ClickAsync(box, pauseAfter: 300);
        }
    }

    // Runs a recipe of the Recipes page: its Run button, and the confirmation if the page asks for one.
    private static async Task RunRecipeAsync(Scene scene, string id)
    {
        await scene.ClickAsync(scene.Page.Locator("#btn-run-" + id), pauseAfter: 1200);
        var confirm = scene.Page.Locator(".modal.show .btn-primary, .modal.show .btn-danger, .modal.show button.btn-success").First;

        if (await confirm.IsVisibleAsync())
        {
            await scene.ClickAsync(confirm, pauseAfter: 300);
            await scene.OffCameraAsync(async () =>
            {
                await Task.Delay(1500);
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
        }
    }

    // A permission of the role editor by its name: its row of the table.
    private static ILocator Permission(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { HasTextString = name, Visible = true }).First;

    private static async Task EditRoleAsync(Scene scene, string role)
    {
        var edit = Row(scene, role).Locator("a").Filter(new() { HasTextString = "Edit" }).First;
        await scene.ClickAndWaitForNavigationAsync(edit);
        await scene.PauseAsync(500);
    }

    private static async Task PermissionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("perm-1", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await EditRoleAsync(scene, "Store manager");
            await SearchAsync(scene, "agent");
            await ShowAsync(scene, Permission(scene, "Manage AI agent platforms"), 2500);
        });

        await scene.StepAsync("perm-2", async () =>
        {
            await ShowAsync(scene, Permission(scene, "Manage agentic commerce settings"), 2000);
            await ShowAsync(scene, Permission(scene, "Manage agent product feeds"), 2000);
            await GoToAsync(scene, "Roles", "Access Control");
            await EditRoleAsync(scene, "Administrator");
            await ShowAsync(scene, scene.Page.Locator(".alert").Filter(new() { HasTextString = "comprehensive access", Visible = true }).First, 2500);
        });

        await scene.StepAsync("perm-3", async () =>
        {
            await GoToAsync(scene, "Users", "Access Control");
            await scene.PauseAsync(2500);
            await GoToAsync(scene, "AI Agents", "Commerce");
            await ShowAsync(scene, Row(scene, "Tailspin Shopper"), 2500);
        });
    }

    private static async Task LinkingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("link-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchAsync(scene, "agentic");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "UCP account linking" }).First, 2000);
            await RunRecipeAsync(scene, "AgenticCommerceAccountLinking");
            await scene.PauseAsync(1000);
            await GoToAsync(scene, "Features", "Tools");
            await SearchAsync(scene, "UCP Account Linking");
            await ShowAsync(scene, Feature(scene, "UCP Account Linking"), 2500);
        });

        await scene.StepAsync("link-2", async () =>
        {
            await GoToAsync(scene, "Applications", "Access Control", "OpenID Connect");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New application", Visible = true }).First);
            await QuickSetAsync(scene, scene.Page.Locator("#DisplayName"), "Tailspin Shopper");
            await scene.SelectAsync(scene.Page.Locator("#Type"), "Public client");
            await QuickSetAsync(scene, scene.Page.Locator("#ClientId"), "tailspin-shopper");
            await QuickTickAsync(scene, "AllowAuthorizationCodeFlow");
            await QuickTickAsync(scene, "RequireProofKeyForCodeExchange");
            await QuickSetAsync(scene, scene.Page.Locator("#RedirectUris"), "https://shopper.tailspin.example.com/callback");
                        await QuickTickAsync(scene, "ScopeEntries_4__Selected");
            await QuickTickAsync(scene, "ScopeEntries_5__Selected");
            await QuickTickAsync(scene, "ScopeEntries_6__Selected");
            await SaveAsync(scene);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Tailspin Shopper" }).First, 2000);
        });

        await scene.StepAsync("link-3", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await EditPlatformAsync(scene, "Tailspin Shopper");
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await SetAsync(scene, scene.Page.Locator("#AgentPlatform_OAuthClientId"), "tailspin-shopper");
            await SaveAsync(scene);
            await ShowAsync(scene, Row(scene, "Tailspin Shopper"), 2000);
        });
    }

    private static async Task TasksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("task-1", async () =>
        {
            await GoToAsync(scene, "Background Tasks", "Tools");
            await SearchSubmitAsync(scene, "Agent checkout");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Agent checkout expiry" }).First, 4500);
        });

        await scene.StepAsync("task-2", async () =>
        {
            await SearchSubmitAsync(scene, "Signing key");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Signing key rotation" }).First, 3500);
            await SearchSubmitAsync(scene, "Agent product");
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Agent product feeds push" }).First, 3500);
        });
    }

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dep-1", async () =>
        {
            await GoToAsync(scene, "Plans", "Tools", "Deployments");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Manage Steps", Visible = true }).First);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Add Step", Visible = true }).First, pauseAfter: 900);
            var filter = scene.Page.Locator(".modal.show #search-box");
            await scene.ClickAsync(filter, pauseAfter: 200);
            await scene.TypeAsync(filter, "AI agent", 60);
            await scene.PauseAsync(700);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { HasTextString = "AI agent platforms", Visible = true }).First;
            await ShowAsync(scene, card, 2800);
            await scene.ClickAndWaitForNavigationAsync(card.Locator("a, button").Filter(new() { HasTextString = "Add" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.btn-primary[type=submit]").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await GoToAsync(scene, "AI Agents", "Commerce");
            await EditPlatformAsync(scene, "Tailspin Shopper");
            await Heading(scene, "How It Signs In").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("label, div").Filter(new() { HasTextRegex = new Regex(@"^\s*API key") }).Last, 3000);
            await Heading(scene, "Payments and Order Updates").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, scene.Page.Locator("div").Filter(new() { HasTextRegex = new Regex(@"^\s*Signing secret") }).Last, 3000);
        });
    }

    private static async Task DashboardAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("dash-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Manage Dashboard" }).First);
            await scene.ClickAsync(scene.Page.Locator("a.dropdown-toggle, button.dropdown-toggle").Filter(new() { HasTextString = "Add Widget" }).First, pauseAfter: 600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextRegex = new Regex(@"^\s*Sales Summary\s*$") }).First);
            await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), "Agent sales");
            await scene.SelectAsync(scene.Page.Locator("#SalesSummaryPart_Channel"), "Orders placed by AI agents", 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish']").First);
            await scene.PauseAsync(1200);
            await scene.NavigateAsync("/Admin");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/ai/profile/create");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tool-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex(@"^\s*Capabilities\s*$"), Visible = true }).First, pauseAfter: 700);
            var box = scene.Page.GetByPlaceholder("Search tools...");
            await box.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(box, pauseAfter: 200);
            await scene.TypeAsync(box, "agent", 90);
            await scene.PauseAsync(900);
            var heading = scene.Page.Locator("h1, h2, h3, h4, h5, h6, legend, .fw-bold").Filter(new() { HasTextRegex = new Regex(@"^\s*Agentic Commerce\s*$"), Visible = true }).First;
            await ShowAsync(scene, heading, 1500);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "List Agent Checkouts" }).First, 1800);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Get Agent Feed Status" }).First, 1800);
            await ShowAsync(scene, scene.Page.Locator("label").Filter(new() { HasTextString = "Push Agent Feeds" }).First, 1800);
        });
    }
}
