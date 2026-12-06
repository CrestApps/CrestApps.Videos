using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Cfo = "Certified Forklift Operator";
    private const string Sac = "Safety Awareness Card";
    private const string WorkplaceSafetyBasics = "4xcxb0kcs9emn7rpzbyn64csmh";

    // The card of a certification on My Certifications.
    private static ILocator CertCard(Scene scene, string title)
        => scene.Page.Locator(".card").Filter(new() { Has = scene.Page.GetByRole(AriaRole.Heading, new() { Name = title }) }).Last;

    // The verification code of a certificate on My Certifications, read from its Verification Page link.
    private static async Task<string> CodeOfAsync(Scene scene, string title)
    {
        var href = await CertCard(scene, title).Locator("a[href*='/certificates/verify/']").Last.GetAttributeAsync("href");
        return href.Split('/', StringSplitOptions.RemoveEmptyEntries).Last();
    }

    // Signs a person in, off camera, reads the code of one of their certificates and signs them out again.
    private static async Task<string> CodeOfPersonAsync(Scene scene, string userName, string title)
    {
        await SignInAsAsync(scene, userName);
        await scene.Page.GotoAsync(BaseUrl + "/learning/certifications", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var code = await CodeOfAsync(scene, title);
        await scene.Context.ClearCookiesAsync();
        return code;
    }

    // Completes a course for a person, off camera, the way the learner's pages do: every item is marked viewed and the acknowledgement is confirmed.
    private static async Task CompleteCourseAsync(string userName, string courseId)
    {
        using var handler = new HttpClientHandler { CookieContainer = new System.Net.CookieContainer(), UseProxy = false };
        using var http = new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) };
        static string TokenOf(string html) => Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;

        var login = await http.GetStringAsync("/Login");
        await http.PostAsync("/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = TokenOf(login),
            ["LoginForm.UserName"] = userName,
            ["LoginForm.Password"] = "Password1!",
            ["LoginForm.RememberMe"] = "false",
        }));

        var basePath = $"/learning/courses/{courseId}/play";
        var play = await http.GetStringAsync(basePath);
        var items = Regex.Matches(play, "data-learning-item=\"(\\w+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
        if (items.Count == 0)
        {
            items = Regex.Matches(play, Regex.Escape(basePath) + "/(\\w+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
        }

        foreach (var item in items)
        {
            var page = await http.GetStringAsync($"{basePath}/{item}");
            var token = TokenOf(page);
            var match = Regex.Match(page, "/learning/progress/(\\w+)/" + item + "/viewed");
            if (!match.Success)
            {
                continue;
            }

            var enrollment = match.Groups[1].Value;
            using var viewed = new HttpRequestMessage(HttpMethod.Post, $"/learning/progress/{enrollment}/{item}/viewed")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token }),
            };
            viewed.Headers.Add("RequestVerificationToken", token);
            await http.SendAsync(viewed);

            if (page.Contains($"/learning/progress/{enrollment}/{item}/acknowledge"))
            {
                await http.PostAsync($"/learning/progress/{enrollment}/{item}/acknowledge", new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token, ["confirm"] = "true" }));
            }
        }
    }

    // The PDF a click opens in another tab. The capture does not draw the PDF viewer of a tab, so the cursor goes to the button on camera, the click and the load of the viewer happen off camera, and a photo of the viewer is shown in its place.
    private static async Task ShowPdfAsync(Scene scene, ILocator button, int milliseconds, string returnPath)
    {
        await scene.MoveToAsync(button);
        await scene.PauseAsync(500);
        byte[] photo = null;
        await scene.OffCameraAsync(async () =>
        {
            var popup = await scene.Page.RunAndWaitForPopupAsync(async () => await button.ClickAsync());
            await popup.WaitForLoadStateAsync(LoadState.Load);
            await Task.Delay(2000);
            photo = await popup.ScreenshotAsync();
            await popup.CloseAsync();
        }, 300);
        await scene.Page.RouteAsync("**/pdf-photo.png", route => route.FulfillAsync(new() { BodyBytes = photo, ContentType = "image/png" }));
        await scene.NavigateAsync("/pdf-photo.png");
        await scene.PauseAsync(milliseconds);
        await scene.NavigateAsync(returnPath);
    }

    // ----- 03-learner -----

    private static async Task LearnerAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await SignInAsAsync(scene, "jamie.chen");
        await scene.OpenAsync("/learning");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("my-1", async () =>
        {
            await scene.NavigateAsync("/learning/certifications");
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("h1").First, 1500);
            await ShowAsync(scene, CertCard(scene, Cfo), 2600);
        });

        await scene.StepAsync("my-2", async () =>
        {
            var card = CertCard(scene, Cfo);
            await ShowAsync(scene, card.Locator(".badge").First, 1600);
            await ShowAsync(scene, card.GetByText(new Regex("^\\s*Issued ")).First, 2400);
            await ShowAsync(scene, card.GetByText(new Regex("^\\s*Valid until")).First, 2200);
            await ShowAsync(scene, card, 1200);
        });

        await scene.StepAsync("my-3", async () =>
        {
            var button = CertCard(scene, Cfo).Locator("a[href$='certificate.pdf']").First;
            await ShowPdfAsync(scene, button, 4500, "/learning/certifications");
        });

        await scene.StepAsync("my-4", async () =>
        {
            var card = CertCard(scene, Cfo);
            await scene.MoveToAsync(card.Locator("a[href*='/certificates/verify/']").Last);
            await scene.PauseAsync(900);
            await ShowAsync(scene, card.GetByText(new Regex("Anyone you give the code")).First, 3400);
        });

        await scene.StepAsync("my-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "marcus.hill");
                await scene.Page.GotoAsync(BaseUrl + "/learning/certifications", new() { WaitUntil = WaitUntilState.NetworkIdle });
            }, 400);
            await scene.NavigateAsync("/learning/certifications");
            await scene.PauseAsync(800);
            await ShowAsync(scene, CertCard(scene, Cfo), 2800);
            await ShowAsync(scene, CertCard(scene, Cfo).GetByText(new Regex("requirement")).First, 2600);
        });
    }

    // ----- 04-verify -----

    private static async Task VerifyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        var code = await CodeOfPersonAsync(scene, "jamie.chen", Cfo);
        await scene.OpenAsync("/certificates/verify");
        await scene.PauseAsync(1000);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ver-1", async () =>
        {
            await ShowAsync(scene, scene.Page.Locator("h1").First, 1200);
            await scene.TypeAsync(Id(scene, "code"), code, delay: 70);
            await ShowAsync(scene, scene.Page.GetByText("The code is printed on the certificate").First, 1800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Verify" }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("ver-2", async () =>
        {
            var result = scene.Page.Locator(".card").First;
            await ShowAsync(scene, result.Locator(".badge"), 1500);
            foreach (var label in new[] { "Holder", "Issued by", "Number", "Issued on", "Valid until", "Code" })
            {
                var term = result.Locator("dt").Filter(new() { HasTextString = label }).First;
                await ShowAsync(scene, term.Locator("xpath=following-sibling::dd[1]"), 900);
            }

            await scene.MoveToAsync(result.Locator("a.btn").First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, result, 1500);
        });

        await scene.StepAsync("ver-3", async () =>
        {
            var field = Id(scene, "code");
            await field.FillAsync("");
            await scene.TypeAsync(field, "AAAA-BBBB-CCCC", delay: 70);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Verify" }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("No certificate has this code").First, 3600);
        });
    }
}
