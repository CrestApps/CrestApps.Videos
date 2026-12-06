# Surveys: translations

**Feature:** `CrestApps.OrchardCore.Surveys`

Why a survey is translated instead of copied, the **Translations** page of a survey (**Translate into**, the cards **Survey**, **Pages**, **Questions**, **Choices**, **Rows** and **Endings**), saving translations in the draft and publishing them, the **Language** of a collector link and what a respondent sees, the **Translation file** with **Export** and **Import**, and the **Out of date** and **Check** badges with **Mark current**. The video shows the admin and the public survey page only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **Localization**, with the cultures en-US (default) and fr-FR. Run the recipe **Surveys: samples**.

Seed data (the exact values are in `shots.md` of the content package): a snapshot with one culture for the first step, then fr-FR added; a translated export file of **Net Promoter Score** and one reworded question in that survey for the import clip; one reworded question in **Customer satisfaction** after it was published in French, for the Out of date badge.

Clips, in order: `03-open`, `04-translate`, `05-publish`, `06-file`, `07-current`. The off-camera edits between clips are listed under Seed data. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme, **The Default Theme** as the front end (the survey pages of the
  clip `05-publish` are styled); features **Surveys**, **Deployment** and **Localization**; the recipe **Surveys: samples**. The cultures are
  en-US (default) and fr-FR; `03-open` removes fr-FR from **Settings**, **Localization**, **Cultures** off camera to show the notice
  "The site has only one culture. Add cultures in Configuration, Settings, Localization to translate this survey.", then adds it back.
- `03-open`: the list **Translate into** offers only **français (France)** (the default culture is left out); the hint counts
  "0 of 7 texts are translated". Customer satisfaction has seven texts: the title, the introduction, the page, two questions and the
  title and text of the ending (no choices and no rows, so the cards **Choices** and **Rows** do not exist; the narration describes them).
- `04-translate`: the title, the page and the first question are typed on camera, the other four texts are filled at once; **Save** shows
  "The translation has been saved in the draft. Publish the survey to show it to respondents." and the hint "7 of 7 texts are translated".
- `05-publish`: saving a translation makes the header show **Unpublished changes**; the publish page lists one change, "Changed survey
  settings ... translations". **Publish Version 2** lands on the **Collect Responses** page. The collector's **Language** field takes `fr-FR`;
  the link then shows the title, the introduction, the questions and the ending in French; the buttons (**Start**, **Submit**) and the rating
  labels stay English (they are not survey texts), and the title above the questions stays "How did we do?".
- `06-file`: the file `net-promoter-score.fr-FR.json` is made off camera from the export of Net Promoter Score (five texts, all translated) and
  put in the folder named by `VIDEO_UPLOAD_DIR` (outside the workspace, never committed); the second question is then reworded in the draft
  ("What is the main reason for the score you gave?"), so the import says "4 texts were imported" and warns that "1 texts were left out because
  their original text has changed since the file was exported". **Export** is a link that downloads the file; the download is not shown.
- `07-current`: the question "What could we do better?" of Customer satisfaction is reworded in the draft off camera ("What should we do better?");
  its French text then carries **Out of date** and the warning "1 translations are out of date". **Mark current** and **Save** clear both. The
  **Check** badge cannot be produced on a fresh site: it is narrated, not shown. **Translate with AI** (Surveys AI) is off: named, not shown.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.
