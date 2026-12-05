# Work Orders: Create a Job and Work It to Completion

**Feature:** `CrestApps.OrchardCore.WorkOrders`

Why a work order keeps the whole job on one page, the statuses it moves through, and how to create one (type, summary,
who, where with the map, when, assets, lines), work it (move its status, put it on hold with a sub-status, record what
was used, see what is missing when it is completed too early, answer the checklist, record a signature, add a note,
complete it, create a follow-up), and read the service level card and the list's badges. The video shows the admin
only. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso Heating and Air, the customer Priya Patel at `priya.patel@example.com`, 555 numbers). The only
outside request is the browser's for map tiles; the site itself contacts nothing.

1. Start from the site the `field-service-work-orders-setup` video left (`newsite fs Blank`, CrestApps.OrchardCore
   at `de69f2ee7`, site name **Contoso Heating and Air**, the service level policy, checklist, type and sub-status):
   `restore` its snapshot.
2. Features: **Work Orders**, **Skills**, **Geo, Maps and Territories**, **Assets**, **Accounts**
   (`CrestApps.OrchardCore.Accounts`) and the CRM contact management feature
   (`CrestApps.OrchardCore.Omnichannel.Managements`). **Transactions** (`CrestApps.OrchardCore.Transactions`, for the invoice of `work-7`). Dispatch, Inventory, Invoicing and Attachments stay off.
3. Settings, Maps and Geocoding: **Maps start at** 42.3736, -71.1097, zoom 13.
4. Seed (see `shots.md`): set Furnace repair's **Photos needed** to 0; the account Fabrikam Apartments, the CRM
   contact Priya Patel, the asset Alder Street furnace (made by `Recorder prepare` in the UI, because the recipe's
   Assets step fails when it holds an asset); the service level policy **Emergency** (Content, Service Levels; Urgent
   60 / 240 minutes, Around the clock) linked on the type **Emergency call-out** with Usual priority **Urgent** (a
   policy only has targets for the priorities it lists, so a Normal work order shows "No targets.").
5. Record `03-create`, then `04-work` (it works the work order `03-create` made), and `snap` the site.
6. Stage the timed work orders for `05-service-levels` (`VIDEO_PREPARE="Type|Summary[|hold]" Recorder prepare` makes
   one): with the policy at Response 20 / Resolution 240 create **Carbon monoxide alarm**, then change the policy to
   Response 3 / Resolution 6 and create **Gas smell in the basement**, **No hot water** and (type Furnace repair, with
   `|hold`) **Thermostat not responding**; put the policy back to 60 / 240. Record `05-service-levels` while the alarm's
   Respond by is in its warning, 16 to 20 minutes after it was made (the real timing, 48 to 60 minutes, is too long
   to wait). The site must keep running: the service level monitor runs every minute.
