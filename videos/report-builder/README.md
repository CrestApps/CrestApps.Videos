# The CrestApps Report Builder

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

The overview of the Report Builder for someone who has never used it: why it exists, how it is organized, and every
task in the order a person does them. Getting started (the feature, the permission, the list of reports), building a
report (a data set, columns, sorting, a cross-tab on the Rows shelf, the date filter), columns and formulas
(aggregate, transform, format, **Show as**, **Colors**, **Link**, a calculated field), filters that viewers can change,
with their **Choices** and the **Exclude** switch, visuals (a chart with a reference line, metrics, a table whose
headers sort, widths, and where dashboards are built), joining data sets on the
**Data model** tab, kinds of reports, the data sources, publishing and versions, a reusable view, and sharing: groups,
the admin menu, **Wait for viewers to run the report**, people and roles, a share link, **Run Report**, **Reset
Filters**, header sorting, and exporting to CSV, Excel and PDF. The video shows the admin only: no code or configuration files. Each task chapter is also assembled as a
short video (`"short"` in the storyboard) for the page of the manual about that task; `sections.json` lists them. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

Dashboards, report groups and PDF, workflows, formulas and administration each have their own video
(`report-builder-dashboards`, `report-builder-groups-and-pdf`, `report-builder-workflows`, `report-builder-formulas`,
`report-builder-administration`), and so do cross-tabs and colors (`report-builder-cross-tabs-and-colors`) and table
calculations and reference lines (`report-builder-table-calculations-and-reference-lines`). This video names the
screen each of them is on, and does not teach them again.

## Recording it again

Fake data only (Contoso, the staff users `jamie.chen`, `maria.lopez`, `sam.patel`, `alex.kim` and `priya.shah`, made-up
contacts, 555 phone numbers); the site runs behind a dead proxy, so no provider is contacted and the video needs no
mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): a fresh site from the
   **Blank** recipe, site name **Contoso**, SQLite, user `admin`; the features **Reports**
   (`CrestApps.OrchardCore.Reports`), **Reports (OpenXml)** (`CrestApps.OrchardCore.Reports.OpenXml`) and
   **Reports (PDF)** (`CrestApps.OrchardCore.Reports.Pdf`); the **Omnichannel CRM starter** recipe; the Contact Center
   features and the five staff users; then, with the site stopped, the fake data of
   `videos/reports-run-and-export/seed-reports-data.py` (about 250 activities and 450 calls over the last 45 days, so
   run it the day you record). The script writes to the Contact Center queue, agent and phone-number-verification
   tables, so enable these features before running it and make one request so their migrations run, or it fails on
   a missing index table and rolls back: **Queues**, **Agents**, **Agent entitlements**, **Voice** and **Recording**
   of Contact Center, and **Phone number verifications** with its Veriphone provider.
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`), **Orders** (`CrestApps.OrchardCore.Orders`), **Products** (`CrestApps.OrchardCore.Products`), **Customers**
   (`CrestApps.OrchardCore.Customers`), **Inventory** (`CrestApps.OrchardCore.Inventory`) and **Data Connectors**
   (`CrestApps.OrchardCore.DataConnectors`). The store features and Data Connectors are on only so that the
   `10-sources` clip lists their data sources; they need no data.
3. Seed what `shots.md` lists under "Seed data": the roles **Sales team**, **Support team** and **Analyst**, the four
   ready-made reports (from `seed-designs.json` of the previous take, imported with **Tools > Deployments > JSON
   Import** as a `ReportDesigns` step; imported while signed in as `admin` they belong to `admin`, and a step imported
   another way takes `"OwnedBySuperUser": true`). Copy `App_Data` aside.
4. Narrate, then record every clip in one take from that copy, in this order: `03-start`, `04-build`, `05-columns`,
   `06-filters`, `07-visuals`, `08-joins`, `09-kinds`, `12-views`, `11-publish`, `13-share`, and last `10-sources`.
   The clips build on each other's report (**Activities by channel** is made in `04-build` and published in
   `11-publish`), and `12-views` is recorded before `10-sources`, which shows the view it saves. Enable the store
   features and Data Connectors of step 2 only after `13-share`, so the admin menu of `03-start` stays as it is for
   a reader who has not got them. Chapters `01` and `02` and the first clip of `08` are slides.
   Two help texts of the product name another product (Tableau); record with an init script (`VIDEO_INIT_SCRIPT`,
   kept outside the repository) that removes those phrases from the page.
5. This is the next version of a published video: keep the `youtube` block and its history from
   `videos/report-builder/video.json` on `public/main`.
6. After assembly, fill the `start` and `end` of `sections.json` (whole seconds: each chapter starts where its chapter
   card starts and ends a second after the next one starts) and update the embeds that `embeddedIn` lists.

