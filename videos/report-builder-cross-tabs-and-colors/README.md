# Report Builder cross-tabs and colors

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why a list of totals is hard to compare, how the **Rows**, **Columns** and **Filters** shelves, the menus and the
**Colors** settings fit together, and how to lay out a cross-tab by dragging a dimension onto **Rows**, add a second
row dimension, use the menu of a column (**Dimension**, **Measure**, **Transform**, the sorts, **Filter on this
field**, **Move to Rows**, **Format and colors…**, **Hide from tables**) and of a field (**Add to Columns**, **Add
to Rows**, **Add to filters**, **New calculated field**), make a calculated field from a quick formula, list several
measures across or down, and color a column: **Header fill** and the other color boxes, a **Color scale**, and
**Color rules** with **Add red, orange, green**. The video shows the admin only: no code or configuration files. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, the staff users `jamie.chen`, `maria.lopez`, `sam.patel`, `alex.kim` and `priya.shah`, made-up
contacts); the site runs behind a dead proxy, so no provider is contacted and the video needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record: its activities cover the last 45 days).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`); **Reports (OpenXml)**
   (`CrestApps.OrchardCore.Reports.OpenXml`) and **Reports (PDF)** (`CrestApps.OrchardCore.Reports.Pdf`) are on, so
   the **Export** menu of `color-6` lists Excel and PDF.
3. Import the report **Outcomes by agent** that `shots.md` describes under "Seed data" (**Tools > Deployments > JSON
   Import**, a `ReportDesigns` step), published. Copy `App_Data` aside.
4. Narrate, then record `03-crosstab`, `04-menus`, `05-formulas` and `06-colors` in this order, in one take: each
   clip opens the same report and continues from the draft the clip before left. Chapters `01`, `02` and `07` are
   slides.

   The seed script writes the Contact Center queue and verification tables, so enable those features first (see the
   README of `videos/report-builder`); `seed-designs.json` holds the report, and **Outcomes by agent** is found by its
   exact title, because **Activity outcomes by agent** also exists in the starter reports.
5. `ct-2` drags **Assigned to** onto **Rows**; `color-1` starts from the same cross-tab (the clip moves **Assigned
   to** to **Rows** before the capture, with the menu of its pill). `qf-1` clicks **New calculated field** to open
   the flyout, and `qf-2` closes the list of common formulas by clicking the window title (Escape closes the whole
   window). The colors use 3 and 8: red below 3, orange from 3 to 8, green from 8, and all three show with the
   fake data.
