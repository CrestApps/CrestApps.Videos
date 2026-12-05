using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Recorder;

/// <summary>
/// The clips of the "Point of sale: the web register" video, one method per "clip" of storyboard.json. Clips 03 to 08
/// are one continuous shift, recorded in order as Marcus Hill; 09 is recorded as the administrator.
/// </summary>
public static partial class Scenes
{
    private static readonly (string Name, Func<IBrowser, string, IReadOnlyDictionary<string, double>, Task> Record)[] s_clips =
    [
        ("03-open", OpenAsync),
        ("04-department", DepartmentAsync),
        ("05-item", ItemAsync),
        ("06-pay", PayAsync),
        ("07-cash", CashAsync),
        ("08-close", CloseAsync),
        ("09-manager", ManagerAsync),
    ];

    /// <summary>
    /// Seeds the demo store outside the capture: a store location, the sales tax, the Store manager role, Marcus Hill,
    /// the departments, the two registers with the first one's keys, a product with stock and an empty deployment plan.
    /// </summary>
    public static async Task PrepareAsync(IBrowser browser)
    {
        var page = await Seed.NewPageAsync(browser);
        var stages = (Environment.GetEnvironmentVariable("VIDEO_STAGE") ?? "all").Split(',');
        bool On(string stage) => stages.Contains("all") || stages.Contains(stage);

        if (On("settings"))
        {
            await Seed.SubmitAsync(
                page,
                "/Admin/Settings/inventory",
                new() { ["ISite.InventorySettings.Locations[1].Name"] = "Downtown store", ["ISite.InventorySettings.Locations[1].Address"] = "100 Main Street, Reno, NV 89501" },
                "css:button.btn-primary[type=submit]");
            await Seed.SubmitAsync(page, "/Admin/taxation/categories/create", new() { ["TaxCategory.Name"] = "Groceries", ["TaxCategory.Code"] = "GROCERY" }, "css:button.btn-primary[type=submit]");
            await Seed.SubmitAsync(
                page,
                "/Admin/taxation/rules/create/Percentage",
                new() { ["TaxRule.Name"] = "Sales tax", ["TaxRule.TaxName"] = "Sales tax", ["TaxRule.Rate"] = "0.08" },
                "css:button.btn-primary[type=submit]");
            Console.WriteLine("Settings done");
        }

        if (On("people"))
        {
            await Seed.SubmitAsync(page, "/Admin/Roles/Create", new() { ["RoleName"] = "Store manager" }, "css:form button.btn-primary[type=submit]");

            await page.GotoAsync(BaseUrl + "/Admin/Users/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("[name='User.UserName']").FillAsync("marcus.hill");
            await page.Locator("[name='User.Email']").FillAsync("marcus.hill@example.com");
            await page.Locator("[name='User.Password']").FillAsync("Password1!");
            await page.Locator("[name='User.PasswordConfirmation']").FillAsync("Password1!");
            var role = await page.EvaluateAsync<string>("""
                () => {
                    const boxes = [...document.querySelectorAll("input[type=checkbox][name^='User.Roles']")];
                    const box = boxes.find(b => (document.querySelector('label[for="' + b.id + '"]')?.textContent ?? '').trim() === 'Store manager');
                    if (!box) { return 'missing'; }
                    box.checked = true;
                    return box.name;
                }
                """);
            Console.WriteLine("Role box: " + role);
            await page.RunAndWaitForNavigationAsync(() => page.Locator("button.btn-primary[type=submit]").First.ClickAsync());
            Console.WriteLine("People done");
        }

        if (On("departments"))
        {
            (string Name, string Number, string Color, string Max, string Tax, bool On)[] departments =
            [
                ("Grocery", "1", null, null, null, true),
                ("Candy", "4", "#fd7e14", "100.00", null, true),
                ("Coffee", "6", null, null, null, true),
                ("Lottery", "9", null, null, null, true),
            ];

            foreach (var department in departments)
            {
                var values = new Dictionary<string, string> { ["Name"] = department.Name, ["Number"] = department.Number };

                if (department.Color is not null)
                {
                    values["Color"] = department.Color;
                }

                if (department.Max is not null)
                {
                    values["MaximumAmount"] = department.Max;
                }

                await Seed.SubmitAsync(page, "/Admin/pos-departments/create", values, "css:button.btn-primary[type=submit]");
            }

            Console.WriteLine("Departments done");
        }

        if (On("registers"))
        {
            (string Name, (string Department, string Preset)[] Keys)[] registers =
            [
                ("Downtown till 1", [("Grocery", null), ("Candy", null), ("Coffee", "1.50"), ("Lottery", null)]),
                ("Downtown till 2", []),
            ];

            foreach (var (name, keys) in registers)
            {
                await page.GotoAsync(BaseUrl + "/Admin/point-of-sale/Create", new() { WaitUntil = WaitUntilState.NetworkIdle });
                await page.Locator("#Name").FillAsync(name);
                await page.Locator("#LocationId").SelectOptionAsync(new SelectOptionValue { Label = "Downtown store" });
                await page.Locator("#Currency").FillAsync("USD");
                await page.Locator("#IsEnabled").CheckAsync();
                await page.Locator("#AddressLine1").FillAsync("100 Main Street");
                await page.Locator("#City").FillAsync("Reno");
                await page.Locator("#Region").FillAsync("NV");
                await page.Locator("#PostalCode").FillAsync("89501");
                await page.Locator("#Country").FillAsync("US");

                for (var i = 0; i < keys.Length; i++)
                {
                    await page.Locator("button").Filter(new() { HasTextString = "Add Key" }).First.ClickAsync();
                    await page.Locator($"[name='Keys[{i}].DepartmentId']").SelectOptionAsync(new SelectOptionValue { Label = keys[i].Department });

                    if (keys[i].Preset is not null)
                    {
                        await page.Locator($"[name='Keys[{i}].PresetAmount']").FillAsync(keys[i].Preset);
                    }
                }

                await page.RunAndWaitForNavigationAsync(() => page.Locator("button.btn-primary.save").ClickAsync());
            }

            Console.WriteLine("Registers done");
        }

        if (On("plan"))
        {
            await Seed.SubmitAsync(page, "/Admin/DeploymentPlan/Create", new() { ["Name"] = "Store setup" }, "css:button.btn-primary.create");
            Console.WriteLine("Plan done");
        }

        if (On("product"))
        {
            await Seed.CreateAsync(page, "Product", new()
            {
                ["TitlePart.Title"] = "Steel Water Bottle",
                ["ProductPart.Price"] = "19",
                ["ProductPart.Sku"] = "BOTTLE-300",
                ["HtmlBodyPart.Html"] = "<p>Keeps drinks cold for a day and hot for twelve hours.</p>",
            });
            Console.WriteLine("Product done");
        }

        await page.Context.CloseAsync();
    }
}
