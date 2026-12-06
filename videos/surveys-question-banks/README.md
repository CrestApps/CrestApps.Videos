# Surveys: question banks

**Feature:** `CrestApps.OrchardCore.Surveys` (and `CrestApps.OrchardCore.Surveys.Qti` for the QTI chapter)

**Surveys**, **Question Banks**: creating a bank (**Add Question Bank**), the bank list and its row menu, the permissions **Manage question banks** and **View question banks**, adding a question with the **Question Bank** card (**Tags**, **Difficulty**, **Retired**, revisions), the question list with its search, filters and bulk actions (**Retire**, **Restore**, **Move to another bank**, **Delete**), **Import** from a CSV file or an Excel workbook with **Check the File**, the **QTI Question Import** feature, and drawing from a bank with **Add Pool** in the **Question Pools** card of a page. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **QTI Question Import** (it needs **Media**). Run the recipe **Surveys: samples** for the bank **General knowledge** and the sample surveys.

Seed data (the exact values and the two import files are in `shots.md` of the content package): the bank **Product knowledge** with five questions (one retired), a second empty bank **Archive**, and a draft survey **Safety refresher** with one page to add the pool to. The bank **Workplace safety** is created on camera.

Clips, in order: `03-create`, `04-questions`, `05-organize`, `06-import`, `07-qti`, `08-pool`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.

## What the recording did

Site: the seeded site described above, without the front-end theme (the pool clip ends on the respondent's first page only).
Bank **Workplace safety** was created on camera. Its first question, a Single choice **What do you do first when the fire alarm sounds?** (code `q_alarm`, two choices, tag `fire`, difficulty **2 - Easy**), was saved twice to show **Revision 1** and **Revision 2**; the right answer is not set. The **Add Choice** button of the bank's question editor does not work in this build, so the two choices are the ones the editor opens with. Five more questions came from a CSV file on **Import** (the sixth row, type "Hologram", is refused). The QTI clip imports one choice item and then checks an adaptive item, which is refused. The pool clip adds a pool **Safety draw** (Draw 3) over the bank **Workplace safety**, tag `fire`, publishes, and opens the survey's web link: it shows the survey's own question and three drawn bank questions.
Not shown: **Excel workbook** import, **Most questions** and **Difficulty** of a pool, **Present evenly**, and the **Shuffle** box was ticked and cleared again.
