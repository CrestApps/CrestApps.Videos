using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string CourseTitle = "Workplace Safety Basics";

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    private static ILocator ItemBox(Scene scene, string title)
        => scene.Page.Locator("fieldset").Filter(new() { Has = scene.Page.Locator("legend").Filter(new() { HasTextString = title }) }).First;

    private static Task<ILocator> PublishButtonAsync(Scene scene)
        => Task.FromResult(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Publish") }).First);

    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(await PublishButtonAsync(scene));
        await scene.PauseAsync(1500);
    }

    // Learning, Courses, then Edit on the course's row.
    private static async Task OpenCourseEditorAsync(Scene scene)
    {
        await GoToAsync(scene, "Courses", "Learning");
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = CourseTitle, Visible = true }).First;
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    // Learning, Courses, the course's title (its list of items), then Edit on one item.
    private static async Task OpenItemEditorAsync(Scene scene, string item)
    {
        await GoToAsync(scene, "Courses", "Learning");
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact(CourseTitle) }).First);
        await scene.PauseAsync(500);
        var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = item, Visible = true }).First;
        await scene.ClickAndWaitForNavigationAsync(row.Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    private static async Task ChooseAsync(Scene scene, string id, string label, int size = 4, int milliseconds = 1800)
    {
        var select = scene.Page.Locator("#" + id);
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await ShowAsync(scene, Field(scene, id), milliseconds);
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await select.EvaluateAsync("e => { e.removeAttribute('size'); }");
        await scene.PauseAsync(400);
    }

    private static async Task SetDateAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator("#" + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 400);
        await field.FillAsync(value);
        await scene.PauseAsync(500);
    }

    private static async Task SignInAsAsync(Scene scene, string user, string path)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.Page.GotoAsync(BaseUrl + path);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // The empty "New section" boxes of the Outline card: the title fields with no value.
    private static async Task<ILocator> EmptySectionTitleAsync(Scene scene, int which = 0)
    {
        var titles = scene.Page.Locator("input[id^='CourseOutlinePart_Sections_'][id$='__Title']");
        var count = await titles.CountAsync();
        var seen = 0;

        for (var i = 0; i < count; i++)
        {
            if (string.IsNullOrEmpty(await titles.Nth(i).InputValueAsync()) && seen++ == which)
            {
                return titles.Nth(i);
            }
        }

        throw new InvalidOperationException("No empty section.");
    }

    private static ILocator SectionPart(ILocator title, string suffix)
    {
        // CourseOutlinePart_Sections_<n>__Title -> the sibling field of the same fieldset.
        return title.Locator("xpath=ancestor::fieldset[1]").Locator("input[id$='" + suffix + "']");
    }

    // The "Course Outline" part of the course's page on the site.
    private static async Task ShowOutlineAsync(Scene scene, int milliseconds)
    {
        var heading = scene.Page.GetByText("Course Outline", new() { Exact = true }).First;
        await heading.ScrollIntoViewIfNeededAsync();
        await scene.PauseAsync(600);
        await ShowAsync(scene, heading.Locator("xpath=.."), milliseconds);
    }

    private static async Task SectionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sec-1", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "Sections group the course items"), 2200);
            var title = await EmptySectionTitleAsync(scene);
            await SetAsync(scene, title, "Getting Started");
            await SetAsync(scene, SectionPart(title, "__Summary"), "What the course covers and how it works.");
        });

        await scene.StepAsync("sec-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#CourseOutlinePart_Sections_0__Order"), "1");
            await PublishAsync(scene);
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowAsync(scene, Card(scene, "Outline").Locator("fieldset").First, 1500);
            var title = await EmptySectionTitleAsync(scene);
            await SetAsync(scene, title, "On the Floor");
            await SetAsync(scene, SectionPart(title, "__Summary"), "Lifting, reporting and the safety policy.");
            await SetAsync(scene, SectionPart(title, "__Order"), "2");
        });

        await scene.StepAsync("sec-3", async () =>
        {
            var days = scene.Page.Locator("#CourseOutlinePart_Sections_1__OpensDaysAfterEnrollment");
            await days.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "CourseOutlinePart_Sections_1__OpensDaysAfterEnrollment"), 1500);
            await SetAsync(scene, days, "7");
            await scene.PauseAsync(1200);
            await days.FillAsync("");
            await ShowAsync(scene, Hint(scene, "Leave empty for a section that opens with the course").Locator("xpath=.."), 1500);
        });

        await scene.StepAsync("sec-4", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Clear a section's title to remove it"), 2200);
            await PublishAsync(scene);
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "Outline"), 3000);
        });
    }

    private static async Task ItemsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("item-1", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Items in the outline").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, ItemBox(scene, "Before You Start").Locator("legend"), 1500);
            await ShowAsync(scene, ItemBox(scene, "Seasonal Hazards").Locator("legend"), 3200);
        });

        await scene.StepAsync("item-2", async () =>
        {
            async Task Place(string item, string section, string position, bool onCamera)
            {
                var box = ItemBox(scene, item);
                var select = box.Locator("select");
                var order = box.Locator("input[type=number]");

                if (onCamera)
                {
                    await box.ScrollIntoViewIfNeededAsync();
                    await scene.PauseAsync(400);
                    await scene.SelectAsync(select, section, 700);
                    await SetAsync(scene, order, position);
                }
                else
                {
                    await select.SelectOptionAsync(new SelectOptionValue { Label = section });
                    await order.FillAsync(position);
                }
            }

            await Place("Before You Start", "Getting Started", "1", true);
            await Place("Welcome to the Course", "Getting Started", "2", true);
            await Place("Lifting Safely", "On the Floor", "1", false);
            await Place("Safety Handbook", "On the Floor", "2", false);
            await Place("Report a Hazard", "On the Floor", "3", false);
            await Place("Safety Policy", "On the Floor", "4", false);
            await ShowAsync(scene, ItemBox(scene, "Seasonal Hazards").Locator("select"), 2200);
        });

        await scene.StepAsync("item-3", async () =>
        {
            var box = ItemBox(scene, "Safety Handbook");
            await box.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(box.Locator("input[type=checkbox]").First, pauseAfter: 900);
            await ShowAsync(scene, box.Locator(".form-check").First, 1800);
        });

        await scene.StepAsync("item-4", async () =>
        {
            await PublishAsync(scene);
            await scene.NavigateAsync("/courses/workplace-safety-basics");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1800);
            await ShowOutlineAsync(scene, 3500);
        });
    }

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ord-1", async () =>
        {
            await OpenCourseEditorAsync(scene);
            await Card(scene, "Order of the items").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await TickAsync(scene, "CoursePart_ItemsInOrder");
            await ShowAsync(scene, Field(scene, "CoursePart_ItemsInOrder"), 1500);
        });

        await scene.StepAsync("ord-2", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Each required item opens once every required item before it"), 3000);
            await PublishAsync(scene);
        });

        await scene.StepAsync("ord-3", async () =>
        {
            await scene.OffCameraAsync(async () => await SignInAsAsync(scene, "jamie.chen", "/courses/workplace-safety-basics"));
            await scene.PauseAsync(1500);
            await ShowOutlineAsync(scene, 4500);
        });
    }

    private static async Task ReleaseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rel-1", async () =>
        {
            await OpenItemEditorAsync(scene, "Report a Hazard");
            await Card(scene, "When it opens").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Card(scene, "When it opens"), 2200);
        });

        await scene.StepAsync("rel-2", async () =>
        {
            await ChooseAsync(scene, "CourseItemPart_AfterItemId", "Lifting Safely", 7, 2800);
            await ShowAsync(scene, Field(scene, "CourseItemPart_AfterMinimumScore"), 2200);
        });

        await scene.StepAsync("rel-3", async () =>
        {
            await SetDateAsync(scene, "CourseItemPart_OpensFrom", "2027-01-01T09:00");
            await ShowAsync(scene, Hint(scene, "In your time zone."), 1800);
            await SetAsync(scene, scene.Page.Locator("#CourseItemPart_OpensDaysAfterEnrollment"), "3");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("rel-4", async () =>
        {
            await scene.Page.Locator("#CourseItemPart_OpensFrom").FillAsync("");
            await scene.Page.Locator("#CourseItemPart_OpensDaysAfterEnrollment").FillAsync("");
            var after = scene.Page.Locator("#CourseItemPart_AfterItemId");
            await after.EvaluateAsync("e => { e.size = 7; }");
            await ShowAsync(scene, after.Locator("option").First, 2200);
            await after.EvaluateAsync("e => { e.removeAttribute('size'); }");
            await PublishAsync(scene);
        });
    }

    private static async Task PickPersonAsync(Scene scene, string search, string name)
    {
        await scene.ClickAsync(scene.Page.Locator("button[data-id='user-picker-CourseItemPart-RestrictedUserIds']"), pauseAfter: 700);
        await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, search, delay: 90);
        var option = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await option.WaitForAsync();
        await scene.PauseAsync(500);
        await scene.ClickAsync(option, pauseAfter: 700);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(400);
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("who-1", async () =>
        {
            await OpenItemEditorAsync(scene, "Report a Hazard");
            await Card(scene, "Who can open it").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Hint(scene, "Leave both empty to open the item to every learner"), 3000);
        });

        await scene.StepAsync("who-2", async () =>
        {
            await PickPersonAsync(scene, "sofia", "sofia.reyes");
            var audience = scene.Page.Locator("#CourseItemPart_RestrictedAudience");
            await audience.ScrollIntoViewIfNeededAsync();
            await audience.EvaluateAsync("e => { e.size = 2; }");
            await ShowAsync(scene, Field(scene, "CourseItemPart_RestrictedAudience"), 2400);
            await audience.SelectOptionAsync(new SelectOptionValue { Label = "Warehouse Team" });
            await audience.EvaluateAsync("e => { e.removeAttribute('size'); }");
            await ShowAsync(scene, Hint(scene, "A group of people from Users"), 2600);
        });

        await scene.StepAsync("who-3", async () =>
        {
            await ShowAsync(scene, Hint(scene, "Leave both empty to open the item to every learner"), 2600);
            await PublishAsync(scene);
        });
    }
}
