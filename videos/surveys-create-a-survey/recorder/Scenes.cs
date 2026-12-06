using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Surveys "create a survey" video, one method per "clip" of storyboard.json. They start from the
/// Contoso site described in README.md and run in order: 04-create makes Store visit feedback, the clips after it use it.
/// admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-features", FeaturesAsync),
        ("04-create", CreateAsync),
        ("05-pages", PagesAsync),
        ("06-list", ListAsync),
        ("07-details", DetailsAsync),
        ("08-defaults", DefaultsAsync),
    ];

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

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").Last);
    }

    private static ILocator Hint(Scene scene, string text) => scene.Page.Locator("span.hint").Filter(new() { HasTextString = text }).First;

    private static ILocator SurveyRow(Scene scene, string title)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = title, Visible = true }).First;

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    // Opens the designer of a survey without the camera, by its title in the list.
    private static async Task OpenSurveyAsync(Scene scene, string title, string page = "design")
    {
        await scene.OpenAsync("/Admin/surveys");
        var href = await SurveyRow(scene, title).Locator("a[href$='/design']").First.GetAttributeAsync("href");
        await scene.Page.GotoAsync(BaseUrl + href.Replace("/design", "/" + page), new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Task.Delay(600);
    }

    // Opens a filter of the survey list (a select shown as a button) and returns its menu.
    private static async Task<ILocator> OpenFilterAsync(Scene scene, string current)
    {
        await scene.ClickAsync(scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(current)}\s*$"), Visible = true }).First, pauseAfter: 900);
        return scene.Page.Locator(".dropdown-menu.show").First;
    }

    // The menu of a row of the list.
    private static async Task<ILocator> OpenRowMenuAsync(Scene scene, string title)
    {
        await scene.ClickAsync(SurveyRow(scene, title).Locator("button.dropdown-toggle").First, pauseAfter: 800);
        return scene.Page.Locator(".dropdown-menu.show").First;
    }

    private static ILocator MenuItem(Scene scene, string text)
        => scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(text)}\s*$") }).First;

    private static async Task ConfirmIfAskedAsync(Scene scene)
    {
        await scene.PauseAsync(900);
        var ok = scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes)\s*$") }).First;

        if (await ok.IsVisibleAsync())
        {
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 2200);
            await scene.ClickAndWaitForNavigationAsync(ok);
        }
    }

    // ----- 03-features -----

    private static async Task FeaturesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("feat-1", async () =>
        {
            await MenuPathAsync(scene, ["Tools"], "/Admin/Features");
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "Survey");
            await scene.PauseAsync(1200);

            foreach (var id in new[] { "CrestApps.OrchardCore.Surveys", "CrestApps.OrchardCore.Surveys.Invitations", "CrestApps.OrchardCore.Surveys.Embedding", "CrestApps.OrchardCore.Surveys.Qti", "CrestApps.OrchardCore.Surveys.Api", "CrestApps.OrchardCore.Surveys.AI" })
            {
                var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex(Regex.Escape(id) + @"(?![\w.])") }).First;
                await scene.MoveToAsync(1895, 640);
                await ScrollToAsync(scene, row, 220);
                await ShowAsync(scene, row, null, 1500);
            }
        });

        await scene.StepAsync("feat-2", async () =>
        {
            var nav = scene.Page.Locator("#left-nav");
            var group = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex(@"^\s*Surveys\s*$") }).First;
            await scene.ClickAsync(group, pauseAfter: 600);

            foreach (var href in new[] { "/Admin/surveys", "/Admin/surveys/banks", "/Admin/surveys/grading", "/Admin/surveys/templates" })
            {
                await scene.MoveToAsync(nav.Locator($"a[href$='{href}']").Last);
                await scene.PauseAsync(1100);
            }

            await scene.ClickAndWaitForNavigationAsync(nav.Locator("a[href$='/Admin/surveys']").Last);
            await scene.PauseAsync(1500);
        });
    }

    // ----- 04-create -----

    private static async Task CreateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("new-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/Admin/surveys/create']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#Title"), "Store visit feedback");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("new-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#Name"), null, 1600);
            await ShowAsync(scene, Hint(scene, "Lowercase letters"), null, 2600);
        });

        await scene.StepAsync("new-3", async () =>
        {
            var tiles = scene.Page.Locator("label[for^='template-']");
            await ScrollToAsync(scene, tiles.First, 300);
            await scene.PauseAsync(700);

            for (var i = 0; i < await tiles.CountAsync(); i++)
            {
                await ShowAsync(scene, tiles.Nth(i), null, 1000);
            }

            await ShowAsync(scene, scene.Page.GetByText("Manage templates").First, null, 1800);
        });

        await scene.StepAsync("new-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='template-customer-satisfaction']"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(2200);
        });
    }

    // ----- 05-pages -----

    private static async Task PagesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenSurveyAsync(scene, "Store visit feedback");
        await scene.StartCaptureAsync();

        var menu = scene.Page.Locator("#survey-nav-menu");

        await scene.StepAsync("pg-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("div.border-bottom").Filter(new() { Has = scene.Page.Locator(".badge") }).First, null, 3200);
            await ShowAsync(scene, scene.Page.Locator("a[href$='/preview']").First, null, 1800);
        });

        await scene.StepAsync("pg-2", async () =>
        {
            foreach (var name in new[] { "Design", "Logic", "Access and Settings", "Translations", "Versions" })
            {
                await scene.MoveToAsync(menu.Locator("a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First);
                await scene.PauseAsync(800);
            }
        });

        await scene.StepAsync("pg-3", async () =>
        {
            foreach (var name in new[] { "Collectors", "Responses", "Accommodations" })
            {
                await scene.MoveToAsync(menu.Locator("a").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First);
                await scene.PauseAsync(1100);
            }

            await ShowAsync(scene, menu, null, 1800);
        });
    }

    // ----- 06-list -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await MenuPathAsync(scene, ["Surveys"], "/Admin/surveys");
            await scene.PauseAsync(900);
            await ShowAsync(scene, SurveyRow(scene, "Store visit feedback").Locator(".badge").First, null, 1800);

            foreach (var title in new[] { "Customer satisfaction", "General knowledge quiz" })
            {
                await ShowAsync(scene, SurveyRow(scene, title).Locator(".badge").First, null, 1200);
                await ShowAsync(scene, SurveyRow(scene, title).Locator(".badge").Nth(1), null, 1200);
                await ShowAsync(scene, SurveyRow(scene, title).Locator(".badge").Nth(2), null, 1200);
            }
        });

        await scene.StepAsync("list-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "feedback");
            await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("#search-box").PressAsync("Enter"));
            await scene.PauseAsync(1400);
            await scene.Page.Locator("#search-box").ClearAsync();
            await scene.WaitForNavigationAsync(async () => await scene.Page.Locator("#search-box").PressAsync("Enter"));
            await scene.PauseAsync(900);

            await OpenFilterAsync(scene, "All kinds");
            await scene.PauseAsync(1500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);

            await OpenFilterAsync(scene, "Not archived");
            await scene.PauseAsync(1300);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(MenuItem(scene, "Archived"), pauseAfter: 400));
            await scene.PauseAsync(1800);

            await OpenFilterAsync(scene, "Archived");
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(MenuItem(scene, "Not archived"), pauseAfter: 400));
            await scene.PauseAsync(1000);

            await OpenFilterAsync(scene, "All tags");
            await scene.PauseAsync(1800);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("list-3", async () =>
        {
            await OpenFilterAsync(scene, "Standalone surveys");
            await scene.MoveToAsync(MenuItem(scene, "Also surveys owned by other features"));
            await scene.PauseAsync(2800);
            await scene.Page.Keyboard.PressAsync("Escape");
        });

        await scene.StepAsync("list-4", async () =>
        {
            var row = SurveyRow(scene, "Customer satisfaction");
            await ShowAsync(scene, row.Locator("a[href$='/design']").First, null, 1300);
            await ShowAsync(scene, row.Locator("a[href$='/preview']").First, null, 1300);
            await OpenRowMenuAsync(scene, "Customer satisfaction");

            foreach (var item in new[] { "Collect Responses", "Responses", "Versions", "Access and Settings", "Logic Overview", "Accommodations", "Save as a Template" })
            {
                await scene.MoveToAsync(MenuItem(scene, item));
                await scene.PauseAsync(550);
            }
        });

        await scene.StepAsync("list-5", async () =>
        {
            await scene.MoveToAsync(MenuItem(scene, "Copy as a Draft"));
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(MenuItem(scene, "Close"));
            await scene.PauseAsync(900);
            await scene.ClickAsync(MenuItem(scene, "Close"), pauseAfter: 300);
            await ConfirmIfAskedAsync(scene);
            await scene.PauseAsync(1500);
            await OpenRowMenuAsync(scene, "Customer satisfaction");
            await scene.MoveToAsync(MenuItem(scene, "Archive"));
            await scene.PauseAsync(1300);
            await scene.ClickAsync(MenuItem(scene, "Open"), pauseAfter: 300);
            await ConfirmIfAskedAsync(scene);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("list-6", async () =>
        {
            await OpenRowMenuAsync(scene, "Store visit feedback");
            await ShowAsync(scene, MenuItem(scene, "Delete"), null, 1500);
            await scene.ClickAsync(MenuItem(scene, "Delete"), pauseAfter: 600);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 3600);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*Cancel\s*$") }).First, pauseAfter: 1500);
        });
    }

    // ----- 07-details -----

    private static async Task DetailsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/surveys");
        await scene.StartCaptureAsync();

        await scene.StepAsync("det-1", async () =>
        {
            await OpenRowMenuAsync(scene, "Store visit feedback");
            await scene.ClickAndWaitForNavigationAsync(MenuItem(scene, "Access and Settings"));
            await scene.PauseAsync(1000);

            foreach (var id in new[] { "#Survey_Title", "#Survey_Name", "#Survey_Description", "#Survey_Tags" })
            {
                await ShowAsync(scene, scene.Page.Locator(id), null, 1300);
            }

            await scene.TypeAsync(scene.Page.Locator("#Survey_Description"), "Asked at the till after each visit", delay: 35);
            await scene.TypeAsync(scene.Page.Locator("#Survey_Tags"), "stores, customers", delay: 35);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("det-2", async () =>
        {
            foreach (var card in new[] { "Who May Respond", "Anonymity", "When", "Limits", "Retention" })
            {
                var header = scene.Page.Locator(".card-header, legend, h3, h4").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(card)}\s*$") }).First;
                await ScrollToAsync(scene, header, 200);
                await scene.PauseAsync(1100);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).Last);
            await scene.PauseAsync(2200);
        });
    }

    // ----- 08-defaults -----

    private static async Task DefaultsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await MenuPathAsync(scene, ["Settings"], "/Admin/Settings/surveys");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_DefaultRetentionDays").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 2600);
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_DefaultIncompleteExpiryHours").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 2600);
        });

        await scene.StepAsync("set-2", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_DefaultMinimumGroupSize").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 3000);
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_MinimumGroupSizeFloor").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 3000);
        });

        await scene.StepAsync("set-3", async () =>
        {
            await ScrollToAsync(scene, scene.Page.Locator("#ISite_SurveySettings_MaxUploadMegabytes"), 260);
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_MaxUploadMegabytes").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 2200);
            await scene.TypeAsync(scene.Page.Locator("#ISite_SurveySettings_AllowedRedirectHosts"), "www.example.com", delay: 40);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("#ISite_SurveySettings_InvitationEmailsPerDay").Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), null, 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).Last);
            await scene.PauseAsync(2200);
        });
    }
}
