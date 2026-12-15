using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
        private static ILocator ListRow(Scene scene, string text)
        => scene.Page.Locator("li.list-group-item").Filter(new() { HasTextString = text }).First;

    private static ILocator Widget(Scene scene) => scene.Page.Locator("#AiAdminWidget_Container");

    private static ILocator Prompt(Scene scene) => scene.Page.Locator("#AiAdminWidget_Prompt");

    // ---- The chat -------------------------------------------------------------------------------------------

    // The raw result of a tool card is code: it is shown, but kept unreadable.
    private static async Task BlurToolResultsAsync(Scene scene)
    {
        await scene.Page.AddStyleTagAsync(new() { Content = ".ai-chat-agui-tool pre, .ai-chat-agui-tool td.blurred, #AiAdminWidget_Container code { filter: blur(5px); }" });

        // The values of an approval card that are code (a list of schedules) or an id are kept unreadable.
        await scene.Page.EvaluateAsync("() => setInterval(() => document.querySelectorAll('.ai-chat-agui-tool td').forEach(td => { const t = td.textContent.trim(); if (/^[\\[{]/.test(t) || /^[0-9a-z]{20,}$/.test(t)) { td.classList.add('blurred'); } }), 200)");
    }

    private static async Task OpenWidgetAsync(Scene scene, bool newChat)
    {
        if (!await Prompt(scene).IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Toggle"), pauseAfter: 1200);
        }

        if (newChat)
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_NewChat"), pauseAfter: 600);
        }
    }

    private static async Task CloseWidgetAsync(Scene scene)
    {
        if (await Prompt(scene).IsVisibleAsync())
        {
            await scene.ClickAsync(scene.Page.Locator("#AiAdminWidget_Close"), pauseAfter: 700);
        }
    }

    private static async Task AskAsync(Scene scene, string text)
    {
        await scene.TypeAsync(Prompt(scene), text, delay: 16);
        await scene.PauseAsync(300);
        await scene.Page.Keyboard.PressAsync("Enter");
    }

    // Waits (off camera) until the answer to the last question is complete: the text of the panel has not changed for
    // a few seconds. The answer is printed. An approval card stops the wait early.
    private static async Task WaitForAnswerAsync(Scene scene, string step, bool untilApproval = false)
    {
        await scene.OffCameraAsync(async () =>
        {
            await Task.Delay(4000);
            var last = "";
            var still = 0;
            var approval = 0;

            for (var i = 0; i < 150; i++)
            {
                var text = await Widget(scene).InnerTextAsync();

                if (untilApproval && await Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).CountAsync() > 0)
                {
                    approval++;

                    if (approval >= 2)
                    {
                        break;
                    }

                    await Task.Delay(1000);
                    continue;
                }

                approval = 0;

                still = text == last ? still + 1 : 0;
                last = text;

                // A tool that is still working shows "Running" on its card: the answer is not complete yet.
                var reply = text[(text.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..];

                if (still >= 5 && text.Contains("ASSISTANT", StringComparison.OrdinalIgnoreCase) && !reply.Contains("Running", StringComparison.Ordinal))
                {
                    break;
                }

                await Task.Delay(1000);
            }

            var answer = last[(last.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..].Replace("\r", " ").Replace("\n", " ");
            Console.WriteLine($"  ANSWER {step}: {answer}");
        });
    }

    // Asks, and when the assistant asks "Allow this action?" first, shows the card and clicks Allow.
    private static async Task AskAndWaitAsync(Scene scene, string step, string text)
    {
        await AskAsync(scene, text);

        for (var round = 0; round < 4; round++)
        {
            await WaitForAnswerAsync(scene, round == 0 ? step : $"{step}-{round}", untilApproval: true);
            var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First;

            if (await allow.CountAsync() == 0)
            {
                break;
            }

            Console.WriteLine($"  APPROVAL CARD {step} #{round + 1}");
            await ShowManyAsync(scene, 1800, Widget(scene).GetByText("to do this?").First);
            await scene.ClickAsync(allow, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await Task.Delay(2500));
        }
    }

    private static async Task ReloadAsync(Scene scene)
    {
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
            await Task.Delay(1500);
        });
    }

    private static async Task ExpandFirstCardAsync(Scene scene)
    {
        var card = Widget(scene).Locator(".ai-chat-agui-tool").First;

        if (await card.CountAsync() == 0)
        {
            return;
        }

        await ShowManyAsync(scene, 1500, card);
        var summary = card.Locator("summary").First;
        await scene.ClickAsync(summary, pauseAfter: 2200);
        await scene.ClickAsync(summary, pauseAfter: 500);
    }

    // Asks, waits until the "Allow this action?" card is up and holds on it, without answering it.
    private static async Task AskUntilApprovalAsync(Scene scene, string step, string text)
    {
        await AskAsync(scene, text);
        await WaitForAnswerAsync(scene, step, untilApproval: true);
        await ShowManyAsync(scene, 2600, Widget(scene).GetByText("to do this?").First);
    }

    // Clicks Allow on the card that is up, then waits (off camera) for the answer.
    private static async Task ApproveAndWaitAsync(Scene scene, string step)
    {
        var allow = Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First;
        await scene.ClickAsync(allow, pauseAfter: 600);
        await scene.OffCameraAsync(async () => await Task.Delay(2500));
        await WaitForAnswerAsync(scene, step + "-done", untilApproval: true);

        // A second card (some tools ask twice): allow it as well.
        for (var round = 0; round < 3 && await Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).CountAsync() > 0; round++)
        {
            await scene.ClickAsync(Widget(scene).Locator("button").Filter(new() { HasTextString = "Allow" }).First, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await Task.Delay(2500));
            await WaitForAnswerAsync(scene, step + "-done", untilApproval: true);
        }
    }

    private static ILocator PermissionRow(Scene scene, string name)
        => scene.Page.Locator("tr").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(name) + "\\s") }).First;

    private static ILocator AgentBox(Scene scene, string name)
        => scene.Page.Locator($"div[data-agent-name='{name}']").First;

    private static async Task SearchPermissionsAsync(Scene scene, string text)
    {
        var search = scene.Page.Locator("#search-box");
        await scene.ClickAsync(search, pauseAfter: 200);
        await search.FillAsync("");
        await scene.TypeAsync(search, text, 50);
        await scene.PauseAsync(600);
    }

    // The full-page chat of a profile (Artificial Intelligence, <profile name>).
    private static async Task AskFullPageAsync(Scene scene, string step, string text)
    {
        var prompt = scene.Page.Locator("#AIChatSession_UserPrompt");
        await scene.TypeAsync(prompt, text, delay: 16);
        await scene.PauseAsync(300);
        await scene.Page.Keyboard.PressAsync("Enter");

        await scene.OffCameraAsync(async () =>
        {
            await Task.Delay(4000);
            var last = "";
            var still = 0;

            for (var i = 0; i < 120; i++)
            {
                var text = await scene.Page.Locator("main, body").First.InnerTextAsync();
                still = text == last ? still + 1 : 0;
                last = text;

                if (still >= 5 && text.Contains("ASSISTANT", StringComparison.OrdinalIgnoreCase) && !text.Contains("Running", StringComparison.Ordinal))
                {
                    break;
                }

                await Task.Delay(1000);
            }

            Console.WriteLine($"  ANSWER {step}: {last[(last.LastIndexOf("ASSISTANT", StringComparison.OrdinalIgnoreCase) + 1)..].Replace("\r", " ").Replace("\n", " ")}");
        });
    }
}

