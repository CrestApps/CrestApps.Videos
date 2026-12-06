using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Tax Forms" video, one method per "clip" of storyboard.json.
/// The site is the one of batch 2-04: Payroll, United States Payroll Filings, Tax Returns, Deployment, Recipes and Roles on.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-list", ListAsync),
        ("04-ready", ReadyAsync),
        ("05-form", FormAsync),
        ("06-payroll", PayrollAsync),
        ("07-sales", SalesAsync),
        ("08-off", OffAsync),
        ("09-admin", AdminAsync),
    ];

    /// <summary>
    /// The deployment plan the last clip adds a step to.
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);

        if (Environment.GetEnvironmentVariable("VIDEO_STAGE") == "945-on")
        {
            // After "08-off": the other videos of the batch need every form on.
            await page.GotoAsync(BaseUrl + "/Admin/taxation/tax-forms");
            var href = await page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "US-945" }).Locator("a.btn").First.GetAttributeAsync("href");
            await Seed.SubmitAsync(page, href, new() { ["TaxForm.Enabled"] = "true" }, "css:button.btn-primary[type=submit]");
            Console.WriteLine("Form 945 is on");
        }
        else
        {
            await Seed.SubmitAsync(page, "/Admin/DeploymentPlan/Create", new() { ["Name"] = "Contoso finance setup" }, "css:button.btn-primary.create");
            Console.WriteLine("Plan added");
        }

        await page.Context.CloseAsync();
    }

    private static ILocator FormRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static ILocator Tag(Scene scene, string row, string text)
        => FormRow(scene, row).Locator(".badge").Filter(new() { HasTextString = text }).First;

    private static ILocator Card(Scene scene, string title)
        => Heading(scene, title).Locator("xpath=ancestor::fieldset[1]");

    // The field with its label and hint of a tax form editor.
    private static ILocator FormField(Scene scene, string id) => scene.Page.Locator("#TaxForm_" + id).Locator("xpath=ancestor::div[contains(@class,'-wrapper')][1]");

    private static async Task OpenListAsync(Scene scene)
        => await GoToAsync(scene, "Tax Forms", "Commerce", "Taxation");

    private static async Task EditFormAsync(Scene scene, string name)
    {
        await scene.ClickAndWaitForNavigationAsync(FormRow(scene, name).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(800);
    }
}
