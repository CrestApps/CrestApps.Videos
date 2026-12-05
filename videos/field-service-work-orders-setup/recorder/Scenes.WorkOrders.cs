using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Btn(Scene scene, string text)
        => scene.Page.Locator("button, a.btn").Filter(new() { HasTextString = text }).First;

    private static ILocator Field(Scene scene, string id) => scene.Page.Locator("#" + id);

    private static ILocator Card(Scene scene, string legend)
        => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextString = legend }) }).First;

    private static ILocator Cell(Scene scene, int index) => Field(scene, $"ServiceLevelPolicy_Cells_{index}__Minutes");

    private static ILocator Flash(Scene scene)
        => scene.Page.Locator(".message, .alert, .notification, .toast").Filter(new() { HasTextString = "" }).First;

    // Picks an option of a selectpicker (Counted on).
    private static async Task PickAsync(Scene scene, ILocator host, string option)
    {
        await scene.ClickAsync(host.Locator("button.dropdown-toggle").First, pauseAfter: 700);
        await scene.ClickAsync(host.Locator(".dropdown-menu li a, .dropdown-menu .dropdown-item").Filter(new() { HasTextString = option }).First, pauseAfter: 600);
    }

    // Replaces the value a field already holds.
    private static async Task Put(Scene scene, ILocator box, string text, int delay)
    {
        await box.FillAsync(string.Empty);
        await scene.TypeAsync(box, text, delay: delay);
        await scene.Page.Keyboard.PressAsync("Tab");
    }

    private static async Task ServiceLevelAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/service-levels");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sl-1", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("button.create"), pauseAfter: 900);
            var card = scene.Page.Locator(".modal.show .card, .modal.show .list-group-item").Filter(new() { HasTextString = "Work orders" }).First;
            await scene.HighlightAsync(card);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
            await scene.ClickAndWaitForNavigationAsync(card.Locator("button, a").Filter(new() { HasTextString = "Add" }).First);
        });

        await scene.StepAsync("sl-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "ServiceLevelPolicy_Name"), "Standard service", delay: 40);
            await scene.HighlightAsync(scene.Page.Locator(".ocat-card-general .form-control-plaintext").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await PickAsync(scene, scene.Page.Locator(".ocat-card-general .bootstrap-select").First, "Office hours");
        });

        await scene.StepAsync("sl-3", async () =>
        {
            await scene.HighlightAsync(Field(scene, "ServiceLevelPolicy_WarningPercent"));
            await scene.PauseAsync(900);
            await Field(scene, "ServiceLevelPolicy_WarningPercent").FillAsync(string.Empty);
            await scene.TypeAsync(Field(scene, "ServiceLevelPolicy_WarningPercent"), "80", delay: 80);
            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.PauseAsync(600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sl-4", async () =>
        {
            await scene.ScrollAsync(0, 380);
            string[] values = ["120", "480", "240", "1440", "480", "2880", "1440", "7200"];
            for (var i = 0; i < values.Length; i++)
            {
                await scene.TypeAsync(Cell(scene, i), values[i], delay: 12);
            }

            await scene.Page.Keyboard.PressAsync("Tab");
            await scene.HighlightAsync(scene.Page.Locator(".ocat-card-targets th").Filter(new() { HasTextString = "Response" }).First);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator(".ocat-card-targets th").Filter(new() { HasTextString = "Resolution" }).First);
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.GetByText("Minutes allowed", new() { Exact = false }).Last);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sl-5", async () =>
        {
            await scene.ScrollAsync(0, 600);
            var box = Field(scene, "ServiceLevelPolicy_PauseStatuses-OnHold");
            await scene.ClickAsync(box, pauseAfter: 500);
            await scene.ClickAsync(box, pauseAfter: 500);
            await scene.HighlightAsync(scene.Page.GetByText("A work order's timers stop").Last);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sl-6", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(600);
            var badges = scene.Page.Locator(".list-group-item .badge, .list-group-item .item-badge");
            var count = await badges.CountAsync();
            for (var i = 0; i < Math.Min(count, 4); i++)
            {
                await scene.HighlightAsync(badges.Nth(i));
                await scene.PauseAsync(800);
                await scene.ClearHighlightsAsync();
            }
        });
    }

    private static async Task Row(Scene scene, int index, string section, string text, string answer, bool required, string min = null, string max = null, string unit = null)
    {
        await scene.TypeAsync(Field(scene, $"Questions_{index}__Section"), section, delay: 30);
        await scene.TypeAsync(Field(scene, $"Questions_{index}__Text"), text, delay: 25);
        await scene.SelectAsync(Field(scene, $"Questions_{index}__Kind"), answer, pauseAfter: 400);
        if (required)
        {
            await scene.ClickAsync(Field(scene, $"Questions_{index}__Required"), pauseAfter: 300);
        }

        if (min is not null)
        {
            await scene.TypeAsync(Field(scene, $"Questions_{index}__Min"), min, delay: 40);
            await scene.TypeAsync(Field(scene, $"Questions_{index}__Max"), max, delay: 40);
            await scene.TypeAsync(Field(scene, $"Questions_{index}__Unit"), unit, delay: 40);
        }
    }

    private static async Task ChecklistAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders/settings/checklists");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cl-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add checklist"));
            await scene.TypeAsync(Field(scene, "Name"), "Furnace safety check", delay: 35);
            await scene.ScrollAsync(0, 250);
        });

        await scene.StepAsync("cl-2", async () =>
        {
            await scene.TypeAsync(Field(scene, "Questions_0__Section"), "Before", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_0__Text"), "Gas smell on arrival?", delay: 25);
            await scene.TypeAsync(Field(scene, "Questions_0__Help"), "Ask the customer before going in.", delay: 18);
            await scene.HighlightAsync(Field(scene, "Questions_0__Kind"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(Field(scene, "Questions_0__Kind"), "Yes or no", pauseAfter: 600);
        });

        await scene.StepAsync("cl-3", async () =>
        {
            await scene.ClickAsync(Field(scene, "Questions_0__Required"), pauseAfter: 400);
            await scene.TypeAsync(Field(scene, "Questions_1__Section"), "After", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_1__Text"), "Flue gas CO reading", delay: 25);
            await scene.SelectAsync(Field(scene, "Questions_1__Kind"), "Number", pauseAfter: 400);
            await scene.ClickAsync(Field(scene, "Questions_1__Required"), pauseAfter: 300);
            await scene.TypeAsync(Field(scene, "Questions_1__Min"), "0", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_1__Max"), "100", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_1__Unit"), "ppm", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_2__Section"), "After", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_2__Text"), "Heat exchanger", delay: 25);
            await scene.SelectAsync(Field(scene, "Questions_2__Kind"), "Pass, fail or N/A", pauseAfter: 400);
            await scene.ClickAsync(Field(scene, "Questions_2__Required"), pauseAfter: 300);
            await scene.HighlightAsync(Field(scene, "Questions_1__Choices"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("cl-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".list-group-item a").Filter(new() { HasTextString = "Furnace safety check" }).First);
            await scene.ScrollAsync(0, 500);
            await scene.TypeAsync(Field(scene, "Questions_3__Section"), "After", delay: 40);
            await scene.TypeAsync(Field(scene, "Questions_3__Text"), "Photo of the damage", delay: 25);
            await scene.SelectAsync(Field(scene, "Questions_3__Kind"), "Photo", pauseAfter: 400);
            await scene.SelectAsync(Field(scene, "Questions_3__ShowWhenQuestionId"), "Heat exchanger", pauseAfter: 400);
            await scene.TypeAsync(Field(scene, "Questions_3__ShowWhenEquals"), "Fail", delay: 50);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
        });
    }

    private static async Task TypeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders/settings/types");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add work order type"));
            await scene.TypeAsync(Field(scene, "Name"), "Furnace repair", delay: 40);
            await Field(scene, "Color").FillAsync("#c92a2a");
            await scene.HighlightAsync(Field(scene, "Color"));
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("type-2", async () =>
        {
            await Put(scene, Field(scene, "DefaultDurationMinutes"), "60", delay: 60);
            await Put(scene, Field(scene, "CrewSize"), "1", delay: 60);
            await scene.SelectAsync(Field(scene, "DefaultPriority"), "High", pauseAfter: 500);
            await scene.SelectAsync(Field(scene, "ServiceLevelPolicyId"), "Standard service", pauseAfter: 600);
        });

        await scene.StepAsync("type-3", async () =>
        {
            await scene.ScrollAsync(0, 400);
            await scene.HighlightAsync(Field(scene, "BillingMode"));
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
            await scene.SelectAsync(Field(scene, "BillingMode"), "For the time and materials used", pauseAfter: 600);
            await scene.HighlightAsync(Field(scene, "FixedPrice"));
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Field(scene, "Currency"));
            await scene.PauseAsync(700);
            await scene.ClearHighlightsAsync();
            await Put(scene, Field(scene, "Currency"), "USD", delay: 60);
        });

        await scene.StepAsync("type-4", async () =>
        {
            await scene.ScrollAsync(0, 400);
            await scene.SelectAsync(Field(scene, "RequiredSkills_0__SkillId"), "Gas heating", pauseAfter: 400);
            await Put(scene, Field(scene, "RequiredSkills_0__MinProficiency"), "2", delay: 60);
            await scene.ClickAsync(Card(scene, "Who Can Do It").Locator("input.form-check-input").First, pauseAfter: 600);
            await scene.HighlightAsync(scene.Page.GetByText("Dispatch offers only technicians").First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("type-5", async () =>
        {
            await scene.ScrollAsync(0, 400);
            await scene.ClickAsync(Field(scene, "RequiresSignature"), pauseAfter: 500);
            await Put(scene, Field(scene, "RequiredPhotos"), "1", delay: 60);
        });

        await scene.StepAsync("type-6", async () =>
        {
            await scene.ScrollAsync(0, 400);
            await scene.ClickAsync(Card(scene, "Checklists").Locator("input.form-check-input").First, pauseAfter: 600);
            var lines = Card(scene, "Lines Every Work Order Starts With");
            var row1 = lines.Locator("tbody tr, .row-line").Nth(0);
            await scene.ScrollAsync(0, 400);
            await scene.SelectAsync(lines.Locator("select").Nth(0), "Labor", pauseAfter: 300);
            await scene.TypeAsync(lines.Locator("input.form-control-sm").Nth(0), "Labor, per hour", delay: 25);
            await Put(scene, lines.Locator("input.form-control-sm").Nth(1), "1", delay: 40);
            await Put(scene, lines.Locator("input.form-control-sm").Nth(2), "95.00", delay: 40);
            if (!await lines.Locator("input.form-check-input").Nth(0).IsCheckedAsync())
            {
                await scene.ClickAsync(lines.Locator("input.form-check-input").Nth(0), pauseAfter: 300);
            }
            await scene.SelectAsync(lines.Locator("select").Nth(1), "Product", pauseAfter: 300);
            await scene.TypeAsync(lines.Locator("input.form-control-sm").Nth(3), "Furnace filter", delay: 25);
            await Put(scene, lines.Locator("input.form-control-sm").Nth(4), "1", delay: 40);
            await Put(scene, lines.Locator("input.form-control-sm").Nth(5), "24.00", delay: 40);
            if (!await lines.Locator("input.form-check-input").Nth(1).IsCheckedAsync())
            {
                await scene.ClickAsync(lines.Locator("input.form-check-input").Nth(1), pauseAfter: 300);
            }
        });

        await scene.StepAsync("type-7", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
            await scene.PauseAsync(800);
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item .badge").First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item a, .list-group-item button").Filter(new() { HasTextString = "Add Work Order" }).First);
            await scene.PauseAsync(1200);
            await scene.ClearHighlightsAsync();
        });
    }

    private static async Task SubStatusAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders/settings/sub-statuses");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Add sub-status"));
            await scene.TypeAsync(Field(scene, "Name"), "Waiting for parts", delay: 40);
            await scene.SelectAsync(Field(scene, "ParentStatus"), "On hold", pauseAfter: 500);
            await Field(scene, "Color").FillAsync("#e8590c");
            await scene.HighlightAsync(Field(scene, "Color"));
            await scene.PauseAsync(1000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await scene.ClickAsync(Field(scene, "PausesSla"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Save"));
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[type=search]").First, "wait", delay: 80);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item a.btn, .list-group-item button").Filter(new() { HasTextString = "Edit" }).First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator(".list-group-item a.btn, .list-group-item button").Filter(new() { HasTextString = "Delete" }).First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.NavigateAsync("/Admin/work-orders/settings/checklists");
            await scene.ClickAsync(scene.Page.Locator(".list-group-item a.btn, .list-group-item button").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal.show #modalOkButton, .modal.show .btn-danger").First, pauseAfter: 1200);
        });

        await scene.StepAsync("sub-4", async () =>
        {
            await scene.NavigateAsync("/Admin/service-levels");
            await scene.ClickAsync(scene.Page.Locator(".list-group-item a.btn, .list-group-item button").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator(".modal.show #modalOkButton, .modal.show .btn-danger").First, pauseAfter: 1500);
        });
    }

    private static async Task TogetherAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fit-1", async () =>
        {
            await scene.ClickAsync(Btn(scene, "Add Work Order"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextString = "Furnace repair" }).First);
            await scene.PauseAsync(700);
            await scene.HighlightAsync(scene.Page.Locator("select").First);
            await scene.PauseAsync(1100);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(scene.Page.Locator("input[type=number]").First);
            await scene.PauseAsync(1100);
            await scene.ClearHighlightsAsync();
            await scene.ScrollAsync(0, 3000);
            await scene.PauseAsync(600);
            await scene.HighlightAsync(Card(scene, "Lines").Locator("tbody tr").Nth(0));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            await scene.HighlightAsync(Card(scene, "Lines").Locator("tbody tr").Nth(1));
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("fit-2", async () =>
        {
            for (var i = 0; i < 6; i++)
            {
                await scene.ScrollAsync(0, -330);
                await scene.PauseAsync(900);
            }

            await scene.ScrollAsync(0, -3000);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Cancel"));
        });
    }
}
