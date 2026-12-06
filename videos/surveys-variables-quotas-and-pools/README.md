# Surveys: variables, quotas and question pools

**Feature:** `CrestApps.OrchardCore.Surveys`

Three parts of the survey designer that are not questions: the **Variables** tab of Survey Settings (hidden and calculated variables, **From the link**, **Default value**, **Formula**), the **Quotas** tab (**Limit**, **Count responses when**, **When full**, the ending), the page's **Question order** with **Keep its place when the page shuffles**, and **Question Pools** (**Pool name**, **Draw**, **Shuffle**, **Present evenly**, the **Question pool** of a question, and a pool drawn from a **Bank**), then the draw in **Preview**. Question banks themselves are in `surveys-question-banks`; links that set a hidden variable in `surveys-share-links-and-kiosk`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Feature: **Surveys**. Run the recipe **Surveys: samples**: it adds the question bank **General knowledge** that `07-bank` picks.

Seed data (the exact values are in `shots.md` of the content package): the survey **Reader survey** (Blank survey) with three pages, eight questions and two endings, without variables, quotas or pools; those are made on camera.

Clips, in order: `03-variables`, `04-quotas`, `05-order`, `06-pools`, `07-bank`, `08-try`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.

## Notes from the take

- Narration changed in three steps, where the live screen differs:
  - `var-3`: now "Type a Default value, used when nothing sets the variable. After a save, a hidden variable shows From the link: tick it to let the survey's link set the value, such as source equals newsletter." A row made with **Add Variable** has no **From the link** box until the draft is saved and the page reloads (the row template of the view leaves it out), so the take saves the draft first and then ticks the box.
  - `qu-1`: added "Click Save Draft, so that the quota shows its rule." A quota row made with **Add Quota** has no **Count responses when** list until the draft is saved (same cause), so `qu-2` opens the Quotas tab again after the save.
  - `qu-4`: "Leave it on Ending for screened-out respondents to use the survey's own." is now "..., here Enough subscribers." to match the shot list, which picks **Enough subscribers**.
- The survey Reader survey is imported as a draft from a recipe (three pages, nine questions, two endings, **Go straight to the first page** ticked, no variable, quota or pool); nothing about it is shown being typed. The site's front-end theme is the default one.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- The Value of a condition on a Yes or no question is a plain text box, so the quota rule types `true` (Yes).
- Defaults that differ from the shot list: a new pool already has **Draw** 1 and **Shuffle** ticked (the take sets Draw to 2 and only points at Shuffle, then ticks **Present evenly**); the **Bank** row shows on every pool row, with or without a bank.
- `try-1`/`try-2`: Preview opens on the first page; the second preview starts from the designer, off camera, and the take repeats it until the pair of statements differs from the first one.
- Checked on screen: an empty Variables tab shows the hint and **Add Variable**; the placeholders **Code**, **Formula (calculated)**, **Default value**; **Question pool** shows in the Question card once the page has a saved pool; the outline shows the pool icon on the four rows; **Bank** lists **General knowledge**; **Tags**, **Difficulty** and **Most questions** are empty by default.
- Not checked: that the Formula box is required for a Calculated variable; that a quota without a rule counts every completed response; whether the ending list stays usable for **Close the survey** and **Only count**; that bank questions are drawn in Preview before publishing; that a respondent who comes back keeps the same draw; that a response lists its variables.
- Possible bugs seen: the row templates of **Add Variable** and **Add Quota** leave out **From the link** and **Count responses when** (fix: separate PR); **From the link** and **Default value** show for a Calculated variable, where they do nothing; the ending list of a quota has no visible label.
