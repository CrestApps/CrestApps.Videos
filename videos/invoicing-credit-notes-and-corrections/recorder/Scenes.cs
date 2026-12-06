using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Credit notes and corrections video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (see README.md).
/// </summary>
public static class Scenes
{
    public static string BaseUrl { get; } = Environment.GetEnvironmentVariable("VIDEO_BASE_URL") ?? "http://localhost:5505";

    public static string UserName { get; } = Environment.GetEnvironmentVariable("VIDEO_USER_NAME") ?? "admin";

    public static string Password { get; } = Environment.GetEnvironmentVariable("VIDEO_PASSWORD") ?? "Password1!";

    public static string Root { get; } = Environment.GetEnvironmentVariable("VIDEO_ROOT") ?? throw new InvalidOperationException("Set VIDEO_ROOT to the workspace.");

    public static string StatePath => Path.Combine(Root, "state.json");

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-credit", CreditAsync),
        ("04-lines", LinesAsync),
        ("05-void", VoidAsync),
        ("06-write-off", WriteOffAsync),
        ("07-revise", ReviseAsync),
    ];

    public static async Task RecordAsync(IBrowser browser, string outputRoot, IReadOnlyDictionary<string, double> durations, string[] names)
    {
        var selected = names is ["all"] ? s_clips : s_clips.Where(clip => names.Contains(clip.Name)).ToArray();

        foreach (var (name, record) in selected)
        {
            Console.WriteLine($"Recording {name}");
            await record(browser, Path.Combine(outputRoot, name), durations);
        }
    }

    private static Task<Scene> NewSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath, Path.GetDirectoryName(directory), durations);

    // The first clip starts signed out: a state path that does not exist gives a context with no session.
    private static Task<Scene> NewSignedOutSceneAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
        => Scene.StartAsync(browser, Path.GetFileName(directory), BaseUrl, StatePath + ".none", Path.GetDirectoryName(directory), durations);

    // ----- Helpers -----

    // Visits pages before the capture starts, so their first (slow) load is not in the video.
    private static async Task WarmAsync(Scene scene, params string[] paths)
    {
        foreach (var path in paths)
        {
            await scene.OpenAsync(path);
        }
    }

    // Clicks a link or button that loads a page; the wait for the next page is cut out of the video.
    private static async Task SubmitAsync(Scene scene, ILocator button)
    {
        var before = scene.Page.Url;
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url != before, new() { Timeout = 30000 }), 200);
        await scene.PauseAsync(500);
    }

    private static ILocator Nav(Scene scene) => scene.Page.Locator("#left-nav");

    private static ILocator Exactly(ILocator scope, string selector, string text) => scope.Locator(selector).Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    // A menu link, found by the end of its address, so that two items with one name (Templates, Profiles) stay apart.
    private static ILocator Link(Scene scene, string hrefEnd) => Nav(scene).Locator($"a[href$='{hrefEnd}']").First;

    // Opens the groups of the admin menu, outermost first, unless they are open already.
    private static async Task OpenAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await scene.ClickAsync(button, pauseAfter: 350);
            }
        }
    }

    // Opens the groups off camera, for a clip that starts with part of the menu open.
    private static async Task OpenQuietlyAsync(Scene scene, params string[] groups)
    {
        foreach (var group in groups)
        {
            var button = Exactly(Nav(scene), "button", group);

            if (await button.GetAttributeAsync("aria-expanded") != "true")
            {
                await button.ClickAsync();
                await scene.PauseAsync(400);
            }
        }

        await scene.Page.Mouse.MoveAsync(900, 500);
    }

    // Highlights a menu item for a moment and clears it.
    private static async Task PointAsync(Scene scene, ILocator target, int ms = 1100)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static async Task PointAtAsync(Scene scene, int ms, params string[] hrefEnds)
    {
        foreach (var hrefEnd in hrefEnds)
        {
            await PointAsync(scene, Link(scene, hrefEnd), ms);
        }
    }

    private static ILocator UserMenu(Scene scene) => scene.Page.Locator("#navbarDropdown");

    private static ILocator Modal(Scene scene) => scene.Page.Locator(".modal.show");

    // ----- Helpers of the invoice editor -----

    private static ILocator Card(Scene scene, string legend) => scene.Page.Locator("fieldset.card").Filter(new() { Has = scene.Page.Locator("legend", new() { HasTextRegex = new Regex(@"^\s*" + Regex.Escape(legend) + @"\s*$") }) }).First;

    private static async Task HoldAsync(Scene scene, ILocator target, int ms = 1500)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.HighlightAsync(target);
        await scene.PauseAsync(ms);
        await scene.ClearHighlightsAsync();
    }

    private static ILocator LineRow(Scene scene, int index) => scene.Page.Locator("tr[data-line-row]").Nth(index);

    private static ILocator Field(ILocator scope, string field) => scope.Locator($"[data-line-field='{field}']").First;

    private static async Task GoToAsync(Scene scene, ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        await scene.MoveToAsync(target);
    }

    // Picks the customer with the search box of the Billed To card, on camera.
    private static async Task PickCustomerAsync(Scene scene, string query, string name)
    {
        var card = Card(scene, "Billed To");
        await scene.ClickAsync(card.Locator("button.dropdown-toggle").First, pauseAfter: 600);
        await scene.TypeAsync(scene.Page.Locator(".bootstrap-select.show .bs-searchbox input, .bs-searchbox input").First, query);
        var result = scene.Page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await scene.PauseAsync(500);
        await scene.ClickAsync(result, pauseAfter: 600);
    }

    // The same, off camera, for a clip that starts with the customer chosen.
    private static async Task PickCustomerQuietlyAsync(IPage page, string query, string name)
    {
        await page.Locator("fieldset.card button.dropdown-toggle").First.ClickAsync();
        await page.Locator(".bs-searchbox input").First.FillAsync(query);
        var result = page.Locator(".dropdown-menu.show li a").Filter(new() { HasTextString = name }).First;
        await result.WaitForAsync();
        await result.ClickAsync();
    }

    // Two lines of the fit-out invoice, typed off camera for the clips that start with them in place.
    private static async Task FillLinesQuietlyAsync(IPage page)
    {
        var row0 = page.Locator("tr[data-line-row]").Nth(0);
        await row0.Locator("[data-line-field='kind']").SelectOptionAsync("Service");
        await row0.Locator("[data-line-field='name']").FillAsync("Ergonomic workspace assessment");
        await row0.Locator("input[name$='.Quantity']").FillAsync("1");
        await row0.Locator("input[name$='.Unit']").FillAsync("project");
        await row0.Locator("[data-line-field='unitPrice']").FillAsync("1500");
        await page.Locator("[data-line-add]").ClickAsync();
        var row1 = page.Locator("tr[data-line-row]").Nth(1);
        await row1.Locator("[data-line-product]").ClickAsync();
        await row1.Locator("[data-line-product-query]").FillAsync("chair");
        await row1.Locator("[data-line-product-results] > *").Filter(new() { HasTextString = "Ergonomic Desk Chair" }).First.ClickAsync();
        await row1.Locator("[data-line-field='quantity']").FillAsync("4");
        await row1.Locator("[data-line-field='discountPercent']").FillAsync("10");
        await page.Locator("body").ClickAsync(new() { Position = new() { X = 5, Y = 300 } });
    }

    private static async Task OpenInvoicesAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/invoices");
    }

    // ----- Helpers of this video -----

    private static ILocator DCard(Scene scene, string text) => scene.Page.Locator(".card").Filter(new() { HasTextString = text }).Last;

    private static ILocator Btn(Scene scene, string text) => scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(text) + "\\s*$") }).First;

    private static ILocator Text(Scene scene, string text) => scene.Page.GetByText(text).Locator("visible=true").First;

    private static ILocator Row(Scene scene, string text) => scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = text }).First;

    // Opens an invoice from the list by a word in its row (a number, a customer), on camera.
    private static async Task ViewAsync(Scene scene, string text)
    {
        await SubmitAsync(scene, Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First);
        await scene.PauseAsync(700);
    }

    // The same, off camera.
    private static async Task ViewQuietlyAsync(Scene scene, string text)
    {
        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, text).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static async Task ConfirmAsync(Scene scene, string button)
    {
        await scene.HighlightAsync(Modal(scene).First);
        await scene.PauseAsync(1500);
        await scene.ClearHighlightsAsync();
        await scene.OffCameraAsync(async () =>
        {
            await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(button) + "\\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
        await scene.PauseAsync(800);
    }

    // Loads the Send and Print pages once, off camera, so that their first (slow) load is not in the video.
    private static async Task WarmInvoicePagesAsync(Scene scene)
    {
        var hrefs = new List<string>();

        foreach (var part in new[] { "Send", "Document" })
        {
            hrefs.Add(await scene.Page.Locator($"a[href*='/Admin/invoices/{part}/']").First.GetAttributeAsync("href"));
        }

        foreach (var href in hrefs)
        {
            await scene.Page.GotoAsync(scene.BaseUrl + href, new() { WaitUntil = WaitUntilState.NetworkIdle });
        }
    }

    private static async Task SignInQuietlyAsync(Scene scene, string user)
    {
        await scene.Page.Context.ClearCookiesAsync();
        await scene.Page.GotoAsync(scene.BaseUrl + "/Login", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }


    // ----- Helpers of this video -----

    private static ILocator Form(Scene scene, string action) => scene.Page.Locator($"form[action$='{action}']").First;

    private static ILocator CardOf(ILocator inner) => inner.Locator("xpath=ancestor::*[contains(@class,'card')][1]");

    // Clicks a button of a form; a dialog that asks to confirm is held for a moment and confirmed off camera.
    private static async Task ClickFormAsync(Scene scene, ILocator button, string confirm = null, bool stopAtDialog = false)
    {
        await scene.ClickAsync(button, pauseAfter: 500);

        var dialog = false;

        try
        {
            await Modal(scene).First.WaitForAsync(new() { Timeout = 900 });
            dialog = true;
        }
        catch (TimeoutException)
        {
        }

        if (dialog)
        {
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(1500);
            await scene.ClearHighlightsAsync();

            if (stopAtDialog)
            {
                return;
            }

            await ConfirmModalAsync(scene, confirm ?? button.ToString());
        }
        else
        {
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
        }

        await scene.PauseAsync(700);
    }

    private static async Task ConfirmModalAsync(Scene scene, string label)
    {
        await scene.OffCameraAsync(async () =>
        {
            await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*" + Regex.Escape(label) + "\\s*$") }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }, 200);
    }

    private static async Task OpenInvoiceQuietlyAsync(Scene scene, string number)
    {
        await scene.OpenAsync("/Admin/invoices");
        await Row(scene, number).Locator("a").Filter(new() { HasTextString = "View" }).First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // ----- Clips -----

    private static async Task CreditAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cn-1", async () =>
        {
            await scene.PauseAsync(100);
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(200);
            await ViewAsync(scene, "INV-1005");
            var card = DCard(scene, "Credit notes");
            await GoToAsync(scene, card);
            await HoldAsync(scene, Text(scene, "Correct an issued invoice with a credit note"), 1500);
            await SubmitAsync(scene, Btn(scene, "New Credit Note"));
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("cn-2", async () =>
        {
            await scene.TypeAsync(scene.Page.Locator("#Reason"), "One chair returned", 40);
            await HoldAsync(scene, scene.Page.Locator("#Reason").Locator("xpath=following-sibling::*[1]"), 1500);
            await HoldAsync(scene, scene.Page.Locator("#Notes"), 1200);
        });

        await scene.StepAsync("cn-3", async () =>
        {
            var select = scene.Page.Locator("#Disposition");
            await GoToAsync(scene, select);
            await HoldAsync(scene, select, 2500);
            await HoldAsync(scene, select.Locator("xpath=following::*[contains(@class,'hint') or contains(@class,'form-text')][1]"), 2500);
        });

        await scene.StepAsync("cn-4", async () =>
        {
            var select = scene.Page.Locator("#Disposition");
            await scene.SelectAsync(select, "Refund", 1800);
            await scene.SelectAsync(select, "CustomerCredit", 1800);
            await scene.SelectAsync(select, "ReduceBalance", 1500);
        });
    }

    private static async Task LinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The draft credit note made in the last clip, opened from the invoice's Credit notes card.
        await OpenInvoiceQuietlyAsync(scene, "INV-1005");
        await DCard(scene, "Credit notes").Locator("a[href*='/Admin/credit-notes/']").First.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (await scene.Page.Locator("#Reason").CountAsync() == 0)
        {
            await scene.Page.Locator("a").Filter(new() { HasTextString = "Edit" }).First.ClickAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        await scene.Page.Locator("#Reason").FillAsync("One chair returned");
        await scene.StartCaptureAsync();

        await scene.StepAsync("cnl-1", async () =>
        {
            var lines = Card(scene, "Lines");
            await GoToAsync(scene, lines);
            await scene.PauseAsync(200);
            var remove = LineRow(scene, 0).Locator("button, a").Last;
            await scene.ClickAsync(remove, pauseAfter: 400);
            var quantity = Field(LineRow(scene, 0), "quantity");

            if (await scene.Page.Locator("tr[data-line-row]").CountAsync() > 1)
            {
                quantity = Field(LineRow(scene, 1), "quantity");
            }

            await scene.ClickAsync(quantity, pauseAfter: 200);
            await quantity.FillAsync("1");
            await quantity.PressAsync("Tab");
            await scene.PauseAsync(300);
            await HoldAsync(scene, Text(scene, "Lower a quantity or price"), 2200);
        });

        await scene.StepAsync("cnl-2", async () =>
        {
            await HoldAsync(scene, Text(scene, "Total credited"), 1200);
            await HoldAsync(scene, scene.Page.Locator("button[value='save']").First, 1000);
            await scene.ClickAsync(scene.Page.Locator("button[value='issue']").First, pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("text=was issued").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("cnl-3", async () =>
        {
            await scene.PauseAsync(300);

            foreach (var label in new[] { "Credits invoice", "Reason", "Credit given by", "Total credited" })
            {
                var target = scene.Page.Locator("dt, th, .text-muted, label").Filter(new() { HasTextRegex = new Regex("^\\s*" + label + "\\s*$") }).First;

                if (await target.CountAsync() > 0)
                {
                    await HoldAsync(scene, target, 1000);
                }
            }

            await HoldAsync(scene, Btn(scene, "Print"), 700);
            await HoldAsync(scene, Btn(scene, "PDF"), 700);
        });

        await scene.StepAsync("cnl-4", async () =>
        {
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Back to Invoice" }).First);
            await scene.PauseAsync(500);
            await GoToAsync(scene, DCard(scene, "Credit notes"));
            await HoldAsync(scene, DCard(scene, "Credit notes"), 2000);
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(500);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Credited\\s*$") }).First, 1400);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Still due\\s*$") }).First, 1400);
            await GoToAsync(scene, DCard(scene, "History"));
            await HoldAsync(scene, DCard(scene, "History"), 2200);
        });
    }

    private static async Task VoidAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices");
        await scene.OpenAsync("/Admin");
        await OpenQuietlyAsync(scene, "Commerce");
        await scene.StartCaptureAsync();

        await scene.StepAsync("void-1", async () =>
        {
            await scene.PauseAsync(100);
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(200);
            await ViewAsync(scene, "INV-1004");
            var form = Form(scene, "/Admin/invoices/Void");
            await GoToAsync(scene, form);
            await HoldAsync(scene, CardOf(form), 1500);
            await scene.TypeAsync(form.Locator("input[name='reason']"), "Duplicate of the March retainer", 25);
            await scene.ClickAsync(form.Locator("button[type='submit']").First, pauseAfter: 500);
            await Modal(scene).First.WaitForAsync();
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("void-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await ConfirmModalAsync(scene, "Void");
            await scene.PauseAsync(800);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Void" }).First, 1500);
            await HoldAsync(scene, Text(scene, "Voided"), 2000);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Still due\\s*$") }).First, 1500);
        });
    }

    private static async Task WriteOffAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInvoiceQuietlyAsync(scene, "INV-1002");
        await scene.StartCaptureAsync();

        await scene.StepAsync("wo-1", async () =>
        {
            await scene.PauseAsync(400);
            var form = Form(scene, "/Admin/invoices/WriteOff");
            await GoToAsync(scene, form);
            await scene.TypeAsync(form.Locator("input[name='reason']"), "The project was canceled", 25);
            await ClickFormAsync(scene, form.Locator("button[type='submit']").First, "Write Off");
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Written off" }).First, 1500);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Still due\\s*$") }).First, 1200);
        });

        await scene.StepAsync("wo-2", async () =>
        {
            var form = Form(scene, "/Admin/invoices/Reinstate");
            await GoToAsync(scene, form);
            await HoldAsync(scene, CardOf(form), 1000);
            await scene.TypeAsync(form.Locator("input[name='reason']"), "The customer agreed to pay the rest", 25);
            await ClickFormAsync(scene, form.Locator("button[type='submit']").First, "Reinstate");
            await scene.ScrollAsync(0, -2000);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Open" }).First, 1500);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Still due\\s*$") }).First, 1500);
        });
    }

    private static async Task ReviseAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await OpenInvoiceQuietlyAsync(scene, "INV-1001");
        await scene.StartCaptureAsync();

        await scene.StepAsync("rev-1", async () =>
        {
            await scene.PauseAsync(100);
            var form = Form(scene, "/Admin/invoices/Revise");
            await GoToAsync(scene, form);
            await HoldAsync(scene, CardOf(form), 1500);
            await ClickFormAsync(scene, form.Locator("button[type='submit']").First, "Draft a Revision");
            await scene.PauseAsync(200);
            var quantity = Field(LineRow(scene, 0), "quantity");
            await GoToAsync(scene, quantity);
            await scene.ClickAsync(quantity, pauseAfter: 200);
            await quantity.FillAsync("8");
            await quantity.PressAsync("Tab");
            await scene.PauseAsync(300);
            await scene.ClickAsync(scene.Page.Locator("button[value='issue']").First, pauseAfter: 300);
            await scene.OffCameraAsync(async () => await scene.Page.Locator("text=was issued").First.WaitForAsync(new() { Timeout = 30000 }), 200);
            await scene.PauseAsync(1000);
        });

        await scene.StepAsync("rev-2", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Revises\\s*$") }).First, 1800);
            await SubmitAsync(scene, scene.Page.Locator("a[href*='/Admin/invoices/Detail/']").Filter(new() { HasTextString = "INV-" }).First);
            await scene.PauseAsync(600);
            await HoldAsync(scene, scene.Page.Locator(".badge").Filter(new() { HasTextString = "Void" }).First, 1500);
            await HoldAsync(scene, scene.Page.Locator("dt, th, .text-muted").Filter(new() { HasTextRegex = new Regex("^\\s*Replaced by\\s*$") }).First, 2000);
        });

        await scene.StepAsync("rev-3", async () =>
        {
            await scene.NavigateAsync("/Admin/invoices");
            await scene.PauseAsync(600);
            await ViewAsync(scene, "INV-1005");
            await GoToAsync(scene, DCard(scene, "Write off"));
            await HoldAsync(scene, DCard(scene, "Write off"), 2500);
        });
    }
}
