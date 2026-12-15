using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ShowReportsAsync(Scene scene, string path)
    {
        await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + path));
        await scene.PauseAsync(600);
    }

    // Opens the Reports page behind the panel and the chat on it.
    private static async Task OpenChatOnReportsAsync(Scene scene, string path, bool newChat)
    {
        await ShowReportsAsync(scene, path);
        await BlurToolResultsAsync(scene);
        await OpenWidgetAsync(scene, newChat);
    }

    // Reloads the page behind the panel; the open chat stays open.
    private static Task RefreshBehindAsync(Scene scene) => ReloadAsync(scene);

    // ---- 03-tools ---------------------------------------------------------------------------------------------

    private static async Task ToolsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tools-1", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, ListRow(scene, "Report assistant").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(500);
            await TabAsync(scene, "Capabilities");
            var search = scene.Page.Locator("input[placeholder^='Search tools']").First;
            await search.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(search, pauseAfter: 300);
            await scene.TypeAsync(search, "report", 90);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tools-2", async () =>
        {
            var all = scene.Page.GetByText("Select All in Reports", new() { Exact = true }).First;
            await all.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ScrollByAsync(scene, 260, steps: 8);
            await scene.PauseAsync(1400);
            await all.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(all, pauseAfter: 900);
        });

        await scene.StepAsync("tools-3", async () =>
        {
            var all = scene.Page.GetByText("Select All in Report Builder", new() { Exact = true }).First;
            await all.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ScrollByAsync(scene, 300, steps: 8);
            await scene.PauseAsync(1400);
            await all.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(all, pauseAfter: 900);
            var search = scene.Page.Locator("input[placeholder^='Search tools']").First;
            await search.FillAsync("");
            await scene.Page.EvaluateAsync("() => document.querySelector(\"input[placeholder^='Search tools']\").dispatchEvent(new Event('input', { bubbles: true }))");
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }

    // ---- 04-run -----------------------------------------------------------------------------------------------

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/reports", newChat: true);
            await AskAndWaitAsync(scene, "run-1", "Which reports show calls?");
            await ExpandFirstCardAsync(scene);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("run-2", async () =>
        {
            await AskAndWaitAsync(scene, "run-2", "Run Call insights for the last 30 days, from 2026-11-15 to 2026-12-15.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await AskAndWaitAsync(scene, "run-3", "Search the designed reports for Activity outcomes by agent, then get it and show me its filters and the values they allow.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("run-4", async () =>
        {
            await AskAndWaitAsync(scene, "run-4", "Export Call insights from 2026-11-15 to 2026-12-15 as an Excel file.");
            await scene.PauseAsync(1200);
            var link = Widget(scene).Locator("a").Filter(new() { HasTextRegex = new("Download|Excel|xlsx") }).Last;

            if (await link.CountAsync() > 0)
            {
                await link.ScrollIntoViewIfNeededAsync();
                await scene.Page.Mouse.MoveAsync(0, 0);
                await link.HoverAsync();
                await scene.PauseAsync(1600);
            }

            await scene.PauseAsync(2200);
        });
    }

    // ---- 05-query ---------------------------------------------------------------------------------------------

    private static async Task QueryAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("q-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/reports/designs", newChat: true);
            await AskAsync(scene, "How many activities did each campaign have, by disposition? Use the activity data, not a report.");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("q-2", async () =>
        {
            await WaitForAnswerAsync(scene, "q-1", untilApproval: true);
            var cards = Widget(scene).Locator("[class*='tool'], [class*='step'], details, summary").Filter(new() { HasTextRegex = new(@"List Report Data Sets|Get Report Data Set Schema|Query Report Data") });
            await scene.PauseAsync(800);

            foreach (var name in new[] { "List Report Data Sets", "Get Report Data Set Schema", "Query Report Data" })
            {
                var card = Widget(scene).GetByText(name).First;

                if (await card.CountAsync() > 0)
                {
                    await card.ScrollIntoViewIfNeededAsync();
                    await scene.ClickAsync(card, pauseAfter: 1600);
                    await scene.ClickAsync(card, pauseAfter: 400);
                }
            }
        });

        await scene.StepAsync("q-3", async () =>
        {
            await ScrollChatToEndAsync(scene);
            await scene.PauseAsync(3200);
        });
    }

    private static async Task ScrollChatToEndAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await Widget(scene).EvaluateAsync("w => { for (const e of w.querySelectorAll('*')) { if (e.scrollHeight > e.clientHeight + 40) e.scrollTop = e.scrollHeight; } }");
        });
    }

    // ---- 06-build ---------------------------------------------------------------------------------------------

    private static async Task BuildAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("b-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/reports/designs", newChat: true);
            await AskAndWaitAsync(scene, "b-1", "Create a report group named Weekly under Operations, then show me the report groups.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("b-2", async () =>
        {
            await AskAndWaitAsync(scene, "b-2", "Save the number of activities by campaign and disposition as a report named Campaign dispositions, with a bar chart, in the group Operations / Weekly.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("b-3", async () =>
        {
            await RefreshBehindAsync(scene);
            await ShowManyAsync(scene, 2000, ListRow(scene, "Campaign dispositions"));
            await ClickCutAsync(scene, ListRow(scene, "Campaign dispositions").Locator("a").Filter(new() { HasTextRegex = Exact("Run") }).First);
            await scene.PauseAsync(2600);
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/reports/designs"));
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "b-3a", "Change the chart of Campaign dispositions to a line chart.");
            await AskAndWaitAsync(scene, "b-3b", "Undo that: restore the previous version.");
            await ClickCutAsync(scene, ListRow(scene, "Campaign dispositions").Locator("a").Filter(new() { HasTextRegex = Exact("Run") }).First);
            await scene.PauseAsync(3000);
        });
    }

    // ---- 07-views ---------------------------------------------------------------------------------------------

    private static async Task ViewsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("v-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/reports/views", newChat: true);
            await AskAndWaitAsync(scene, "v-1", "Save the activities with the name of the agent they are assigned to as a report view named Activities with agents.");
            await RefreshBehindAsync(scene);
            await ShowManyAsync(scene, 2200, ListRow(scene, "Activities with agents"));
        });

        await scene.StepAsync("v-2", async () =>
        {
            await AskAndWaitAsync(scene, "v-2", "Which reports and views use the view Activities with agents?");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("v-3", async () =>
        {
            await AskAndWaitAsync(scene, "v-3", "Delete the report view Calls this month.");
            await RefreshBehindAsync(scene);
            await scene.PauseAsync(2600);
        });
    }

    // ---- 08-share ---------------------------------------------------------------------------------------------

    private static async Task ShareAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("s-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/reports/designs", newChat: true);
            await ClickCutAsync(scene, ListRow(scene, "Campaign dispositions").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(2500);
            await AskAndWaitAsync(scene, "s-1", "Share Campaign dispositions with the role named Sales team.");
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("s-2", async () =>
        {
            await AskAndWaitAsync(scene, "s-2", "Create a share link to Campaign dispositions for Jamie Chen, whose user name is jamie.chen, that expires in 7 days.");
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("s-3", async () =>
        {
            await RefreshBehindAsync(scene);
            await scene.PauseAsync(1500);
            await TabAsync(scene, "Sharing");
            await scene.PauseAsync(2600);
            await scene.Page.EvaluateAsync("() => { const h = [...document.querySelectorAll('h1,h2,h3,h4,h5,h6,label,legend,div,span,p')].find(e => e.children.length === 0 && e.textContent.trim() === 'Share links'); if (h) h.scrollIntoView({ behavior: 'smooth', block: 'center' }); }");
            await scene.PauseAsync(2600);
            await scene.Page.EvaluateAsync("() => { const t = [...document.querySelectorAll('td,li,div,span,p,a')].filter(e => e.children.length === 0 && /jamie\\.chen/i.test(e.textContent) && e.closest('form, .tab-pane, [role=tabpanel]')); const e = t[t.length - 1]; if (e) e.scrollIntoView({ behavior: 'smooth', block: 'end' }); else window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' }); }");
            await scene.PauseAsync(4200);
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/reports/designs"));
            await OpenWidgetAsync(scene, newChat: false);
            await AskAndWaitAsync(scene, "s-3a", "Delete the report Campaign dispositions.");
            await AskAndWaitAsync(scene, "s-3b", "Now delete the report group Weekly.");
            await RefreshBehindAsync(scene);
            await scene.PauseAsync(2600);
        });
    }

    // ---- 09-subscriptions -------------------------------------------------------------------------------------

    private static async Task SubscriptionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sub-1", async () =>
        {
            await OpenChatOnReportsAsync(scene, "/Admin/Reports/subscriptions", newChat: true);
            await AskAndWaitAsync(scene, "sub-1", "Email Call insights every Monday at 8:00 to jamie.chen@example.com and priya.shah@example.com.");
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("sub-2", async () =>
        {
            await RefreshBehindAsync(scene);
            await scene.PauseAsync(2200);
            await AskAndWaitAsync(scene, "sub-2", "List my report subscriptions.");
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("sub-3", async () =>
        {
            await AskAndWaitAsync(scene, "sub-3a", "Send that subscription now.");
            await AskAndWaitAsync(scene, "sub-3b", "Delete it.");
            await RefreshBehindAsync(scene);
            await scene.PauseAsync(2600);
        });
    }
}
