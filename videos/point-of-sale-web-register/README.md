# Point of sale: the web register

**Feature:** `CrestApps.OrchardCore.PointOfSale.WebRegister`

A whole shift at the real web register, the page of the admin that sells at the counter with no till app: picking a
register, opening a shift with its float, ringing up amounts by department (plain, preset, several at once, and an
amount over a department's limit), ringing up an item by SKU, voiding, taking cash and a card on the counter terminal,
the receipt, cash in or out, the shift report, closing the shift with the count, and what the manager then sees under
Shifts and Orders. Setting up departments and a register's department keys is in `point-of-sale-departments`;
registers, shifts and tips are in `point-of-sale-till`. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the cashier Marcus Hill). No card terminal or payment provider is contacted: a card
payment on the counter terminal is only recorded. The full shot list is in `shots.md`.

1. `newsite <name> OnlineStore` (the shared build of `C:\cavideo\r4\oc-main`, behind the dead proxy, Blue admin scheme).
2. Site name **Contoso**, SQLite, user `admin`.
3. Enable **Point of Sale** and **Point of Sale Web Register**, and seed what "Seed data" in `shots.md` lists: the
   store location, two registers, the departments, the department keys, a tax rule, the product, and the cashier.
4. Copy the site's `App_Data` aside, narrate, and record the clips in order, signed in as `marcus.hill`: `03-open`,
   `04-department`, `05-item`, `06-pay`, `07-cash`, `08-close`, then `09-manager` signed in as `admin`. The clips are
   one shift, so each depends on the one before; the amounts in `shots.md` make every total on screen predictable.

The recording session completes this file with what it actually did.
