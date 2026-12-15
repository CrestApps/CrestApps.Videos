# Report Builder dashboards

**Feature:** `CrestApps.OrchardCore.Reports.Builder`

Why a dashboard needs several queries, using one (click an agent, a queue or a day, Ctrl-click, **Clear selection**),
several queries and **Add query**, containers (title, width, height, the visual's **Container** setting), **When
clicked** (**Pick the value of**, **Filter these visuals**) and the Excel and PDF export that keeps the containers. The
video shows the admin only: no code or configuration files. This is the next version of the published video of the
same slug. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Start from the site of `videos/reports-run-and-export` (fresh Contoso site, the Reports features, the CRM starter
recipe and the fake data of `seed-reports-data.py` in that folder; behind a dead proxy).

1. Turn the Report Builder on and import `seed-reports.json` of this folder on `public/main` (the **Call dashboard**)
   with **Tools > Deployments > JSON Import**. Copy `App_Data` aside.
2. Record `03-run`, `04-queries`, `05-containers`, `06-clicks` and `07-export` in this order. Nothing is published.
   `07-export` saves the Excel and PDF files to `shots/downloads/` for the `07-files` slides.
3. Keep the `youtube` block and history of `video.json` on `public/main`.

The recording session completes this section with what it actually did.

## What the recording session did

- Recorded on a Blank site (Contoso) with the Omnichannel CRM starter recipe, the five demo staff users and
  `reports-run-and-export/seed-reports-data.py` (450 calls over the last 45 days), then the **Call dashboard** from
  `seed-reports.json` imported with Tools > Deployments > JSON Import. Nothing is published by the clips: `04-queries`
  adds and removes a query and `05-containers` a container, each leaving an unpublished draft, and the site is restored
  between takes.
- The Contact Center agent bar ("Offline") is hidden by a style rule in the init script (outside the repository), as
  in `reports-run-and-export`.
- The Excel workbook and the PDF are saved by `07-export` to `shots/downloads/`; `slides.py` draws the first
  worksheet and the first PDF page from them in the `07-files` slides.
- Agents show their user names (`maria.lopez`), as the seed data creates them.
