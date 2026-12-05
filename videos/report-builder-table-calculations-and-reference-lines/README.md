# Report Builder table calculations and reference lines

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why a total is rarely the last question, where **Show as** and **Reference lines** are, and how to show a measure as
**Percent of total**, **Rank** and **Running total** (from the column's menu and under **Properties**), keep the plain
count beside the calculation, read the **Total** row, show the change over time with **Difference from previous**
and **Percent difference from previous**, name the column with a **Header** and give its percentages a **Format**,
choose what a calculation runs over in a cross-tab with **Compute along** (**Down the rows**, **Across the columns**,
**Over the whole table**), and draw reference lines on a chart with **Add reference line**: **Line at** Average,
Median or Constant, **Of**, **Value** and **Label**. The video shows the admin only: no code or configuration files.
The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, made-up staff users and contacts); the site runs behind a dead proxy, so no provider is
contacted and the video needs no mask script.

1. Start from the site of `videos/reports-run-and-export` (its README on `public/main`): the **Blank** recipe, site
   name **Contoso**, the Reports features, the **Omnichannel CRM starter** recipe and the fake data of
   `seed-reports-data.py` in that folder (run it the day you record: its activities cover the last 45 days).
2. Enable **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`).
3. Import the three reports that `shots.md` describes under "Seed data" (**Activities by status**, **Activities per
   week** and **Statuses by channel**) with **Tools > Deployments > JSON Import** (a `ReportDesigns` step),
   published. Copy `App_Data` aside.
4. Narrate, then record `03-show-as`, `04-change`, `05-compute-along` and `06-lines`. Each clip changes a report as
   an unpublished draft: `04-change` and `06-lines` use the same report, so record them in this order, and restore
   the copy before recording a clip again. Chapters `01`, `02` and `07` are slides.

   The seed script writes the Contact Center queue and verification tables, so enable those features first (see the
   README of `videos/report-builder`). `seed-designs.json` holds the three reports; the count columns have no
   **Header**, so a calculation names its column (**% of total Number of rows**, **Change in Number of rows**), and
   the second count of **Activities per week** keeps no header. The reports are opened by their address
   (`/Admin/reports/builder/edit/<id>`: `activities-by-status`, `activities-per-week`, `statuses-by-channel`).
5. `04-change` and `06-lines` use the same report, each a draft the clip before left: restore the copy before
   recording either again, and record `04-change` again before `06-lines`. `rl-2` picks **Median** and goes back to
   **Average**. While `rl-3` types the constant, the Preview shows a short warning that a line needs a value; it
   goes when the value is typed.
