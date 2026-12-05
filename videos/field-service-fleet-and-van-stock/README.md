# Fleet: Book Vehicles and Equipment, and Keep Van Stock

**Feature:** `CrestApps.OrchardCore.Assets.Fleet`

Why vans and equipment need a calendar and a stock location, how the Fleet card works, and the tasks: make a van
bookable (Book it for visits, capacity and fuel in the Fleet card; plate and VIN in the Vehicle card), see its Equipment calendar and the equipment booked with a
visit, set its default driver, let it carry stock, load it from Commerce, Inventory, choose stock items on work order
lines, use a part from the van on a work order, and see the same on the technician's Field page and in the KPIs. The
title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air, Van 1, Lift 1, Jamie Chen, Marcus Hill, the product Furnace filter). No outside
service. CrestApps.OrchardCore `de69f2ee7`.

1. Site: **Blank** recipe, site name **Contoso Heating and Air**, SQLite, user `admin`, Blue admin scheme, run with the
   dead proxy.
2. Features: **Assets**, **Fleet**, **Inventory** (brings Commerce and Products), **Work Orders**, **Dispatch**,
   **Technician Mobile**, **Reports**, **Workforce Shift Planning**, and **Display Name**
   (`CrestApps.OrchardCore.Users.DisplayName`).
3. Seed:
   - Settings, Users, Display name: first and last name required (recipe step `Settings` with `DisplayNameSettings`).
     A staff member linked to a user takes the name from the user, so `jamie` is created as Jamie Chen and `marcus` as
     Marcus Hill (the Add User form then asks for the names), with the role **Technician** (permissions Access admin
     panel and Use the workforce portal). Never save those users again after the staff step, or the staff names follow.
   - Recipe: a content type with Title, Product and Inventory parts, the product **Furnace filter** (SKU `FF-1620`),
     `StockLocations` (default location renamed **Main warehouse**), `Stock` (20), the asset type **Lift** (Equipment),
     the team **Field Service** (`Workforce` step), and the work order type **Furnace installation** (People needed 2,
     required equipment the Lift type's real id; a made-up id shows in the refusal "No <id> is free then") by the
     `WorkOrders` step.
   - `Staff` step: Jamie Chen and Marcus Hill with `userName`, capability Technician and a home base
     (`"homeBase": { "address": "..." }`; a plain string fails).
   - By the UI: the assets **Van 1** (empty Vehicle and Fleet cards) and **Lift 1** (Book it for visits ticked); the
     work orders **No heat upstairs** (Furnace repair, CRM contact Priya Patel, 12 Alder Street, Cambridge, its Furnace
     filter line with the stock item chosen) and **Install a new furnace** (Furnace installation, Fabrikam Apartments,
     40 Maple Avenue); a shift schedule of the team for two weeks from today with a 08:00-18:00 shift for both
     technicians every day, published; the visits assigned tomorrow (install 09:00 to Jamie Chen and Marcus Hill, repair
     14:00 to Jamie Chen); No heat upstairs moved to In progress.
   - Snapshot it (`v5seed`).
4. Record `03-book`, `04-driver`, `05-van-stock` in one run from that snapshot (each one saves what the next needs).
5. Before `06-parts`, from the end state of `05-van-stock`: add the work order type **Filter change** (Furnace filter line
   with the stock item) and two work orders of it, each moved to In progress, one filter used from **Van 1**, then
   **Complete**: that fills the KPI table of `prt-5`. Snapshot, then record `06-parts`.
   `06-parts` has one step on a phone (`prt-4`: the Field page in a phone-sized frame, signed in as `jamie`) and one on the
   KPI page; the phone's drop-down list is drawn open in place, because a screen capture doesn't show the phone's own list.
