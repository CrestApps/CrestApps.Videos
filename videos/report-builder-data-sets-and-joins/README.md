# Report Builder data sets and joins

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why a report needs joins, and how to work with data sets: the **Add Data Set** window (**Filter**, **All**, the data
sources, **Related**, **Added** and **Add again**), a data set's card in the **Data** pane (**Base**, the type signs,
**Remove data set**), a join the builder makes for you, a join it suggests and you check (**Matching columns**, **Add
matching columns**, the **Joins** row and its red **Not joined yet**), the **Data model** tab (cards, key columns,
lines, badges, dragging a column onto another), and the four join types with what each keeps. The video shows the
admin only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

Fake data only; the site runs behind a dead proxy and needs no mask script.

1. Set up a site as in `videos/report-builder-visuals` step 1 (the **Blank** recipe, site name **Contoso**, SQLite,
   user `admin`, the Blue admin scheme, the Reports and Contact Center features, the **Omnichannel CRM starter**
   recipe, the five fake users and the fake activities of `videos/reports-run-and-export/seed-reports-data.py`).
2. Import `seed-reports.json` (Tools, Deployments, JSON Import, signed in as `admin`): the published report
   **Activities per agent** that `06-types` changes. Copy `App_Data` aside.
3. Narrate, then record `03-add`, `04-join`, `05-model` and `06-types` in this order, in one take: `03-add` starts the
   report **Activities with contacts** as a draft, `04-join` and `05-model` continue it, and `06-types` works on
   **Activities per agent**. Chapters `01`, `02` and `07` are slides. The recorder collapses the **Columns and
   filters** section before `06-types` (so the preview shows the rows of each join type) and opens it again for the
   last step.

The builder suggests a join pair it cannot know is right (**Users** with **Contact** matches **User id** to
**Owner**): the video shows it as it is, then fixes the pair, so the take must not change that.
