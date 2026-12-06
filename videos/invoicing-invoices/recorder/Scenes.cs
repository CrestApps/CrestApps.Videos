using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Create and issue invoices video, one method per "clip" of storyboard.json. The site is seeded outside the
/// capture (payment terms, tax rule, products, accounts, four issued invoices and one draft: see README.md).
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
        ("03-list", ListAsync),
        ("04-billed-to", BilledToAsync),
        ("05-lines", LinesAsync),
        ("06-schedule", ScheduleAsync),
        ("07-payment", PaymentAsync),
        ("08-text", TextAsync),
        ("09-issue", IssueAsync),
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

    // ----- Clips -----

    private static async Task ListAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await WarmAsync(scene, "/Admin/invoices", "/Admin/invoices?Options.Search=Northwind", "/Admin/invoices/Create");
        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("list-1", async () =>
        {
            await scene.PauseAsync(400);
            await OpenAsync(scene, "Commerce");
            await SubmitAsync(scene, Link(scene, "/Admin/invoices"));
            await scene.PauseAsync(800);

            var rows = scene.Page.Locator("main .list-group-item");

            await HoldAsync(scene, rows.Nth(0), 1600);
            await HoldAsync(scene, rows.Nth(1), 1600);
            await HoldAsync(scene, rows.Nth(3), 1600);
        });

        await scene.StepAsync("list-2", async () =>
        {
            var search = scene.Page.Locator("#search-box");
            await scene.TypeAsync(search, "Northwind");
            await search.PressAsync("Enter");
            await scene.OffCameraAsync(async () => await scene.Page.WaitForURLAsync(url => url.Contains("Northwind"), new() { Timeout = 20000 }), 200);
            await scene.PauseAsync(1800);
            await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/invoices", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(800);
            await scene.SelectAsync(scene.Page.Locator("select[name='Options.Status']"), "Open", 1200);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.SelectAsync(scene.Page.Locator("select[name='Options.Settlement']"), "Partly paid", 1500);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 300);
            await scene.PauseAsync(1500);
            await scene.Page.GotoAsync(scene.BaseUrl + "/Admin/invoices", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("list-3", async () =>
        {
            var draft = scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Draft invoice" }).First;
            await HoldAsync(scene, draft.Locator("a").Filter(new() { HasTextString = "View" }).First, 1500);
            await HoldAsync(scene, draft.Locator("a").Filter(new() { HasTextString = "Edit" }).First, 1500);
            await SubmitAsync(scene, scene.Page.Locator("main a").Filter(new() { HasTextString = "New Invoice" }).First);
            await scene.PauseAsync(1200);
        });
    }

    private static async Task BilledToAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices/Create");
        await scene.StartCaptureAsync();

        await scene.StepAsync("bill-1", async () =>
        {
            await scene.PauseAsync(500);
            await PickCustomerAsync(scene, "Fab", "Fabrikam Inc");
            await HoldAsync(scene, Card(scene, "Billed To").Locator(".hint, .form-text").First, 2500);
        });

        await scene.StepAsync("bill-2", async () =>
        {
            var card = Card(scene, "Billed To");
            await HoldAsync(scene, card.Locator("#ContactName").First, 1800);
            await HoldAsync(scene, card.Locator("#ContactEmail").First, 1800);
            await HoldAsync(scene, card, 2500);
        });
    }

    private static async Task LinesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices/Create");
        await PickCustomerQuietlyAsync(scene.Page, "Fab", "Fabrikam Inc");
        await scene.StartCaptureAsync();

        await scene.StepAsync("line-1", async () =>
        {
            var row = LineRow(scene, 0);
            await scene.PauseAsync(500);
            await GoToAsync(scene, Card(scene, "Lines"));
            await scene.SelectAsync(Field(row, "kind"), "Service", 900);
            await scene.TypeAsync(Field(row, "name"), "Ergonomic workspace assessment");
            await scene.ClickAsync(row.Locator("[data-line-details]"), pauseAfter: 500);
            await scene.TypeAsync(row.Locator("textarea"), "On-site review of 40 workstations.");
        });

        await scene.StepAsync("line-2", async () =>
        {
            var row = LineRow(scene, 0);
            await row.Locator("input[name$='.Quantity']").FillAsync(string.Empty);
            await scene.TypeAsync(row.Locator("input[name$='.Quantity']"), "1");
            await scene.TypeAsync(row.Locator("input[name$='.Unit']"), "project");
            await scene.TypeAsync(Field(row, "unitPrice"), "1500");
            await HoldAsync(scene, row.Locator("[data-line-amount]"), 1200);
            await scene.ClickAsync(scene.Page.Locator("[data-line-add]"), pauseAfter: 900);
        });

        await scene.StepAsync("line-3", async () =>
        {
            await HoldAsync(scene, Field(LineRow(scene, 0), "taxCategory"), 2500);
        });

        await scene.StepAsync("line-4", async () =>
        {
            var row = LineRow(scene, 1);
            await scene.ClickAsync(row.Locator("[data-line-product]"), pauseAfter: 500);
            await scene.TypeAsync(row.Locator("[data-line-product-query]"), "chair");
            var result = row.Locator("[data-line-product-results] > *").Filter(new() { HasTextString = "Ergonomic Desk Chair" }).First;
            await result.WaitForAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(result, pauseAfter: 700);
            await Field(row, "quantity").FillAsync(string.Empty);
            await scene.TypeAsync(Field(row, "quantity"), "4");
            await scene.TypeAsync(Field(row, "discountPercent"), "10");
            await HoldAsync(scene, row.Locator("[data-line-amount]"), 1500);
        });

        await scene.StepAsync("line-5", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("[data-line-add]"), pauseAfter: 500);
            var section = LineRow(scene, 2);
            await scene.SelectAsync(Field(section, "kind"), "Section", 700);
            await scene.TypeAsync(Field(section, "name"), "Furniture");
            await scene.ClickAsync(section.Locator("[data-line-move='-1']"), pauseAfter: 900);
            await scene.ClickAsync(scene.Page.Locator("[data-line-add]"), pauseAfter: 500);
            var note = LineRow(scene, 3);
            await scene.SelectAsync(Field(note, "kind"), "Text", 700);
            await scene.TypeAsync(Field(note, "name"), "Delivery within two weeks of approval.");
            await GoToAsync(scene, note.Locator("[data-line-remove]"));
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("line-6", async () =>
        {
            await HoldAsync(scene, scene.Page.Locator("[data-lines-subtotal]").First, 1200);
            await HoldAsync(scene, scene.Page.Locator("[data-lines-estimate]").First, 1200);
            await HoldAsync(scene, scene.Page.Locator("[data-lines-total]").First, 1200);
            var update = scene.Page.Locator("button[name='submit'][value='update']").First;
            await SubmitReloadAsync(scene, update);
            await scene.PauseAsync(800);
            await GoToAsync(scene, Card(scene, "Lines"));
            await HoldAsync(scene, scene.Page.Locator("tfoot").Filter(new() { HasTextString = "Total" }).First, 2500);
        });
    }

    // A click whose page loads again at the same address: the wait is cut out of the video.
    private static async Task SubmitReloadAsync(Scene scene, ILocator button)
    {
        await scene.ClickAsync(button, pauseAfter: 100);
        await scene.OffCameraAsync(async () =>
        {
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.Page.Locator(".message, .alert, .toast, .notification").First.WaitForAsync(new() { Timeout = 15000 });
        }, 200);
        await scene.PauseAsync(500);
    }

    private static async Task ScheduleAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices/Create");
        await PickCustomerQuietlyAsync(scene.Page, "Fab", "Fabrikam Inc");
        await FillLinesQuietlyAsync(scene.Page);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sch-1", async () =>
        {
            var card = Card(scene, "Payment Schedule");
            await scene.PauseAsync(400);
            await GoToAsync(scene, card);
            await scene.PauseAsync(600);
            await HoldAsync(scene, card.Locator(".hint").First, 2200);
            await scene.ClickAsync(card.Locator("label[for='ScheduleModeAmount']"), pauseAfter: 700);
            await scene.ClickAsync(card.Locator("[data-schedule-add]"), pauseAfter: 700);
            await scene.ClickAsync(card.Locator("[data-schedule-add]"), pauseAfter: 900);
        });

        await scene.StepAsync("sch-2", async () =>
        {
            var card = Card(scene, "Payment Schedule");
            var rows = card.Locator("tr[data-schedule-row]");
            var today = DateTime.Today;
            await scene.ClickAsync(rows.Nth(0).Locator("input[type=date]"), pauseAfter: 300);
            await rows.Nth(0).Locator("input[type=date]").FillAsync(today.AddDays(14).ToString("yyyy-MM-dd"));
            await scene.TypeAsync(rows.Nth(0).Locator("[data-schedule-value]"), "1000");
            await scene.ClickAsync(rows.Nth(1).Locator("input[type=date]"), pauseAfter: 300);
            await rows.Nth(1).Locator("input[type=date]").FillAsync(today.AddDays(44).ToString("yyyy-MM-dd"));
            await scene.TypeAsync(rows.Nth(1).Locator("[data-schedule-value]"), "1000");
            await HoldAsync(scene, card.Locator("[data-schedule-allocated]").First, 1500);
            await HoldAsync(scene, card.Locator("[data-schedule-left]").First, 1500);
            await scene.ClickAsync(rows.Nth(1).Locator("[data-schedule-remove]"), pauseAfter: 700);
            await scene.ClickAsync(rows.Nth(0).Locator("[data-schedule-remove]"), pauseAfter: 1200);
        });
    }

    private static async Task PaymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices/Create");
        await PickCustomerQuietlyAsync(scene.Page, "Fab", "Fabrikam Inc");
        await FillLinesQuietlyAsync(scene.Page);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            var card = Card(scene, "Payment");
            await scene.PauseAsync(400);
            await GoToAsync(scene, card);
            await HoldAsync(scene, card.Locator("#Currency"), 1800);
            await HoldAsync(scene, card.Locator("#Currency").Locator("xpath=following-sibling::span[contains(@class,'hint')]"), 1800);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            var card = Card(scene, "Payment");
            await HoldAsync(scene, card.Locator("#IssueDate"), 1800);
            await HoldAsync(scene, card.Locator("#PaymentTermId"), 2500);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            var card = Card(scene, "Payment");
            await HoldAsync(scene, card.Locator(".form-check").Filter(new() { HasTextString = "Prices include tax" }).First, 2500);
            await HoldAsync(scene, card.Locator(".form-check").Filter(new() { HasTextString = "Let the customer pay part" }).First, 2500);
        });

        await scene.StepAsync("pay-4", async () =>
        {
            var card = Card(scene, "Payment");
            await HoldAsync(scene, card.Locator(".form-check").Filter(new() { HasTextString = "saved card" }).First, 1800);
            await HoldAsync(scene, card.Locator(".form-check").Filter(new() { HasTextString = "No late fees" }).First, 1800);
            await scene.TypeAsync(card.Locator("#PurchaseOrderNumber"), "PO-7731");
            await scene.TypeAsync(card.Locator("#Reference"), "Fit-out phase 1");
            await scene.PauseAsync(1200);
        });
    }

    private static async Task TextAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        await scene.OpenAsync("/Admin/invoices/Create");
        await PickCustomerQuietlyAsync(scene.Page, "Fab", "Fabrikam Inc");
        await FillLinesQuietlyAsync(scene.Page);
        await scene.StartCaptureAsync();

        await scene.StepAsync("text-1", async () =>
        {
            var card = Card(scene, "Printed Text");
            await scene.PauseAsync(400);
            await GoToAsync(scene, card);
            await scene.TypeAsync(card.Locator("#Notes"), "Thank you for your business.");
            await HoldAsync(scene, card.Locator("#Terms").Locator("xpath=following::*[contains(@class,'hint')][1]"), 1800);
            await HoldAsync(scene, card.Locator("#Footer").Locator("xpath=following::*[contains(@class,'hint')][1]"), 1800);
            await scene.TypeAsync(card.Locator("#InternalNote"), "Quoted by Priya Patel by phone.");
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("text-2", async () =>
        {
            var bar = scene.Page.Locator("button[name='submit'][value='save']").First;
            await HoldAsync(scene, bar, 1200);
            await HoldAsync(scene, scene.Page.Locator("button[name='submit'][value='update']").First, 1200);
            await HoldAsync(scene, scene.Page.Locator("button[name='submit'][value='issue']").First, 1200);
            await SubmitAsync(scene, bar);
            await scene.PauseAsync(1500);
        });
    }

    private static async Task IssueAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);

        // The draft made in the last clip: the newest draft invoice of Fabrikam Inc.
        await scene.OpenAsync("/Admin/invoices");
        var draftLink = scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Fabrikam" }).Locator("a").Filter(new() { HasTextString = "Draft invoice" }).First;
        await draftLink.ClickAsync();
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("iss-1", async () =>
        {
            await scene.PauseAsync(800);
            var draftCard = scene.Page.Locator(".card").Filter(new() { HasTextString = "Delete Draft" }).Last;
            await HoldAsync(scene, draftCard, 2200);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*Issue\\s*$") }).First, pauseAfter: 900);
            await scene.HighlightAsync(Modal(scene).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("iss-2", async () =>
        {
            await scene.ClearHighlightsAsync();
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Issue\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.Locator("text=was issued").First.WaitForAsync();
            }, 200);
            await scene.PauseAsync(800);
            foreach (var label in new[] { "Issued", "Due", "Total", "Paid", "Still due" })
            {
                var cell = scene.Page.Locator("dt, th, .text-muted, label").Filter(new() { HasTextRegex = new Regex("^\\s*" + label + "\\s*$") }).First;
                if (await cell.CountAsync() > 0)
                {
                    await HoldAsync(scene, cell, 1100);
                }
            }
        });

        await scene.StepAsync("iss-3", async () =>
        {
            var history = scene.Page.Locator(".card").Filter(new() { HasTextString = "History" }).Last;
            await GoToAsync(scene, history);
            await HoldAsync(scene, history, 2000);
            await SubmitAsync(scene, scene.Page.Locator("a").Filter(new() { HasTextString = "Open the transaction" }).First);
            await scene.PauseAsync(2000);
            await scene.Page.GoBackAsync();
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle), 200);
            await scene.PauseAsync(800);
        });

        await scene.StepAsync("iss-4", async () =>
        {
            await scene.NavigateAsync("/Admin/invoices");
            await scene.PauseAsync(900);
            var fitOut = scene.Page.Locator("main .list-group-item").Filter(new() { HasTextString = "Adventure Works" }).Locator("a").Filter(new() { HasTextString = "Draft invoice" }).First;
            await SubmitAsync(scene, fitOut);
            await scene.ClickAsync(scene.Page.Locator("button, a").Filter(new() { HasTextRegex = new Regex("^\\s*Issue\\s*$") }).First, pauseAfter: 900);
            await scene.OffCameraAsync(async () =>
            {
                await Modal(scene).Locator("button").Filter(new() { HasTextRegex = new Regex("^\\s*Issue\\s*$") }).First.ClickAsync();
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await scene.Page.Locator("text=was issued").First.WaitForAsync();
            }, 200);
            var schedule = scene.Page.Locator(".card").Filter(new() { HasTextString = "Payment schedule" }).Last;
            await GoToAsync(scene, schedule);
            await HoldAsync(scene, schedule, 3000);
        });
    }
}
