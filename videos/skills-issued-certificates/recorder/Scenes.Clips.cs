using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string JamieCode = "K7M2-PQ4X-H9RT-3WDN";

    private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator HintOf(Scene scene, string fieldId)
        => scene.Page.Locator("#" + fieldId).Locator("xpath=ancestor::div[contains(@class,'mb-3') or contains(@class,'mb-2') or contains(@class,'ocat-wrapper')][1]").Locator(".hint, .form-text, small").First;

    private static ILocator Wrapper(Scene scene, string fieldId)
        => scene.Page.Locator("#" + fieldId).Locator("xpath=ancestor::div[contains(@class,'ocat-wrapper') or contains(@class,'form-check') or contains(@class,'mb-3')][1]");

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

    // ---- The printed certificate is a PDF, and the recording browser cannot draw a PDF. Its first page is drawn to a
    // picture and shown in the tab instead, on the grey of a PDF viewer.

    private static async Task ShowPdfAsPictureAsync(IRoute route)
    {
        var response = await route.FetchAsync();
        var type = response.Headers.TryGetValue("content-type", out var value) ? value : "";

        if (!type.Contains("pdf", StringComparison.OrdinalIgnoreCase))
        {
            await route.FulfillAsync(new() { Response = response });

            return;
        }

        var temp = Path.Combine(Path.GetTempPath(), "certificate-" + Guid.NewGuid().ToString("N"));
        await File.WriteAllBytesAsync(temp + ".pdf", await response.BodyAsync());

        using (var process = Process.Start(new ProcessStartInfo("python", $"\"C:/cavideo/r4/L4/pdf2png.py\" \"{temp}.pdf\" \"{temp}.png\"") { UseShellExecute = false, CreateNoWindow = true })!)
        {
            await process.WaitForExitAsync();
        }

        var picture = Convert.ToBase64String(await File.ReadAllBytesAsync(temp + ".png"));
        File.Delete(temp + ".pdf");
        File.Delete(temp + ".png");

        var html = "<!doctype html><html><head><title>Certificate</title></head><body style=\"margin:0;background:#525659;height:100vh;display:flex;align-items:center;justify-content:center\">"
            + "<img style=\"max-height:96vh;max-width:96vw;box-shadow:0 2px 14px rgba(0,0,0,.6)\" src=\"data:image/png;base64," + picture + "\"></body></html>";
        await route.FulfillAsync(new() { Status = 200, ContentType = "text/html", Body = html });
    }

    private static Task InstallPdfStillsAsync(Scene scene)
        => scene.Context.RouteAsync(new Regex(@"(/certificate-preview/|/certificates/document/|/certificate\.pdf)"), ShowPdfAsPictureAsync);

    // Clicks a link that opens a tab, records the tab for a while, closes it and comes back.
    private static async Task ShowTabAsync(Scene scene, ILocator link, int milliseconds)
    {
        var opener = scene.Page;
        await scene.MoveToAsync(link);
        await scene.PauseAsync(250);
        var popup = await opener.RunAndWaitForPopupAsync(async () => await link.ClickAsync());
        await popup.WaitForLoadStateAsync(LoadState.Load);
        await scene.SwitchToAsync(popup);
        await scene.PauseAsync(milliseconds);
        await scene.SwitchToAsync(opener);
        await popup.CloseAsync();
        await scene.PauseAsync(400);
    }

    // The public pages are shown signed out: the cookies are dropped (off camera) and the address is opened again.
    private static async Task OpenSignedOutAsync(Scene scene, string path)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Context.ClearCookiesAsync();
            var page = await scene.Context.NewPageAsync();
            await page.GotoAsync(BaseUrl + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.SwitchToAsync(page);
        });
    }

    private static async Task GoToCertificationTypeAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Certification Types", "Content");
        await scene.PauseAsync(1200);
        await ClickCutAsync(scene, ListRow(scene, "First aid").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(1200);
    }

    // ---- 03-numbering -----------------------------------------------------------------------------------------

    private static async Task NumberingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await InstallPdfStillsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await GoToCertificationTypeAsync(scene);
            await scene.Page.Locator("#IssuedCertificates_GenerateNumbers").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await TickAsync(scene, "IssuedCertificates_GenerateNumbers");
            await ShowManyAsync(scene, 5000, Wrapper(scene, "IssuedCertificates_GenerateNumbers"));
        });

        await scene.StepAsync("type-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#IssuedCertificates_NumberPrefix"), "FA-");
            var template = scene.Page.Locator("#IssuedCertificates_CertificateTemplateId");
            await OpenAsListAsync(scene, template, 2, 2500);
            await ShowManyAsync(scene, 3500, scene.Page.GetByText("Certificate templates are content items of the Certificate Template type.").First);
            await CloseListAsync(template);
        });

        await scene.StepAsync("type-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ListRow(scene, "First aid").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(1000);
            var preview = scene.Page.Locator("a").Filter(new() { HasTextString = "Preview a Certificate" }).First;
            await preview.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2500, scene.Page.GetByText("The preview uses the saved settings and template.").First);
            await ShowTabAsync(scene, preview, 4500);
        });
    }

    // ---- 04-template ------------------------------------------------------------------------------------------

    private static async Task TemplateAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await InstallPdfStillsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        var title = scene.Page.Locator("#TitlePart_Title");

        await scene.StepAsync("tpl-1", async () =>
        {
            await GoToCutAsync(scene, "Content Items", "Content");
            await scene.PauseAsync(1500);
            await ClickCutAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "New Certificate Template" }).First);
            await scene.PauseAsync(1200);
            await SetAsync(scene, title, "Contoso certificate");
            await ShowManyAsync(scene, 4500, scene.Page.GetByText("Background image", new() { Exact = true }).First, scene.Page.GetByText("A JPEG or PNG stretched over the whole page").First);
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            var paper = scene.Page.Locator("#CertificateTemplatePart_PageSize");
            await OpenAsListAsync(scene, paper, 2, 2800);
            await CloseListAsync(paper);
            await ShowManyAsync(scene, 2200, Wrapper(scene, "CertificateTemplatePart_Landscape"));
            await ShowManyAsync(scene, 2800, Wrapper(scene, "CertificateTemplatePart_FontFamily"));
            var accent = scene.Page.Locator("#CertificateTemplatePart_AccentColor");
            await accent.ScrollIntoViewIfNeededAsync();
            await scene.MoveToAsync(accent);
            await accent.EvaluateAsync("e => { e.value = '#166534'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); }");
            await ShowManyAsync(scene, 2200, Wrapper(scene, "CertificateTemplatePart_AccentColor"), Wrapper(scene, "CertificateTemplatePart_TextColor"));
            await ShowManyAsync(scene, 2000, Wrapper(scene, "CertificateTemplatePart_ShowBorder"));
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            await ShowManyAsync(scene, 3500, Wrapper(scene, "CertificateTemplatePart_ShowQrCode"));
            await ShowManyAsync(scene, 4000, Wrapper(scene, "CertificateTemplatePart_QrX"), Wrapper(scene, "CertificateTemplatePart_QrTop"), Wrapper(scene, "CertificateTemplatePart_QrSize"));
            var points = scene.Page.GetByText("Positions are in points").First;
            await scene.Page.Locator("#CertificateTemplatePart_Landscape").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 3000, points);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            var first = scene.Page.Locator("#CertificateTemplatePart_Blocks_0__Text");
            await first.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 280, 8);
            await scene.PauseAsync(400);
            await SetAsync(scene, first, "Certificate of Completion");
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = Exact("Publish") }).Last, pauseAfter: 400);
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Create"), new() { Timeout = 30000 });
            await scene.PauseAsync(1500);
            await GoToCertificationTypeAsync(scene);
            var template = scene.Page.Locator("#IssuedCertificates_CertificateTemplateId");
            await template.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await template.SelectOptionAsync(new SelectOptionValue { Label = "Contoso certificate" });
            await OpenAsListAsync(scene, template, 3, 1500);
            await CloseListAsync(template);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await ClickCutAsync(scene, ListRow(scene, "First aid").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(800);
            var preview = scene.Page.Locator("a").Filter(new() { HasTextString = "Preview a Certificate" }).First;
            await preview.ScrollIntoViewIfNeededAsync();
            await ShowTabAsync(scene, preview, 3500);
        });
    }

    // ---- 05-list ----------------------------------------------------------------------------------------------

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await InstallPdfStillsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await GoToCutAsync(scene, "Certificates", "Content");
            await scene.PauseAsync(1500);
            var jamie = ListRow(scene, "Jamie Chen");
            await ShowManyAsync(scene, 3000, jamie);
            await ShowManyAsync(scene, 4000, jamie.Locator("a").Filter(new() { HasTextString = "Certificate" }).First, jamie.Locator("a").Filter(new() { HasTextString = "Verification Page" }).First);
        });

        await scene.StepAsync("list-2", async () =>
        {
            await ShowTabAsync(scene, ListRow(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Certificate\\s*$") }).First, 5500);
        });
    }

    // ---- 06-verify --------------------------------------------------------------------------------------------

    private static async Task VerifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await InstallPdfStillsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await GoToCutAsync(scene, "Certificates", "Content");
            await scene.PauseAsync(1500);
            var link = ListRow(scene, "Jamie Chen").Locator("a").Filter(new() { HasTextString = "Verification Page" }).First;
            await ShowManyAsync(scene, 2000, link);
            await OpenSignedOutAsync(scene, "/certificates/verify/" + JamieCode);
            await scene.PauseAsync(2500);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            await ShowManyAsync(scene, 2200, scene.Page.Locator(".badge").First);

            foreach (var label in new[] { "Holder", "Issued by", "Number", "Issued on", "Valid until", "Code" })
            {
                var term = scene.Page.Locator("dt").Filter(new() { HasTextRegex = Exact(label) }).First;
                await ShowManyAsync(scene, 900, term, term.Locator("xpath=following-sibling::dd[1]"));
            }

            await ShowManyAsync(scene, 2500, scene.Page.Locator("a").Filter(new() { HasTextString = "View the Certificate" }).First);
        });

        await scene.StepAsync("ver-3", async () =>
        {
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/certificates/verify", new() { WaitUntil = WaitUntilState.NetworkIdle }));
            await scene.PauseAsync(1200);
            await SetAsync(scene, scene.Page.Locator("#code"), "b5tq8jz2m6rw4khc");
            await ShowManyAsync(scene, 2800, scene.Page.GetByText("The code is printed on the certificate, under its QR code.").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Verify") }).First);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 3500, scene.Page.Locator(".badge").First);
        });
    }

    // ---- 07-withdraw ------------------------------------------------------------------------------------------

    private static async Task WithdrawAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await InstallPdfStillsAsync(scene);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("wd-1", async () =>
        {
            await GoToCutAsync(scene, "Certificates", "Content");
            await scene.PauseAsync(1500);
            var jamie = ListRow(scene, "Jamie Chen");
            await scene.ClickAsync(jamie.GetByRole(AriaRole.Button, new() { Name = "Actions" }).First, pauseAfter: 700);
            var withdraw = jamie.Locator(".dropdown-menu:visible a").Filter(new() { HasTextString = "Withdraw" }).First;
            await ShowManyAsync(scene, 3500, withdraw);
            await scene.ClickAsync(withdraw, pauseAfter: 1500);
            await ShowManyAsync(scene, 2000, scene.Page.Locator(".modal:visible .modal-body").First);
            await scene.ClickAsync(scene.Page.Locator(".modal:visible button").Filter(new() { HasTextRegex = Exact("Ok") }).First, pauseAfter: 400);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2500);
            await ShowManyAsync(scene, 2500, ListRow(scene, "Jamie Chen"));
        });

        await scene.StepAsync("wd-2", async () =>
        {
            await OpenSignedOutAsync(scene, "/certificates/verify/" + JamieCode);
            await scene.PauseAsync(2000);
            await ShowManyAsync(scene, 2500, scene.Page.Locator(".badge").First);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("dt").Filter(new() { HasTextString = "Revoked on" }).First);
        });
    }

    // ---- 08-automation ----------------------------------------------------------------------------------------

    private static ILocator Category(Scene scene, string name) => scene.Page.Locator($"[data-cy='toolbox-category-{name}']");

    private static ILocator Card(Scene scene, string activity) => scene.Page.Locator($"[data-cy='toolbox-activity-{activity}']");

    private static ILocator Panel(Scene scene) => scene.Page.Locator(".wfd-activity-panel").First;

    private static async Task CompactMenuAsync(Scene scene)
    {
        await scene.Page.EvaluateAsync("() => { if (!document.body.classList.contains('left-sidebar-compact')) document.querySelector('.leftbar-compactor')?.click(); }");
        await Task.Delay(500);
    }

    private static async Task AutomationAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("auto-1", async () =>
        {
            // The workflow is created off camera: the video starts at the designer.
            await scene.OffCameraAsync(async () =>
            {
                await scene.Page.GotoAsync(BaseUrl + "/Admin/Workflows/Types/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await scene.Page.Locator("#Name").FillAsync("Send the certificate");
                await scene.Page.Locator("button").Filter(new() { HasTextString = "Create and open the designer" }).First.ClickAsync();
                await scene.Page.WaitForURLAsync("**/Types/Edit/**");
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await CompactMenuAsync(scene);
                await Task.Delay(2000);
            });
            await scene.ClickAsync(scene.Page.Locator("label[for='wfd-kind-events']"), pauseAfter: 500);
            await scene.ClickAsync(Category(scene, "Skills"), pauseAfter: 500);
            await Card(scene, "CertificateIssuedEvent").ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 2200, Card(scene, "CertificateIssuedEvent"));
            await ShowManyAsync(scene, 1600, Card(scene, "CertificateRenewedEvent"));
            await ShowManyAsync(scene, 1600, Card(scene, "CertificateRevokedEvent"));
            await Card(scene, "CertificateIssuedEvent").ScrollIntoViewIfNeededAsync();
            await scene.DragAsync(Card(scene, "CertificateIssuedEvent"), 780, 330);
            await Panel(scene).EvaluateAsync("e => { e.style.height = '520px'; }");
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 1800, scene.Page.GetByText("Certification types", new() { Exact = true }).First);
            await scene.ClickAsync(Panel(scene).Locator("button.dropdown-toggle").First, pauseAfter: 600);
            await scene.ClickAsync(Panel(scene).Locator(".dropdown-menu:visible li").Filter(new() { HasTextRegex = Exact("First aid") }).First, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await scene.ClickAsync(Panel(scene).Locator("button[type=submit]").Filter(new() { HasTextRegex = Exact("Apply") }).First, pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = Exact("Publish") }).First, pauseAfter: 1800);
        });

        await scene.StepAsync("auto-2", async () =>
        {
            await scene.OffCameraAsync(() => scene.Page.GotoAsync(BaseUrl + "/Admin/webhooks", new() { WaitUntil = WaitUntilState.NetworkIdle }));
            await scene.PauseAsync(1200);
            await ClickCutAsync(scene, ListRow(scene, "Training records").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await scene.PauseAsync(1500);
            await TickAsync(scene, "AllEvents", false);
            await scene.PauseAsync(800);
            var issued = scene.Page.Locator("input[value='skills.certificate.issued'], #event-skills-certificate-issued").First;
            var revoked = scene.Page.Locator("input[value='skills.certificate.revoked'], #event-skills-certificate-revoked").First;
            await issued.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await scene.ClickAsync(issued, pauseAfter: 900);
            await scene.ClickAsync(revoked, pauseAfter: 900);
            await ShowManyAsync(scene, 3500, scene.Page.Locator("#event-skills-certificate-renewed").Locator("xpath=ancestor::div[contains(@class,'form-check')][1]"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2500);
        });
    }
}
