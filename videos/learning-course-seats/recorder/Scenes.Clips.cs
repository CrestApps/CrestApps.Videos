using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private const string DataPrivacy = "/courses/data-privacy-essentials";

    // Draws the options of a closed native list (a headless browser draws none): shows it as a list, then back.
    private static async Task OpenListAsync(ILocator select, int size)
        => await select.EvaluateAsync("(e, n) => { e.size = n; }", size);

    private static Task CloseListAsync(ILocator select) => select.EvaluateAsync("e => { e.removeAttribute('size'); }");

    private static ILocator Card(Scene scene, string title)
        => scene.Page.Locator("div.card").Filter(new() { Has = scene.Page.Locator(".card-header").Filter(new() { HasTextRegex = Exact(title) }) }).First;

    private static ILocator Hint(Scene scene, string text) => scene.Page.GetByText(text, new() { Exact = false }).First;

    private static ILocator GrantInclude(Scene scene) => scene.Page.Locator("input[type=checkbox][name='LearningProductPart.Grants[0].Include']");

    private static async Task DumpAsync(Scene scene, string label)
    {
        var text = await scene.Page.Locator("body").InnerTextAsync();
        var flat = Regex.Replace(text, @"\s+", " ");
        Console.WriteLine($"DUMP {label} {scene.Page.Url}: {flat[..Math.Min(1200, flat.Length)]}");
    }

    private static ILocator AddToCart(Scene scene)
        => scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = new Regex("Add to Cart") }).First;

    // Off camera: signs out and signs in again as another person (or stays signed out when the user is empty).
    private static async Task SignInAsAsync(Scene scene, string user)
    {
        await scene.Context.ClearCookiesAsync();

        if (string.IsNullOrEmpty(user))
        {
            return;
        }

        await scene.Page.GotoAsync(BaseUrl + "/Login");
        await scene.Page.Locator("#LoginForm_UserName").FillAsync(user);
        await scene.Page.Locator("#LoginForm_Password").FillAsync(Password);
        await scene.Page.Locator("#LoginForm_Password").PressAsync("Enter");
        await scene.Page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    // Courses list, then the Edit link of a course.
    private static async Task EditCourseAsync(Scene scene, string title)
    {
        await GoToAsync(scene, "Courses", "Learning");
        await scene.ClickAndWaitForNavigationAsync(ListRow(scene, title).Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
        await scene.PauseAsync(500);
    }

    private static async Task PublishAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[name='submit.Publish']").First);
        await scene.PauseAsync(900);
    }


    private const string Safety = "/courses/workplace-safety-basics";

    private static async Task SellAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("sell-1", async () =>
        {
            await EditCourseAsync(scene, "Workplace Safety Basics");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
            await Field(scene, "ProductPart_Price").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await SetAsync(scene, scene.Page.Locator("#ProductPart_Price"), "200");
            await ShowAsync(scene, Field(scene, "ProductPart_Price"), 1400);
        });

        await scene.StepAsync("sell-2", async () =>
        {
            await Card(scene, "What buying it grants").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await scene.ClickAsync(GrantInclude(scene), pauseAfter: 800);
            var kind = scene.Page.Locator("select[name='LearningProductPart.Grants[0].Kind']");
            await OpenListAsync(kind, 3);
            await ShowAsync(scene, kind, 1800);
            await kind.SelectOptionAsync(new SelectOptionValue { Label = "Seats for an account" });
            await CloseListAsync(kind);
            await scene.PauseAsync(800);
            await ShowAsync(scene, GrantInclude(scene).Locator("xpath=ancestor::tr"), 1800);
        });

        await scene.StepAsync("sell-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("input[name='LearningProductPart.Grants[0].Seats']"), "5");
            await SetAsync(scene, scene.Page.Locator("input[name='LearningProductPart.Grants[0].AccessDays']"), "365");
            await ShowAsync(scene, Hint(scene, "Seats go to the buyer"), 2400);
        });

        await scene.StepAsync("sell-4", async () =>
        {
            await PublishAsync(scene);
            await scene.PauseAsync(800);
            await EditCourseAsync(scene, "Workplace Safety Basics");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await Card(scene, "What buying it grants").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(800);
            await ShowAsync(scene, Card(scene, "What buying it grants"), 2600);
        });
    }

    private static ILocator ViewCart(Scene scene)
        => scene.Page.Locator("a:visible, button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*View cart\s*$", RegexOptions.IgnoreCase) }).First;

    // Checks out the cart with the bank transfer method (the only one of a store without a payment provider).
    private static async Task CheckoutAsync(Scene scene, string name, string email)
    {
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Checkout") }).First);
        await scene.PauseAsync(1000);
        await scene.Page.GetByLabel("Full name").FillAsync(name);
        await scene.Page.GetByLabel("Email").FillAsync(email);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]:visible").Last);
        await scene.PauseAsync(1000);
        await scene.ClickAsync(scene.Page.Locator("label:visible").Filter(new() { HasTextString = "Bank transfer" }).First, pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = new Regex("Pay Now|Place") }).First);
        await scene.PauseAsync(1500);
    }

    private static async Task BuyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await SignInAsAsync(scene, "jamie.chen");
        await scene.Page.GotoAsync(BaseUrl + Safety);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("buy-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2200, scene.Page.GetByText("$200").First, AddToCart(scene));
            await scene.ClickAsync(AddToCart(scene), pauseAfter: 900);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(2600);
        });

        await scene.StepAsync("buy-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "nora.blake");
                await scene.Page.GotoAsync(BaseUrl + Safety);
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await scene.ClickAsync(AddToCart(scene), pauseAfter: 900);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.ClickAndWaitForNavigationAsync(ViewCart(scene));
            await scene.PauseAsync(1200);
            var quantity = scene.Page.Locator("input[name='quantity']");
            await SetAsync(scene, quantity, "2");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Update") }).First);
            await scene.PauseAsync(1200);
            await CheckoutAsync(scene, "Nora Blake", "nora.blake@example.com");
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("buy-3", async () =>
        {
            await scene.OffCameraAsync(async () => await MarkPaidAsync(browser));
            await scene.Page.GotoAsync(BaseUrl + "/account/learning-seats");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("Workplace Safety Basics").First, 2400);
        });
    }

    private static ILocator SeatCard(Scene scene, string course)
        => scene.Page.Locator("div.card, .card").Filter(new() { HasTextString = course }).Filter(new() { Has = scene.Page.Locator("select") }).First;

    // Opens the account menu of the signed-in person and clicks an entry.
    private static async Task AccountMenuAsync(Scene scene, string user, string item)
    {
        var account = scene.Page.Locator("a.dropdown-toggle:visible, button.dropdown-toggle:visible").Filter(new() { HasTextString = user }).First;
        await scene.ClickAsync(account, pauseAfter: 900);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a:visible").Filter(new() { HasTextRegex = Exact(item) }).First);
        await scene.PauseAsync(900);
    }

    private static async Task GiveAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await SignInAsAsync(scene, "nora.blake");
        await scene.Page.GotoAsync(BaseUrl + "/");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("give-1", async () =>
        {
            await scene.PauseAsync(600);
            await AccountMenuAsync(scene, "nora.blake", "Account");
            var link = scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Course seats") }).First;
            await ShowAsync(scene, link, 1600);
            await scene.ClickAndWaitForNavigationAsync(link);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("give-2", async () =>
        {
            await ShowAsync(scene, scene.Page.GetByText("10 of 10 seats left").First.Locator("xpath=.."), 2600);
        });

        await scene.StepAsync("give-3", async () =>
        {
            var select = SeatCard(scene, "Workplace Safety Basics").Locator("select").First;
            await select.ScrollIntoViewIfNeededAsync();
            await OpenListAsync(select, 3);
            await ShowAsync(scene, select, 1600);
            await select.SelectOptionAsync(new SelectOptionValue { Label = "sofia.reyes" });
            await CloseListAsync(select);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Give a Seat") }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("give-4", async () =>
        {
            await scene.PauseAsync(1500);
            await ShowManyAsync(scene, 2600, SeatRow(scene, "sofia.reyes"), scene.Page.GetByText("9 of 10 seats left").First);
        });

        await scene.StepAsync("give-5", async () =>
        {
            var select = SeatCard(scene, "Workplace Safety Basics").Locator("select").First;
            await select.ScrollIntoViewIfNeededAsync();
            await OpenListAsync(select, 3);
            await ShowAsync(scene, select, 2400);
            await CloseListAsync(select);
            await scene.PauseAsync(500);
        });

        await scene.StepAsync("give-6", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "sofia.reyes");
                await scene.Page.GotoAsync(BaseUrl + "/");
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.Locator("a[aria-label='Notifications']:visible").First, pauseAfter: 900);
            await ShowAsync(scene, scene.Page.Locator(".notification-navbar:visible").First, 3000);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
            await AccountMenuAsync(scene, "sofia.reyes", "My Courses");
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Workplace Safety Basics").Filter(new() { Visible = true }).First, 2000);
        });
    }

    private static ILocator SeatRow(Scene scene, string text)
        => scene.Page.Locator("div.list-group-item").Filter(new() { HasTextString = text, Visible = true }).First;

    private static async Task InviteAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await SignInAsAsync(scene, "nora.blake");
        await scene.Page.GotoAsync(BaseUrl + "/account/learning-seats");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        scene.Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();
        await scene.StartCaptureAsync();

        await scene.StepAsync("inv-1", async () =>
        {
            await scene.PauseAsync(600);
            var email = scene.Page.Locator("input[type=email]:visible, input[name*='mail' i]:visible").First;
            await email.ScrollIntoViewIfNeededAsync();
            await SetAsync(scene, email, "lena.ortiz@example.com");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = Exact("Invite") }).First);
            await scene.PauseAsync(2200);
        });

        await scene.StepAsync("inv-2", async () =>
        {
            await scene.PauseAsync(1200);
            await ShowManyAsync(scene, 3200, SeatRow(scene, "lena.ortiz@example.com"), scene.Page.GetByText("8 of 10 seats left").First, Hint(scene, "They join your account"));
        });

        await scene.StepAsync("inv-3", async () =>
        {
            await scene.ClickAndWaitForNavigationAsync(SeatRow(scene, "lena.ortiz@example.com").Locator("button:visible").Filter(new() { HasTextRegex = Exact("Take Back") }).First);
            await scene.PauseAsync(2000);
            await ShowAsync(scene, scene.Page.GetByText("9 of 10 seats left").First, 2200);
        });
    }

    // A second browser session of a person, off camera.
    private static async Task<IPage> UserPageAsync(IBrowser browser, string user)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = new ViewportSize { Width = Scene.Width, Height = Scene.Height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);
        page.Dialog += async (_, dialog) => await dialog.AcceptAsync();
        await page.GotoAsync(BaseUrl + "/Login");
        await page.Locator("#LoginForm_UserName").FillAsync(user);
        await page.Locator("#LoginForm_Password").FillAsync(Password);
        await page.Locator("#LoginForm_Password").PressAsync("Enter");
        await page.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return page;
    }

    // Off camera: Nora buys one more unit and gives a seat to Daniel; the administrator then cancels that order.
    private static async Task SecondPoolAsync(IBrowser browser)
    {
        var nora = await UserPageAsync(browser, "nora.blake");
        await nora.GotoAsync(BaseUrl + Safety);
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await nora.Locator("button:visible").Filter(new() { HasTextRegex = new Regex("Add to Cart") }).First.ClickAsync();
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(1500);
        await nora.GotoAsync(BaseUrl + "/cart");
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await nora.Locator("button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Checkout") }).First.ClickAsync();
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await nora.GetByLabel("Full name").FillAsync("Nora Blake");
        await nora.GetByLabel("Email").FillAsync("nora.blake@example.com");
        await nora.Locator("form button[type=submit]:visible").Last.ClickAsync();
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await nora.Locator("label:visible").Filter(new() { HasTextString = "Bank transfer" }).First.ClickAsync();
        await nora.Locator("button:visible").Filter(new() { HasTextRegex = new Regex("Pay Now|Place") }).First.ClickAsync();
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(1500);
        await MarkPaidAsync(browser);
        await nora.GotoAsync(BaseUrl + "/account/learning-seats");
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var card = nora.Locator(".card").Filter(new() { HasTextString = "Workplace Safety Basics" }).Filter(new() { Has = nora.Locator("select") }).First;
        await card.Locator("select").SelectOptionAsync(new SelectOptionValue { Label = "daniel.okafor" });
        await card.Locator("button").Filter(new() { HasTextRegex = Exact("Give a Seat") }).ClickAsync();
        await nora.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(1500);
        await nora.Context.CloseAsync();

        var admin = await Seed.NewPageAsync(browser);
        admin.Dialog += async (_, dialog) => await dialog.AcceptAsync();
        await admin.GotoAsync(BaseUrl + "/Admin/orders");
        await admin.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await admin.Locator("a:visible").Filter(new() { HasTextRegex = Exact("View") }).First.ClickAsync();
        await admin.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await admin.Locator("#cancel-note").FillAsync("Bought by mistake");
        var refund = admin.Locator("#cancel-refund");
        if (await refund.CountAsync() > 0 && await refund.IsCheckedAsync())
        {
            await refund.UncheckAsync();
        }

        await admin.Locator("form[action$='/cancel'] button[type=submit]").ClickAsync();
        await admin.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(2500);
        await admin.Context.CloseAsync();
    }

    private static async Task AfterAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await SecondPoolAsync(browser);
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await SignInAsAsync(scene, "nora.blake");
        await scene.Page.GotoAsync(BaseUrl + "/account/learning-seats");
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("after-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowAsync(scene, scene.Page.GetByText("Refunded").First.Locator("xpath=ancestor::*[contains(@class,'card')][1]"), 3600);
        });

        await scene.StepAsync("after-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "admin");
                await scene.Page.GotoAsync(BaseUrl + "/Admin");
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await GoToAsync(scene, "Workflows", "Design");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Create Workflow") }).First);
            await scene.PauseAsync(900);
            await SetAsync(scene, scene.Page.Locator("input[name$='Name'], #WorkflowType_Name, input[type=text]:visible").First, "Seat follow-up");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button[type=submit]:visible").Filter(new() { HasTextString = "Create and open the designer" }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button:visible, a:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Learning\s*19\s*$") }).First, pauseAfter: 1000);
            Task<ILocator> Thumb(string title) => Task.FromResult(scene.Page.Locator(".wfd-toolbox-thumb").Filter(new() { HasTextString = title }).First);
            await ShowEachAsync(scene, 1000, await Thumb("Course Seats Purchased"), await Thumb("Course Seat Given"), await Thumb("Licence Pool Running Low"));
            await scene.DragAsync(await Thumb("Course Seat Given"), 640, 280);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("after-3", async () =>
        {
            Task<ILocator> Thumb(string title) => Task.FromResult(scene.Page.Locator(".wfd-toolbox-thumb").Filter(new() { HasTextString = title }).First);
            await scene.DragAsync(await Thumb("Give Course Seat"), 640, 430);
            await scene.PauseAsync(1500);
            await scene.MoveToAsync(800, 700);
            await scene.Page.Mouse.WheelAsync(0, 150);
            await scene.PauseAsync(700);
            var pool = scene.Page.GetByText("Licence pool id").Filter(new() { Visible = true }).First;
            await ShowAsync(scene, pool, 1600);
            await scene.Page.Mouse.WheelAsync(0, 250);
            await scene.PauseAsync(800);
            var user = scene.Page.GetByText("User id").Filter(new() { Visible = true }).First;
            await ShowAsync(scene, user, 1800);
        });

        await scene.StepAsync("after-4", async () =>
        {
            await GoToAsync(scene, "Report Builder", "Reports");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible, button:visible").Filter(new() { HasTextRegex = Exact("New Report") }).First);
            await scene.PauseAsync(1500);
            await scene.ClickAsync(scene.Page.Locator("button:visible, a:visible").Filter(new() { HasTextRegex = Exact("Add data set") }).First, pauseAfter: 1500);
            await scene.ClickAsync(scene.Page.Locator("button:visible, a:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Learning commerce\s*2\s*$") }).First, pauseAfter: 1200);
            ILocator DataSet(string name) => scene.Page.GetByText(Exact(name)).Filter(new() { Visible = true }).First.Locator("xpath=ancestor::*[.//button[normalize-space()='Add']][1]");
            await ShowEachAsync(scene, 1800, DataSet("Licence pools"), DataSet("Seat holders"));
            await scene.ClickAsync(DataSet("Seat holders").Locator("button").Filter(new() { HasTextRegex = Exact("Add") }).First, pauseAfter: 1500);
            await ShowAsync(scene, scene.Page.GetByText("Given by").Filter(new() { Visible = true }).First, 2600);
            await scene.PauseAsync(1500);
        });
    }

    // Off camera: an administrator marks the outstanding bank transfer as paid (the transaction of the only order).
    private static async Task MarkPaidAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);
        await page.GotoAsync(BaseUrl + "/Admin/transactions");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("a[href*='/Admin/transactions/Detail/']").First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        page.Dialog += async (_, dialog) => await dialog.AcceptAsync();
        await page.Locator("form[action$='/MarkPaid'] button[type=submit]").ClickAsync();
        await page.Locator(".modal.show button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Mark as Paid\s*$") }).First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(3000);
        await page.Context.CloseAsync();
    }

}
