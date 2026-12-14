using System.Net.Http;
using System.Text;
using System.Text.Json;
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



    private const string EmailsDirectory = "C:/cavideo/r4/L4/sites/emailsite/App_Data/Sites/Default/Emails";
    private static readonly string s_baseUrl = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5504";

    private static async Task<string> InboundKeyAsync(IPage page)
    {
        var helper = await page.Context.NewPageAsync();
        await helper.GotoAsync(s_baseUrl + "/Admin/Settings/email");
        var html = await helper.ContentAsync();
        await helper.CloseAsync();
        return Regex.Match(html, "/api/omnichannel/email/inbound/json\\?key=([A-Za-z0-9_\\-]+)").Groups[1].Value;
    }

    private static async Task PostEmailAsync(string key, string subject, string messageId, string? inReplyTo, string text)
    {
        var payload = new Dictionary<string, object?>
        {
            ["from"] = "Jamie Chen <jamie.chen@example.com>",
            ["to"] = new[] { "support@example.com" },
            ["subject"] = subject,
            ["messageId"] = messageId,
            ["text"] = text,
        };

        if (inReplyTo is not null)
        {
            payload["inReplyTo"] = inReplyTo;
        }

        using var http = new HttpClient();
        var response = await http.PostAsync(s_baseUrl + "/api/omnichannel/email/inbound/json?key=" + key, new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();
    }

    private static int SentCount() => Directory.Exists(EmailsDirectory) ? Directory.GetFiles(EmailsDirectory, "*.eml").Length : 0;

    // ---- 03-profile -------------------------------------------------------------------------------------------

    private static async Task ProfileAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pro-1", async () =>
        {
            await GoToCutAsync(scene, "Features", "Tools");
            await scene.PauseAsync(600);
            await SetAsync(scene, scene.Page.Locator("#search-box"), "Email Omni");
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Email Omnichannel Automation" }).First;
            await ShowManyAsync(scene, 1500, row);
            await scene.ClickAndWaitForNavigationAsync(row.Locator("a:has-text('Enable')").First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("pro-2", async () =>
        {
            await GoToCutAsync(scene, "Profiles", "Artificial Intelligence");
            await scene.PauseAsync(600);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Profile" }).First, pauseAfter: 1200);
            await scene.ClickAsync(scene.Page.Locator(".modal.show button:visible").Filter(new() { HasTextRegex = Exact("Email") }).First, pauseAfter: 1200);
            var care = scene.Page.Locator(".modal.show a[href$='email-customer-care']").First;
            await ShowManyAsync(scene, 2500, scene.Page.Locator(".modal.show a[href$='email-qualify-leads']"), care);
            await scene.ClickAndWaitForNavigationAsync(care);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pro-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#DisplayText"), "Contoso customer care");
            await scene.SelectAsync(scene.Page.Locator("#ChatDeploymentName"), "gpt-4.1-mini", pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Create Profile" }).First);
            await scene.PauseAsync(1000);
            var auto = scene.Page.Locator("#AIProfile_AddInitialPrompt");
            await auto.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 120, 4);
            await ShowManyAsync(scene, 2000, auto.Locator("xpath=ancestor::*[contains(@class,'form-check')][1]"));
            await ShowManyAsync(scene, 3000, scene.Page.Locator("#AIProfile_InitialPrompt"));
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("pro-4", async () =>
        {
            var row = scene.Page.Locator("li.item").Filter(new() { HasTextString = "Contoso customer care" }).First;
            await ClickCutAsync(scene, row.Locator("a.btn:has-text('Edit')").First);
            await scene.PauseAsync(800);
            await scene.Page.EvaluateAsync(@"() => {
                const cm = document.getElementById('AIProfile_SystemMessage').parentElement.querySelector('.CodeMirror').CodeMirror;
                let at = 0;
                for (let i = 0; i < cm.lineCount(); i++) { if (cm.getLine(i).startsWith('## About the business')) { at = i; break; } }
                cm.scrollIntoView({ line: Math.min(cm.lineCount() - 1, at + 12), ch: 0 }, 60);
            }");
            await scene.PauseAsync(1500);

            var facts = new[]
            {
                "Contoso",
                "kitchen appliances, sold online",
                "Monday to Friday, 9:00 to 17:00",
                "support@example.com or 555-0100",
                "Returns are free within 30 days of delivery; reply with the order number and we send a prepaid return label.",
            };

            for (var i = 0; i < facts.Length; i++)
            {
                await scene.Page.EvaluateAsync(@"() => {
                    const cm = document.getElementById('AIProfile_SystemMessage').parentElement.querySelector('.CodeMirror').CodeMirror;
                    for (let i = 0; i < cm.lineCount(); i++) {
                        const line = cm.getLine(i);
                        if (line.startsWith('- ') && line.includes('[')) {
                            cm.focus();
                            cm.setSelection({ line: i, ch: line.indexOf('[') }, { line: i, ch: line.length });
                            cm.scrollIntoView({ line: i, ch: 0 }, 200);
                            return;
                        }
                    }
                }");
                await scene.PauseAsync(300);
                await scene.Page.Keyboard.TypeAsync(facts[i], new() { Delay = 12 });
                await scene.PauseAsync(250);
            }

            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1000);
        });
    }

    // ---- 04-entry-point ---------------------------------------------------------------------------------------

    private static async Task OpenEntryPointAsync(Scene scene)
    {
        await GoToCutAsync(scene, "Inbound Entry Points", "Interaction Center", "Management");
        await scene.PauseAsync(600);
        var row = scene.Page.Locator("li.item").Filter(new() { HasTextString = "Support email" }).First;
        var edit = row.Locator("a.btn:has-text('Edit')").First;
        await edit.WaitForAsync();
        await ClickCutAsync(scene, edit);
        await scene.PauseAsync(600);
    }

    private static async Task EntryPointAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        var key = await InboundKeyAsync(scene.Page);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ai-1", async () =>
        {
            await OpenEntryPointAsync(scene);
            var target = scene.Page.Locator("#ContactCenterEntryPoint_TargetType");
            await target.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 900, target);
            await scene.SelectAsync(target, "AI agent", pauseAfter: 900);
            await PickAsync(scene, "ContactCenterEntryPoint_TargetAIProfileId", "Contoso customer care");
            var ai = scene.Page.Locator("#ContactCenterEntryPoint_TargetAIProfileId").Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group')][1]");
            await ShowManyAsync(scene, 2500, ai);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("ai-2", async () =>
        {
            await scene.PauseAsync(2500);

            // Off camera: the customer writes, the AI answers, the customer says thanks, the AI concludes.
            await scene.OffCameraAsync(async () =>
            {
                var before = SentCount();
                await PostEmailAsync(key, "Returning a kettle", "<ai-1@mail.example.com>", null, "Hi, the kettle I ordered last week is the wrong colour. Can I send it back? Order 2087. Jamie");

                for (var i = 0; i < 60 && SentCount() <= before; i++)
                {
                    await Task.Delay(5000);
                }

                await Task.Delay(5000);
                await PostEmailAsync(key, "Re: Returning a kettle", "<ai-2@mail.example.com>", "<ai-1@mail.example.com>", "Thanks, that is all I needed. Jamie");

                var helper = await scene.Page.Context.NewPageAsync();

                for (var i = 0; i < 60; i++)
                {
                    await helper.GotoAsync(s_baseUrl + "/Admin/Contents/ContentItems/Contact");
                    var href = await helper.Locator("a:has-text('List Activities')").First.GetAttributeAsync("href");
                    await helper.GotoAsync(s_baseUrl + href);

                    if (await helper.GetByText("Review AI Conversation").CountAsync() > 0)
                    {
                        break;
                    }

                    await Task.Delay(5000);
                }

                await helper.CloseAsync();
            }, 300);

            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ai-3", async () =>
        {
            await GoToCutAsync(scene, "Inbox", "Messaging");
            await scene.PauseAsync(2500);
            await GoToCutAsync(scene, "Contacts", "Interaction Center");
            await scene.PauseAsync(600);
            var row = scene.Page.Locator("li:has(a:has-text('List Activities'))").Filter(new() { HasTextString = "Jamie Chen" }).First;
            await ClickCutAsync(scene, row.Locator("a:has-text('List Activities')").First);
            await scene.PauseAsync(1200);
            var review = scene.Page.GetByText("Review AI Conversation").First;
            await ShowManyAsync(scene, 1800, review.Locator("xpath=ancestor::li[1]"));
            await ClickCutAsync(scene, review);
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 360, 6);
            await scene.PauseAsync(1500);
            await ScrollByAsync(scene, 360, 6);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("ai-4", async () =>
        {
            await OpenEntryPointAsync(scene);
            var hours = scene.Page.Locator("#ContactCenterEntryPoint_BusinessHoursCalendarId").Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group')][1]");
            await hours.ScrollIntoViewIfNeededAsync();
            await ShowManyAsync(scene, 5000, hours);
        });
    }

    // ---- 05-load ----------------------------------------------------------------------------------------------

    private static async Task LoadAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("load-1", async () =>
        {
            await GoToCutAsync(scene, "Load Activities", "Interaction Center", "Management");
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Activity Load" }).First, pauseAfter: 1200);
            var automatic = scene.Page.Locator(".modal.show a[href$='create/Automatic']").First;
            await ShowManyAsync(scene, 1500, automatic.Locator("xpath=ancestor::*[contains(@class,'card') or contains(@class,'list-group-item') or contains(@class,'col')][1]"));
            await scene.ClickAndWaitForNavigationAsync(automatic);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("load-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#OmnichannelActivityBatch_DisplayText"), "Spring check-in by email");
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivityBatch_SubjectContentType"), "Check-In Email", pauseAfter: 600);
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivityBatch_CampaignId"), "Spring Check-In", pauseAfter: 600);
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivityBatch_AIProfileId"), "Contoso customer care", pauseAfter: 600);
            var channel = scene.Page.Locator("#OmnichannelActivityBatch_Channel");
            await channel.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, 120, 3);
            await scene.SelectAsync(channel, "Email", pauseAfter: 900);
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivityBatch_ChannelEndpointId"), "Contoso Support (support@example.com)", pauseAfter: 600);
            await ShowManyAsync(scene, 1200, scene.Page.Locator("#OmnichannelActivityBatch_Channel"), scene.Page.Locator("#OmnichannelActivityBatch_ChannelEndpointId"));
        });

        await scene.StepAsync("load-3", async () =>
        {
            var cadence = scene.Page.Locator("#OmnichannelActivityBatch_CadenceId");
            await cadence.ScrollIntoViewIfNeededAsync();
            await ScrollByAsync(scene, -120, 3);
            await scene.SelectAsync(cadence, "Gentle follow-up", pauseAfter: 700);
            await scene.SelectAsync(scene.Page.Locator("#OmnichannelActivityBatch_BusinessHoursCalendarId"), "Office hours", pauseAfter: 700);
            var hours = scene.Page.Locator("#OmnichannelActivityBatch_BusinessHoursCalendarId").Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group')][1]");
            await ShowManyAsync(scene, 3500, hours);

            // The load also needs the type of record it takes its contacts from.
            var record = scene.Page.Locator("#OmnichannelActivityBatch_ContactContentType");
            await record.ScrollIntoViewIfNeededAsync();
            await scene.SelectAsync(record, "Contact", pauseAfter: 800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(2200);
        });
    }
}
