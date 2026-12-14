using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task ClickCutAsync(Scene scene, ILocator locator)
    {
        await scene.MoveToAsync(locator);
        await scene.PauseAsync(180);
        await scene.OffCameraAsync(() => scene.WaitForNavigationAsync(() => locator.ClickAsync()), 150);
    }

    private static async Task GoToCutAsync(Scene scene, string item, params string[] menus)
    {
        var link = scene.Page.Locator("#left-nav a:visible").Filter(new() { HasTextRegex = Exact(item) }).First;

        for (var i = 0; i < menus.Length; i++)
        {
            if (await link.IsVisibleAsync())
            {
                break;
            }

            var toggle = scene.Page.Locator("#left-nav button[aria-expanded]:visible").Filter(new() { HasTextRegex = Exact(menus[i]) }).First;

            if (await toggle.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(toggle, pauseAfter: 500);
            }
        }

        await ClickCutAsync(scene, link);
    }

    private static ILocator SaveButton(Scene scene) => scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextRegex = Exact("Save") }).Last;

    private static async Task ScrollByAsync(Scene scene, int pixels, int steps = 6)
    {
        for (var i = 0; i < steps; i++)
        {
            await scene.Page.EvaluateAsync("p => window.scrollBy(0, p)", pixels / steps);
            await scene.PauseAsync(150);
        }
    }

    private static async Task TabAsync(Scene scene, string name)
        => await scene.ClickAsync(scene.Page.Locator("a.nav-link:visible, button.nav-link:visible").Filter(new() { HasTextRegex = Exact(name) }).First, pauseAfter: 700);

    // Opens the picker of a field (a selectpicker) and chooses an entry by its text.
    private static async Task PickAsync(Scene scene, string dataId, string text, string? search = null)
    {
        var button = scene.Page.Locator($"button[data-id='{dataId}']");
        await button.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(button, pauseAfter: 500);

        if (search is not null)
        {
            await scene.Page.Keyboard.TypeAsync(search, new() { Delay = 60 });
            await scene.PauseAsync(1500);
        }

        var item = button.Locator("xpath=following-sibling::div[contains(@class,'dropdown-menu')]").Locator("li a").Filter(new() { HasTextRegex = new Regex("^" + (char)92 + "s*" + Regex.Escape(text)) }).First;
        await item.WaitForAsync();
        await scene.ClickAsync(item, pauseAfter: 600);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
        await scene.Page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
    }


    private const string P = "#OmnichannelChannelEndpoint_";

    private static async Task EditAddressAsync(Scene scene, string name)
    {
        var row = scene.Page.Locator("li.item").Filter(new() { HasTextString = name }).First;
        var edit = row.Locator("a.btn:has-text('Edit')").First;
        await edit.WaitForAsync();
        await ClickCutAsync(scene, edit);
        await scene.PauseAsync(600);
    }

    private static async Task OpenAddressAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Omnichannel Addresses", "Interaction Center", "Management");
        await scene.PauseAsync(500);
        await EditAddressAsync(scene, "Contoso News");
    }

    private static async Task SetNumberAsync(Scene scene, string id, string value)
    {
        var field = scene.Page.Locator(P + id);
        await field.ScrollIntoViewIfNeededAsync();
        await scene.ClickAsync(field, pauseAfter: 150);
        await field.FillAsync("");
        await scene.TypeAsync(field, value, 60);
        await scene.PauseAsync(400);
    }

    private static ILocator Wrap(Scene scene, string id) => scene.Page.Locator(P + id).Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group') or contains(@class,'form-check')][1]");

    // ---- 03-limits --------------------------------------------------------------------------------------------

    private static async Task LimitsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("lim-1", async () =>
        {
            await OpenAddressAsync(scene);
            var heading = scene.Page.GetByText(Exact("Sending limits")).First;
            await heading.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 80, 3);
            await ShowManyAsync(scene, 2000, heading);
        });

        await scene.StepAsync("lim-2", async () =>
        {
            await ShowManyAsync(scene, 1500, Wrap(scene, "MaxPerHour"), Wrap(scene, "MaxPerDay"));
            await SetNumberAsync(scene, "MaxPerHourPerDomain", "100");
            await SetNumberAsync(scene, "MinimumSecondsBetweenSends", "5");
            await ShowManyAsync(scene, 1200, Wrap(scene, "MaxPerHourPerDomain"), Wrap(scene, "MinimumSecondsBetweenSends"));
        });

        await scene.StepAsync("lim-3", async () =>
        {
            await ShowManyAsync(scene, 3000, scene.Page.GetByText("wait their turn").First);
        });

        await scene.StepAsync("lim-4", async () =>
        {
            await TickAsync(scene, "OmnichannelChannelEndpoint_WarmUp");
            await scene.PauseAsync(600);
            await SetNumberAsync(scene, "WarmUpFirstDayLimit", "50");
            await ShowManyAsync(scene, 1500, Wrap(scene, "WarmUp"), Wrap(scene, "WarmUpFirstDayLimit"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }

    // ---- 04-health --------------------------------------------------------------------------------------------

    private static async Task HealthAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("hlt-1", async () =>
        {
            await OpenAddressAsync(scene);
            var panel = scene.Page.GetByText("Sending health, last 7 days").First;
            await panel.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 80, 3);
            await ShowManyAsync(scene, 2500, panel.Locator("xpath=ancestor::*[contains(@class,'alert') or contains(@class,'card') or contains(@class,'border')][1]"));
            await ShowManyAsync(scene, 1800, scene.Page.GetByText("Last hour:").First);
        });

        await scene.StepAsync("hlt-2", async () =>
        {
            await ShowManyAsync(scene, 3000, Wrap(scene, "PauseOnPoorHealth"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 05-unsubscribe ---------------------------------------------------------------------------------------

    private static async Task UnsubscribeAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("uns-1", async () =>
        {
            await OpenAddressAsync(scene);
            var box = Wrap(scene, "IncludeUnsubscribeLink");
            await box.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 100, 3);
            await ShowManyAsync(scene, 3500, box);
        });

        await scene.StepAsync("uns-2", async () =>
        {
            var send = scene.Page.Locator(P + "TransportName");
            await send.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 1500, Wrap(scene, "TransportName"));
            await scene.SelectAsync(send, "Orchard Core email service", pauseAfter: 1200);
            var warning = scene.Page.Locator(".alert-warning:visible").First;
            await ShowManyAsync(scene, 3200, warning);
            await scene.SelectAsync(send, "The address's own SMTP server", pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn:visible, button:visible").Filter(new() { HasTextRegex = Exact("Cancel") }).Last);
            await scene.PauseAsync(800);
        });
    }

    // ---- 06-broadcast -----------------------------------------------------------------------------------------

    private static async Task BroadcastAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("bro-1", async () =>
        {
            await GoToCutAsync(scene, "Broadcasts", "Messaging");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('New Broadcast')").First);
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#Name"), "December news");
            await PickAsync(scene, "endpoint-select", "Contoso News");
            await scene.Page.Locator("#Subject").WaitForAsync();
            await ShowManyAsync(scene, 1200, scene.Page.Locator("#Subject"));

            foreach (var (name, search) in new[] { ("Jamie Chen", "Jamie"), ("Dana Brooks", "Dana"), ("Morgan Lee", "Morgan") })
            {
                await PickAsync(scene, "recipient-select", name, search);
            }

            await SetAsync(scene, scene.Page.Locator("#Subject"), "Holiday opening hours");
            await SetAsync(scene, scene.Page.Locator("#Body"), "Our shop is open every day until December 24. We look forward to seeing you.");
        });

        await scene.StepAsync("bro-2", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:has-text('Queue Broadcast')").First);
            await scene.PauseAsync(1500);

            // The counts appear once the sender has made its first pass; wait for them off camera.
            await scene.OffCameraAsync(async () =>
            {
                for (var i = 0; i < 40; i++)
                {
                    await scene.Page.ReloadAsync();
                    if (await scene.Page.Locator("[data-bs-original-title^='Queued']").CountAsync() > 0)
                    {
                        return;
                    }

                    await Task.Delay(5000);
                }
            }, 300);
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.item, li.list-group-item").Filter(new() { HasTextString = "December news" }).First;
            await ShowManyAsync(scene, 2200, row);

            foreach (var tip in new[] { "Queued", "Skipped" })
            {
                var badge = row.Locator("[data-bs-original-title^='" + tip + "'], [title^='" + tip + "']").First;

                if (await badge.CountAsync() > 0)
                {
                    await scene.MoveToAsync(badge);
                    await scene.PauseAsync(1500);
                }
            }
        });
    }

    // ---- 07-suppressions --------------------------------------------------------------------------------------

    private static async Task SuppressionsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sup-1", async () =>
        {
            await GoToCutAsync(scene, "Email Suppressions", "Interaction Center", "Management");
            await scene.PauseAsync(700);
            await ShowManyAsync(scene, 2000, scene.Page.GetByText("Nothing is sent to these addresses").First);
            await ShowManyAsync(scene, 2200, scene.Page.Locator("li.item, li.list-group-item").Filter(new() { HasTextString = "@example.com" }).First.Locator("xpath=.."));
        });

        await scene.StepAsync("sup-2", async () =>
        {
            foreach (var reason in new[] { "Bounced", "Kept bouncing", "Spam complaint", "Added by hand" })
            {
                var badge = scene.Page.GetByText(Exact(reason)).First;
                await badge.ScrollIntoViewIfNeededAsync();
                await scene.MoveToAsync(badge);
                await scene.HighlightAsync(badge, padding: 3);
                await scene.PauseAsync(1300);
                await scene.ClearHighlightsAsync();
            }
        });

        await scene.StepAsync("sup-3", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add an Address" }).First, pauseAfter: 900);
            await SetAsync(scene, scene.Page.Locator("#suppression-address"), "wrong.person@example.com");
            await SetAsync(scene, scene.Page.Locator("#suppression-note"), "Wrote to us by mistake");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button[type=submit]").First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("sup-4", async () =>
        {
            var row = scene.Page.Locator("li.item, li.list-group-item").Filter(new() { HasTextString = "wrong.person@example.com" }).First;
            await ShowManyAsync(scene, 1000, row);
            await scene.ClickAsync(row.Locator("a:has-text('Remove')").First, pauseAfter: 1200);
            var title = scene.Page.GetByText("Remove From the List").First;
            await ShowManyAsync(scene, 2000, scene.Page.Locator(".modal.show").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button:visible").Filter(new() { HasTextRegex = new Regex("Remove|Yes|OK") }).Last);
            await scene.PauseAsync(1200);
            var boxes = scene.Page.Locator("input[id^='itemIds-']");
            await scene.ClickAsync(boxes.Nth(0), pauseAfter: 500);
            await scene.ClickAsync(boxes.Nth(1), pauseAfter: 1500);
            await scene.ClickAsync(boxes.Nth(0), pauseAfter: 400);
            await scene.ClickAsync(boxes.Nth(1), pauseAfter: 500);
        });

        await scene.StepAsync("sup-5", async () =>
        {
            await GoToCutAsync(scene, "Plans", "Tools", "Deployments");
            await scene.PauseAsync(500);
            await ClickCutAsync(scene, scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Contoso settings") }).First);
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Step" }).First, pauseAfter: 900);
            await SetAsync(scene, scene.Page.Locator("#search-box"), "email");
            await scene.PauseAsync(600);
            var card = scene.Page.Locator("div.card:visible").Filter(new() { HasTextString = "Email Suppression List" }).First;
            await ShowManyAsync(scene, 2200, card);
            await ClickCutAsync(scene, card.Locator("a.btn").First);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Last);
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 2200, scene.Page.GetByText("Every suppressed address").First);
        });
    }
}
