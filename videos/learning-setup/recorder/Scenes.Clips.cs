using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // A feature or a recipe row by the text that its list filters on.
    private static ILocator FeatureRow(Scene scene, string id)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator($"input[id='{id}']") }).First;

    // Replaces what the search box holds, which filters the list as it is typed.
    private static async Task ReplaceSearchAsync(Scene scene, string text)
    {
        var box = scene.Page.Locator("#search-box");
        await scene.ClickAsync(box, pauseAfter: 150);
        await box.FillAsync("");
        await scene.TypeAsync(box, text, 55);
        await scene.PauseAsync(600);
    }

    // Draws the options of a closed native list (a headless browser draws none): shows it as a list, then back.
    private static async Task OpenListAsync(ILocator select, int size)
        => await select.EvaluateAsync("(e, n) => { e.size = n; }", size);

    private static Task CloseListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    // Waits for the toast of a finished recipe (a page that turns features on may ask for the sign-in again).
    private static async Task WaitForRecipeAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.Locator(".toast.message-success, #LoginForm_UserName").First.WaitForAsync(new() { Timeout = 240_000 });
            await EnsureSignedInAsync(scene);
        });
    }

    private static async Task RecipeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rec-1", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "Learning");
            await ShowManyAsync(scene, 3000, ListRow(scene, "Learning setup"));
            await ShowManyAsync(scene, 1300, ListRow(scene, "Learning roles"), ListRow(scene, "Learning course catalog"), ListRow(scene, "Learning public media"));
            await scene.ClickAsync(scene.Page.Locator("#btn-run-LearningSetup"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await WaitForRecipeAsync(scene);
            await ShowManyAsync(scene, 1500, scene.Page.Locator(".toast.message-success").First);
        });

        await scene.StepAsync("rec-2", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SearchListAsync(scene, "Learning");
            await ShowEachAsync(scene, 1200,
                FeatureRow(scene, "CrestApps.OrchardCore.Learning"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.LearnerPages"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.SelfEnrollment"));
            await ShowEachAsync(scene, 1500,
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.Cohorts"),
                FeatureRow(scene, "CrestApps.OrchardCore.Learning.CourseCategories"));
        });

        await scene.StepAsync("rec-3", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            await scene.HighlightAsync(scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact("Courses") }).First, padding: 3);
            await scene.HighlightAsync(scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact("Enrollments") }).First, padding: 3);
            await scene.PauseAsync(4500);
            await scene.ClearHighlightsAsync();
        });
    }

    // The row of a role of the Roles list.
    private static ILocator RoleRow(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { Has = scene.Page.Locator("a").Filter(new() { HasTextRegex = Exact(name) }) }).First;

    private static ILocator Permission(Scene scene, string name) => scene.Page.Locator($"tr[data-text='{name}']").First;

    private static async Task EditRoleAsync(Scene scene, string name)
    {
        var row = RoleRow(scene, name);
        await row.ScrollIntoViewIfNeededAsync();
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    private static async Task RolesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Roles/Index");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("role-1", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await ShowEachAsync(scene, 1050,
                RoleRow(scene, "Learning Administrator"),
                RoleRow(scene, "Course Author"),
                RoleRow(scene, "Instructor"),
                RoleRow(scene, "Grader"),
                RoleRow(scene, "Training Manager"),
                RoleRow(scene, "Learner"));
        });

        await scene.StepAsync("role-2", async () =>
        {
            await EditRoleAsync(scene, "Course Author");
            await scene.ClickAsync(scene.Page.Locator("#search-box"), pauseAfter: 150);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "courses", 60);
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 3000, Permission(scene, "Manage courses"));
            await ShowManyAsync(scene, 3200, Permission(scene, "Manage the courses you teach"));
        });

        await scene.StepAsync("role-3", async () =>
        {
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.ClickAsync(scene.Page.Locator("#search-box"), pauseAfter: 100);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "enrollments", 50);
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 1500, Permission(scene, "Manage enrollments"), Permission(scene, "View enrollments"));
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "learner records", 40);
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 1500, Permission(scene, "View learner records"));
        });

        await scene.StepAsync("role-4", async () =>
        {
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "learn", 60);
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 3200, Permission(scene, "View learning reports"), Permission(scene, "Export learner records"), Permission(scene, "Access learning"));
        });

        await scene.StepAsync("role-5", async () =>
        {
            await GoToAsync(scene, "Roles", "Access Control");
            await EditRoleAsync(scene, "Training Manager");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "enrollments", 40);
            await scene.PauseAsync(400);
            await ShowManyAsync(scene, 1200, Permission(scene, "Manage enrollments"));
            await scene.Page.Locator("#search-box").FillAsync("");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "learn", 40);
            await scene.PauseAsync(400);
            await ShowManyAsync(scene, 2000, Permission(scene, "View learner records"), Permission(scene, "View learning reports"), Permission(scene, "Access learning"));
            await GoToAsync(scene, "Roles", "Access Control");
            await EditRoleAsync(scene, "Instructor");
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "courses", 40);
            await scene.PauseAsync(500);
            await ShowManyAsync(scene, 2800, Permission(scene, "Manage the courses you teach"), Permission(scene, "Manage courses"));
        });

        await scene.StepAsync("role-6", async () =>
        {
            await GoToAsync(scene, "Users", "Access Control");
            var search = scene.Page.Locator("#Options_SearchText");
            await scene.ClickAsync(search, pauseAfter: 150);
            await scene.TypeAsync(search, "priya", 60);
            await search.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(500);
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "priya.patel", Visible = true }).First;
            await ShowManyAsync(scene, 700, row);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            var label = scene.Page.Locator("label.form-check-label").Filter(new() { HasTextRegex = Exact("Instructor") }).First;
            await label.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(label, pauseAfter: 900);
            await SaveAsync(scene);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task CategoriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Features");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        const string feature = "CrestApps.OrchardCore.Learning.CourseCategories";

        await scene.StepAsync("cat-1", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SearchListAsync(scene, "Course Categories");
            var row = FeatureRow(scene, feature);
            await ShowManyAsync(scene, 1600, row);
            await scene.ClickAsync(scene.Page.Locator("#btn-enable-" + feature.Replace('.', '_')), pauseAfter: 600);

            if (await scene.Page.Locator("#modalOkButton").IsVisibleAsync())
            {
                await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            }

            await scene.OffCameraAsync(async () =>
            {
                // The list comes back with the feature marked enabled (no message), or the sign-in asks again.
                await scene.Page.Locator("#btn-disable-" + feature.Replace('.', '_') + ", #LoginForm_UserName").First.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 240_000 });
                await EnsureSignedInAsync(scene);
                await scene.OpenAsync("/Admin/Features");
                await scene.Page.Locator("#left-nav a:visible").First.WaitForAsync();
            });
            await ShowManyAsync(scene, 900, FeatureRow(scene, feature));
            await GoToAsync(scene, "Content Items", "Content");
            await scene.OffCameraAsync(async () => await scene.OpenAsync("/Admin/Contents/ContentItems?contentTypeId=Taxonomy"));
            await ShowManyAsync(scene, 1500, ListRow(scene, "Course categories"));
        });

        await scene.StepAsync("cat-2", async () =>
        {
            var edit = ListRow(scene, "Course categories").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First;
            await scene.ClickAndWaitForNavigationAsync(edit);

            foreach (var term in new[] { "Safety", "Compliance", "Warehouse" })
            {
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("Add Course category") }).First);
                await SetAsync(scene, scene.Page.Locator("#TitlePart_Title"), term);
                await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Save']").First);
            }

            // Drag Warehouse under Safety, then publish the taxonomy.
            var rows = scene.Page.Locator("li.menu-item");
            var warehouse = rows.Filter(new() { HasTextString = "Warehouse" }).First.Locator("div.menu-item-title");
            var safety = rows.Filter(new() { HasTextString = "Safety" }).First.Locator("div.menu-item-title");
            await warehouse.ScrollIntoViewIfNeededAsync();
            var from = (await warehouse.BoundingBoxAsync())!;
            var to = (await safety.BoundingBoxAsync())!;
            await scene.Page.Mouse.MoveAsync(from.X + 100, from.Y + from.Height / 2, new() { Steps = 8 });
            await scene.Page.Mouse.DownAsync();
            await scene.Page.Mouse.MoveAsync(from.X + 130, from.Y + from.Height / 2 - 5, new() { Steps = 8 });
            await scene.Page.Mouse.MoveAsync(to.X + 110, to.Y + to.Height + 8, new() { Steps = 14 });
            await scene.Page.Mouse.MoveAsync(to.X + 160, to.Y + to.Height + 8, new() { Steps = 12 });
            await scene.Page.Mouse.UpAsync();
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish']").First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("cat-3", async () =>
        {
            await GoToAsync(scene, "Courses", "Learning");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("New Course") }).First);
            var category = scene.Page.Locator("#Course_Category_TermEntries_FieldWrapper");
            await ShowManyAsync(scene, 2600, category);
            await GoToAsync(scene, "Courses", "Learning");
            await scene.ClickAsync(scene.Page.Locator("button[data-id^='Taxonomy']").First, pauseAfter: 700);
            await ShowManyAsync(scene, 2400, scene.Page.Locator(".bootstrap-select.show .dropdown-menu").First);
            await scene.Page.Keyboard.PressAsync("Escape");
        });
    }

    private static async Task MediaAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Features");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("med-1", async () =>
        {
            await GoToAsync(scene, "Features", "Tools");
            await SearchListAsync(scene, "Secure Media");
            await ShowManyAsync(scene, 4500, FeatureRow(scene, "OrchardCore.Media.Security"));
        });

        await scene.StepAsync("med-2", async () =>
        {
            await GoToAsync(scene, "Recipes", "Tools");
            await SearchListAsync(scene, "Learning public media");
            await ShowManyAsync(scene, 4500, ListRow(scene, "Learning public media"));
            await scene.ClickAsync(scene.Page.Locator("#btn-run-LearningPublicMedia"), pauseAfter: 700);
            await scene.ClickAsync(scene.Page.Locator("#modalOkButton"), pauseAfter: 100);
            await WaitForRecipeAsync(scene);
            await ShowManyAsync(scene, 1800, scene.Page.Locator(".toast.message-success").First);
        });

        await scene.StepAsync("med-3", async () =>
        {
            await ReplaceSearchAsync(scene, "Learning course catalog");
            await ShowManyAsync(scene, 3400, ListRow(scene, "Learning course catalog"));
            await GoToAsync(scene, "Indexes", "Search");
            await ShowManyAsync(scene, 2800, scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "courses" }).First);
        });
    }
}
