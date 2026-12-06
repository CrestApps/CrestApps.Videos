using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    // ----- 06-renewal -----

    private static async Task RenewalAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();
        string firstCode = null;

        await scene.StepAsync("rnw-1", async () =>
        {
            await OpenCertificationAsync(scene, Sac);
            await ToLocatorAsync(scene, CardOf(scene, "expiry-and-renewal"));
            await ShowAsync(scene, Wrap(scene, "CertificationPath_RenewalWindowDays"), 2400);
            await ShowAsync(scene, Wrap(scene, "CertificationPath_EnrollOnRenewal"), 2800);
            await ShowAsync(scene, CardOf(scene, "expiry-and-renewal"), 1000);
        });

        await scene.StepAsync("rnw-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "sofia.reyes");
                await scene.Page.GotoAsync(BaseUrl + "/learning/certifications", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await scene.NavigateAsync("/learning/certifications");
            firstCode = await CodeOfAsync(scene, Sac);
            var card = CertCard(scene, Sac);
            await ShowAsync(scene, card.Locator(".badge").First, 1800);
            await ShowAsync(scene, card.GetByText(new Regex("^\\s*Valid until")).First, 1500);
            await ShowAsync(scene, card.GetByText(new Regex("Renew it by completing")).First, 1500);
            await ShowAsync(scene, card.Locator("a").Filter(new() { HasTextString = "Workplace Safety Basics" }).First, 1600);
            await ShowAsync(scene, card, 800);
        });

        await scene.StepAsync("rnw-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "admin");
                await OpenPeopleQuietAsync(scene, Sac);
            }, 400);
            await ShowAsync(scene, PersonRow(scene, "sofia.reyes"), 3000);
            await ShowAsync(scene, PersonRow(scene, "daniel.okafor"), 2200);
            await scene.OffCameraAsync(async () =>
            {
                await CompleteCourseAsync("sofia.reyes", WorkplaceSafetyBasics);
                await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await ShowAsync(scene, PersonRow(scene, "sofia.reyes"), 3200);
        });

        await scene.StepAsync("rnw-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Context.ClearCookiesAsync();
                await scene.Page.GotoAsync(BaseUrl + "/certificates/verify", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await scene.TypeAsync(Id(scene, "code"), firstCode, delay: 60);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Verify" }).First);
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.GetByText("renewed with a newer one").First, 3400);
        });

        await scene.StepAsync("rnw-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "admin");
                await OpenPeopleQuietAsync(scene, Sac);
            }, 400);
            var state = scene.Page.Locator("select[name='state']");
            await scene.ClickAsync(state, pauseAfter: 1200);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.WaitForNavigationAsync(async () => await state.SelectOptionAsync(new SelectOptionValue { Label = "Lapsed" }));
            await scene.PauseAsync(1600);
            await OpenCertificationAsync(scene, Sac);
            await ToLocatorAsync(scene, Id(scene, "CertificationPath_GracePeriodDays"));
            await ShowAsync(scene, Wrap(scene, "CertificationPath_GracePeriodDays"), 3400);
        });
    }

    // ----- 07-revoke -----

    private static async Task RevokeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var code = await CodeOfPersonAsync(scene, "jamie.chen", Cfo);
        await SignInAsAsync(scene, "admin");
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await MenuAsync(scene, "Content", "Certificates");
            await scene.PauseAsync(900);
            var row = RowOf(scene, "CFO000001");
            await ShowAsync(scene, row, 2200);
            await scene.ClickAsync(row.Locator("button").Filter(new() { HasTextString = "Actions" }).First, pauseAfter: 900);
            var withdraw = row.Locator("a.dropdown-item").Filter(new() { HasTextString = "Withdraw" }).First;
            await scene.MoveToAsync(withdraw);
            await scene.PauseAsync(900);
            await scene.ClickAsync(withdraw, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.Locator(".modal.show .modal-content").First, 2000);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(scene.Page.Locator(".modal.show .btn-danger, .modal.show .btn-primary").Last, pauseAfter: 0));
            await scene.PauseAsync(1000);
            await ShowAsync(scene, RowOf(scene, "CFO000001"), 3000);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await scene.Context.ClearCookiesAsync();
                await scene.Page.GotoAsync(BaseUrl + "/certificates/verify", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await scene.TypeAsync(Id(scene, "code"), code, delay: 55);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Verify" }).First);
            await scene.PauseAsync(800);
            var result = scene.Page.Locator(".card").First;
            await ShowAsync(scene, result.Locator(".badge"), 1800);
            await ShowAsync(scene, result.Locator("dt").Filter(new() { HasTextString = "Revoked on" }).First.Locator("xpath=.."), 1800);
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "admin");
                await OpenPeopleQuietAsync(scene, Cfo);
            }, 400);
            await ShowAsync(scene, PersonRow(scene, "jamie.chen"), 3000);
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await MenuAsync(scene, "Learning", "Enrollments");
            await scene.PauseAsync(1000);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 1800);
            await scene.ClickAsync(scene.Page.Locator(".bootstrap-select").Filter(new() { Has = scene.Page.Locator("select[name='status']") }).First.Locator("button.dropdown-toggle").First, pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator(".dropdown-menu.show").Filter(new() { Has = scene.Page.Locator(".popover-header") }).First, 1800);
            await scene.WaitForNavigationAsync(async () => await scene.ClickAsync(scene.Page.Locator(".dropdown-menu.show a[role=option]").Filter(new() { HasTextString = "Needs review" }).First, pauseAfter: 0));
            await scene.PauseAsync(2600);
        });
    }
}
