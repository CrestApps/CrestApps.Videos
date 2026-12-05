using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Properties(Scene scene) => scene.Page.Locator(".report-designer-properties");

    private static ILocator Visuals(Scene scene) => scene.Page.Locator(".report-designer-visuals");

    private static ILocator FieldByLabel(Scene scene, string label)
        => scene.Page.Locator(".report-designer-field").Filter(new() { Has = scene.Page.Locator("span.flex-grow-1", new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(label)}\\s*$") }) }).First;

    private static async Task ColumnsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "Activities by channel");
        await scene.Page.Locator("button[aria-label='Remove: Status']").First.ClickAsync();
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("col-1", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.Attempts"), Shelf(scene, "columns"), 330);
            await scene.PauseAsync(900);
            await scene.HighlightAsync(Property(scene, "Aggregate"));
            await scene.SelectAsync(Property(scene, "Aggregate").Locator("select"), "Average");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("col-2", async () =>
        {
            await scene.TypeAsync(Search(scene), "created", delay: 25);
            await scene.PauseAsync(200);
            await scene.DragToAsync(Field(scene, "Activities.CreatedUtc"), Shelf(scene, "columns"), -260);
            await scene.PauseAsync(300);
            await scene.SelectAsync(Property(scene, "Transform").Locator("select"), "Week", pauseAfter: 400);
            await Search(scene).FillAsync(string.Empty);
            await scene.ClickAsync(PillButton(scene, "Attempts"), pauseAfter: 300);
            await scene.ClickAsync(Property(scene, "Format").Locator("button[aria-label='Common formats']"), pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".rd-format-option").Filter(new() { HasTextString = "One decimal" }).First, pauseAfter: 400);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("col-3", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "Number of rows"), pauseAfter: 600);
            var showAs = Property(scene, "Show as");
            await scene.HighlightAsync(showAs);
            await scene.SelectAsync(showAs.Locator("select"), "Percent of total", pauseAfter: 1300);
            await scene.SelectAsync(showAs.Locator("select"), "Rank", pauseAfter: 1300);
            await scene.SelectAsync(showAs.Locator("select"), "Value", pauseAfter: 500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("col-4", async () =>
        {
            var header = Properties(scene).Locator("button[aria-label^='Header fill']").First;
            await header.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(header, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator(".rd-palette .rd-swatch[title='#CFE2FF']").First, pauseAfter: 500);
            await scene.SelectAsync(Property(scene, "Color scale").Locator("select"), "White to blue", pauseAfter: 900);
            var rules = Properties(scene).GetByText("Color rules").First;
            await scene.HighlightAsync(rules);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("col-link", async () =>
        {
            await scene.ClickAsync(PillButton(scene, "Channel"), pauseAfter: 600);
            var cells = Property(scene, "Cells link to");
            await cells.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(cells);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(cells.Locator("select"), "An address I write", pauseAfter: 500);
            var address = Properties(scene).Locator("input[aria-label='Link address']");
            await address.FillAsync(string.Empty);
            await scene.TypeAsync(address, "https://intranet.example.com/channels/{value}", delay: 6);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.ClickAsync(Check(scene, ".report-designer-properties", "Open in a new tab"), pauseAfter: 300);
            await scene.HighlightAsync(Property(scene, "Link text"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("col-5", async () =>
        {
            var add = scene.Page.Locator(".report-designer-data button, .report-designer-data a").Filter(new() { HasTextString = "New" }).First;
            await scene.ClickAsync(add, pauseAfter: 800);
            var modal = scene.Page.Locator(".modal.show");
            await scene.TypeAsync(modal.Locator("input").First, "Completion rate", delay: 20);
            await scene.TypeAsync(modal.Locator("textarea").First, "SUM(IF([Activities.Status] = 'Completed', 1, 0)) / COUNT()", delay: 8);
            await scene.ClickAsync(modal.Locator("button").Filter(new() { HasTextString = "Apply" }), pauseAfter: 300);
            var calculated = scene.Page.Locator(".report-designer-field").Filter(new() { HasTextString = "Completion rate" }).First;
            await scene.DragToAsync(calculated, Shelf(scene, "columns"), 150);
            await scene.PauseAsync(1000);
        });
    }

    private static async Task FiltersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "Activities by channel");
        await scene.StartCaptureAsync();

        await scene.StepAsync("filter-1", async () =>
        {
            await scene.DragToAsync(Field(scene, "Activities.Channel"), Shelf(scene, "filters"), 120);
            await scene.PauseAsync(800);
            await scene.SelectAsync(Property(scene, "Condition").Locator("select"), "is", pauseAfter: 400);
            await scene.TypeAsync(Property(scene, "Value").Locator("input, select").First, "Phone", delay: 60);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(900);
            await scene.HighlightAsync(Property(scene, "Applies to"));
            await scene.MoveToAsync(Property(scene, "Applies to").Locator("select"));
            await scene.PauseAsync(1200);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("filter-2", async () =>
        {
            await scene.ClickAsync(Check(scene, ".report-designer-properties", "Let viewers change this filter"), pauseAfter: 800);
            await scene.HighlightAsync(Property(scene, "Control"));
            await scene.SelectAsync(Property(scene, "Control").Locator("select"), "List with several choices", pauseAfter: 900);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("filter-choices", async () =>
        {
            var choices = Property(scene, "Choices");
            await scene.SelectAsync(choices.Locator("select"), "The rows of another data set", pauseAfter: 1100);
            await scene.SelectAsync(choices.Locator("select"), "A list I type", pauseAfter: 400);
            var typed = Property(scene, "Choices typed").Locator("textarea");
            await scene.TypeAsync(typed, "Phone = Phone calls\nSMS = Text messages", delay: 12);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(300);
            await scene.ClickAsync(Check(scene, ".report-designer-properties", "Let viewers exclude the picked values"), pauseAfter: 600);
        });

        await scene.StepAsync("filter-3", async () =>
        {
            await scene.PauseAsync(800);
            var picker = scene.Page.Locator(".report-designer-preview .bootstrap-select").Last;
            await scene.ClickAsync(picker.Locator(".dropdown-toggle"), pauseAfter: 700);
            await scene.ClickAsync(picker.Locator(".dropdown-menu .dropdown-item").Filter(new() { HasTextString = "Text messages" }).First, pauseAfter: 500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(scene.Page.Locator(".report-designer-preview button").Filter(new() { HasTextString = "Apply" }).First, pauseAfter: 900);
        });
    }

    private static async Task VisualsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "Activities by channel");

        // Give the preview the room: collapse the data pane and the columns and filters.
        await scene.Page.Locator("button[aria-label='Collapse the data pane']").First.ClickAsync();
        await scene.Page.Locator("button[aria-label='Collapse the columns and filters']").First.ClickAsync();
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();
        var visuals = Visuals(scene);
        var preview = scene.Page.Locator(".report-designer-preview").First;

        ILocator Select(string label)
            => visuals.Locator($"xpath=.//*[normalize-space(text())='{label}']/following::select[1]").First;

        ILocator Option(string well, string text)
            => visuals.Locator($"xpath=.//*[normalize-space(text())='{well}']/following::*[contains(@class,'form-check')][.//label[normalize-space()='{text}']][1]//input").First;

        async Task MoveUpAsync(string name, int times)
        {
            for (var i = 0; i < times; i++)
            {
                var row = visuals.Locator(".list-group-item").Filter(new() { HasTextString = name }).First;
                await scene.ClickAsync(row.Locator("button[aria-label='Move up']"), pauseAfter: 700);
            }
        }

        await scene.StepAsync("vis-1", async () =>
        {
            await scene.HighlightAsync(visuals.Locator(".card").First);
            await scene.PauseAsync(1500);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("vis-2", async () =>
        {
            await scene.ClickAsync(visuals.Locator(".card-body button").Filter(new() { HasTextString = "Chart" }).First, pauseAfter: 800);
            await scene.SelectAsync(Select("Chart type"), "Bar", pauseAfter: 300);
            await scene.SelectAsync(Select("Categories"), "Created (Week)", pauseAfter: 300);
            await scene.ClickAsync(Option("Values", "Average Attempts"), pauseAfter: 200);
            await scene.ClickAsync(Option("Values", "Completion rate"), pauseAfter: 200);
            await scene.ClickAsync(visuals.Locator("button").Filter(new() { HasTextString = "Add reference line" }).First, pauseAfter: 700);
            await MoveUpAsync("Chart", 1);
            await scene.MoveToAsync(preview);
        });

        await scene.StepAsync("vis-3", async () =>
        {
            await scene.ClickAsync(visuals.Locator(".card-body button").Filter(new() { HasTextString = "Metrics" }).First, pauseAfter: 500);
            await MoveUpAsync("Metrics", 2);
            await scene.ClickAsync(visuals.Locator(".list-group-item").Filter(new() { HasTextString = "Table" }).Last, pauseAfter: 500);
            await scene.ClickAsync(Check(scene, ".report-designer-visuals", "Let viewers sort by clicking a column header"), pauseAfter: 600);
            await scene.SelectAsync(Select("Width"), "Half", pauseAfter: 900);
            await scene.MoveToAsync(preview);
        });

        await scene.StepAsync("vis-4", async () =>
        {
            var query = scene.Page.Locator(".rd-query-bar button").Filter(new() { HasTextString = "Add query" }).First;
            await scene.MoveToAsync(query);
            await scene.HighlightAsync(query);
            await scene.PauseAsync(1700);
            await scene.ClearHighlightsAsync();
            var containers = visuals.Locator(".card").Filter(new() { HasTextString = "Containers" }).First;
            await scene.HighlightAsync(containers);
            await scene.PauseAsync(1700);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(visuals.Locator(".list-group-item").Filter(new() { HasTextString = "Chart" }).First, pauseAfter: 600);
            var clicked = visuals.GetByText("When clicked").First;
            await clicked.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(clicked);
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task JoinsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // A small report of its own, made off camera, so the effect of the join shows in a small table.
        await scene.OpenAsync("/Admin/reports/builder/create");
        await CompactMenuAsync(scene);
        await ClearLayoutAsync(scene);
        await scene.PauseAsync(1500);
        await Tab(scene, "Settings").ClickAsync();
        await scene.Page.Locator(".report-designer-settings input[type=text]").First.FillAsync("Activities per agent");
        await scene.PauseAsync(800);
        await Tab(scene, "Design").ClickAsync();
        await scene.PauseAsync(1500);
        await AddDataSetAsync(scene, "Omnichannel", "Activities");
        await scene.DragToAsync(Field(scene, "$count"), Shelf(scene, "columns"));
        await scene.PauseAsync(1000);
        await PillButton(scene, "Created").ClickAsync();
        await Property(scene, "Default period").Locator("select").SelectOptionAsync("Last 90 days");
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();

        var preview = scene.Page.Locator(".report-designer-preview table").First;

        await scene.StepAsync("join-2", async () =>
        {
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 900);
            var modal = scene.Page.Locator(".modal.show");
            await scene.HighlightAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "Related" }).First);
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
            var card = modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = new Regex(@"^\s*Users\s*$") }) }).First;
            await scene.MoveToAsync(card);
            await scene.HighlightAsync(card.Locator(".badge").First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 1200);
            await scene.OffCameraAsync(async () =>
            {
                await Search(scene).FillAsync("user name");
                await scene.PauseAsync(400);
                await scene.DragToAsync(Field(scene, "Users.UserName"), Shelf(scene, "columns"), -200);
                await scene.PauseAsync(1500);
            });
        });

        await scene.StepAsync("join-3", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Data model"), pauseAfter: 1200);
            await scene.HighlightAsync(scene.Page.Locator(".rd-model-badge").First, "Inner join");
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.DragToAsync(scene.Page.Locator(".rd-model-field[data-field-key='Activities.AssignedToId']"), scene.Page.Locator(".rd-model-field[data-field-key='Users.UserId']"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("join-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator(".rd-model-badge").First, pauseAfter: 800);
            var keep = scene.Page.Locator(".rd-model-side select").First;
            await scene.HighlightAsync(keep);
            await scene.SelectAsync(keep, "Left", pauseAfter: 1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(Tab(scene, "Design"), pauseAfter: 1500);
            await scene.HighlightAsync(preview, "Assigned to nobody");
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task KindsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var campaigns = await RunUrlAsync(scene, "Campaign activity summary");
        var outcomes = await RunUrlAsync(scene, "Activity outcomes by agent");
        var roles = await RunUrlAsync(scene, "Activities by role and agent");
        var dispositions = await RunUrlAsync(scene, "Dispositions by channel");
        await scene.OpenAsync(campaigns);
        await CompactMenuAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("kinds-1", async () =>
        {
            await scene.HighlightAsync(scene.Page.Locator("form").Filter(new() { HasTextString = "Created" }).Last);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("table").First);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("table tr.fw-semibold, table tfoot tr").Last, "Total");
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("kinds-2", async () =>
        {
            await scene.NavigateAsync(outcomes);
            await scene.PauseAsync(1500);
            await scene.ScrollAsync(0, 300);
        });

        await scene.StepAsync("kinds-3", async () =>
        {
            await scene.NavigateAsync(roles);
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator("tr.table-info").First, "Subtotal per agent");
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.NavigateAsync(dispositions);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task SourcesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/builder/create");
        await CompactMenuAsync(scene);
        await ClearLayoutAsync(scene);
        await scene.Page.Locator("button").Filter(new() { HasTextString = "Add data set" }).First.ClickAsync();
        await scene.PauseAsync(900);
        await scene.StartCaptureAsync();
        var modal = scene.Page.Locator(".modal.show");

        ILocator Source(string source)
            => modal.Locator(".nav-link").Filter(new() { HasTextRegex = new Regex($"^\\s*{Regex.Escape(source)}") }).First;

        async Task ShowAsync(string source)
        {
            await scene.ClickAsync(Source(source), pauseAfter: 900);
        }

        await scene.StepAsync("src-1", async () =>
        {
            await scene.HighlightAsync(modal.Locator("nav").First);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            await ShowAsync("Content items");
            await scene.PauseAsync(1200);
            await ShowAsync("Users");
        });

        await scene.StepAsync("src-2", async () =>
        {
            await ShowAsync("Omnichannel");
            await scene.PauseAsync(1200);
            await ShowAsync("Contact Center");
            await scene.PauseAsync(1200);
            await ShowAsync("Orders");
            await scene.HighlightAsync(Source("Products"));
            await scene.HighlightAsync(Source("Customers"));
            await scene.HighlightAsync(Source("Inventory"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("src-3", async () =>
        {
            await ShowAsync("Report views");
            await scene.HighlightAsync(Source("Connected data (live)"));
            await scene.HighlightAsync(Source("Connected data (imported)"));
        });

        await scene.ClearHighlightsAsync();
    }

    private static async Task PublishAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "Activities by channel");
        var url = scene.Page.Url.Replace(BaseUrl, string.Empty);

        // Version 1, then a small change that stays a draft.
        await scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Publish" }).First.ClickAsync();
        await scene.PauseAsync(2000);
        await Visuals(scene).Locator(".list-group-item").Filter(new() { HasTextString = "Chart" }).First.ClickAsync();
        var title = Visuals(scene).Locator("xpath=.//*[normalize-space(text())='Title']/following::input[1]").First;
        await title.FillAsync("Activities per week");
        await scene.Page.Keyboard.PressAsync("Tab");
        await scene.PauseAsync(1800);
        await scene.OpenAsync(url);
        await CompactMenuAsync(scene);
        await scene.PauseAsync(1500);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pub-1", async () =>
        {
            var bar = scene.Page.Locator("[data-report-designer] div").Filter(new() { HasTextRegex = new Regex(@"^\s*Unpublished changes by") }).Last;
            await scene.HighlightAsync(bar);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
            await scene.ClickAsync(scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Publish" }).First, pauseAfter: 1800);
        });

        await scene.StepAsync("pub-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Versions" }).First, pauseAfter: 1200);
            var preview = scene.Page.Locator(".modal.show button, .modal.show a").Filter(new() { HasTextString = "Preview" }).First;
            await scene.MoveToAsync(preview);
            await scene.HighlightAsync(preview);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
            var restore = scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Restore" }).First;
            await scene.MoveToAsync(restore);
            await scene.HighlightAsync(restore);
            await scene.PauseAsync(1800);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task ViewsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/reports/views");
        await CompactMenuAsync(scene);
        await ClearLayoutAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("view-1", async () =>
        {
            await scene.PauseAsync(2800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Add View" }).First);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("view-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await AddDataSetAsync(scene, "Omnichannel", "Activities");
                await AddDataSetAsync(scene, "Users", "Users");

                foreach (var key in new[] { "Activities.ItemId", "Activities.Channel", "Activities.Status", "Users.UserName" })
                {
                    await Field(scene, key).Locator("button[aria-label^='Add to columns']").ClickAsync();
                    await scene.PauseAsync(350);
                }
            });

            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 500);
            var settings = scene.Page.Locator(".report-designer-settings");
            await scene.TypeAsync(settings.Locator("input[type=text]").First, "Activities with agents", delay: 35);
            await scene.TypeAsync(settings.Locator("textarea").First, "Each activity with the agent it is assigned to.", delay: 15);
            await scene.SelectAsync(settings.GetByLabel("Refresh", new() { Exact = true }), "Every hour", pauseAfter: 600);
            await scene.ClickAsync(scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Save" }).First, pauseAfter: 1200);
        });

        await scene.StepAsync("view-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.NavigateAsync("/Admin/reports/builder/create");
                await CompactMenuAsync(scene);
                await ClearLayoutAsync(scene);
                await scene.PauseAsync(1200);
            });
            await AddDataSetAsync(scene, "Report views", "Activities with agents");
            await scene.DragToAsync(FieldByLabel(scene, "User name"), Shelf(scene, "columns"));
            await scene.PauseAsync(900);
        });
    }

    private static async Task ShareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenReportAsync(scene, "Activities by channel");

        // A new link shows its address once: never record it.
        await scene.Page.AddStyleTagAsync(new() { Content = ".report-designer-sharing .alert input { filter: blur(6px); }" });
        await scene.StartCaptureAsync();
        var settings = scene.Page.Locator(".report-designer-settings");
        var sharing = scene.Page.Locator(".report-designer-sharing");

        await scene.StepAsync("share-1", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 600);
            await scene.SelectAsync(settings.GetByLabel("Group", new() { Exact = true }), "Operations", pauseAfter: 900);
            var inMenu = Check(scene, ".report-designer-settings", "Show in the admin menu");
            await scene.ClickAsync(inMenu, pauseAfter: 500);

            if (!await inMenu.IsCheckedAsync())
            {
                await scene.ClickAsync(inMenu, pauseAfter: 500);
            }

            var manage = settings.Locator("a").Filter(new() { HasTextString = "Manage groups" }).First;
            await scene.MoveToAsync(manage);
            await scene.HighlightAsync(manage);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("share-wait", async () =>
        {
            var wait = Check(scene, ".report-designer-settings", "Wait for viewers to run the report");
            await scene.ClickAsync(wait, pauseAfter: 600);
            await scene.HighlightAsync(wait.Locator("xpath=ancestor::*[contains(@class,'form-check')][1]"));
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("share-2", async () =>
        {
            await scene.ClickAsync(Tab(scene, "Sharing"), pauseAfter: 600);
            var people = sharing.Locator("input[type=search]").First;
            await scene.TypeAsync(people, "jamie", delay: 40);
            await scene.PauseAsync(800);
            await scene.ClickAsync(sharing.Locator(".report-designer-user-results button").First, pauseAfter: 500);
            await scene.ClickAsync(Check(scene, ".report-designer-sharing", "Sales team"), pauseAfter: 400);
            await scene.HighlightAsync(sharing.GetByText("A shared report shows its data with your access").First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("share-3", async () =>
        {
            await scene.ScrollAsync(0, 500, steps: 6);
            var recipients = sharing.Locator("input[type=search]").Nth(1);
            await scene.TypeAsync(recipients, "maria", delay: 30);
            await scene.PauseAsync(700);
            await scene.ClickAsync(sharing.Locator(".report-designer-user-results button").Last, pauseAfter: 400);
            var email = sharing.GetByLabel("Email the link to the recipients");

            if (await email.IsCheckedAsync())
            {
                await scene.ClickAsync(email, pauseAfter: 400);
            }

            await scene.ClickAsync(sharing.Locator("button").Filter(new() { HasTextString = "Create link" }).First, pauseAfter: 1000);
            await scene.HighlightAsync(sharing.Locator("table").First);
        });

        await scene.ClearHighlightsAsync();

        await scene.StepAsync("share-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.ScrollAsync(0, -1500);
                await scene.Page.Locator("[data-report-designer] button").Filter(new() { HasTextString = "Publish" }).First.ClickAsync();
                await scene.PauseAsync(1800);
                var run = scene.Page.Locator("[data-report-designer] a").Filter(new() { HasTextString = "Run report" }).First;
                await scene.WaitForNavigationAsync(() => run.ClickAsync());
                await scene.PauseAsync(1500);
            });
            var picker = scene.Page.Locator(".bootstrap-select").Last;
            await scene.ClickAsync(picker.Locator(".dropdown-toggle"), pauseAfter: 500);
            await scene.ClickAsync(picker.Locator(".dropdown-menu .dropdown-item").Filter(new() { HasTextString = "Text messages" }).First, pauseAfter: 400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextString = "Run Report" }).First, pauseAfter: 1800);
            var reset = scene.Page.Locator("button, a").Filter(new() { HasTextString = "Reset Filters" }).First;
            await scene.MoveToAsync(reset);
            await scene.HighlightAsync(reset);
            await scene.PauseAsync(800);
            await scene.ClearHighlightsAsync();
            var header = scene.Page.Locator("table th").Filter(new() { HasTextString = "Number of rows" }).First;
            await scene.ClickAsync(header, pauseAfter: 1100);
            header = scene.Page.Locator("table th").Filter(new() { HasTextString = "Number of rows" }).First;
            await scene.ClickAsync(header, pauseAfter: 1100);
            var export = scene.Page.Locator("button.dropdown-toggle").Filter(new() { HasTextString = "Export" }).First;
            await scene.ClickAsync(export, pauseAfter: 800);
        });

        await scene.ClearHighlightsAsync();
    }
}
