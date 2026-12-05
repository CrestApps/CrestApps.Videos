using Microsoft.Playwright;

namespace Recorder;

public static partial class Scenes
{
    private static async Task DumpAsync(IPage page, string what)
    {
        Console.WriteLine($"--- {what}: {page.Url}");
        foreach (var e in await page.Locator("main input:not([type=hidden]), main select, main textarea, main button, main a.btn").AllAsync())
        {
            var tag = await e.EvaluateAsync<string>("e => e.tagName + ' #' + e.id + ' [' + (e.getAttribute('name')||'') + '] ' + (e.type||'') + ' ' + (e.textContent||'').trim().slice(0,40) + ' ' + (e.getAttribute('href')||'')");
            Console.WriteLine("   " + tag.Replace("\n", " "));
        }
    }

    // Creates a staff member from the Staff form, linked to a user.
    private static async Task NewStaffAsync(IPage page, string name, string user)
    {
        await page.GotoAsync(BaseUrl + "/Admin/staff/edit");
        await page.Locator("#StaffMember_DisplayName").FillAsync(name);
        await PickQuietAsync(page, "user-picker-StaffMember-UserId", user, user);
        await page.Locator("#StaffMember_JobTitle").FillAsync("Service technician");
        await page.Locator("#StaffMember_HomeBase").FillAsync("1 Depot Way, Boston, MA 02118");
        await page.Locator("#staff-capability-Technician").CheckAsync();
        await page.Locator("main button[type=submit]:has-text('Save'), main button.btn-primary").Last.ClickAsync();
        await page.WaitForURLAsync(u => !u.Contains("/edit"));
    }

    // Starts an asset of a type from the type list's row button, and names it.
    private static async Task NewAssetAsync(IPage page, string type, string name, string serial, string ownerKind, string ownerSearch, string ownerName, bool address)
    {
        await page.GotoAsync(BaseUrl + "/Admin/assets/types");
        var row = page.Locator(".list-group-item.item").Filter(new() { HasTextString = type }).First;
        await row.Locator("a:has-text('Add Asset')").First.ClickAsync();
        await page.Locator("#Asset_Name").FillAsync(name);
        await page.Locator("main button:has-text('Save')").Last.ClickAsync();
        await page.WaitForURLAsync("**/assets/view/**");
    }

    // Opens the form of a new work order of a type, from the type list's Add Work Order button.
    private static async Task NewWorkOrderAsync(IPage page, string type)
    {
        await page.GotoAsync(BaseUrl + "/Admin/work-orders/settings/types");
        await page.Locator(".list-group-item.item").Filter(new() { HasTextString = type }).First.Locator("a:has-text('Add Work Order')").First.ClickAsync();
    }

