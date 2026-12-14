using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string ImportPath = "/Admin/import/contents/MailingLists.MailingListMember";
    private const string CsvFile = "C:/cavideo/r4/L4/files/trade-fair-2026.csv";

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Term(Scene scene, string label)
        => scene.Page.Locator("dt").Filter(new() { HasTextRegex = Exact(label) }).First;

    private static ILocator Described(Scene scene, string label)
        => Term(scene, label).Locator("xpath=following-sibling::dd[1]");

    private static async Task ShowTermsAsync(Scene scene, int milliseconds, params string[] labels)
    {
        var targets = new List<ILocator>();

        foreach (var label in labels)
        {
            if (await Term(scene, label).CountAsync() > 0)
            {
                targets.Add(Term(scene, label));
                targets.Add(Described(scene, label));
            }
        }

        await ShowManyAsync(scene, milliseconds, targets.ToArray());
    }

    private static ILocator ColumnRow(Scene scene, string name)
        => scene.Page.Locator("table tbody tr").Filter(new() { Has = scene.Page.Locator("tbody th", new() { HasTextRegex = Exact(name) }) }).First;

    private static ILocator FilterGroup(Scene scene, string header)
        => scene.Page.Locator("div.btn-group.filter").Filter(new() { Has = scene.Page.Locator($"select[aria-label='{header}']") }).First;

    private static async Task OpenFilterAsync(Scene scene, string header, int pause = 2200)
        => await scene.ClickAsync(FilterGroup(scene, header).Locator("button.dropdown-toggle"), pauseAfter: pause);

    private static async Task ChooseFilterAsync(Scene scene, string header, string text)
    {
        var item = FilterGroup(scene, header).Locator("ul.dropdown-menu a").Filter(new() { HasTextRegex = Exact(text) }).First;
        await scene.MoveToAsync(item);
        await scene.PauseAsync(400);
        await scene.WaitForNavigationAsync(() => item.ClickAsync());
        await scene.PauseAsync(1200);
    }

    // ---- 03-file ----------------------------------------------------------------------------------------------

    private static async Task FileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("file-1", async () =>
        {
            await GoToCutAsync(scene, "Import", "Content");
            await scene.PauseAsync(1500);
            var import = scene.Page.Locator("main button.dropdown-toggle:has-text('Import')").First;
            await scene.ClickAsync(import, pauseAfter: 1200);
            await ClickCutAsync(scene, scene.Page.Locator(".dropdown-menu.show a:has-text('Mailing list members')").First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("file-2", async () =>
        {
            await Heading(scene, "File Requirements").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-header, .card-title, h5", new() { HasTextString = "File Requirements" }) }).First;
            await ShowManyAsync(scene, 6000, card.Locator("ul, ol, p").First, scene.Page.Locator("a:has-text('Download template'), button:has-text('Download template')").First);
        });

        await scene.StepAsync("file-3", async () =>
        {
            await scene.Page.Locator("thead th:has-text('Columns Requirements')").First.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 6000, ColumnRow(scene, "List"), ColumnRow(scene, "Email"));
        });

        await scene.StepAsync("file-4", async () =>
        {
            await ShowManyAsync(scene, 9000, ColumnRow(scene, "Name"), ColumnRow(scene, "Status"), ColumnRow(scene, "Source"), ColumnRow(scene, "Tags"));
        });
    }

    // ---- 04-upload --------------------------------------------------------------------------------------------

    private static async Task UploadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(ImportPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("up-1", async () =>
        {
            await scene.Page.EvaluateAsync("() => window.scrollTo({ top: 0, behavior: 'smooth' })");
            await scene.PauseAsync(1200);
            var box = scene.Page.Locator("input[type=file]").First;
            await scene.MoveToAsync(scene.Page.Locator("input[type=file]").First.Locator("xpath=.."));
            await scene.PauseAsync(600);
            await box.SetInputFilesAsync(CsvFile);
            await scene.PauseAsync(1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:has-text('Upload')").First);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("up-2", async () =>
        {
            // The import runs in the background: it is waited for off camera.
            await scene.OffCameraAsync(async () =>
            {
                for (var attempt = 0; attempt < 60; attempt++)
                {
                    await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });

                    if ((await scene.Page.ContentAsync()).Contains("Download Errors"))
                    {
                        break;
                    }

                    await Task.Delay(2000);
                }
            });

            var row = ListRow(scene, "trade-fair-2026.csv");
            await ShowManyAsync(scene, 4500, row.Locator(".metadata"), row.Locator("div[aria-label='Records with errors, by reason']"));
            await scene.ClickAsync(row.Locator("button.actions"), pauseAfter: 900);
            await ShowManyAsync(scene, 4500, row.Locator("a:has-text('Download Errors')").First);
        });
    }

    // ---- 05-result --------------------------------------------------------------------------------------------

    private static async Task ResultAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("res-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1000);
            await ClickCutAsync(scene, ListRow(scene, "Trade Fair Contacts").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(1000);
            await OpenFilterAsync(scene, "Joined through");
            await ChooseFilterAsync(scene, "Joined through", "Import");
            await ShowManyAsync(scene, 4500, ListRow(scene, "dana.lee@example.com"), ListRow(scene, "omar.haddad@example.com"), ListRow(scene, "sofia.rossi@example.com"), ListRow(scene, "liam.oconnor@example.com"));
        });

        await scene.StepAsync("res-2", async () =>
        {
            await ClickCutAsync(scene, ListRow(scene, "dana.lee@example.com").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await scene.Page.Locator(".card-header:has-text('Evidence of consent')").First.ScrollIntoViewIfNeededAsync();
            await ShowTermsAsync(scene, 5000, "Where", "Added by");
        });

        await scene.StepAsync("res-3", async () =>
        {
            await scene.NavigateAsync("/Admin/mailing-lists");
            await ClickCutAsync(scene, ListRow(scene, "Weekly News").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(800);
            await OpenFilterAsync(scene, "Show");
            await ChooseFilterAsync(scene, "Show", "Unsubscribed");
            await ShowManyAsync(scene, 5000, ListRow(scene, "taylor.brooks@example.com"));
        });

        await scene.StepAsync("res-4", async () =>
        {
            await scene.NavigateAsync("/Admin/mailing-lists");
            await ClickCutAsync(scene, ListRow(scene, "Trade Fair Contacts").Locator("a:has-text('Members')").First);
            await scene.PauseAsync(800);
            await ClickCutAsync(scene, ListRow(scene, "liam.oconnor@example.com").Locator("a:has-text('View')").First);
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 5000, scene.Page.Locator("button:has-text('Send a New Link'), a:has-text('Send a New Link')").First);
        });
    }

    // ---- 06-report --------------------------------------------------------------------------------------------

    private static ILocator Tab(Scene scene, string name)
        => scene.Page.Locator("[data-report-designer] .nav-link").Filter(new() { HasTextString = name });

    private static ILocator DesignerField(Scene scene, string key)
        => scene.Page.Locator($".report-designer-field[data-field-key=\"{key}\"]");

    private static ILocator Shelf(Scene scene, string kind)
        => scene.Page.Locator($".report-designer-shelf-zone[data-shelf={kind}]");

    private static ILocator Pill(Scene scene, string text)
        => scene.Page.Locator(".report-designer-pill").Filter(new() { HasTextString = text }).First;

    private static ILocator Button(Scene scene, string name)
        => scene.Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(400);
    }

    private static async Task ReportAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();
        const string Prefix = "Mailinglistmembers.";

        await scene.StepAsync("rep-1", async () =>
        {
            await GoToCutAsync(scene, "Report Builder", "Reports");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "New Report" }).First);
            await scene.Page.EvaluateAsync("() => localStorage.removeItem('crestapps-report-designer-layout')");
            await CompactMenuAsync(scene);
            await scene.ClickAsync(Tab(scene, "Settings"), pauseAfter: 300);
            await scene.TypeAsync(scene.Page.Locator(".report-designer-settings input[type=text]").First, "Members by list", delay: 28);
            await scene.ClickAsync(Tab(scene, "Design"), pauseAfter: 600);
            await scene.ClickAsync(Button(scene, "Add data set"), pauseAfter: 800);
            var modal = scene.Page.Locator(".modal.show");
            await scene.ClickAsync(modal.Locator(".nav-link").Filter(new() { HasTextString = "Mailing lists" }), pauseAfter: 600);
            var card = modal.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = Exact("Mailing list members") }) }).First;
            await ShowManyAsync(scene, 2500, card);
            await scene.MoveToAsync(card);
            await scene.ClickAsync(card.Locator(".card-footer button").First, pauseAfter: 1800);
        });

        await scene.StepAsync("rep-2", async () =>
        {
            await ShowManyAsync(scene, 4500, DesignerField(scene, Prefix + "List"), DesignerField(scene, Prefix + "Email"), DesignerField(scene, Prefix + "Name"), DesignerField(scene, Prefix + "Status"), DesignerField(scene, Prefix + "Source"), DesignerField(scene, Prefix + "SourceName"), DesignerField(scene, Prefix + "IsVerified"), DesignerField(scene, Prefix + "SyncState"));
            await ShowManyAsync(scene, 4500, DesignerField(scene, Prefix + "SignedUpUtc"), DesignerField(scene, Prefix + "SubscribedUtc"), DesignerField(scene, Prefix + "UnsubscribedUtc"), DesignerField(scene, Prefix + "EmailVerifiedUtc"), DesignerField(scene, Prefix + "StatusChangedUtc"));
        });

        await scene.StepAsync("rep-3", async () =>
        {
            await scene.DragToAsync(DesignerField(scene, Prefix + "List"), Shelf(scene, "columns"));
            await scene.PauseAsync(250);
            await scene.DragToAsync(DesignerField(scene, Prefix + "Status"), Shelf(scene, "columns"), 120);
            await scene.PauseAsync(250);
            await scene.DragToAsync(DesignerField(scene, "$count"), Shelf(scene, "columns"), 220);
            await scene.PauseAsync(3000);
            await scene.ClickAsync(Pill(scene, "Status").Locator("button").Last, pauseAfter: 900);
            await scene.DragToAsync(DesignerField(scene, Prefix + "SourceName"), Shelf(scene, "columns"), 120);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("rep-4", async () =>
        {
            await scene.PauseAsync(3500);
            var export = scene.Page.Locator("[data-report-designer] :is(a,button)").Filter(new() { HasTextRegex = new Regex("CSV|Export", RegexOptions.IgnoreCase) }).First;

            if (await export.CountAsync() > 0)
            {
                await scene.MoveToAsync(export);
            }

            await scene.PauseAsync(3000);
        });
    }

    // ---- 07-deploy --------------------------------------------------------------------------------------------

    private static async Task DeployAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        async Task AddStepAsync(string title)
        {
            await scene.ClickAsync(scene.Page.Locator("main :is(a,button):has-text('Add Step')").First, pauseAfter: 900);
            await scene.PauseAsync(800);
            var card = scene.Page.Locator(".modal.show .card").Filter(new() { Has = scene.Page.Locator(".card-title", new() { HasTextRegex = Exact(title) }) }).First;
            await card.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 4500, card);
            await ClickCutAsync(scene, card.Locator("a.btn").Last);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.create").First);
            await scene.PauseAsync(2000);
        }

        await scene.StepAsync("dep-1", async () =>
        {
            await GoToCutAsync(scene, "Plans", "Tools", "Deployments");
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ListRow(scene, "Lists to staging").Locator("a:has-text('Manage Steps')").First);
            await scene.PauseAsync(800);
            await AddStepAsync("Mailing lists");
        });

        await scene.StepAsync("dep-2", async () =>
        {
            await AddStepAsync("Mailing list members");
            await scene.PauseAsync(3500);
        });
    }
}
