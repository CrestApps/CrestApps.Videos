using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static ICDPSession s_zone;

    private static IFrameLocator Phone(Scene scene) => scene.Page.FrameLocator("#phone");

    private static string PhoneUrl(string path) => "/__phone?src=" + Uri.EscapeDataString(path);

    // The Field page is built for a phone, so it is shown in a phone-sized frame inside the scene's screen: a page of the
    // site's own address holds one frame, the phone, and the page runs in it at 390 pixels wide.
    private static async Task PreparePhoneAsync(Scene scene)
    {
        s_zone = await scene.Context.NewCDPSessionAsync(scene.Page);
        await s_zone.SendAsync("Emulation.setTimezoneOverride", new Dictionary<string, object> { ["timezoneId"] = "America/New_York" });
        await scene.Context.AddInitScriptAsync("delete Navigator.prototype.geolocation;");
        await scene.Page.RouteAsync("**/__phone*", async route =>
        {
            var query = new Uri(route.Request.Url).Query.TrimStart('?');
            var src = Uri.UnescapeDataString(query["src=".Length..]);
            var html = """
                <!doctype html><html><head><meta charset="utf-8"><title>Phone</title><style>
                html, body { margin: 0; height: 100%; overflow: hidden; background: radial-gradient(1100px 650px at 50% 45%, #1d4b66, #0a2030); }
                #bezel { position: absolute; left: 563px; top: 12px; width: 390px; height: 820px; border: 10px solid #0f1418; border-radius: 40px; overflow: hidden; background: #fff; box-shadow: 0 26px 70px rgba(0, 0, 0, .55); }
                iframe { display: block; width: 390px; height: 820px; border: 0; background: #fff; }
                #demo-cursor { display: none !important; }
                </style></head><body><div id="bezel"><iframe id="phone" src="__SRC__"></iframe></div></body></html>
                """.Replace("__SRC__", System.Net.WebUtility.HtmlEncode(src));
            await route.FulfillAsync(new() { Status = 200, ContentType = "text/html; charset=utf-8", Body = html });
        });
    }

    // Signs in with the form, between captured steps.
    private static async Task SignInAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.RunAndWaitForNavigationAsync(() => scene.Page.Locator("#LoginForm_Password").PressAsync("Enter"), new() { WaitUntil = WaitUntilState.NetworkIdle });
    }

    // Shows the Field page of the signed-in technician in the phone and waits for it to have its visits.
    private static async Task OpenFieldAsync(Scene scene)
    {
        await scene.Page.GotoAsync(BaseUrl + PhoneUrl("/Admin/my-work/field"), new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Phone(scene).Locator("[data-field-sync]").Filter(new() { HasTextRegex = new Regex("^(?!Loading)") }).WaitForAsync(new() { Timeout = 30_000 });
        await Phone(scene).Locator("a.field-visit-row").First.WaitForAsync(new() { Timeout = 30_000 });
        await scene.PauseAsync(500);
    }

    // prt-4 and prt-5: the Parts used card on a phone, and the KPI table.
    private static async Task PartsOnPhoneAsync(Scene scene)
    {
        await scene.StepAsync("prt-4", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, "jamie");
                await OpenFieldAsync(scene);
            });

            await scene.PauseAsync(800);
            await scene.ClickAsync(Phone(scene).Locator("a.field-visit-row").Filter(new() { HasText = "No heat upstairs" }).First, pauseAfter: 1400);
            var parts = Phone(scene).Locator(".card").Filter(new() { HasTextRegex = new Regex(@"^\s*Parts used") }).First;
            await parts.WaitForAsync(new() { Timeout = 20_000 });
            await parts.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(900);
            await scene.HighlightAsync(parts.Locator("label:has-text('From')").First);
            await scene.PauseAsync(900);
            await scene.ClearHighlightsAsync();
            var from = parts.Locator("select").First;

            // A phone draws the choices in its own list, which a screen capture doesn't show: the list is shown open in place.
            await from.EvaluateAsync("e => { e.size = e.options.length; }");
            await scene.PauseAsync(1200);
            await scene.HighlightAsync(from);
            await scene.PauseAsync(2600);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("prt-5", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsync(scene, "admin");
                await scene.NavigateAsync("/Admin/dispatch/kpis");
            });

            var heading = scene.Page.GetByText("Parts Used by Stock Location").First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.ScrollAsync(0, 200);
            await scene.PauseAsync(800);
            await ShowAsync(scene, heading, 1000);
            await ShowAsync(scene, scene.Page.Locator("table").Filter(new() { HasTextString = "Stock location" }).First, 2600);
        });
    }
}
