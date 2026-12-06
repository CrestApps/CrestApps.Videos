using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string CertName = "Certified Forklift Operator";

    private static ILocator CardOf(Scene scene, string cssClass) => scene.Page.Locator(".ocat-card-" + cssClass).First;

    // The block of a field: the label, the field and its hint.
    private static ILocator Wrap(Scene scene, string id)
        => scene.Page.Locator("#" + id).Locator("xpath=ancestor::*[contains(concat(' ',normalize-space(@class),' '),' ocat-wrapper ') or contains(concat(' ',normalize-space(@class),' '),' form-check ') or contains(concat(' ',normalize-space(@class),' '),' mb-3 ')][1]");

    private static async Task TickAsync(Scene scene, string id)
    {
        var box = Id(scene, id);
        if (!await box.IsCheckedAsync())
        {
            await scene.ClickAsync(box, pauseAfter: 700);
        }
    }

    private static async Task TickQuietAsync(Scene scene, string id)
    {
        var box = Id(scene, id);
        if (!await box.IsCheckedAsync())
        {
            await box.CheckAsync();
        }
    }

    private static ILocator ReqSelect(Scene scene, string list, int row, string field)
        => scene.Page.Locator($"select[name='CertificationPath.{list}[{row}].{field}']");

    // Opens a native select, as a click does, and chooses an option; the popup itself is not drawn by the capture.
    private static async Task ChooseAsync(Scene scene, ILocator select, string label, int pause = 900)
    {
        await select.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(select, pauseAfter: pause);
        await scene.Page.Keyboard.PressAsync("Escape");
        await select.SelectOptionAsync(new SelectOptionValue { Label = label });
        await scene.PauseAsync(500);
    }

    private static async Task OpenCertificationAsync(Scene scene)
    {
        await MenuAsync(scene, "Content", "Certification Types");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + CertName + "\\s*$") }).First);
        await scene.PauseAsync(1000);
    }

    // What the earlier clips leave on the editor (nothing is saved until the end of 05-renewal), done off camera.
    private static async Task EarnedQuietAsync(Scene scene)
    {
        await TickQuietAsync(scene, "CertificationPath_Earned");
        await TickQuietAsync(scene, "CertificationPath_Enabled");
        await TickQuietAsync(scene, "CertificationPath_StartsOnFirstRequirement");
    }

    private static async Task RequirementsQuietAsync(Scene scene)
    {
        await ReqSelect(scene, "InitialRequirements", 0, "Kind").SelectOptionAsync(new SelectOptionValue { Label = "Course completed" });
        await ReqSelect(scene, "InitialRequirements", 0, "TargetId").SelectOptionAsync(new SelectOptionValue { Label = "Workplace Safety Basics" });
        await ReqSelect(scene, "InitialRequirements", 1, "Kind").SelectOptionAsync(new SelectOptionValue { Label = "Course completed" });
        await ReqSelect(scene, "InitialRequirements", 1, "TargetId").SelectOptionAsync(new SelectOptionValue { Label = "Forklift Operation" });
        await ReqSelect(scene, "RenewalRequirements", 0, "Kind").SelectOptionAsync(new SelectOptionValue { Label = "Course completed" });
        await ReqSelect(scene, "RenewalRequirements", 0, "TargetId").SelectOptionAsync(new SelectOptionValue { Label = "Forklift Operation" });
    }

    // ----- 03-earned -----

    private static async Task EarnedAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("earn-1", async () =>
        {
            await OpenCertificationAsync(scene);
            await ShowAsync(scene, Wrap(scene, "Certification_Name"), 1800);
            await ShowAsync(scene, Wrap(scene, "Certification_Issuer"), 1800);
            await ShowAsync(scene, Wrap(scene, "Certification_ValidityMonths"), 2600);
            await ShowAsync(scene, CardOf(scene, "certification"), 1200);
        });

        await scene.StepAsync("earn-2", async () =>
        {
            await ToLocatorAsync(scene, CardOf(scene, "issued-certificates"));
            await ShowAsync(scene, Wrap(scene, "IssuedCertificates_GenerateNumbers"), 3000);
            await ShowAsync(scene, Wrap(scene, "IssuedCertificates_NumberPrefix"), 2200);
            await ShowAsync(scene, Wrap(scene, "IssuedCertificates_CertificateTemplateId"), 2400);
        });

        await scene.StepAsync("earn-3", async () =>
        {
            await ToLocatorAsync(scene, CardOf(scene, "earned-through-learning"));
            await TickAsync(scene, "CertificationPath_Earned");
            await ShowAsync(scene, Wrap(scene, "CertificationPath_Earned"), 3500);
        });

        await scene.StepAsync("earn-4", async () =>
        {
            await ShowAsync(scene, Wrap(scene, "CertificationPath_Enabled"), 2800);
            await TickAsync(scene, "CertificationPath_Enabled");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("earn-5", async () =>
        {
            await ShowAsync(scene, Wrap(scene, "CertificationPath_StartsOnFirstRequirement"), 2800);
            await TickAsync(scene, "CertificationPath_StartsOnFirstRequirement");
            await ShowAsync(scene, CardOf(scene, "earned-through-learning"), 2400);
        });
    }

    // ----- 04-requirements -----

    private static async Task RequirementsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/certifications");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + CertName + "\\s*$") }).First);
        await EarnedQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("req-1", async () =>
        {
            await ToLocatorAsync(scene, CardOf(scene, "requirements"));
            await ChooseAsync(scene, Id(scene, "CertificationPath_Join"), "All of them", 1800);
            await ShowAsync(scene, Wrap(scene, "CertificationPath_Join"), 1500);
        });

        await scene.StepAsync("req-2", async () =>
        {
            var table = CardOf(scene, "requirements").Locator("table").First;
            await ToLocatorAsync(scene, table);
            await ChooseAsync(scene, ReqSelect(scene, "InitialRequirements", 0, "Kind"), "Course completed", 1800);
            await ChooseAsync(scene, ReqSelect(scene, "InitialRequirements", 0, "TargetId"), "Workplace Safety Basics", 1800);
            await ChooseAsync(scene, ReqSelect(scene, "InitialRequirements", 1, "Kind"), "Course completed", 900);
            await ChooseAsync(scene, ReqSelect(scene, "InitialRequirements", 1, "TargetId"), "Forklift Operation", 900);
            await ShowAsync(scene, table, 2200);
        });

        await scene.StepAsync("req-3", async () =>
        {
            var table = CardOf(scene, "requirements").Locator("table").First;
            await ShowAsync(scene, table.Locator("th").Filter(new() { HasTextString = "Minimum grade" }).First, 2200);
            await ShowAsync(scene, scene.Page.GetByText("A minimum grade is a percent from 0 to 100.").First, 3200);
        });

        await scene.StepAsync("req-4", async () =>
        {
            var table = CardOf(scene, "requirements").Locator("table").Nth(1);
            await ToLocatorAsync(scene, table);
            await ChooseAsync(scene, ReqSelect(scene, "RenewalRequirements", 0, "Kind"), "Course completed", 1200);
            await ChooseAsync(scene, ReqSelect(scene, "RenewalRequirements", 0, "TargetId"), "Forklift Operation", 1200);
            await ShowAsync(scene, scene.Page.GetByText("Leave empty to renew with the same requirements").First, 3200);
            await ShowAsync(scene, table, 1500);
        });
    }

    // ----- 05-renewal -----

    private static async Task RenewalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/certifications");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + CertName + "\\s*$") }).First);
        await EarnedQuietAsync(scene);
        await RequirementsQuietAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ren-1", async () =>
        {
            await ToLocatorAsync(scene, CardOf(scene, "expiry-and-renewal"));
            await ChooseAsync(scene, Id(scene, "CertificationPath_ReferenceDate"), "The day the requirements are met", 2600);
            await ShowAsync(scene, scene.Page.GetByText("How long a certificate lasts comes from").First, 3000);
        });

        await scene.StepAsync("ren-2", async () =>
        {
            await ShowAsync(scene, Wrap(scene, "CertificationPath_FixedMonth"), 1700);
            await ShowAsync(scene, Wrap(scene, "CertificationPath_FixedDay"), 1700);
            await ShowAsync(scene, Wrap(scene, "CertificationPath_MinimumIntervalMonths"), 2400);
        });

        await scene.StepAsync("ren-3", async () =>
        {
            await ToLocatorAsync(scene, Id(scene, "CertificationPath_RenewalWindowDays"));
            await TypeNumberAsync(scene, "CertificationPath_RenewalWindowDays", "60");
            await TypeNumberAsync(scene, "CertificationPath_GracePeriodDays", "30");
            await ShowAsync(scene, Wrap(scene, "CertificationPath_GracePeriodDays"), 3200);
        });

        await scene.StepAsync("ren-4", async () =>
        {
            await TickAsync(scene, "CertificationPath_EnrollOnRenewal");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type='submit']").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(2200);
        });
    }
}
