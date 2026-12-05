# Report Builder visuals

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why visuals, the **Visuals** card, and every setting of the four visuals: a **Table** (**Title**, **Columns
shown**, **Show totals**, **Show subtotals**), a **Chart** (**Chart type** with its six types, **Categories**,
**Values**, **Split into series by**, **Stack series**, **Show legend**, and dropping a field on a setting),
**Metrics** (**Values**) and a **Pivot table** (**Rows**, **Columns across**, **Values**, **Show totals**); then
**Width**, the order of the list, and the published page. Reference lines, **When clicked**, queries and containers
are in their own videos. The video shows the admin only: no code or configuration files. The title, description and
tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Set up a site with the **Blank** recipe (site name **Contoso**, SQLite, user `admin`) and the Blue admin scheme.
   Enable `CrestApps.OrchardCore.Reports`, `.Reports.OpenXml`, `.Reports.Pdf`, `.Reports.Builder`,
   `CrestApps.OrchardCore.ContentTransfer`, `CrestApps.OrchardCore.Omnichannel.Managements`,
   `CrestApps.OrchardCore.ContactCenter` (with `.Agents`, `.AgentEntitlements`, `.Queues` and `.Voice`), run the
   **Omnichannel CRM starter** recipe (Tools, Recipes), create the users `jamie.chen`, `maria.lopez`, `sam.patel`,
   `alex.kim` and `priya.shah` (password `Password1!`), and, on the stopped site, fill it with fake activities:
   `python videos/reports-run-and-export/seed-reports-data.py <App_Data>/Sites/Default/OrchardCore.db` (the data is
   relative to the day you run it). The script also writes the `PhoneNumberVerificationPartIndex` rows: create that
   table first when the phone verification features are off.
2. Import `seed-reports.json` (Tools, Deployments, JSON Import, signed in as `admin`): the published report
   **Team activity** that `03-tables` to `06-arrange` build on. Copy `App_Data` aside.
3. Narrate, then record `03-tables`, `04-charts`, `05-metrics` and `06-arrange` in this order, in one take: each
   continues from the draft the clip before left, and `06-arrange` publishes it. Chapters `01`, `02` and `07` are
   slides. The recorder collapses the admin menu and the **Columns and filters** section before each clip.
