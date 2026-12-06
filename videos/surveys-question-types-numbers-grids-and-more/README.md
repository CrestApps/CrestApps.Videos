# Surveys: number, rating, grid and date questions

**Feature:** `CrestApps.OrchardCore.Surveys`

The settings card of each measuring question type in the survey designer: **Number Settings**, **Slider Settings**, **Constant Sum Settings**, **Rating Settings** (with the **Net Promoter Score** and **Customer satisfaction** questions of the Add a Question window), **Matrix Settings**, **Drop-Down Matrix Settings** and **Date and Time Settings**, then the same questions in **Preview**. The choice and text types are in `surveys-question-types-choice-and-text`; file upload, signature, text block, hidden and calculated values and the quiz types in `surveys-question-types-files-content-and-advanced`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Feature: **Surveys**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Workshop feedback** (Blank survey) with seven questions on two pages, made off camera so each clip only opens a question and shows its settings card.

Clips, in order: `03-number`, `04-sum`, `05-rating`, `06-matrix`, `07-date`, `08-preview`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips change the survey they record.

## Notes from the take

- No narration was changed: every step matches the live screen.
- The survey Workshop feedback is imported as a draft from a recipe (two pages, seven questions, the values of the seed table); nothing about it is shown being typed. Its Number and Date questions keep their default settings, and the Constant sum starts at a Total of 100 (the field is not empty, as the shot list expected).
- The site's front-end theme is **The Default Theme** (set as current, off camera) so the preview looks like a real page.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- **Every row must be answered** of a new matrix is already ticked, so the take points at it instead of ticking it. A retake unticks it off camera before the clip starts, so keep the box ticked there.
- In **Preview** a slider shows the check box "Use this value as my answer" under the track; moving the slider ticks it.
- The preview of the constant sum shows the running total in red until it reaches 100, then in green.
- Not checked: that a number outside Smallest value and Largest value is refused, that a preview refuses a date outside Earliest and Latest, and what saving a Rating with a Highest value above 11 does (the view accepts up to 20, the hint says at most 11 values). The take does not touch them.
- Possible bugs seen: the Number card says **Smallest value** and **Largest value** where the Slider and Rating cards say **Lowest value** and **Highest value** (wording only, unchanged).
