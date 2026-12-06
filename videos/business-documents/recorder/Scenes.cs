using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Business Documents video, one method per "clip" of storyboard.json. They start from the Contoso
/// site described in README.md and run in order: 03-templates and 04-look make the template Standard in one take,
/// 05-numbers changes the Invoices series, 06-print issues the draft invoice, 07-manage adds and removes a template.
/// admin is the only user who signs in.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-templates", TemplatesAsync),
        ("04-look", LookAsync),
        ("05-numbers", NumbersAsync),
        ("06-print", PrintAsync),
        ("07-manage", ManageAsync),
    ];

    private const string TemplatesHref = "/Admin/business-documents/templates";

    private static async Task MenuPathAsync(Scene scene, string[] groups, string href)
    {
        var nav = scene.Page.Locator("#left-nav");

        foreach (var group in groups)
        {
            var button = nav.Locator("button.nav-group-label, button.item-label").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(group)}\s*$") }).First;

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 400);
            }
        }

        await scene.ClickAndWaitForNavigationAsync(nav.Locator($"a[href$='{href}']").Last);
    }

    private static ILocator RowOf(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text, Visible = true }).Last;

    private static ILocator RowButton(Scene scene, string row, string name)
        => RowOf(scene, row).Locator("a, button").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(name)}\s*$") }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.Locator("span.hint").Filter(new() { HasTextString = text }).First;

    private static ILocator Template(Scene scene, string field) => scene.Page.Locator($"#BusinessDocumentTemplate_{field}");

    // Scrolls the page with the mouse wheel until the element is on screen.
    private static async Task ScrollToAsync(Scene scene, ILocator target, double margin = 140)
    {
        await target.WaitForAsync();

        for (var i = 0; i < 12; i++)
        {
            var box = await target.BoundingBoxAsync();
            var height = await scene.Page.EvaluateAsync<double>("() => window.innerHeight");

            if (box is null)
            {
                return;
            }

            if (box.Y >= margin && box.Y + Math.Min(box.Height, 300) <= height - 40)
            {
                return;
            }

            await ScrollAsync(scene, 0, Math.Clamp(box.Y - margin, -900, 900));
        }
    }

    private static Task ConfirmAsync(Scene scene)
        => scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextRegex = new Regex(@"^\s*(Ok|Yes|Issue)\s*$") }).First);

    // The Standard template as 03-templates and 04-look build it, filled without the camera up to the given step.
    private static async Task FillStandardAsync(Scene scene, bool withLook)
    {
        var page = scene.Page;
        await page.Locator("#BusinessDocumentTemplate_Name").FillAsync("Standard");
        await page.Locator("#BusinessDocumentTemplate_Description").FillAsync("Logo and footer for everything we send.");
        await page.Locator("#BusinessDocumentTemplate_IsDefault").CheckAsync(new() { Force = true });

        if (withLook)
        {
            await page.Locator("#BusinessDocumentTemplate_LogoUrl").FillAsync("/media/logo.png");
            await page.Locator("#BusinessDocumentTemplate_UseAccentColor").CheckAsync(new() { Force = true });
            await page.Locator("#BusinessDocumentTemplate_AccentColor").FillAsync("#2563eb");
            await page.Locator("#BusinessDocumentTemplate_PaperSize").SelectOptionAsync(new SelectOptionValue { Label = "A4" });
        }
    }

    // ----- 03-templates -----

    private static async Task TemplatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("tpl-1", async () =>
        {
            await MenuPathAsync(scene, ["Settings", "Business Documents"], TemplatesHref);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("There are no document templates yet").First, null, 2600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/templates/create']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(900);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            await scene.TypeAsync(Template(scene, "Name"), "Standard");
            await ShowAsync(scene, Hint(scene, "A name staff recognize"), null, 1800);
            await scene.TypeAsync(Template(scene, "Description"), "Logo and footer for everything we send.", delay: 35);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            var invoices = scene.Page.Locator("#BusinessDocumentTemplate_Kinds-Invoice");
            await ScrollToAsync(scene, invoices, 260);
            await ShowAsync(scene, invoices.Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'ocat-wrapper') or contains(@class,'form-group')][1]"), null, 2200);
            await ShowAsync(scene, Hint(scene, "The kinds of documents the template is for"), null, 2800);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            var isDefault = Template(scene, "IsDefault");
            await ScrollToAsync(scene, isDefault, 260);
            await scene.ClickAsync(scene.Page.Locator("label[for='BusinessDocumentTemplate_IsDefault']").First, pauseAfter: 900);
            await ShowAsync(scene, Hint(scene, "Documents of its kinds that name no template"), null, 3200);
        });
    }

    // ----- 04-look -----

    private static async Task LookAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(TemplatesHref + "/create");
        await FillStandardAsync(scene, withLook: false);
        await scene.StartCaptureAsync();

        await scene.StepAsync("look-1", async () =>
        {
            var logo = Template(scene, "LogoUrl");
            await ScrollToAsync(scene, logo, 260);
            await scene.TypeAsync(logo, "/media/logo.png");
            await ShowAsync(scene, Hint(scene, "The address of a PNG or JPEG image"), null, 3000);
        });

        await scene.StepAsync("look-2", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("label[for='BusinessDocumentTemplate_UseAccentColor']").First, pauseAfter: 900);
            await Template(scene, "AccentColor").FillAsync("#2563eb");
            await ShowAsync(scene, Template(scene, "AccentColor"), null, 1600);
            await ShowAsync(scene, Hint(scene, "The title, the header of the line table"), null, 3200);
        });

        await scene.StepAsync("look-3", async () =>
        {
            var paper = Template(scene, "PaperSize");
            await ShowAsync(scene, paper, null, 1500);
            await scene.SelectAsync(paper, "A4", pauseAfter: 1400);
            await ShowAsync(scene, Hint(scene, "The size of the pages"), null, 2400);
        });

        await scene.StepAsync("look-4", async () =>
        {
            var footer = Template(scene, "Footer");
            await ScrollToAsync(scene, footer, 260);
            await scene.TypeAsync(footer, "Contoso Ltd. Registered in Texas. Thank you for your business.", delay: 30);
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Standard"), null, 3200);
        });
    }

    // ----- 05-numbers -----

    private static ILocator Series(Scene scene, int index, string field) => scene.Page.Locator($"#ISite_NumberSeriesSettings_Series_{index}__{field}");

    private static ILocator SeriesCard(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator(".card-header, legend, h4, h5").Filter(new() { HasTextRegex = new Regex($@"^\s*{Regex.Escape(title)}") }) }).Last;

    private static async Task NumbersAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("num-1", async () =>
        {
            await MenuPathAsync(scene, ["Settings", "Business Documents"], "/Admin/Settings/number-series");
            await scene.PauseAsync(900);
            await ShowAsync(scene, SeriesCard(scene, "How Numbers Are Written"), null, 2200);

            await ShowAsync(scene, SeriesCard(scene, "Credit notes"), null, 800);
            await ScrollAsync(scene, 0, 480);
            await scene.PauseAsync(500);
            await ShowAsync(scene, SeriesCard(scene, "Invoices"), null, 800);
            await ShowAsync(scene, SeriesCard(scene, "Receipts"), null, 800);

            await ScrollToAsync(scene, SeriesCard(scene, "Invoices"), 200);
        });

        await scene.StepAsync("num-2", async () =>
        {
            var pattern = Series(scene, 1, "Pattern");
            await ShowAsync(scene, pattern, null, 1800);
            await pattern.ClearAsync();
            await scene.TypeAsync(pattern, "INV-{yyyy}-{seq:0000}", delay: 45);
            await scene.PauseAsync(1400);
        });

        await scene.StepAsync("num-3", async () =>
        {
            var first = Series(scene, 1, "FirstNumber");
            await first.ClearAsync();
            await scene.TypeAsync(first, "1");
            await scene.PauseAsync(700);
            var reset = Series(scene, 1, "Reset");
            await ShowAsync(scene, reset, null, 1400);
            await scene.SelectAsync(reset, "Each year", pauseAfter: 1200);
            await ShowAsync(scene, SeriesCard(scene, "Invoices").GetByText("INV-").Last, null, 3200);
        });

        await scene.StepAsync("num-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, SeriesCard(scene, "Invoices"), null, 3200);
        });
    }

    // ----- 06-print -----

    private static string RenderPdf(string pdf)
    {
        var png = Path.ChangeExtension(pdf, ".png");
        var script = "import pypdfium2 as p,sys;d=p.PdfDocument(sys.argv[1]);d[0].render(scale=1.2).to_pil().save(sys.argv[2])";
        using var process = Process.Start(new ProcessStartInfo("python", ["-c", script, pdf, png]) { UseShellExecute = false });
        process.WaitForExit();
        return png;
    }

    private static async Task PrintAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("print-1", async () =>
        {
            await MenuPathAsync(scene, ["Commerce"], "/Admin/invoices");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/invoices/Detail/']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAsync(scene.Page.Locator("button").Filter(new() { HasTextRegex = new Regex(@"^\s*Issue\s*$"), Visible = true }).First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 2200);
            await ConfirmAsync(scene);
            await scene.PauseAsync(1600);
        });

        await scene.StepAsync("print-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/invoices/Document/']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, 400);
            await scene.PauseAsync(1800);
            await scene.ScrollAsync(0, -400);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("print-3", async () =>
        {
            var link = scene.Page.Locator("a, button").Filter(new() { HasTextRegex = new Regex(@"^\s*Download PDF\s*$"), Visible = true }).First;
            await ShowAsync(scene, link, null, 1400);
            var download = await scene.Page.RunAndWaitForDownloadAsync(() => scene.ClickAsync(link, pauseAfter: 600));
            var pdf = Path.Combine(Path.GetTempPath(), "business-document.pdf");
            await download.SaveAsAsync(pdf);
            string png = null;
            await scene.OffCameraAsync(() =>
            {
                png = RenderPdf(pdf);
                return Task.CompletedTask;
            });

            // The browser that records has no PDF viewer: the first page of the PDF that was just downloaded is shown as
            // an opened file would be.
            var data = Convert.ToBase64String(File.ReadAllBytes(png));
            await scene.Page.GotoAsync("data:text/html,<body style='margin:0;background:%23525659;display:flex;justify-content:center;align-items:flex-start;height:100vh;overflow:hidden'><img style='height:96vh;margin-top:2vh;box-shadow:0 2px 14px rgba(0,0,0,.5)' src='data:image/png;base64," + data + "'></body>");
            await scene.PauseAsync(4500);
        });
    }

    // ----- 07-manage -----

    private static async Task ManageAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("man-1", async () =>
        {
            await MenuPathAsync(scene, ["Settings", "Business Documents"], TemplatesHref);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href$='/templates/create']").Filter(new() { Visible = true }).First);
            await scene.PauseAsync(700);
            await scene.TypeAsync(Template(scene, "Name"), "Invoices, Letter");
            await scene.ClickAsync(scene.Page.Locator("label[for='BusinessDocumentTemplate_Kinds-Invoice']").First, pauseAfter: 500);
            await scene.ClickAsync(scene.Page.Locator("label[for='BusinessDocumentTemplate_IsDefault']").First, pauseAfter: 700);
            await scene.SelectAsync(Template(scene, "PaperSize"), "Letter", pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, RowOf(scene, "Standard"), null, 1800);
            await ShowAsync(scene, RowOf(scene, "Invoices, Letter"), null, 2200);
        });

        await scene.StepAsync("man-2", async () =>
        {
            await scene.ClickAsync(RowButton(scene, "Invoices, Letter", "Delete"), pauseAfter: 1000);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-dialog").First, null, 2400);
            await ConfirmAsync(scene);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("man-3", async () =>
        {
            await MenuPathAsync(scene, ["Access Control"], "/Admin/Roles/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a[href*='/Admin/Roles/Edit/Editor']").First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "business document");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage business document templates" }).First, null, 2200);
            await scene.Page.Locator("#search-box").ClearAsync();
            await scene.TypeAsync(scene.Page.Locator("#search-box"), "number series");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("tr").Filter(new() { HasTextString = "Manage number series" }).First, null, 2400);
        });

        await scene.StepAsync("man-4", async () =>
        {
            await MenuPathAsync(scene, ["Tools", "Deployments"], "/Admin/DeploymentPlan/Index");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "Documents to staging" }).First);
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await scene.TypeAsync(scene.Page.Locator(".modal.show #search-box").First, "document");
            await scene.PauseAsync(900);
            var add = scene.Page.Locator(".modal.show a[href*='BusinessDocumentTemplatesDeploymentStep']").First;
            await ShowAsync(scene, add.Locator("xpath=ancestor::div[contains(concat(' ',@class,' '),' card ')][1]"), null, 2600);
            await scene.ClickAndWaitForNavigationAsync(add);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).Last);
            await scene.PauseAsync(2000);
        });
    }
}
