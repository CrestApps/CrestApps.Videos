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

    private static async Task PriceAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("price-1", async () =>
        {
            await EditCourseAsync(scene, "Data Privacy Essentials");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(1500);
            await Field(scene, "ProductPart_Price").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Field(scene, "ProductPart_Price"), 2400);
        });

        await scene.StepAsync("price-2", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("#ProductPart_Price"), "49");
            await ShowAsync(scene, Field(scene, "ProductPart_Currency"), 1200);
            await SetAsync(scene, scene.Page.Locator("#ProductPart_Sku"), "PRIV-101");
            await ShowAsync(scene, Field(scene, "ProductPart_Sku"), 900);
        });

        await scene.StepAsync("price-3", async () =>
        {
            await ShowEachAsync(scene, 900,
                Field(scene, "ProductPart_CompareAtPrice"),
                Field(scene, "ProductPart_SalePrice"),
                Field(scene, "ProductPart_SaleStarts"),
                Field(scene, "ProductPart_SaleEnds"),
                Heading(scene, "Quantities and volume pricing"),
                Field(scene, "ProductPart_PriceTiers_0__MinQuantity"),
                Field(scene, "ProductPart_RoleDiscounts_0__Role"));
            await Field(scene, "ProductPart_Price").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(700);
            await scene.OffCameraAsync(async () => await PublishAsync(scene));
        });
    }

    private static async Task GrantsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("grant-1", async () =>
        {
            await EditCourseAsync(scene, "Data Privacy Essentials");
            await Card(scene, "What buying it grants").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(500);
            await ShowAsync(scene, Hint(scene, "With no row ticked"), 2600);
        });

        await scene.StepAsync("grant-2", async () =>
        {
            await scene.ClickAsync(GrantInclude(scene), pauseAfter: 800);
            var kind = scene.Page.Locator("select[name='LearningProductPart.Grants[0].Kind']");
            await OpenListAsync(kind, 3);
            await ShowAsync(scene, kind, 2200);
            await CloseListAsync(kind);
            await scene.ClickAsync(scene.Page.Locator("button[data-id='LearningProductPart_Grants_0_TargetId']"), pauseAfter: 700);
            await scene.TypeAsync(scene.Page.Locator(".dropdown-menu.show .bs-searchbox input").First, "Work", delay: 90);
            await scene.PauseAsync(1400);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.PauseAsync(400);
        });

        await scene.StepAsync("grant-3", async () =>
        {
            await SetAsync(scene, scene.Page.Locator("input[name='LearningProductPart.Grants[0].AccessDays']"), "365");
            await ShowAsync(scene, Card(scene, "What buying it grants"), 1800);
        });

        await scene.StepAsync("grant-4", async () =>
        {
            await ShowAsync(scene, GrantInclude(scene).Locator("xpath=ancestor::tr"), 1800);
            await ShowAsync(scene, Hint(scene, "With no row ticked"), 1600);
        });

        await scene.StepAsync("grant-5", async () =>
        {
            await TickAsync(scene, "LearningProductPart_EnrollsWithoutKeyOrApproval");
            await ShowAsync(scene, Field(scene, "LearningProductPart_EnrollsWithoutKeyOrApproval"), 1800);
            await PublishAsync(scene);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("grant-6", async () =>
        {
            await GoToAsync(scene, "Content Items", "Content");
            await scene.NavigateAsync("/Admin/Contents/ContentItems?contentTypeId=LearningPath");
            await scene.PauseAsync(900);
            await scene.ClickAndWaitForNavigationAsync(ListRow(scene, "Warehouse Onboarding").Locator("a").Filter(new() { HasTextRegex = Exact("Edit") }).First);
            await Card(scene, "What buying it grants").ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, Hint(scene, "With no row ticked"), 2200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible, button:visible").Filter(new() { HasTextRegex = Exact("Cancel") }).First);
        });
    }

    private static async Task BuyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await SignInAsAsync(scene, "");
        await scene.Page.GotoAsync(BaseUrl + DataPrivacy);
        await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await scene.StartCaptureAsync();

        await scene.StepAsync("buy-1", async () =>
        {
            await scene.PauseAsync(800);
            await ShowManyAsync(scene, 2200, scene.Page.GetByText("$49").First, AddToCart(scene));
            await scene.ClickAsync(AddToCart(scene), pauseAfter: 900);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await ShowAsync(scene, scene.Page.GetByText("Sign in to buy").First, 2400);
        });

        await scene.StepAsync("buy-2", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await SignInAsAsync(scene, "jamie.chen");
                await scene.Page.GotoAsync(BaseUrl + DataPrivacy);
                await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            });
            await scene.ClickAsync(AddToCart(scene), pauseAfter: 900);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible, button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*View cart\s*$", RegexOptions.IgnoreCase) }).First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*Checkout") }).First);
            await scene.PauseAsync(1000);
            await scene.Page.GetByLabel("Full name").FillAsync("Jamie Chen");
            await scene.Page.GetByLabel("Email").FillAsync("jamie.chen@example.com");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("form button[type=submit]:visible").Last);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.Locator("label:visible").Filter(new() { HasTextString = "Bank transfer" }).First, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button:visible").Filter(new() { HasTextRegex = new Regex("Pay Now|Place") }).First);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("buy-3", async () =>
        {
            await scene.OffCameraAsync(async () => await MarkPaidAsync(browser));
            await scene.Page.GotoAsync(BaseUrl + DataPrivacy);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var account = scene.Page.Locator("a.dropdown-toggle:visible, button.dropdown-toggle:visible").Filter(new() { HasTextString = "jamie.chen" }).First;
            await scene.ClickAsync(account, pauseAfter: 900);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".dropdown-menu.show a:visible").Filter(new() { HasTextRegex = new Regex("My (Courses|Learning)", RegexOptions.IgnoreCase) }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.GetByText("PRIV-101").First, 1600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = new Regex(@"^\s*(Start|Continue)\s*$") }).First);
            await scene.PauseAsync(1200);
        });

        await scene.StepAsync("buy-4", async () =>
        {
            await scene.Page.GotoAsync(BaseUrl + "/courses/forklift-operation");
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(900);
            await ShowManyAsync(scene, 1600, scene.Page.GetByText("$149").First, AddToCart(scene));
            await scene.ClickAsync(AddToCart(scene), pauseAfter: 1200);
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await scene.PauseAsync(3000);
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

    private static async Task OrderAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("order-1", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1000);
            await ShowManyAsync(scene, 2600, scene.Page.GetByText("Data Privacy Essentials").First, scene.Page.GetByText("Total paid").First);
        });

        await scene.StepAsync("order-2", async () =>
        {
            await GoToAsync(scene, "Enrollments", "Learning");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Open") }).First);
            await scene.PauseAsync(800);
            await ShowAsync(scene, Heading(scene, "Access grants"), 600);
            await ShowAsync(scene, scene.Page.GetByText("Learning.Commerce").First.Locator("xpath=.."), 3200);
        });

        await scene.StepAsync("order-3", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Card(scene, "Notes"), 3200);
        });
    }

    private static async Task RefundAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin/Recipes");
        await OpenDashboardAsync(scene);
        await scene.StartCaptureAsync();

        scene.Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

        await scene.StepAsync("refund-1", async () =>
        {
            await GoToAsync(scene, "Orders", "Commerce");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("View") }).First);
            await scene.PauseAsync(800);
            var cancel = scene.Page.Locator("form[action$='/cancel']");
            await cancel.ScrollIntoViewIfNeededAsync();
            await scene.PauseAsync(600);
            await ShowAsync(scene, cancel, 1400);
            await SetAsync(scene, cancel.Locator("#cancel-note"), "Bought by mistake");
            await ShowAsync(scene, cancel.Locator("#cancel-refund").Locator("xpath=.."), 1600);
            await TickAsync(scene, "cancel-refund", false);
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(cancel.Locator("button[type=submit]"));
            await scene.PauseAsync(1500);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("refund-2", async () =>
        {
            await GoToAsync(scene, "Enrollments", "Learning");
            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a:visible").Filter(new() { HasTextRegex = Exact("Open") }).First);
            await scene.PauseAsync(1000);
            await ShowAsync(scene, Heading(scene, "Access grants"), 1800);
            await scene.PauseAsync(2000);
        });

        await scene.StepAsync("refund-3", async () =>
        {
            await ShowAsync(scene, Heading(scene, "History"), 2400);
            await scene.PauseAsync(1500);
        });
    }
}
