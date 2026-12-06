# Surveys: publish and versions

**Feature:** `CrestApps.OrchardCore.Surveys`

Why a survey has a draft and numbered versions, **Save and Publish** and the publish page (**First Version**, **Fix These Problems Before Publishing**, **Check These Before Publishing**, **Changes Since Version**, the box for changes that affect existing answers, **Notes**, **Publish Version**), the **Unpublished changes** badge, the **Versions** page with **View**, **Compare With Draft** and **Restore to Draft**, **Discard Draft**, the publish permissions, and **Preview**. The video shows the admin and the survey preview only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys**. Run the recipe **Surveys: samples** so the survey list is not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Delivery feedback** made from the template Customer satisfaction and never published. Between the clips, off camera: two responses on Version 1, then draft changes that give one problem (a number question with its smallest value above its largest), one warning (shuffled pages with a branch) and a removed question; later one reworded question for the comparison.

Clips, in order: `03-first`, `04-checks`, `05-changes`, `06-versions`, `07-restore`, `08-preview`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: every clip changes the survey.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme, **The Default Theme** as the front end (the preview and survey pages are styled); feature **Surveys**; the recipe **Surveys: samples**. The survey **Delivery feedback** is made from the template Customer satisfaction and is never published before `03-first`.
- Between `03-first` and `04-checks`, off camera, in the draft: the third question (comment box) is removed; the question "How many days did the delivery take?" (a number with the smallest value 10 and the largest 1) is added; three more pages (Driver, Packaging, Anything else) each get one short-text question; a branch is added to the first page; the page order is set to shuffle. This gives the problem "The smallest value of question q3 is more than its largest value." and the shuffle warning that `04-checks` shows. The clip then fixes the values and publishes version 1 ("First version" notes); two responses are sent to the public link off camera so the Versions page counts 2 responses for version 1.
- `05-changes`: shows the list of changes since version 1; the warning sign and the checkbox are ticked, notes "Delivery days added, comment box removed" are typed and **Publish Version 2** is clicked.
- Before `06-versions`, off camera, the first question of the draft is reworded ("How satisfied are you with the delivery?") so **Compare With Draft** has one changed question to show.
- `07-restore`: **Restore to Draft** copies version 1 into the draft **without a confirmation dialog** (the link's message "Copy this version into the draft? Unpublished changes in the draft are replaced." is never shown); the clip therefore shows the green notice at once. **Discard Draft** does ask ("Replace the draft with the published version? Your unpublished changes are lost.") and the clip confirms it.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear; no key, token or secret.
