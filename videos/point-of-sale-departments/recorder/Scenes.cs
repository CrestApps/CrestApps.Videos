using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Point of sale: departments and department keys" video, one method per "clip" of storyboard.json.
/// The site is the one the web register video leaves behind (registers, four departments, one closed shift).
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-department", DepartmentAsync),
        ("04-keys", KeysAsync),
        ("05-access", AccessAsync),
        ("06-sales", SalesAsync),
        ("07-move", MoveAsync),
    ];

    /// <summary>
    /// Adds what this video needs on top of the web register's site: the department Tobacco, switched off (the plan Store setup
    /// comes from the register video's seed).
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        await Seed.SubmitAsync(
            page,
            "/Admin/pos-departments/create",
            new() { ["Name"] = "Tobacco", ["Number"] = "12", ["IsEnabled"] = "false" },
            "css:button.btn-primary[type=submit]");
        Console.WriteLine("Tobacco added");

        await page.Context.CloseAsync();
    }

    // Searches the Features page, whose box filters the list as it is typed.
    private static async Task SearchFeaturesAsync(Scene scene, string text)
    {
        await GoToAsync(scene, "Features", "Tools");
        var box = scene.Page.Locator("input[type=search], #search-box").First;
        await scene.ClickAsync(box, pauseAfter: 200);
        await scene.OffCameraAsync(async () =>
        {
            await box.FillAsync(text);
            await Task.Delay(1500);
        });
        await scene.PauseAsync(500);
    }

    private static ILocator Feature(Scene scene, string name)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextRegex = new Regex("^\\s*(Select\\s*)?" + Regex.Escape(name) + "\\s+" + Regex.Escape(name) + "(\\s|$)"), Visible = true }).First;

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;
}
