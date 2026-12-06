# Surveys: choice and text questions

**Feature:** `CrestApps.OrchardCore.Surveys`

The settings card of each choice and text question type in the survey designer: **Single Choice Settings**, **Multiple Choice Settings**, **Yes or No Settings**, **Ranking Settings**, **Short Text Settings**, **Long Text Settings**, **Multiple Text Settings** and **Contact Information Settings**, then the **Validation** card, and the same questions in **Preview**. The number, rating, grid and date types are in `surveys-question-types-numbers-grids-and-more`; file upload, signature, text block, hidden and calculated values and the quiz types in `surveys-question-types-files-content-and-advanced`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **Attachments**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Member sign-up form** (Blank survey) with eight questions on two pages, made off camera so each clip only opens a question and shows its settings card.

Clips, in order: `03-choice`, `04-yesno`, `05-text`, `06-contact`, `07-validation`, `08-preview`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips change the survey they record.

## Notes from the take

- No narration was changed: every step matches the live screen.
- The survey Member sign-up form is imported as a draft from a recipe (two pages, eight questions, the values of the seed table); nothing about it is shown being typed.
- The site's front-end theme is **The Default Theme** (set as current, off camera) so the preview looks like a real page; on the Blank site without a theme the respondent page is plain unstyled HTML and the buttons and move arrows of the question types do not show.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- The **Columns** field stays visible for Buttons, drop-down and Image tiles, and its hint speaks of radio buttons only (possible bug, unchanged).
- With **A consent check box** the preview shows the question text next to the box, not **Label of yes** (I agree); the labels apply to the other ways to show the question.
- The Validation card shows on Short text and Long text; the Expect value An e-mail address does not stop the preview from sending the page (the form has no browser validation), so the written message shows under the question next to the built-in "Enter a valid e-mail address."
- The line about the right keyboard on a phone (Expect) was not checked on a phone.
- Possible bugs seen: the Columns field above.
