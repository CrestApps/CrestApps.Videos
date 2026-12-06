using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Payroll Filings" video, one method per "clip" of storyboard.json.
/// The site is the batch site with the Payroll sample, two processed pay runs for Q3 2026 and a deposit (see README.md).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-prepare", PrepareFilingAsync),
        ("04-review", ReviewAsync),
        ("05-file", FileAsync),
        ("06-amend", AmendAsync),
        ("07-yearly", YearlyFormsAsync),
    ];

    // The pay runs and the deposit are seeded through the pages before recording (see README.md), so there is nothing to do here.
    public static Task PrepareAsync(IBrowser browser) => Task.CompletedTask;

    private static async Task ShowManyAsync(Scene scene, int milliseconds, params ILocator[] targets)
    {
        foreach (var target in targets)
        {
            if (await target.CountAsync() > 0)
            {
                await scene.HighlightAsync(target, padding: 3);
            }
        }

        await scene.PauseAsync(milliseconds);
        await scene.ClearHighlightsAsync();
    }

    private static async Task OpenFilingsAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/payroll/filings");
        await scene.PauseAsync(700);
    }

    private static ILocator FilingRow(Scene scene, params string[] texts)
    {
        var rows = scene.Page.Locator("li.list-group-item");

        foreach (var text in texts)
        {
            rows = rows.Filter(new() { HasTextString = text });
        }

        return rows.First;
    }

    // Off camera: the filings list, then the page of the filing whose row has all of these texts.
    private static async Task OpenFilingAsync(Scene scene, params string[] texts)
    {
        await OpenFilingsAsync(scene);
        var open = FilingRow(scene, texts).Locator("a").Filter(new() { HasTextRegex = Exact("Open") }).First;
        await scene.ClickAndWaitForNavigationAsync(open);
        await scene.PauseAsync(600);
    }

    private static ILocator PrepareCard(Scene scene)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = Exact("Prepare a filing") }) }).First;

    private static ILocator FieldsCard(Scene scene)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = Exact("Fields") }) }).First;

    private static ILocator FiledCard(Scene scene)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header", new() { HasTextRegex = Exact("Mark as filed") }) }).First;

    private static ILocator Line(Scene scene, string box)
        => FieldsCard(scene).Locator("tbody tr").Filter(new() { Has = scene.Page.Locator("td", new() { HasTextRegex = Exact(box) }) }).First;

    private static async Task ShowLinesAsync(Scene scene, int each, params string[] boxes)
    {
        foreach (var box in boxes)
        {
            var row = Line(scene, box);
            await row.ScrollIntoViewIfNeededAsync();
            await scene.HighlightAsync(row, padding: 3);
            await scene.PauseAsync(each);
            await scene.ClearHighlightsAsync();
        }
    }

    // A choice of the card "Prepare a filing" (the form, the quarter) and its Prepare button.
    private static async Task ChooseAsync(Scene scene, string id, string value, int pause = 900)
        => await scene.SelectAsync(scene.Page.Locator("#" + id), value, pause);

    private static async Task ClickPrepareAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(PrepareCard(scene).Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Prepare") }).First);
        await scene.PauseAsync(1800);
    }

    // The bottom bar button (the secondary ones may sit in a menu of the bar).
    private static async Task<ILocator> BarButtonAsync(Scene scene, string text)
    {
        var button = scene.Page.Locator(".action-bar-bottom button, .action-bar-bottom a").Filter(new() { HasTextRegex = Exact(text) }).First;

        if (!await button.IsVisibleAsync())
        {
            var more = scene.Page.Locator(".action-bar-bottom [data-bs-toggle=dropdown], .action-bar-bottom .dropdown-toggle, .action-bar-bottom .more-actions").First;

            if (await more.CountAsync() > 0)
            {
                await scene.ClickAsync(more, pauseAfter: 600);
            }
        }

        return button;
    }

    // Fills in the card Mark as filed: the day and the confirmation number.
    private static async Task FillFiledAsync(Scene scene, string day, string reference)
    {
        var date = scene.Page.Locator("#filedOn");
        await date.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(date, pauseAfter: 150);
        await date.FillAsync(day);
        await scene.PauseAsync(350);
        var number = scene.Page.Locator("#reference");
        await scene.TypeAsync(number, reference, 22);
        await scene.PauseAsync(400);
    }

    private static async Task MarkFiledAsync(Scene scene)
    {
        var button = await BarButtonAsync(scene, "Mark as Filed");
        await scene.ClickAndWaitForNavigationAsync(button);
        await scene.PauseAsync(1200);
    }
}
