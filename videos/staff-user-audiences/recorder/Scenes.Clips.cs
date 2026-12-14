using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator RuleSource(Scene scene, int index) => scene.Page.Locator($"select[name='Rules[{index}].Source']");

    private static ILocator RuleValues(Scene scene, int index, string label)
        => scene.Page.Locator($"select[name='Rules[{index}].Values'][aria-label='{label}']");

    // A native select does not draw its list in the recording: it is shown as a list box for a moment, then put back.
    private static async Task OpenAsListAsync(Scene scene, ILocator select, int size, int pause = 1800)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await select.EvaluateAsync("(e, n) => { e.size = n; }", size);
        await scene.PauseAsync(500);
        await scene.HighlightAsync(select, padding: 3);
        await scene.PauseAsync(pause);
        await scene.ClearHighlightsAsync();
    }

    private static async Task CloseListAsync(ILocator select)
        => await select.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");

    // Shows the rules in a list, clicks the one wanted, and puts the select back.
    private static async Task ChooseRuleAsync(Scene scene, int index, string label, int pause = 1400)
    {
        var select = RuleSource(scene, index);
        await OpenAsListAsync(scene, select, 7, pause);
        var option = select.Locator("option").Filter(new() { HasTextRegex = Exact(label) }).First;
        await scene.ClickAsync(option, pauseAfter: 500);
        await CloseListAsync(select);
        await scene.PauseAsync(500);
    }

    private static async Task PickValueAsync(Scene scene, ILocator list, string text)
    {
        await list.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(list.Locator("option").Filter(new() { HasTextRegex = Exact(text) }).First, pauseAfter: 700);
    }

    private static async Task TypeFastAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 100);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 12);
        await scene.PauseAsync(200);
    }

    private static async Task OpenAudiencesAsync(Scene scene)
    {
        await GoToCutAsync(scene, "User Audiences", "Content");
        await scene.PauseAsync(1000);
    }

    private static async Task FillGeneralOffCameraAsync(Scene scene, string name, string technical, string description)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/Admin/user-audiences/edit", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.Page.Locator("#DisplayName").FillAsync(name);
            await scene.Page.Locator("#Name").FillAsync(technical);

            if (description.Length > 0)
            {
                await scene.Page.Locator("#Description").FillAsync(description);
            }
        });
    }

    // ---- 03-add -----------------------------------------------------------------------------------------------

    private static async Task AddAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("aud-1", async () =>
        {
            await OpenAudiencesAsync(scene);
            await ShowManyAsync(scene, 4500, ListRow(scene, "StaffUnlinked").Locator("xpath=preceding::li[contains(@class,'list-group-item')][1]"), ListRow(scene, "StaffUnlinked"));
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a").Filter(new() { HasTextRegex = Exact("Add Audience") }).First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("aud-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#DisplayName"), "Spanish speakers in Seattle");
            await SetAsync(scene, scene.Page.Locator("#Name"), "SpanishSpeakersSeattle");
            await ShowManyAsync(scene, 2800, scene.Page.GetByText("Other features keep this name to target the audience").First);
            await SetAsync(scene, scene.Page.Locator("#Description"), "Service staff in Seattle who can serve customers in Spanish.");
        });

        await scene.StepAsync("aud-3", async () =>
        {
            var join = scene.Page.Locator("#Join");
            await join.ScrollIntoViewIfNeededAsync();
            await OpenAsListAsync(scene, join, 2, 3500);
            await CloseListAsync(join);
            await ShowManyAsync(scene, 1200, join);
        });
    }

    // ---- 04-teams-skills --------------------------------------------------------------------------------------

    private static async Task TeamsSkillsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        await FillGeneralOffCameraAsync(scene, "Spanish speakers in Seattle", "SpanishSpeakersSeattle", "Service staff in Seattle who can serve customers in Spanish.");

        await scene.StepAsync("rule-1", async () =>
        {
            await RuleSource(scene, 0).ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ChooseRuleAsync(scene, 0, "Member of a team or its sub-teams");
            await PickValueAsync(scene, RuleValues(scene, 0, "Member of a team or its sub-teams"), "Seattle Depot");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("rule-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#user-audience-add-rule"), pauseAfter: 400);
            await ChooseRuleAsync(scene, 1, "Holds a skill", 500);
            await PickValueAsync(scene, RuleValues(scene, 1, "Holds a skill"), "Spanish");
            await ChooseRuleAsync(scene, 1, "Holds a valid certification", 400);
            await ShowManyAsync(scene, 1300, RuleValues(scene, 1, "Holds a valid certification"));
            await ChooseRuleAsync(scene, 1, "Holds a skill", 300);
            await ShowManyAsync(scene, 700, RuleValues(scene, 1, "Holds a skill"));
        });

        await scene.StepAsync("rule-2b", async () =>
        {
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("Within a rule a person matches any of the values chosen.").First);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Spanish speakers in Seattle"));
        });
    }

    // ---- 05-people --------------------------------------------------------------------------------------------

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await OpenAudiencesAsync(scene);
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Spanish speakers in Seattle").Locator("a").Filter(new() { HasTextRegex = Exact("People") }).First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("2 people match the rules today.").First);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Sofia Reyes"), ListRow(scene, "Jamie Chen"));
        });

        await scene.StepAsync("ppl-2", async () =>
        {
            await GoToCutAsync(scene, "All Staff", "Staff");
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 4500, ListRow(scene, "Daniel Okafor"));
            await scene.OffCameraAsync(() => scene.Page.GoBackAsync());
            await scene.PauseAsync(600);
            await ShowManyAsync(scene, 1500, ListRow(scene, "Sofia Reyes"));
        });
    }

    // ---- 06-staff ---------------------------------------------------------------------------------------------

    private static async Task StaffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rule-3", async () =>
        {
            await OpenAudiencesAsync(scene);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("main a").Filter(new() { HasTextRegex = Exact("Add Audience") }).First);
            await scene.PauseAsync(600);
            await TypeFastAsync(scene, scene.Page.Locator("#DisplayName"), "Full-time staff past probation");
            await TypeFastAsync(scene, scene.Page.Locator("#Name"), "FullTimePastProbation");
            await RuleSource(scene, 0).ScrollIntoViewIfNeededAsync();
            await ChooseRuleAsync(scene, 0, "Hired at least some days ago", 600);
            await TypeFastAsync(scene, scene.Page.Locator("input[name='Rules[0].Number']"), "90");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rule-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#user-audience-add-rule"), pauseAfter: 400);
            await ChooseRuleAsync(scene, 1, "Employment type", 500);
            var types = RuleValues(scene, 1, "Employment type");
            await ShowManyAsync(scene, 1500, types);
            await PickValueAsync(scene, types, "Full time");
            await scene.PauseAsync(400);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("ppl-3", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "Full-time staff past probation").Locator("a").Filter(new() { HasTextRegex = Exact("People") }).First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("3 people match the rules today.").First);
            await ShowManyAsync(scene, 3500, ListRow(scene, "Priya Patel"), ListRow(scene, "Sofia Reyes"), ListRow(scene, "Marcus Hill"));
        });

        await scene.StepAsync("ppl-4", async () =>
        {
            await OpenAudiencesAsync(scene);
            var row = ListRow(scene, "Full-time staff past probation");
            await ShowManyAsync(scene, 2500, ListRow(scene, "Spanish speakers in Seattle"), row);
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextRegex = Exact("Actions") }).First, pauseAfter: 3000);
        });
    }
}
