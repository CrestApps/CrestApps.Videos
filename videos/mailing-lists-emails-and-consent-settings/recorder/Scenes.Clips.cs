using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string SettingsPath = "/Admin/Settings/mailing-lists";
    private const string ModeId = "ISite_MailingListConsentSettings_RemoteAddressMode";

    private const string LayoutText = "<p><strong>Contoso</strong></p> {{ Content }} <p>Contoso, 100 Main Street, Springfield</p>";

    private const string ConfirmSubject = "Please confirm your subscription to {{ List.Name }}";

    private const string ConfirmBody = "<p>Hello {{ Member.Name }},</p><p>Please confirm that you want {{ List.Name }}.</p><p><a href=\"{{ Links.Verify }}\">Confirm my subscription</a></p><p><a href=\"{{ Links.Unsubscribe }}\">Unsubscribe</a></p>";

    private static ILocator Card(Scene scene, string cssClass) => scene.Page.Locator("fieldset." + cssClass).First;

    // Text that is pasted in one go, as a person would paste it.
    private static async Task PasteAsync(Scene scene, ILocator field, string value)
    {
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 300);
        await field.FillAsync(value);
        await scene.PauseAsync(700);
    }

    // ---- 03-baseurl -------------------------------------------------------------------------------------------

    private static async Task BaseUrlAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("base-1", async () =>
        {
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 4500, scene.Page.Locator(".alert-warning").First);
        });

        await scene.StepAsync("base-2", async () =>
        {
            await GoToCutAsync(scene, "General", "Settings");
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#ISite_BaseUrl"), "http://localhost:5504");
            await ShowManyAsync(scene, 1500, Block(scene, "ISite_BaseUrl"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1800);
            await GoToCutAsync(scene, "Lists", "Mailing Lists");
            await scene.PauseAsync(3000);
        });
    }

    // ---- 04-proof ---------------------------------------------------------------------------------------------

    private static async Task ProofAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        // A drop-down list is drawn by the browser, outside the page, and does not show in the recording: the select is opened as a list of its four choices instead.
        var mode = scene.Page.Locator("#" + ModeId);
        var options = mode.Locator("option");

        await scene.StepAsync("proof-1", async () =>
        {
            await GoToCutAsync(scene, "Mailing Lists", "Settings");
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 1200, Heading(scene, "Proof of Consent"));
            await mode.EvaluateAsync("e => { e.size = 4; }");
            await scene.PauseAsync(600);
            await scene.HighlightAsync(mode, padding: 3);
            await scene.PauseAsync(2500);
            await scene.ClearHighlightsAsync();
        });

        var hints = Card(scene, "ocat-card-proof-of-consent").Locator(".hint");

        // The two hints run together in one paragraph; they are set apart so that each one can be marked on its own.
        await hints.First.EvaluateAsync("e => { for (const h of e.parentElement.querySelectorAll('.hint')) { h.style.display = 'block'; h.style.marginTop = '8px'; } }");

        await scene.StepAsync("proof-2", async () =>
        {
            await scene.ClickAsync(options.Nth(0), pauseAfter: 1200);
            await ShowManyAsync(scene, 5500, hints.Nth(0));
        });

        await scene.StepAsync("proof-3", async () =>
        {
            await scene.ClickAsync(options.Nth(1), pauseAfter: 2800);
            await scene.ClickAsync(options.Nth(2), pauseAfter: 3000);
        });

        await scene.StepAsync("proof-4", async () =>
        {
            await scene.ClickAsync(options.Nth(3), pauseAfter: 2500);
            await scene.ClickAsync(options.Nth(0), pauseAfter: 700);
            await mode.EvaluateAsync("e => { e.size = 0; e.removeAttribute('size'); }");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("proof-5", async () =>
        {
            await ShowManyAsync(scene, 4500, hints.Nth(1));
        });
    }

    // ---- 05-layout --------------------------------------------------------------------------------------------

    private static async Task LayoutAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(SettingsPath);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lay-1", async () =>
        {
            await scene.PauseAsync(600);
            var card = Card(scene, "ocat-card-e-mail-layout");
            await Heading(scene, "E-mail Layout").ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 120, 3);
            await ShowManyAsync(scene, 7500, card.Locator("p.text-body-secondary").First);
        });

        await scene.StepAsync("lay-2", async () =>
        {
            await PasteAsync(scene, scene.Page.Locator("#ISite_MailingListEmailSettings_Layout"), LayoutText);
            await ShowManyAsync(scene, 4500, Block(scene, "ISite_MailingListEmailSettings_Layout"));
        });
    }

    // ---- 06-templates -----------------------------------------------------------------------------------------

    private static async Task TemplatesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync(SettingsPath);
        await scene.StartCaptureAsync();

        var confirm = Card(scene, "ocat-card-confirm-a-sign-up");
        var body = scene.Page.Locator("#ISite_MailingListEmailSettings_Templates_0__Body");

        await scene.StepAsync("tpl-1", async () =>
        {
            await scene.PauseAsync(500);
            await Heading(scene, "Confirm a Sign-Up").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await TickAsync(scene, "ISite_MailingListEmailSettings_Templates_0__IsEnabled");
            await ShowManyAsync(scene, 3500, Block(scene, "ISite_MailingListEmailSettings_Templates_0__IsEnabled"));
        });

        await scene.StepAsync("tpl-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ISite_MailingListEmailSettings_Templates_0__Subject"), ConfirmSubject);
            await PasteAsync(scene, body, ConfirmBody);
            await ShowManyAsync(scene, 4500, confirm.Locator(".hint").Last);
        });

        await scene.StepAsync("tpl-3", async () =>
        {
            await Heading(scene, "Welcome").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(2500);
            await Heading(scene, "Confirm the Address of a Subscriber").ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 300, 4);
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("tpl-4", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(3500);

            // Break the Body on purpose: a closing "}}" is missing.
            await body.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(body, pauseAfter: 400);
            await body.FillAsync(ConfirmBody.Replace("{{ Links.Verify }}", "{{ Links.Verify "));
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
            var error = scene.Page.Locator("span.field-validation-error[data-valmsg-for*='Templates[0].Body']").First;
            await ShowManyAsync(scene, 5500, error);

            await scene.ClickAsync(body, pauseAfter: 400);
            await body.FillAsync(ConfirmBody);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(3000);
        });
    }
}
