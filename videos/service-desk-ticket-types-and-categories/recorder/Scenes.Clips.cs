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

    private static ILocator Text(Scene scene, string text)
        => scene.Page.GetByText(text, new() { Exact = false }).First;

    // The row of a form field: its label, the field and the hint.
    private static ILocator Row(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static ILocator SideLink(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator SideLinkLast(Scene scene, string text)
        => scene.Page.Locator("#left-nav a, #left-nav button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).Last;

    // Clicks the entries of the admin menu in turn, such as Service Desk, Statuses.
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

    private static ILocator Picker(IPage page, string selectId)
        => page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#" + selectId) }).First;

    private static ILocator ModalButton(Scene scene, string pattern)
        => scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(pattern) }).First;

    // Replaces the number in a field, typing it so it shows.
    private static async Task TypeNumberAsync(Scene scene, string id, string value)
    {
        await Id(scene, id).FillAsync("");
        await scene.TypeAsync(Id(scene, id), value, delay: 140);
    }

    private static async Task ToAsync(Scene scene, string id)
    {
        await scene.Page.Locator("#" + id).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

    // A field of a settings form, found by the end of its id (the ids of a part's settings start with the type and part names).
    private static ILocator Ends(Scene scene, string suffix) => scene.Page.Locator($"[id$='{suffix}']").First;

    private static ILocator RowEnds(Scene scene, string suffix)
        => scene.Page.Locator(".ocat-wrapper").Filter(new() { Has = scene.Page.Locator($"[id$='{suffix}']") }).First;

    private static ILocator PickerHost(Scene scene, string idPrefix)
        => scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator($"select[id*='{idPrefix}']") }).First;

    private static async Task ToLocatorAsync(Scene scene, ILocator target)
    {
        await target.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
        await scene.PauseAsync(1000);
    }

    // Design, Content Definition, Content Types.
    private static Task ContentTypesAsync(Scene scene) => MenuAsync(scene, "Design", "Content Definition", "Content Types");

    private static ILocator TypeLink(Scene scene, string name)
        => scene.Page.Locator("a.list-item-search-text").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s*$") }).First;

    private static async Task TypeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await ContentTypesAsync(scene);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, TypeLink(scene, "Ticket"), 1200);
            await ShowAsync(scene, TypeLink(scene, "IT request"), 1200);
            await scene.ClickAndWaitForNavigationAsync(Id(scene, "btnCreate"));
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "DisplayName"), "HR request", delay: 110);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("label.form-check-label").Filter(new() { HasTextRegex = new Regex("^\\s*Title\\s*$") }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("label.form-check-label").Filter(new() { HasTextRegex = new Regex("^\\s*Ticket\\s*$") }).First, pauseAfter: 900);
            await ShowAsync(scene, Text(scene, "Makes a content type a ticket type"), 2200);
            await scene.ClickAndWaitForNavigationAsync(Id(scene, "add-selected-parts-button"));
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("type-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Field" }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "DisplayName"), "Start date", delay: 110);
            await scene.ClickAsync(scene.Page.Locator("label[for='Fields_2_']").First, pauseAfter: 1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.save").First);
            await scene.PauseAsync(1500);
            await MenuAsync(scene, "Service Desk", "Tickets");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Btn(scene, "New Ticket"), pauseAfter: 3000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(700);
        });
    }

    private static async Task SettingsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("set-1", async () =>
        {
            await ContentTypesAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(TypeLink(scene, "HR request"));
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/ContentParts/TicketPart/Edit']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(Ends(scene, "_DefaultDeskId"), pauseAfter: 2200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(Ends(scene, "_DefaultDeskId"), "HR");
            await ShowAsync(scene, RowEnds(scene, "_DefaultDeskId"), 1800);
        });

        await scene.StepAsync("set-2", async () =>
        {
            var team = PickerHost(scene, "DefaultTeamId");
            await scene.ClickAsync(team.Locator("button.dropdown-toggle").First, pauseAfter: 1500);
            await scene.ClickAsync(team.Locator(".dropdown-menu li a").Filter(new() { HasTextRegex = new Regex("^\\s*People Operations\\s*$") }).First, pauseAfter: 900);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, RowEnds(scene, "_DefaultPriorityId"), 1500);
            await ShowAsync(scene, team.Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper')][1]"), 1500);
            await ShowAsync(scene, RowEnds(scene, "_ServiceLevelPolicyId"), 1800);
        });

        await scene.StepAsync("set-3", async () =>
        {
            var skills = PickerHost(scene, "RequiredSkillIds");
            await ToLocatorAsync(scene, skills);
            await scene.ClickAsync(skills.Locator("button.dropdown-toggle").First, pauseAfter: 2500);
            await ShowAsync(scene, Text(scene, "Only team members who hold every one of these skills"), 2200);
        });

        await scene.StepAsync("set-4", async () =>
        {
            await scene.Page.Keyboard.PressAsync("Escape");
            await ToLocatorAsync(scene, Ends(scene, "_CustomerSubmittable"));
            await ShowAsync(scene, RowEnds(scene, "_CustomerSubmittable"), 2000);
            await scene.TypeAsync(Ends(scene, "_PortalDescription"), "Questions about pay, leave and benefits.", delay: 45);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("set-5", async () =>
        {
            await ToLocatorAsync(scene, Ends(scene, "_CategoryTaxonomyId"));
            await scene.ClickAsync(Ends(scene, "_CategoryTaxonomyId"), pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, RowEnds(scene, "_CategoryRequired"), 1800);
            await ShowAsync(scene, RowEnds(scene, "_CategoryLeavesOnly"), 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.save, button[type=submit].btn-primary").First);
            await scene.PauseAsync(2500);
        });
    }

    private static async Task CategoriesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cat-1", async () =>
        {
            await MenuAsync(scene, "Content", "Content Items");
            await scene.PauseAsync(1000);
            await scene.TypeAsync(scene.Page.Locator("#search-box, input[type=search]").First, "type:Taxonomy", delay: 90);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*IT categories\\s*$") }).First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Id(scene, "TaxonomyPart_TermContentType"), 1800);
            await scene.Page.Locator(".menu-item").Filter(new() { HasTextString = "Hardware" }).First.EvaluateAsync("e => e.scrollIntoView({ block: 'center', behavior: 'smooth' })");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("cat-2", async () =>
        {
            var network = scene.Page.Locator(".menu-item.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*Network\\b") }).First;
            await ToLocatorAsync(scene, network);
            await scene.ClickAndWaitForNavigationAsync(network.Locator("a:has-text('Edit')").First);
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Text(scene, "What a new ticket"), 1800);
            await ShowAsync(scene, Row(scene, "TicketCategoryPart_DeskId"), 1000);
            await ShowAsync(scene, Row(scene, "TicketCategoryPart_PriorityId"), 600);
            await scene.SelectAsync(Id(scene, "TicketCategoryPart_PriorityId"), "High");
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("cat-3", async () =>
        {
            await ToAsync(scene, "TicketCategoryPart_HiddenFromCustomers");
            await ShowAsync(scene, Row(scene, "TicketCategoryPart_HiddenFromCustomers"), 2000);
            await scene.TypeAsync(Id(scene, "TicketCategoryPart_CustomerDescription"), "Tell us which office and whether Wi-Fi or cable.", delay: 45);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("cat-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button").Filter(new() { HasTextString = "Save Term" }).First);
            await scene.PauseAsync(1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.publish, button[name='submit.Publish']").First);
            await scene.PauseAsync(2800);
        });
    }

    private static async Task ConditionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        var card = scene.Page.Locator("fieldset").Filter(new() { HasTextString = "Show This Field When" }).First;

        await scene.StepAsync("cond-1", async () =>
        {
            await ContentTypesAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(TypeLink(scene, "IT request"));
            await scene.PauseAsync(1200);
            await ScrollEditAsync(scene, "LaptopModel");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Fields/LaptopModel/Edit']").First);
            await scene.PauseAsync(1200);
            await ToLocatorAsync(scene, card);
        });

        await scene.StepAsync("cond-2", async () =>
        {
            await ShowAsync(scene, Ends(scene, "ConditionalFieldSettingsDisplayDriver_Match"), 1200);
            await scene.ClickAsync(Ends(scene, "Conditions_0__Operator"), pauseAfter: 3500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await ShowAsync(scene, Ends(scene, "Conditions_0__Source").Locator("xpath=ancestor::tr[1]"), 1800);
        });

        await scene.StepAsync("cond-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Cancel" }).First);
            await scene.PauseAsync(1200);
            await ScrollEditAsync(scene, "Affected");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Fields/Affected/Edit']").First);
            await scene.PauseAsync(1200);
            await ToLocatorAsync(scene, card);
            await ShowAsync(scene, Ends(scene, "Conditions_0__Source").Locator("xpath=ancestor::tr[1]"), 1800);
        });

        await scene.StepAsync("cond-4", async () =>
        {
            await ShowAsync(scene, Text(scene, "Leave the conditions empty to always show the field."), 3500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Cancel" }).First);
            await scene.PauseAsync(1500);
        });
    }

    // Scrolls the type editor so the Edit button of a field is on screen.
    private static async Task ScrollEditAsync(Scene scene, string fieldName)
        => await ToLocatorAsync(scene, scene.Page.Locator($"a[href*='/Fields/{fieldName}/Edit']").First);

    private static async Task FormAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("see-1", async () =>
        {
            await MenuAsync(scene, "Service Desk", "Tickets");
            await scene.PauseAsync(900);
            await scene.ClickAsync(Btn(scene, "New Ticket"), pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.dropdown-item").Filter(new() { HasTextRegex = new Regex("^\\s*IT request\\s*$") }).First);
            await scene.PauseAsync(1200);
            var first = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Choose a category" }).First;
            await scene.ClickAsync(first, pauseAfter: 2500);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(first, "Hardware");
            await scene.PauseAsync(1200);
            var second = scene.Page.Locator("select:visible").Filter(new() { HasTextString = "Laptop" }).First;
            await scene.ClickAsync(second, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.SelectAsync(second, "Laptop");
            await scene.PauseAsync(1500);
            await ShowAsync(scene, Row(scene, "ITRequest_LaptopModel_Text"), 2000);
        });

        await scene.StepAsync("see-2", async () =>
        {
            await ToAsync(scene, "ITRequest_Outage_Value");
            await scene.ClickAsync(Id(scene, "ITRequest_Outage_Value"), pauseAfter: 1500);
            await ShowAsync(scene, Row(scene, "ITRequest_Affected_Text"), 2000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Cancel" }).First);
            await scene.PauseAsync(1200);
        });
    }
}