    public static async Task PrepareAsync(IBrowser browser)
    {
        var context = await browser.NewContextAsync(new() { StorageStatePath = StatePath, ViewportSize = new() { Width = 1920, Height = 1080 } });
        var page = await context.NewPageAsync();
        var step = Environment.GetEnvironmentVariable("VIDEO_PREPARE") ?? "";

        if (step == "finish3")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders/view/43s0ntaqf2frnrzezggtkqrccs");
            await page.Locator("main :is(a, button):text-is('Complete')").First.ClickAsync();
            await Task.Delay(2000);
            Console.WriteLine(page.Url + " " + (await page.Locator("main").InnerTextAsync()).Replace((char)10, (char)32).Substring(0, 200));
        }
        else if (step == "kpi")
        {
            foreach (var (summary, street, zip) in new[] { ("Replace the filter, Birch Lane", "4 Birch Lane", "02118") })
            {
                await NewWorkOrderAsync(page, "Filter change");
                await page.Locator("#WorkOrder_Summary").FillAsync(summary);
                await page.Locator("#WorkOrder_AddressLine1").FillAsync(street);
                await page.Locator("#WorkOrder_City").FillAsync("Cambridge");
                await page.Locator("#WorkOrder_Region").FillAsync("MA");
                await page.Locator("#WorkOrder_PostalCode").FillAsync(zip);
                await page.Locator("#WorkOrder_Country").FillAsync("US");
                await page.Locator("button:has-text('Create')").First.ClickAsync();
                await page.WaitForURLAsync("**/view/**");
                await page.Locator("#status").SelectOptionAsync(new SelectOptionValue { Label = "In progress" });
                await page.Locator("form:has(#status) button[type=submit]").First.ClickAsync();
                await Task.Delay(1500);
                var form = page.Locator("form:has(select[name='locationId'])").First;
                await form.Locator("input[name='quantity']").FillAsync("1");
                await form.Locator("select[name='locationId']").SelectOptionAsync(new SelectOptionValue { Label = "Van 1" });
                await form.Locator("button[type=submit]").ClickAsync();
                await Task.Delay(1500);
                await page.Locator("main :is(a, button):text-is('Complete')").First.ClickAsync();
                await Task.Delay(2000);
                Console.WriteLine(summary + " -> " + page.Url + " " + (await page.Locator("main").InnerTextAsync()).Replace((char)10, (char)32).Substring(0, 160));
            }
        }
        else if (step == "lift-tick")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets/edit/4bpqnzwm35ck9wj5159krs8swe");
            await page.Locator("#Asset_Schedulable").CheckAsync();
            await page.Locator("main button:has-text('Save')").Last.ClickAsync();
            await page.WaitForURLAsync("**/assets/view/**");
            Console.WriteLine("ticked " + page.Url);
        }
        else if (step == "assign")
        {
            foreach (var (number, start, who) in new[] { ("V-000002", DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + "T09:00", new[] { "Jamie Chen", "Marcus Hill" }), ("V-000001", DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + "T14:00", new[] { "Jamie Chen" }) })
            {
                await page.GotoAsync(BaseUrl + "/Admin/dispatch/visits");
                await page.Locator(".list-group-item.item").Filter(new() { HasTextString = number }).First.Locator("a:has-text('View')").First.ClickAsync();
                var host = page.Locator(".bootstrap-select").Filter(new() { Has = page.Locator("#assign-workers") }).First;
                await host.Locator("button.dropdown-toggle").First.ClickAsync();
                foreach (var name in who)
                {
                    await host.Locator(".dropdown-menu li a").Filter(new() { HasTextString = name }).First.ClickAsync();
                }

                await page.Keyboard.PressAsync("Escape");
                await page.Locator("#assign-start").FillAsync(start);
                await page.Locator("form:has(#assign-start) button[type=submit]").First.ClickAsync();
                await Task.Delay(2500);
                Console.WriteLine("assigned " + number + " " + page.Url);
            }
        }
        else if (step == "inprogress")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders");
            await page.Locator(".list-group-item.item").Filter(new() { HasTextString = "No heat upstairs" }).First.Locator("a[href*='/view/']").First.ClickAsync();
            await page.Locator("#status").SelectOptionAsync(new SelectOptionValue { Label = "In progress" });
            await page.Locator("form:has(#status) button[type=submit]").First.ClickAsync();
            await Task.Delay(2000);
            Console.WriteLine("status " + await page.Locator("#status").InputValueAsync());
        }
        else if (step == "lift")
        {
            await NewAssetAsync(page, "Lift", "Lift 1", null, null, null, null, false);
            await page.Locator("a.btn:has-text('Edit')").First.ClickAsync();
            await page.Locator("#Asset_Schedulable").CheckAsync();
            await page.Locator("main button:has-text('Save')").Last.ClickAsync();
            await page.WaitForURLAsync("**/assets/view/**");
            Console.WriteLine("lift " + page.Url);
        }
        else if (step == "van")
        {
            await NewAssetAsync(page, "Service van", "Van 1", null, null, null, null, false);
            Console.WriteLine("van " + page.Url);
        }
        else if (step == "wo-repair")
        {
            await NewWorkOrderAsync(page, "Furnace repair");
            await page.Locator("#WorkOrder_Summary").FillAsync("No heat upstairs");
            await PickQuietAsync(page, "work-order-contact", "Priya", "Priya");
            await Task.Delay(800);
            Console.WriteLine("contact: " + await page.Locator("#WorkOrder_ContactName").InputValueAsync() + " / " + await page.Locator("#WorkOrder_AddressLine1").InputValueAsync());
            if (string.IsNullOrEmpty(await page.Locator("#WorkOrder_AddressLine1").InputValueAsync()))
            {
                await page.Locator("#WorkOrder_AddressLine1").FillAsync("12 Alder Street");
                await page.Locator("#WorkOrder_City").FillAsync("Cambridge");
                await page.Locator("#WorkOrder_Region").FillAsync("MA");
                await page.Locator("#WorkOrder_PostalCode").FillAsync("02138");
                await page.Locator("#WorkOrder_Country").FillAsync("US");
            }

            await page.Locator("select[name='WorkOrder.Lines[1].StockItemId']").SelectOptionAsync(new SelectOptionValue { Label = "Furnace filter (FF-1620)" });
            await page.Locator("button:has-text('Create')").First.ClickAsync();
            await page.WaitForURLAsync("**/view/**");
            Console.WriteLine("repair " + page.Url);
        }
        else if (step == "wo-install")
        {
            await NewWorkOrderAsync(page, "Furnace installation");
            await page.Locator("#WorkOrder_Summary").FillAsync("Install a new furnace");
            await PickQuietAsync(page, "work-order-account", "Fabrikam", "Fabrikam");
            await Task.Delay(800);
            Console.WriteLine("addr: " + await page.Locator("#WorkOrder_AddressLine1").InputValueAsync());
            if (string.IsNullOrEmpty(await page.Locator("#WorkOrder_AddressLine1").InputValueAsync()))
            {
                await page.Locator("#WorkOrder_AddressLine1").FillAsync("40 Maple Avenue");
                await page.Locator("#WorkOrder_City").FillAsync("Cambridge");
                await page.Locator("#WorkOrder_Region").FillAsync("MA");
                await page.Locator("#WorkOrder_PostalCode").FillAsync("02139");
                await page.Locator("#WorkOrder_Country").FillAsync("US");
            }

            await page.Locator("button:has-text('Create')").First.ClickAsync();
            await page.WaitForURLAsync("**/view/**");
            Console.WriteLine("install " + page.Url);
        }
        else if (step == "dump-wo-view")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders");
            await page.Locator(".list-group-item.item a[href*='/view/']").First.ClickAsync();
            await DumpAsync(page, "wo view");
            Console.WriteLine((await page.Locator("main").InnerTextAsync()).Replace("\n", " | "));
        }
        else if (step == "delstaff")
        {
            for (var i = 0; i < 6; i++)
            {
                await page.GotoAsync(BaseUrl + "/Admin/staff");
                var row = page.Locator(".list-group-item.item").First;
                if (await row.CountAsync() == 0) { break; }
                await row.Locator("a:has-text('Delete')").First.ClickAsync(new() { Force = true });
                await page.Locator("#modalOkButton").ClickAsync();
                await Task.Delay(1500);
                Console.WriteLine("deleted one");
            }
        }
        else if (step == "fixnames")
        {
            foreach (var (user, name) in new[] { ("jamie", "Jamie Chen"), ("marcus", "Marcus Hill") })
            {
                await page.GotoAsync(BaseUrl + "/Admin/staff");
                await page.Locator(".list-group-item.item").Filter(new() { HasTextString = user }).First.Locator("a:has-text('Edit')").First.ClickAsync();
                await page.Locator("#StaffMember_DisplayName").FillAsync(name);
                await Task.Delay(500);
                Console.WriteLine(user + " value " + await page.Locator("#StaffMember_DisplayName").InputValueAsync());
                await page.Locator("main button.btn-primary[type=submit]").Last.ClickAsync();
                await Task.Delay(2500);
                Console.WriteLine(user + " -> " + page.Url);
            }
        }
        else if (step == "staff")
        {
            await NewStaffAsync(page, "Jamie Chen", "jamie");
            Console.WriteLine("jamie " + page.Url);
            await NewStaffAsync(page, "Marcus Hill", "marcus");
            Console.WriteLine("marcus " + page.Url);
        }
        else if (step == "dump-van-edit")
        {
            await page.GotoAsync(BaseUrl + "/Admin/assets");
            await page.Locator(".list-group-item.item").Filter(new() { HasTextString = "Van 1" }).First.Locator("a:has-text('Edit')").First.ClickAsync();
            await DumpAsync(page, "van edit");
        }
        else if (step == "dump-wo")
        {
            await page.GotoAsync(BaseUrl + "/Admin/work-orders");
            await DumpAsync(page, "work orders");
        }

        await context.CloseAsync();
    }
}
