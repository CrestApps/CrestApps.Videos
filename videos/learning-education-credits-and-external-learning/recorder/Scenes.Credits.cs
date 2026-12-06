using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator Toast(Scene scene, string text)
        => scene.Page.GetByText(text).First;

    // ----- 03-types -----

    private static async Task TypesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("type-1", async () =>
        {
            await MenuAsync(scene, "Learning", "Education Credits");
            await scene.PauseAsync(700);
            await ShowAsync(scene, RowOf(scene, Cpd), 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Add Credit Type" }).First);
            await scene.PauseAsync(700);
            await scene.TypeAsync(Id(scene, "Name"), "CEU", delay: 90);
            await ShowAsync(scene, Wrap(scene, "Name"), 800);
            await scene.TypeAsync(Id(scene, "Unit"), "units", delay: 90);
            await ShowAsync(scene, Wrap(scene, "Unit"), 800);
            await scene.TypeAsync(Id(scene, "Description"), "Continuing education units from Contoso courses.", delay: 25);
            await scene.PauseAsync(700);
        });

        await scene.StepAsync("type-2", async () =>
        {
            await ToLocatorAsync(scene, Id(scene, "AllowExternalLearning"));
            await ShowAsync(scene, Wrap(scene, "AllowExternalLearning"), 3200);
            if (await Id(scene, "AllowExternalLearning").IsCheckedAsync())
            {
                await scene.ClickAsync(Id(scene, "AllowExternalLearning"), pauseAfter: 900);
            }

            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type='submit']").Filter(new() { HasTextRegex = new Regex("^\\s*Save\\s*$") }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Toast(scene, "has been saved"), 2200);
        });

        await scene.StepAsync("type-3", async () =>
        {
            await ShowAsync(scene, RowOf(scene, "CPD Hours"), 1800);
            var ceu = RowOf(scene, "CEU");
            await ShowAsync(scene, ceu, 2600);
            await scene.ClickAsync(ceu.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 800);
            await scene.ClickAsync(ceu.Locator("a.dropdown-item").Filter(new() { HasTextString = "Delete" }).First, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, 3000);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button").Filter(new() { HasTextString = "Cancel" }).First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 1500);
        });
    }

    // ----- 04-course -----

    private static async Task CourseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("crs-1", async () =>
        {
            await MenuAsync(scene, "Learning", "Courses");
            await scene.PauseAsync(600);
            await OpenListedItemAsync(scene, "Data Privacy Essentials");
            var card = scene.Page.Locator(".card").Filter(new() { Has = scene.Page.Locator("select[name='EducationCreditsPart.Awards[0].CreditTypeId']") }).Last;
            await ToLocatorAsync(scene, card);
            await ShowAsync(scene, card.Locator("table thead").First, 900);
            await ChooseAsync(scene, scene.Page.Locator("select[name='EducationCreditsPart.Awards[0].CreditTypeId']"), Cpd, 700);
            await scene.TypeAsync(scene.Page.Locator("input[name='EducationCreditsPart.Awards[0].Amount']"), "3", delay: 140);
            await ShowAsync(scene, card.Locator("tbody tr").First, 900);
        });

        await scene.StepAsync("crs-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("input[name='EducationCreditsPart.Awards[0].ValidityMonths']"), "24", delay: 140);
            await ShowAsync(scene, scene.Page.GetByText("Awarded once when a person completes it").First, 3000);
            await PublishAsync(scene);
            await scene.PauseAsync(900);
            await ShowAsync(scene, Toast(scene, "has been published"), 2200);
        });

        await scene.StepAsync("crs-3", async () =>
        {
            await scene.ClickAsync(RowOf(scene, "Data Privacy Essentials").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*View\\s*$") }).First, pauseAfter: 200);
            await scene.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.GetByText(new Regex("Earns ")).First, 3600);
        });

        // Off camera afterwards: Jamie Chen completes the course, so her page has credits for the next clips.
        await CompleteEnrollmentAsync(browser, "jamie.chen", "Data Privacy Essentials");
    }

    // ----- 05-learner -----

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "jamie.chen");
        await scene.OpenAsync("/learning");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("mine-1", async () =>
        {
            await scene.NavigateAsync("/learning/credits");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator("h1").First, 1200);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = Cpd }).First, 2600);
            await ShowAsync(scene, scene.Page.GetByText("Credits Earned").First.Locator("xpath=ancestor::*[self::section or self::div][1]"), 3200);
        });

        await scene.StepAsync("mine-2", async () =>
        {
            var title = Id(scene, "Form_Title");
            await ToLocatorAsync(scene, title);
            await scene.TypeAsync(title, "First Aid Refresher", delay: 50);
            await scene.TypeAsync(Id(scene, "Form_Provider"), "Fabrikam Training", delay: 50);
            await scene.ClickAsync(Id(scene, "Form_CompletedOn"), pauseAfter: 500);
            await Id(scene, "Form_CompletedOn").FillAsync("2026-11-30");
            await ShowAsync(scene, Wrap(scene, "Form_CompletedOn"), 1200);
            await ChooseAsync(scene, Id(scene, "Form_CreditTypeId"), Cpd, 1400);
            await scene.TypeAsync(Id(scene, "Form_Amount"), "2", delay: 140);
            await ShowAsync(scene, scene.Page.Locator("form").Filter(new() { Has = Id(scene, "Form_Title") }).First, 1500);
        });

        await scene.StepAsync("mine-3", async () =>
        {
            await Id(scene, "evidence").SetInputFilesAsync(EvidenceFile);
            await ShowAsync(scene, scene.Page.GetByText("A certificate or a transcript").First, 3200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Record" }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("Recorded.").First, 2200);
            await ShowAsync(scene, scene.Page.GetByText("First Aid Refresher").First.Locator("xpath=ancestor::*[contains(concat(' ',@class,' '),' list-group-item ') or contains(concat(' ',@class,' '),' card ')][1]"), 2400);
        });
    }

    // ----- 06-review -----

    private static async Task ReviewAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rvw-1", async () =>
        {
            await MenuAsync(scene, "Learning", "External Learning");
            await scene.PauseAsync(800);
            await ShowAsync(scene, RowOf(scene, "First Aid Refresher"), 3200);
            var state = scene.Page.Locator("select[name='state']");
            await scene.ClickAsync(state, pauseAfter: 1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("rvw-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(RowOf(scene, "First Aid Refresher").Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Review\\s*$") }).First);
            await scene.PauseAsync(1000);
            foreach (var label in new[] { "Learning", "Provider", "Completed on", "Credits claimed", "Evidence" })
            {
                var term = scene.Page.Locator("dt").Filter(new() { HasTextRegex = new Regex("^\\s*" + label + "\\s*$") }).First;
                await ShowAsync(scene, term.Locator("xpath=following-sibling::dd[1]"), 1000);
            }

            await scene.PauseAsync(600);
        });

        await scene.StepAsync("rvw-3", async () =>
        {
            var note = scene.Page.Locator("textarea, input[name*='Note']").First;
            await ToLocatorAsync(scene, note);
            await scene.TypeAsync(note, "Certificate checked.", delay: 55);
            await ShowAsync(scene, scene.Page.GetByText("Kept with the review and shown to the person.").First, 2400);
            await scene.MoveToAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Reject" }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Accept and Post the Credits" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, Toast(scene, "Accepted"), 2600);
        });

        await scene.StepAsync("rvw-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "jamie.chen");
                await scene.Page.GotoAsync(BaseUrl + "/learning/credits", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await scene.NavigateAsync("/learning/credits");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator(".card").Filter(new() { HasTextString = Cpd }).First, 2600);
            await ShowAsync(scene, scene.Page.GetByText("Credits Earned").First.Locator("xpath=ancestor::*[self::section or self::div][1]"), 2400);
            await ShowAsync(scene, scene.Page.GetByText("Certificate checked.").First, 2600);
        });
    }

    // ----- 07-certifications -----

    private static async Task CertificationsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "admin");
        await scene.OpenAsync("/Admin/certifications");
        await scene.PauseAsync(600);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Sac + "\\s*$") }).First);
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("cert-1", async () =>
        {
            var table = CardOf(scene, "requirements").Locator("table").Nth(1);
            await ToLocatorAsync(scene, table);
            await ChooseAsync(scene, ReqSelect(scene, "RenewalRequirements", 1, "Kind"), "Education credits earned", 1400);
            await ChooseAsync(scene, ReqSelect(scene, "RenewalRequirements", 1, "TargetId"), Cpd, 1400);
            var grade = scene.Page.Locator("input[name='CertificationPath.RenewalRequirements[1].MinimumGrade']");
            await scene.TypeAsync(grade, "5", delay: 140);
            await ShowAsync(scene, table.Locator("tbody tr").Nth(1), 2600);
        });

        await scene.StepAsync("cert-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*Cancel\\s*$") }).First);
            await MenuAsync(scene, "Learning", "Enrollments");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 1800);
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select[name='status']") }).First.Locator("button.dropdown-toggle").First, pauseAfter: 1200);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a[role=option]").Filter(new() { HasTextString = "Needs review" }).First, pauseAfter: 0));
            await scene.PauseAsync(2600);
        });
    }
}
