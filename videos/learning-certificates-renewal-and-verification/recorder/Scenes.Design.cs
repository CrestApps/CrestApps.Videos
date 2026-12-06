using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Block(Scene scene, int row, string field)
        => Id(scene, $"CertificateTemplatePart_Blocks_{row}__{field}");

    private static ILocator BlockRow(Scene scene, int row)
        => Block(scene, row, "Text").Locator("xpath=ancestor::tr[1]");

    // ----- 05-design -----

    private static async Task DesignAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("tpl-1", async () =>
        {
            await MenuAsync(scene, "Content", "Content Items");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.Locator("#new-dropdown"), pauseAfter: 700);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a").Filter(new() { HasTextString = "Certificate Template" }).First);
            await scene.PauseAsync(900);
            await scene.TypeAsync(Id(scene, "TitlePart_Title"), "Contoso Certificate", delay: 55);
            var paper = Id(scene, "CertificateTemplatePart_PageSize");
            await ToLocatorAsync(scene, paper);
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_PageSize"), 1800);
            await TickAsync(scene, "CertificateTemplatePart_Landscape");
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_Landscape"), 1500);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_FontFamily"), 1700);
            var accent = Id(scene, "CertificateTemplatePart_AccentColor");
            await ToLocatorAsync(scene, accent);
            await scene.ClickAsync(accent, pauseAfter: 700);
            await accent.EvaluateAsync("e => { e.value = '#1e3a8a'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); }");
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_AccentColor"), 1700);
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_TextColor"), 1500);
            await TickAsync(scene, "CertificateTemplatePart_ShowBorder");
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_ShowBorder"), 1400);
            var background = scene.Page.Locator("#CertificateTemplatePart_BackgroundImage_Paths_FieldWrapper");
            await ToLocatorAsync(scene, background);
            await ShowAsync(scene, background, 2200);
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            await ToLocatorAsync(scene, Id(scene, "CertificateTemplatePart_ShowQrCode"));
            await TickAsync(scene, "CertificateTemplatePart_ShowQrCode");
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_ShowQrCode"), 1500);
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_QrX"), 3000);
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_QrTop"), 800);
            await ShowAsync(scene, Wrap(scene, "CertificateTemplatePart_QrSize"), 800);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            var firstRow = BlockRow(scene, 0);
            var table = firstRow.Locator("xpath=ancestor::table[1]");
            await ToLocatorAsync(scene, table);
            foreach (var header in new[] { "Text", "Left", "Top", "Width", "Size", "Align", "Lines", "Bold", "Accent" })
            {
                await ShowAsync(scene, table.Locator("th").Filter(new() { HasTextRegex = new Regex("^\\s*" + header + "\\s*$") }).First, 650);
            }

            await ShowAsync(scene, firstRow, 1600);
            await ShowAsync(scene, BlockRow(scene, 1), 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button, input[type=submit]").Filter(new() { HasTextRegex = new Regex("^\\s*Publish\\s*$") }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".message, .alert, [role=alert]").First, 2200);
        });

        await scene.StepAsync("tpl-5", async () =>
        {
            await OpenCertificationAsync(scene, Cfo);
            var card = CardOf(scene, "issued-certificates");
            await ToLocatorAsync(scene, card);
            await ChooseAsync(scene, Id(scene, "IssuedCertificates_CertificateTemplateId"), "Contoso Certificate", 1200);
            await ShowAsync(scene, Wrap(scene, "IssuedCertificates_CertificateTemplateId"), 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type='submit']").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(600);
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(Cfo) + "\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 300);
            await ToLocatorAsync(scene, CardOf(scene, "issued-certificates"));
            var preview = scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("Preview a Certificate") }).First;
            await ShowPdfAsync(scene, preview, 4500, "/Admin/certifications");
        });
    }
}
