using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ILocator RuleRow(Scene scene, string name)
        => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = name }).First;

    private static ILocator PersonRow(Scene scene, string user)
        => scene.Page.Locator(".list-group-item").Filter(new() { HasTextString = user }).First;

    private static async Task OpenRulesAsync(Scene scene)
    {
        await MenuAsync(scene, "Learning", "Required Learning");
        await scene.PauseAsync(900);
    }

    private static async Task OpenPeopleOfAsync(Scene scene, string rule)
    {
        await scene.ClickAndWaitForNavigationAsync(RuleRow(scene, rule).Locator("a.btn").Filter(new() { HasTextRegex = new Regex("^\\s*People\\s*$") }).First);
        await scene.PauseAsync(900);
    }

    private static async Task RowActionAsync(Scene scene, ILocator row, string action, bool navigates)
    {
        await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextRegex = new Regex("Actions") }).First, pauseAfter: 900);
        var entry = row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(action) + "\\s*$") }).First;

        if (navigates)
        {
            await scene.ClickAndWaitForNavigationAsync(entry);
        }
        else
        {
            await scene.ClickAsync(entry, pauseAfter: 900);
        }
    }

    private static async Task PeopleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ppl-1", async () =>
        {
            await OpenRulesAsync(scene);
            await OpenPeopleOfAsync(scene, "Safety Basics for Warehouse Staff");
            await ShowAsync(scene, scene.Page.Locator(".action-bar, .card").First, 2400);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 2500);
        });

        await scene.StepAsync("ppl-2", async () =>
        {
            await ShowAsync(scene, PersonRow(scene, "marcus.hill"), 1900);
            await ShowAsync(scene, PersonRow(scene, "jamie.chen"), 1900);
            await ShowAsync(scene, PersonRow(scene, "sofia.reyes"), 2200);
        });

        await scene.StepAsync("ppl-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".breadcrumb a").Filter(new() { HasTextString = "Required Learning" }).First);
            await scene.PauseAsync(700);
            await OpenPeopleOfAsync(scene, "Privacy Essentials This Quarter");
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 2000);
            var state = scene.Page.Locator("select[name='state']");
            await scene.ClickAsync(state, pauseAfter: 1800);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.WaitForNavigationAsync(async () => await state.SelectOptionAsync("Overdue"));
            await scene.PauseAsync(2200);
        });
    }

    private static async Task ExemptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/learning/required");
        await scene.PauseAsync(800);
        await OpenPeopleOfAsync(scene, "Safety Basics for Warehouse Staff");
        await scene.StartCaptureAsync();

        await scene.StepAsync("ex-1", async () =>
        {
            await RowActionAsync(scene, PersonRow(scene, "daniel.okafor"), "Exempt", navigates: true);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("ex-2", async () =>
        {
            await scene.TypeAsync(Id(scene, "Reason"), "Completed the same course at Fabrikam in March.", delay: 35);
            await ShowAsync(scene, RowOf2(scene, "Reason").Locator(".hint").First, 1500);
            await Id(scene, "evidence").SetInputFilesAsync(Path.Combine(Root, "fabrikam-safety-certificate.pdf"));
            await ShowAsync(scene, RowOf2(scene, "evidence"), 3000);
        });

        await scene.StepAsync("ex-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(Btn(scene, "Exempt"));
            await scene.PauseAsync(1500);
            await ShowAsync(scene, PersonRow(scene, "daniel.okafor"), 3500);
        });

        await scene.StepAsync("ex-4", async () =>
        {
            // The entry asks for a browser confirmation, which the capture cannot draw: the menu is shown and closed.
            var row = PersonRow(scene, "daniel.okafor");
            await scene.ClickAsync(row.Locator("button.dropdown-toggle, a.dropdown-toggle").Filter(new() { HasTextRegex = new Regex("Actions") }).First, pauseAfter: 900);
            var entry = row.Locator(".dropdown-menu.show a, .dropdown-menu.show button").Filter(new() { HasTextRegex = new Regex("^\\s*Take the Exemption Back\\s*$") }).First;
            await scene.HighlightAsync(entry);
            await scene.PauseAsync(3500);
            await scene.ClearHighlightsAsync();
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(600);
            await ShowAsync(scene, row, 2500);
        });
    }

    private static ILocator RowOf2(Scene scene, string id)
        => scene.Page.Locator(".ocat-wrapper, .ocat-limited-wrapper").Filter(new() { Has = scene.Page.Locator("#" + id) }).First;

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "daniel.okafor");
        await scene.Page.GotoAsync(BaseUrl + "/learning", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("my-1", async () =>
        {
            await scene.NavigateAsync("/learning/required");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 3200);
            await ShowAsync(scene, scene.Page.Locator(".badge").First, 2200);
        });

        await scene.StepAsync("my-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("You are exempt.").First, 2600);
            await ShowAsync(scene, scene.Page.GetByText("My Learning Paths").First, 3000);
        });

        await scene.StepAsync("my-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Notifications");
            await scene.PauseAsync(1500);
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(3500);
        });
    }

    private static async Task TeamAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "elena.novak");
        await scene.Page.GotoAsync(BaseUrl + "/Admin", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("team-1", async () =>
        {
            await MenuAsync(scene, "Learning", "Team Learning");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator(".list-group").First, 3500);
        });

        await scene.StepAsync("team-2", async () =>
        {
            await ShowAsync(scene, PersonRow(scene, "Jamie Chen"), 3200);
            await ShowAsync(scene, PersonRow(scene, "Daniel Okafor"), 2200);
            await ShowAsync(scene, PersonRow(scene, "Priya Patel"), 2200);
        });

        await scene.StepAsync("team-3", async () =>
        {
            await scene.NavigateAsync("/Admin/Notifications");
            await scene.PauseAsync(1500);
            await scene.Page.EvaluateAsync("window.scrollTo(0, 0)");
            await scene.PauseAsync(3000);
        });

        await scene.StepAsync("team-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "admin");
                await scene.Page.GotoAsync(BaseUrl + "/Admin/learning/team", new() { WaitUntil = WaitUntilState.NetworkIdle });
            });
            await ShowAsync(scene, scene.Page.Locator(".alert-info").First, 3800);
        });
    }
}
