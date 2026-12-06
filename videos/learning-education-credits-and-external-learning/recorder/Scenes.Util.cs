using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string Sac = "Safety Awareness Card";

    private static ILocator ReqSelect(Scene scene, string list, int row, string field)
        => scene.Page.Locator($"select[name='CertificationPath.{list}[{row}].{field}']");

    private const string DataPrivacyEssentials = "47p1khbk79krp0dyyxneywphn6";
    private const string Cpd = "CPD Hours";

    // The evidence file the learner attaches: a one-page PDF made for the video, kept next to the lane's assets.
    private const string EvidenceFile = "C:/cavideo/r4/L2/assets/first-aid-certificate.pdf";

    private static ILocator Publish(Scene scene) => scene.Page.Locator("button[name='submit.Publish']").First;

    // Publishing a course takes a while on this site: the click is shown, the wait is not.
    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAsync(Publish(scene), pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForURLAsync(url => !url.Contains("/Edit"), new() { Timeout = 90000 });
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        });
    }

    private static async Task OpenListedItemAsync(Scene scene, string title)
    {
        await scene.ClickAndWaitForNavigationAsync(RowOf(scene, title).Locator("a").Filter(new() { HasTextRegex = new Regex("^\\s*Edit\\s*$") }).First);
        await scene.PauseAsync(900);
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

    // Off camera: an administrator marks a person's enrollment completed, which awards the credits of the course.
    private static async Task CompleteEnrollmentAsync(IBrowser browser, string userName, string course)
    {
        await using var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1600, Height = 1000 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl + "/Admin/Learning/Enrollments", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var row = page.Locator(".list-group-item").Filter(new() { HasTextString = userName }).Filter(new() { HasTextString = course }).First;
        await row.GetByRole(AriaRole.Link, new() { Name = "Open" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("form[action$='/status'] select[name=status]").SelectOptionAsync(new SelectOptionValue { Label = "Mark completed" });
        await page.Locator("form[action$='/status'] input[name=reason]").FillAsync("Completed for the recording");
        await page.Locator("form[action$='/status'] button[type=submit]").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
