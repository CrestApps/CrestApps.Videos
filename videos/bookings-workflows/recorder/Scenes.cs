using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the video, one method per "clip" of storyboard.json: the booking events in the workflow designer, a
/// workflow for paid bookings, and one booking that runs it. 04-payment and 05-run use the workflow 03-events creates.
/// </summary>
public static partial class Scenes
{
    private const string WorkflowName = "Paid bookings";

    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-events", EventsAsync),
        ("04-payment", PaymentAsync),
        ("05-buy", BuyAsync),
        ("05-run", RunAsync),
    ];

    private static string JamieStatePath => Path.Combine(Root, "state-jamie.json");

    // Signs the customer in once and keeps the sign-in (not recorded).
    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync();
        var login = await context.NewPageAsync();
        await login.GotoAsync(BaseUrl + "/Login");
        await login.Locator("#LoginForm_UserName").FillAsync("jamie");
        await login.Locator("#LoginForm_Password").FillAsync(Password);
        await login.Locator("#LoginForm_Password").PressAsync("Enter");
        await login.WaitForURLAsync(url => !url.Contains("/Login", StringComparison.OrdinalIgnoreCase));
        await context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = JamieStatePath });
        await context.CloseAsync();
        Console.WriteLine("Signed in the customer");
    }

    private static ILocator NavButton(Scene scene, string text)
        => scene.Page.Locator("#left-nav button").Filter(new() { HasTextString = text }).First;

    private static async Task ScrollToAsync(ILocator target, string block = "start")
        => await target.EvaluateAsync("(e, block) => e.scrollIntoView({ block, behavior: 'smooth' })", block);

    // The "Commerce" group of the activities on the left of the designer (the admin menu has a button of the same name before it).
    private static ILocator CommerceGroup(Scene scene) => scene.Page.Locator("button[data-cy='toolbox-category-Commerce']");

    private static ILocator EventCard(Scene scene, string title)
        => scene.Page.GetByRole(AriaRole.Listitem).Filter(new() { Has = scene.Page.GetByRole(AriaRole.Heading, new() { Name = title, Exact = true }) }).First;

    private static ILocator WorkflowRow(Scene scene)
        => scene.Page.Locator("a[href*='/Types/Edit/']").Filter(new() { HasTextString = WorkflowName }).First.Locator("xpath=ancestor::li[1]");

    private static async Task WaitForDesignerAsync(Scene scene)
    {
        await scene.Page.GetByPlaceholder("Search activities").First.WaitForAsync();
        await scene.PauseAsync(900);
    }

    private static async Task EventsAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin");
        await scene.StartCaptureAsync();

        await scene.StepAsync("evt-1", async () =>
        {
            await scene.ClickAsync(NavButton(scene, "Design"), pauseAfter: 500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#left-nav a[href$='/Admin/Workflows/Types']").First);
            await scene.PauseAsync(600);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a.btn").Filter(new() { HasTextString = "Create Workflow" }).First);
            await scene.TypeAsync(Fld(scene, "Name"), WorkflowName, delay: 80);
            await scene.PauseAsync(500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("button.save").First);
            await WaitForDesignerAsync(scene);
            await scene.PauseAsync(1500);
        });

        await scene.StepAsync("evt-2", async () =>
        {
            await scene.ClickAsync(CommerceGroup(scene), pauseAfter: 1200);
            await ShowAsync(scene, EventCard(scene, "Booking Canceled"), "A booking event", 2000);
        });

        await scene.StepAsync("evt-3", async () =>
        {
            await ShowAsync(scene, EventCard(scene, "Booking Created"), "Booking Created", 3200);
            await ShowAsync(scene, EventCard(scene, "Booking Confirmed"), "Booking Confirmed", 3200);
        });

        await scene.StepAsync("evt-3b", async () =>
        {
            await ScrollToAsync(EventCard(scene, "Booking Rescheduled"), "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, EventCard(scene, "Booking Rescheduled"), "Booking Rescheduled", 3000);
            await ShowAsync(scene, EventCard(scene, "Booking Canceled"), "Booking Canceled", 2600);
        });

        await scene.StepAsync("evt-4", async () =>
        {
            await ShowAsync(scene, EventCard(scene, "Booking Expired"), "Booking Expired", 3400);
            await ShowAsync(scene, EventCard(scene, "Booking Completed"), "Booking Completed", 3000);
            await ShowAsync(scene, EventCard(scene, "Booking No-Show"), "Booking No-Show", 3000);
        });

        await scene.HoldAsync(2);
    }

    private static async Task PaymentAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/Workflows/Types");
        await scene.Page.RunAndWaitForNavigationAsync(() => WorkflowRow(scene).Locator("a[href*='/Types/Edit/']").First.ClickAsync());
        await WaitForDesignerAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("pay-1", async () =>
        {
            await scene.ClickAsync(CommerceGroup(scene), pauseAfter: 1000);
            var card = EventCard(scene, "Booking Payment Received");
            await ScrollToAsync(card, "center");
            await scene.PauseAsync(900);
            await ShowAsync(scene, card, "Booking Payment Received", 2200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add Booking Payment Received" }).First, pauseAfter: 1500);
        });

        await scene.StepAsync("pay-2", async () =>
        {
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { NameRegex = new System.Text.RegularExpressions.Regex("^Outcome Done") }).First, pauseAfter: 1000);
            await scene.TypeAsync(scene.Page.GetByRole(AriaRole.Combobox, new() { Name = "Search activities" }).Last, "email", delay: 90);
            await scene.PauseAsync(700);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Option).Filter(new() { HasTextString = "Email Task" }).First, pauseAfter: 1800);
        });

        await scene.StepAsync("pay-3", async () =>
        {
            await scene.OffCameraAsync(async () =>
            {
                await Fld(scene, "EmailTask.RecipientsExpression").WaitForAsync();
                await scene.Page.EvaluateAsync("() => { for (const id of ['EmailTask_TextBody', 'EmailTask_HtmlBody']) { const e = document.getElementById(id); if (e) { e.value = '{{ Input.Title }} was paid by {{ Input.CustomerName }}: {{ Input.Amount }} {{ Input.Currency }}.'; e.dispatchEvent(new Event('input', { bubbles: true })); e.dispatchEvent(new Event('change', { bubbles: true })); } } }");
            });
            await scene.TypeAsync(Fld(scene, "EmailTask.RecipientsExpression"), "team@example.com", delay: 60);
            await scene.TypeAsync(Fld(scene, "EmailTask.SubjectExpression"), "Booking paid", delay: 70);
            await ShowAsync(scene, Fld(scene, "EmailTask.RecipientsExpression"), "Who gets it", 1800);
            await scene.ClickAsync(scene.Page.Locator("button[type=submit]").Filter(new() { HasTextString = "Apply" }).Last, pauseAfter: 1500);
        });

        await scene.StepAsync("pay-4", async () =>
        {
            await scene.ClickAsync(scene.Page.Locator("#wfd-panel-v-1-tab-workflow"), pauseAfter: 1200);
            await ShowAsync(scene, scene.Page.Locator("label[for=IsEnabled]").First, "Enabled", 2200);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Publish", Exact = true }).First, pauseAfter: 600);
            await scene.OffCameraAsync(async () => await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task BuyAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewGuestSceneAsync(browser, directory, durations, JamieStatePath);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/tours/alpine-lakes-tour");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-1", async () =>
        {
            var date = scene.Page.Locator("select[name='details[booking.date]']");
            await ShowAsync(scene, date, "Choose a departure", 1500);
            await scene.ClickAsync(date, pauseAfter: 300);
            await date.SelectOptionAsync(new SelectOptionValue { Index = 1 });
            await scene.PauseAsync(800);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).First, pauseAfter: 2500);
            await scene.NavigateAsync("/cart");
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a,button").Filter(new() { HasTextString = "Checkout" }).First);

            var travelers = scene.Page.Locator("input[name$='FullName.Text']");

            for (var t = 0; t < await travelers.CountAsync(); t++)
            {
                await travelers.Nth(t).FillAsync(t == 0 ? "Jamie Chen" : "Sam Chen");
            }

            var name = scene.Page.Locator("#Contact_Name");

            if (await name.CountAsync() > 0 && await name.InputValueAsync() == string.Empty)
            {
                await name.FillAsync("Jamie Chen");
            }

            var email = scene.Page.Locator("#Contact_Email");

            if (await email.CountAsync() > 0 && await email.InputValueAsync() == string.Empty)
            {
                await email.FillAsync("customer@example.com");
            }

            await scene.PauseAsync(800);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).First);
            await scene.ClickAsync(scene.Page.GetByText("Bank transfer", new() { Exact = true }).First, pauseAfter: 1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("#checkout-submit"));
            await scene.PauseAsync(1500);
        });

        await scene.HoldAsync(2);
    }

    private static async Task RunAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        scene.Page.SetDefaultTimeout(60_000);

        await scene.OpenAsync("/Admin/orders");
        await scene.StartCaptureAsync();

        await scene.StepAsync("run-2", async () =>
        {
            await scene.NavigateAsync("/Admin/orders");
            var order = scene.Page.Locator("li.list-group-item.item").Filter(new() { HasTextString = "Payment due" }).First;
            await ShowAsync(scene, order, "Waiting for the money", 2200);
            await scene.ClickAndWaitForNavigationAsync(order.Locator("a[href*='/orders/']").First);
            await scene.PauseAsync(1200);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.GetByRole(AriaRole.Link, new() { Name = "Record payment" }).First);
            await scene.PauseAsync(1000);
            await scene.ClickAsync(scene.Page.GetByRole(AriaRole.Button, new() { Name = "Record Payment", Exact = true }).First, pauseAfter: 1500);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show button.btn-primary, .modal.show button.btn-success, .modal.show button.btn-danger").Filter(new() { HasTextString = "Record Payment" }).First);
            await scene.PauseAsync(1800);
        });

        await scene.StepAsync("run-2b", async () =>
        {
            await scene.NavigateAsync("/Admin/Workflows/Types");
            await ShowAsync(scene, WorkflowRow(scene), WorkflowName, 1500);
            await scene.ClickAndWaitForNavigationAsync(WorkflowRow(scene).GetByRole(AriaRole.Link, new() { Name = "Instances" }).First);
            await scene.PauseAsync(1200);
            await ShowAsync(scene, scene.Page.Locator("li.list-group-item.item").First, "One run", 2600);
        });

        await scene.StepAsync("run-3", async () =>
        {
            await scene.PauseAsync(2500);
        });

        await scene.HoldAsync(2);
    }
}
