# Report Builder columns and sorting

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why a column's settings matter, how dimensions and measures work, and every setting of a column under
**Properties**: **Aggregate** (None, Count, Count distinct, Sum, Average, Minimum, Maximum, Median) on numbers and
on text, **Number of rows**, **Transform** for dates, text and numbers, **Header**, **Format** with its common
formats, **Hide from tables** and the **Field** name; then moving and removing columns on the shelf, **Sort** with
several sorts, and **Top rows**. **Show as**, **Colors** and the **Rows** shelf are in their own videos. The video
shows the admin only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`) and import the report **Activities by
   campaign and agent** (`seed-designs.json`: **Tools > Deployments > JSON Import**, a `ReportDesigns` step),
   published. The seed script writes the Contact Center queue and verification tables, so enable those features
   first (see the README of `videos/report-builder`). Copy `App_Data` aside.
3. Narrate, then record `03-measures`, `04-transforms`, `05-format` and `06-sort` in this order, in one take from the
   copy of step 2: each continues from the draft the clip before left. Chapters `01`, `02` and `07` are slides.
   Type `contact` (not `contact id`) in **Search fields**: the data pane redraws while the search is typed and
   drops the space. The preview sits below the shelves, so the clips scroll the middle column to show the rows
   where the narration talks about them. `seed-designs.json` holds the report of step 2.
