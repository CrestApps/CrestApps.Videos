# Surveys: files, signatures, text blocks and advanced questions

**Feature:** `CrestApps.OrchardCore.Surveys`

The settings card of the question types that are more than a question: **File Upload Settings**, **Signature Settings**, **Text Block Settings**, **Hidden Value Settings**, **Calculated Value Settings**, and the quiz types **Matching Settings**, **Fill in the Blanks Settings** and **Choose the Missing Words Settings**, then the same questions in **Preview**. Points, right answers and feedback of the quiz types are in `surveys-quizzes`; variables in `surveys-variables-quotas-and-pools`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **Attachments** (the File upload type needs it). Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Equipment order form** (Blank survey) with ten questions on two pages and the hidden variable `source`, made off camera so each clip only opens a question and shows its settings card.

Clips, in order: `03-files`, `04-block`, `05-hidden`, `06-calc`, `07-quiz`, `08-preview`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.

## Notes from the take

- Narration changed in two steps, where the live screen differs:
  - `cv-2`: "...See the value, which shows the result on the page as they answer." is now "...See the value, which shows the result to the respondent." In Preview the value does not show while the respondent types: the respondent page has an empty output for it and no script fills it in, even after the page is sent and opened again.
  - `pre-1`: "The order total changes as you type a quantity, and the signature is drawn with the mouse." is now "Type a price and a quantity, and draw the signature with the mouse." Preview shows no total for the same reason.
- The survey Equipment order form is imported as a draft from a recipe (two pages, ten questions, the variable `source` with **From the link** ticked); nothing about it is shown being typed.
- The site's front-end theme is **The Default Theme** (set as current, off camera) so the preview looks like a real page.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- Saving the File upload question with **Allowed file types** filled makes the respondent page fail ("An error occurred while executing this request"): the editor posts its empty boxes as null entries and the page cuts the null. Fix: CrestApps/CrestApps.OrchardCore#1483, not merged when this was recorded. The take ran on a build without it, so the null entry was removed from the stored survey off camera before the Preview clip. Record the Preview clip on a build with the fix, or do the same.
- Defaults that differ from the shot list: the Signature height is already 160 (the take retypes it), and **Show the answers in a random order** of the Matching question is already ticked (the take points at it).
- The File upload card shows three more empty **Allowed file types** boxes after each save (same cause as the bug above).
- Not checked: that the Files group is missing from the Add a Question window when Attachments is off; that the site limit **Largest upload** caps the question's value; that a link with `?source=newsletter` fills the hidden value; the drag-in-the-blanks way of showing **Choose the missing words** (the take leaves A drop-down in each blank).
- Possible bugs seen: the null entry above; the calculated value not showing in Preview (not fixed); the Text block has two fields named **Text** in one editor (the Question card and **Text Block Settings**).
