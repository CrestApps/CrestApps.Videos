using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the Attachments video, one method per "clip" of storyboard.json. The site is seeded outside the capture (see
/// README.md): a work order type, the work order "No heat in the east wing", and the made-up files on the recorder's disk.
/// The clips run in order from one copy of the site, because each adds entries to the same work order.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-attach", AttachAsync),
        ("04-open", OpenFilesAsync),
        ("05-accept", AcceptAsync),
        ("06-access", AccessAsync),
    ];

    private static string FilesDirectory { get; } = Environment.GetEnvironmentVariable("VIDEO_FILES") ?? "C:/cavideo/r4/L4/att-files";

    private static string FilePath(string name) => Path.Combine(FilesDirectory, name);

    private const string Composer = "form[action$='/Admin/timeline/add']";

    private static ILocator Box(Scene scene) => scene.Page.Locator(Composer + " textarea");

    private static ILocator DropZone(Scene scene) => scene.Page.Locator(Composer + " .file-drop-zone");

    private static ILocator Listed(Scene scene) => scene.Page.Locator(Composer + " .file-drop-list");

    private static ILocator AddNote(Scene scene) => scene.Page.Locator(Composer + " button[type=submit]");

    private static ILocator CardOfNotes(Scene scene) => scene.Page.Locator("div.crestapps-timeline");

    private static ILocator Entry(Scene scene, int index) => scene.Page.Locator("li.timeline-entry").Nth(index);

    // Scrolls gently until the element is near the top of the window.
    private static async Task ScrollToAsync(Scene scene, ILocator target, int top = 90)
    {
        var y = await target.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await ScrollByAsync(scene, (int)(y - top), 8);
        await scene.PauseAsync(300);
    }

    // The page was just loaded: bring the card to the top of the window.
    private static async Task ToNotesAsync(Scene scene)
    {
        await scene.Page.WaitForSelectorAsync("div.crestapps-timeline");
        await ScrollToAsync(scene, CardOfNotes(scene), 80);
    }

    // Clicks "browse" and picks the files in the dialog the browser opens (which a screencast does not capture).
    private static async Task BrowseAsync(Scene scene, params string[] names)
    {
        var browse = scene.Page.Locator(Composer + " .file-drop-browse");
        var chooser = await scene.Page.RunAndWaitForFileChooserAsync(() => scene.ClickAsync(browse, pauseAfter: 400));
        await chooser.SetFilesAsync(names.Select(FilePath).ToArray());
        await scene.PauseAsync(900);
    }

    // Puts a picture on the paste event of the note box, as Ctrl+V does with a screenshot on the clipboard.
    private static async Task PasteImageAsync(Scene scene, string name, string asName)
    {
        var bytes = await File.ReadAllBytesAsync(FilePath(name));
        await scene.ClickAsync(Box(scene), pauseAfter: 500);
        await scene.Page.EvaluateAsync("""
            ({ b64, name, selector }) => {
              const bin = atob(b64);
              const data = new Uint8Array(bin.length);
              for (let i = 0; i < bin.length; i++) data[i] = bin.charCodeAt(i);
              const file = new File([data], name, { type: 'image/png' });
              const transfer = new DataTransfer();
              transfer.items.add(file);
              const box = document.querySelector(selector);
              box.dispatchEvent(new ClipboardEvent('paste', { clipboardData: transfer, bubbles: true, cancelable: true }));
            }
            """, new { b64 = Convert.ToBase64String(bytes), name = asName, selector = Composer + " textarea" });
        await scene.PauseAsync(900);
    }

    // Drops files from the desktop onto the area: the area shows its "Drop the files" text while they are over it.
    private static async Task DropFilesAsync(Scene scene, params string[] names)
    {
        var zone = DropZone(scene);
        await scene.MoveToAsync(zone, 0, 0);
        var payload = new List<object>();

        foreach (var name in names)
        {
            payload.Add(new { name, type = name.EndsWith(".png") ? "image/png" : "application/octet-stream", b64 = Convert.ToBase64String(await File.ReadAllBytesAsync(FilePath(name))) });
        }

        await scene.Page.EvaluateAsync("""
            ({ files, selector }) => {
              const transfer = new DataTransfer();
              for (const f of files) {
                const bin = atob(f.b64);
                const data = new Uint8Array(bin.length);
                for (let i = 0; i < bin.length; i++) data[i] = bin.charCodeAt(i);
                transfer.items.add(new File([data], f.name, { type: f.type }));
              }
              window.__transfer = transfer;
              const zone = document.querySelector(selector);
              zone.dispatchEvent(new DragEvent('dragenter', { dataTransfer: transfer, bubbles: true, cancelable: true }));
              zone.dispatchEvent(new DragEvent('dragover', { dataTransfer: transfer, bubbles: true, cancelable: true }));
            }
            """, new { files = payload, selector = Composer + " .file-drop-zone" });
        await scene.PauseAsync(1800);
        await scene.Page.EvaluateAsync("""
            (selector) => {
              const zone = document.querySelector(selector);
              zone.dispatchEvent(new DragEvent('drop', { dataTransfer: window.__transfer, bubbles: true, cancelable: true }));
            }
            """, Composer + " .file-drop-zone");
        await scene.PauseAsync(1000);
    }

    private static async Task SubmitNoteAsync(Scene scene)
    {
        await scene.ClickAndWaitForNavigationAsync(AddNote(scene));
        await scene.PauseAsync(1200);
    }

    // ---- 03-attach ------------------------------------------------------------------------------------------------

    private static async Task AttachAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await scene.OpenAsync("/Admin");
        await scene.PauseAsync(1200);
        await scene.StartCaptureAsync();

        await scene.StepAsync("att-1", async () =>
        {
            await GoToCutAsync(scene, "Work orders", "Field service");
            await scene.PauseAsync(1000);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "No heat in the east wing" }).First);
            await scene.PauseAsync(1000);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 3200, Box(scene), DropZone(scene));
        });

        await scene.StepAsync("att-2", async () =>
        {
            await BrowseAsync(scene, "boiler-nameplate.jpg", "service-quote.pdf", "pressure-gauge.png");
            await ShowManyAsync(scene, 2600, Listed(scene));
            await scene.ClickAsync(scene.Page.Locator(Composer + " .file-drop-remove[title='Remove pressure-gauge.png']"), pauseAfter: 900);
            await ShowManyAsync(scene, 2200, Listed(scene));
        });

        await scene.StepAsync("att-3", async () =>
        {
            await PasteImageAsync(scene, "thermostat.png", "image.png");
            await ShowManyAsync(scene, 3000, Listed(scene));
        });

        await scene.StepAsync("att-4", async () =>
        {
            await scene.TypeAsync(Box(scene), "Boiler label and the quote we left with the tenant. Thermostat shows E4.", 28);
            await scene.PauseAsync(500);
            await SubmitNoteAsync(scene);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 4200, Entry(scene, 0));
        });
    }

    // ---- 04-open --------------------------------------------------------------------------------------------------

    private static async Task OpenToNotesAsync(Scene scene)
    {
        await scene.OpenAsync("/Admin/work-orders");
        await scene.PauseAsync(800);
        await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator("a").Filter(new() { HasTextString = "No heat in the east wing" }).First);
        await scene.PauseAsync(800);
        await ToNotesAsync(scene);
    }

    private static async Task OpenFilesAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenToNotesAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("open-1", async () =>
        {
            var picture = Entry(scene, 0).Locator("a").Filter(new() { HasTextString = "boiler-nameplate.jpg" }).First;
            var main = scene.Page;
            var popupTask = main.Context.WaitForPageAsync();
            await scene.ClickAsync(picture, pauseAfter: 300);
            var popup = await popupTask;
            await scene.SwitchToAsync(popup);
            await scene.PauseAsync(3000);
            await scene.SwitchToAsync(main);
            await popup.CloseAsync();
            await scene.PauseAsync(700);

            var quote = Entry(scene, 0).Locator("a").Filter(new() { HasTextString = "service-quote.pdf" }).First;
            await scene.ClickAsync(quote, pauseAfter: 1500);

            foreach (var other in main.Context.Pages.Where(page => page != main).ToList())
            {
                await other.CloseAsync();
            }

            await scene.Page.BringToFrontAsync();
            await scene.HighlightAsync(quote, "Downloads instead of opening");
            await scene.PauseAsync(3000);
            await scene.ClearHighlightsAsync();
        });

        await scene.StepAsync("open-2", async () =>
        {
            await DropFilesAsync(scene, "pressure-gauge.png");
            await ShowManyAsync(scene, 2200, Listed(scene));
            await SubmitNoteAsync(scene);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 3600, Entry(scene, 0));
        });
    }

    // ---- 05-accept ------------------------------------------------------------------------------------------------

    private static async Task AcceptAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenToNotesAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acc-1", async () =>
        {
            await ShowManyAsync(scene, 6000, Box(scene), DropZone(scene));
        });

        await scene.StepAsync("acc-2", async () =>
        {
            await scene.TypeAsync(Box(scene), "Photos from the east wing.", 45);
            await BrowseAsync(scene, "east-wing-photos.zip");
            await ShowManyAsync(scene, 1500, Listed(scene));
            await scene.ClickAndWaitForNavigationAsync(AddNote(scene));
            await scene.PauseAsync(1000);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(2400);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 2600, Box(scene));
        });

        await scene.StepAsync("acc-3", async () =>
        {
            await scene.ClickAsync(Box(scene), pauseAfter: 300);
            await scene.Page.Keyboard.PressAsync("Control+A");
            await scene.Page.Keyboard.PressAsync("Delete");
            await scene.PauseAsync(500);
            await BrowseAsync(scene, "meter-reading.png");
            await scene.ClickAndWaitForNavigationAsync(AddNote(scene));
            await scene.PauseAsync(800);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(3600);
        });

        await scene.StepAsync("acc-4", async () =>
        {
            await ToNotesAsync(scene);
            await BrowseAsync(scene, "inspection-scan.pdf", "boiler-nameplate.jpg");
            await ShowManyAsync(scene, 1500, Listed(scene));
            await scene.ClickAndWaitForNavigationAsync(AddNote(scene));
            await scene.PauseAsync(800);
            await scene.Page.EvaluateAsync("() => window.scrollTo(0, 0)");
            await scene.PauseAsync(3000);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 2400, CardOfNotes(scene));
        });
    }

    // ---- 06-access ------------------------------------------------------------------------------------------------

    private static async Task AccessAsync(IBrowser browser, string directory, IReadOnlyDictionary<string, double> durations)
    {
        await using var scene = await NewSceneAsync(browser, directory, durations);
        await OpenToNotesAsync(scene);
        await scene.StartCaptureAsync();

        await scene.StepAsync("acs-1", async () =>
        {
            var picture = Entry(scene, 1).Locator("a").Filter(new() { HasTextString = "boiler-nameplate.jpg" }).First;
            var address = await picture.GetAttributeAsync("href");
            await scene.MoveToAsync(picture);
            await scene.PauseAsync(600);
            await scene.RightClickAsync(picture, pauseAfter: 600);
            await scene.Page.Keyboard.PressAsync("Escape");
            await scene.HighlightAsync(picture, "Copy link address");
            await scene.PauseAsync(2200);
            await scene.ClearHighlightsAsync();

            var admin = scene.Page;
            await scene.Context.ClearCookiesAsync();
            var guest = await scene.Context.NewPageAsync();
            await guest.GotoAsync(BaseUrl + address);
            await scene.SwitchToAsync(guest);
            await scene.PauseAsync(5200);
            await SwitchUserAsync(scene, browser, "admin");
            await scene.SwitchToAsync(admin);
            await guest.CloseAsync();
        });

        await scene.StepAsync("acs-2", async () =>
        {
            await scene.Page.ReloadAsync();
            await scene.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await ToNotesAsync(scene);
            var entry = Entry(scene, 0);
            var redact = entry.Locator("button").Filter(new() { HasTextRegex = Exact("Redact") }).First;
            await scene.MoveToAsync(redact);
            await scene.PauseAsync(900);
            await scene.ClickAsync(redact, pauseAfter: 1500);
            await ShowManyAsync(scene, 2400, scene.Page.Locator(".modal.show .modal-content").First);
            await scene.ClickAndWaitForNavigationAsync(scene.Page.Locator(".modal.show .btn-danger, .modal.show .btn-primary").Filter(new() { HasTextRegex = Exact("OK") }).First);
            await scene.PauseAsync(1200);
            await ToNotesAsync(scene);
            await ShowManyAsync(scene, 3600, Entry(scene, 0));
        });
    }
}
