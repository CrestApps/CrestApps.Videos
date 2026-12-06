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

        var item = button.Locator("xpath=following-sibling::div[contains(@class,'dropdown-menu')]").Locator("li a").Filter(new() { HasTextRegex = new Regex("^" + (char)92 + "s*" + Regex.Escape(text) + "(" + (char)92 + "s|$)") }).First;
        await item.WaitForAsync();
        await scene.ClickAsync(item, pauseAfter: 600);
        await scene.Page.Keyboard.PressAsync("Escape");
        await scene.PauseAsync(300);
        await scene.Page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
    }

    private static ILocator Id(Scene scene, string id) => scene.Page.Locator("#OmnichannelChannelEndpoint_" + id);

    private static ILocator FieldOf(Scene scene, string id) => Id(scene, id).Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group') or contains(@class,'ocat-wrapper')][1]");

    // Clicks Test Connection and waits (off camera) until the result is in.
    private static async Task TestConnectionAsync(Scene scene, int which)
    {
        var button = scene.Page.Locator("button:visible:has-text('Test Connection')").Nth(which);
        await scene.ClickAsync(button, pauseAfter: 300);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForTimeoutAsync(800);
            for (var i = 0; i < 80 && await scene.Page.GetByText("Testing").CountAsync() > 0; i++)
            {
                await scene.Page.WaitForTimeoutAsync(500);
            }
        });
        await scene.PauseAsync(1200);
    }

    // ---- 03-feature -------------------------------------------------------------------------------------------

    private static async Task FeatureAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("fea-1", async () =>
        {
            await GoToCutAsync(scene, "Features", "Tools");
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#search-box"), "email");
            await scene.PauseAsync(800);
            var row = scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Email Messaging Channel" }).First;
            await ShowAsync(scene, row, 1500);
            var enable = row.Locator("a[href$='/Enable']").First;
            await scene.MoveToAsync(enable);
            await scene.PauseAsync(300);
            await scene.OffCameraAsync(async () =>
            {
                await enable.ClickAsync();
                var yes = scene.Page.Locator(".modal.show button:has-text('Yes'), .modal.show button:has-text('Enable')");

                if (await yes.CountAsync() > 0)
                {
                    await yes.First.ClickAsync();
                }

                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }, 150);
            await scene.PauseAsync(800);
            await SetAsync(scene, scene.Page.Locator("#search-box"), "email");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Email Messaging Channel" }).First, 1500);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item:visible").Filter(new() { HasTextString = "Email Omnichannel Automation" }).First, 1800);
        });
    }

    // ---- 04-webhooks ------------------------------------------------------------------------------------------

    private static async Task WebhooksAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("key-1", async () =>
        {
            await GoToCutAsync(scene, "Email", "Settings", "Communication");
            await scene.PauseAsync(500);
            await TabAsync(scene, "Inbound Email");
            await ShowAsync(scene, scene.Page.GetByText("Save this page to create the webhook key").First, 1800);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(700);
            await TabAsync(scene, "Inbound Email");
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("key-2", async () =>
        {
            var table = scene.Page.Locator("table").First;
            await table.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            var rows = table.Locator("tbody tr");

            for (var i = 0; i < await rows.CountAsync(); i++)
            {
                await scene.MoveToAsync(rows.Nth(i).Locator("td").First);
                await scene.PauseAsync(1100);
            }

            await ShowAsync(scene, table, 1200);
        });

        await scene.StepAsync("key-3", async () =>
        {
            var heading = scene.Page.GetByText("Bounce and complaint webhooks").First;
            await heading.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            var table = scene.Page.Locator("table").Nth(1);
            var rows = table.Locator("tbody tr");

            for (var i = 0; i < await rows.CountAsync(); i++)
            {
                await scene.MoveToAsync(rows.Nth(i).Locator("td").First);
                await scene.PauseAsync(900);
            }

            await ShowAsync(scene, table, 1500);
        });

        await scene.StepAsync("key-4", async () =>
        {
            var regenerate = scene.Page.Locator("#ISite_EmailInboundSettings_RegenerateWebhookKey");
            await regenerate.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(400);
            await ShowAsync(scene, regenerate.Locator("xpath=ancestor::*[contains(@class,'mb-3') or contains(@class,'form-group') or contains(@class,'ocat-wrapper')][1]"), 2600);
            await ShowAsync(scene, Field(scene, "ISite_EmailInboundSettings_MailgunSigningKey"), 2200);
            await ShowAsync(scene, Field(scene, "ISite_EmailInboundSettings_AmazonSnsTopicArns"), 2200);
        });
    }

    // ---- 05-address -------------------------------------------------------------------------------------------

    private static async Task AddressAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("adr-1", async () =>
        {
            await GoToCutAsync(scene, "Omnichannel Addresses", "Interaction Center", "Management");
            await scene.PauseAsync(500);
            await scene.ClickAsync(scene.Page.Locator("a:has-text('Add Address'), button:has-text('Add Address')").First, pauseAfter: 800);
            var modal = scene.Page.Locator(".modal.show");
            await ShowAsync(scene, modal.Locator(".card").First, 1500);
            await ClickCutAsync(scene, modal.Locator("a:has-text('Add')").First);
        });

        await scene.StepAsync("adr-2", async () =>
        {
            await SetAsync(scene, Id(scene, "DisplayText"), "Contoso Support");
            await SetAsync(scene, Id(scene, "Value"), "support@example.com");
            var email = Id(scene, "Capabilities_0");
            await email.ScrollIntoViewIfNeededAsync();
            await scene.ClickAsync(email, pauseAfter: 900);
            await scene.ClickAsync(email, pauseAfter: 900);
            await ShowAsync(scene, Id(scene, "SenderName").Locator("xpath=ancestor::*[contains(@class,'card')][1]"), 1500);
        });

        await scene.StepAsync("adr-3", async () =>
        {
            await SetAsync(scene, Id(scene, "SenderName"), "Contoso Support");
            await Id(scene, "TransportName").ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, FieldOf(scene, "TransportName"), 2200);
            await ShowAsync(scene, FieldOf(scene, "ProviderName"), 1800);
        });

        await scene.StepAsync("adr-4", async () =>
        {
            await Id(scene, "TransportName").SelectOptionAsync(new SelectOptionValue { Value = "Smtp" });
            await scene.PauseAsync(700);
            await SetAsync(scene, Id(scene, "SmtpHost"), "smtp.example.com");
            await SetAsync(scene, Id(scene, "SmtpPort"), "587");
            await Id(scene, "SmtpSecurity").SelectOptionAsync(new SelectOptionValue { Label = "STARTTLS" });
            await SetAsync(scene, Id(scene, "SmtpUserName"), "support@example.com");
            await SetAsync(scene, Id(scene, "SmtpPassword"), "not-a-real-password");
            await TestConnectionAsync(scene, 0);
            await Id(scene, "TransportName").SelectOptionAsync(new SelectOptionValue { Value = "OrchardCore" });
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("adr-5", async () =>
        {
            await SetAsync(scene, Id(scene, "DefaultSubject"), "A message from Contoso Support");
            var signature = Id(scene, "Signature");
            await scene.ClickAsync(signature, pauseAfter: 200);
            await scene.TypeAsync(signature, "Contoso Support", 40);
            await scene.Page.Keyboard.PressAsync("Enter");
            await scene.TypeAsync(signature, "support@example.com", 40);
            await ShowAsync(scene, FieldOf(scene, "Signature"), 1500);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1200);
        });
    }

    // ---- 06-receiving -----------------------------------------------------------------------------------------

    private static async Task ReceivingAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/omnichannel/channel-endpoints");
        await scene.PauseAsync(800);
        await scene.StartCaptureAsync();

        await scene.StepAsync("rcv-1", async () =>
        {
            var row = scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = "Contoso Support" }).First;
            var edit = row.Locator("a:has-text('Edit')").First;

            if (!await edit.IsVisibleAsync())
            {
                await scene.ClickAsync(row.Locator("button").Last, pauseAfter: 600);
            }

            await ClickCutAsync(scene, edit);
            await scene.PauseAsync(500);
            await Id(scene, "InboundMode").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, FieldOf(scene, "InboundMode"), 1500);
            await Id(scene, "InboundMode").SelectOptionAsync(new SelectOptionValue { Value = "Webhook" });
            await scene.PauseAsync(900);
            await ShowAsync(scene, scene.Page.Locator("table:visible").First, 2200);
        });

        await scene.StepAsync("rcv-2", async () =>
        {
            await Id(scene, "InboundMode").ScrollIntoViewIfNeededAsync();
            await Id(scene, "InboundMode").SelectOptionAsync(new SelectOptionValue { Value = "Mailbox" });
            await scene.PauseAsync(800);
            await SetAsync(scene, Id(scene, "ImapHost"), "imap.example.com");
            await SetAsync(scene, Id(scene, "ImapPort"), "993");
            await Id(scene, "ImapSecurity").SelectOptionAsync(new SelectOptionValue { Label = "SSL/TLS" });
            await SetAsync(scene, Id(scene, "ImapUserName"), "support@example.com");
            await SetAsync(scene, Id(scene, "ImapPassword"), "not-a-real-password");
            await TestConnectionAsync(scene, 0);
        });

        await scene.StepAsync("rcv-3", async () =>
        {
            await ShowAsync(scene, FieldOf(scene, "MailboxFolder"), 1500);
            await Id(scene, "AfterProcessing").SelectOptionAsync(new SelectOptionValue { Value = "MoveToFolder" });
            await scene.PauseAsync(700);
            await SetAsync(scene, Id(scene, "ProcessedFolder"), "Processed");
            await ShowAsync(scene, FieldOf(scene, "AfterProcessing"), 1200);
            await SetAsync(scene, Id(scene, "InitialLookbackDays"), "3");
            await ShowAsync(scene, FieldOf(scene, "InitialLookbackDays"), 1500);
        });

        await scene.StepAsync("rcv-4", async () =>
        {
            await ShowAsync(scene, FieldOf(scene, "TrustedAuthenticationServerId"), 2200);
            await Id(scene, "InboundMode").SelectOptionAsync(new SelectOptionValue { Value = "Webhook" });
            await scene.PauseAsync(800);
            await PickAsync(scene, "user-picker-OmnichannelChannelEndpoint-TextingUserIds", "priya.patel", "priya");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }

    // ---- 07-entry-point ---------------------------------------------------------------------------------------

    private static async Task EntryPointAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("ent-1", async () =>
        {
            await GoToCutAsync(scene, "Inbound Entry Points", "Interaction Center", "Management");
            await scene.PauseAsync(600);
            await ClickCutAsync(scene, scene.Page.Locator("a:has-text('Add inbound entry point'), button:has-text('Add inbound entry point')").First);
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("ent-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ContactCenterEntryPoint_Name"), "Support email");
            await PickAsync(scene, "ContactCenterEntryPoint_AddressIds", "Contoso Support");
            var target = scene.Page.Locator("#ContactCenterEntryPoint_TargetType");
            await target.ScrollIntoViewIfNeededAsync();
            await ShowAsync(scene, Field(scene, "ContactCenterEntryPoint_TargetType"), 1500);
            await PickAsync(scene, "ContactCenterEntryPoint_TargetQueueId", "Support", "Support");
            await ShowAsync(scene, Field(scene, "ContactCenterEntryPoint_TargetQueueId"), 1200);
        });

        await scene.StepAsync("ent-3", async () =>
        {
            await ShowAsync(scene, Field(scene, "ContactCenterEntryPoint_DistributionMode"), 1800);
            await SetAsync(scene, scene.Page.Locator("#ContactCenterEntryPoint_AutoReplyMessage"), "Thanks for writing to Contoso. We answer within one business day.");
            await scene.PauseAsync(600);
        });

        await scene.StepAsync("ent-4", async () =>
        {
            await PickAsync(scene, "ContactCenterEntryPoint_BusinessHoursCalendarId", "Office hours", "Office");
            await SetAsync(scene, scene.Page.Locator("#ContactCenterEntryPoint_ClosedAutoReplyMessage"), "We are closed right now and will answer when we open.");
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(SaveButton(scene));
            await scene.PauseAsync(1500);
        });
    }
}
