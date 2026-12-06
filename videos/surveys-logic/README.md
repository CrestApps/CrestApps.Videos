# Surveys: logic

**Feature:** `CrestApps.OrchardCore.Surveys`

Logic in the survey designer: the **Logic** card of a question (**Shows**: Always, Only when, Unless; the rule builder with **Add condition**, **Add group**, **All of these** and **Any of these**; **And this formula holds**; **Required when**; **Can be answered when**), **Show this choice only when** on a choice, **When the Page Shows** and **Branches** in the page editor, the **Logic Overview** page with **Problems to Fix Before Publishing**, and the rules tried in **Preview**. Endings are in `surveys-settings-and-endings`; variables, quotas and pools in `surveys-variables-quotas-and-pools`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Feature: **Surveys**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Product feedback** (Blank survey) with four pages, seven questions and two endings, without any rule; the rules are made on camera.

Clips, in order: `03-question`, `04-more`, `05-choice-page`, `06-branches`, `07-overview`, `08-try`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips change the survey they record.

## Notes from the take

- Narration changed in two steps, where the live screen differs:
  - `more-2`: added "For a yes or no question, the Value is true for Yes." The Value of a condition on a Yes or no question is a plain text box (a list of choices appears only for choice questions), so the take types `true`.
  - `ov-1`: "...with a line for every rule: what shows when, and where each branch goes." is now "...with lines for the question rules, the page rule, and where each branch goes." The overview does not list the rule of a choice, **Required when** or **Can be answered when**.
- The survey Product feedback is imported as a draft from a recipe (four pages, eight questions, two endings, **Go straight to the first page** ticked, no rule); nothing about it is shown being typed. The site's front-end theme is the default one.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- `ov-3`: the rule builder only offers questions that come earlier, so a rule cannot be made to read a later question on camera. The take moves the page **Support** above **Your product** with the page's up button in a second tab (off camera, then saves the draft), reloads **Logic Overview** to show **Problems to Fix Before Publishing** ("A rule reads the question q_satisfied, which comes later in the survey."), and moves the page back and saves again after the step.
- `try-1`/`try-2`: Preview opens on the first page (no start page); opening Preview again starts a fresh preview. The take starts the second one from the designer, off camera.
- Checked on screen: the builder shows **All of these**, "No conditions: it always applies." and **Add condition** / **Add group** even with **Shows** at Always; the comparison list is the same for every question type (17 entries, from **is** to **has at most this many chosen**); the summary under a choice reads **Show this choice only when**; **Go to** lists "Page: ..." and "Ending: ..." entries, only pages after the current one, no groups; **Add condition** is disabled on the first page (nothing earlier to read); the menu item is **Logic** and the page **Logic Overview**; **Add Branch** and **Add Pool** are Title Case.
- Not checked: that a hidden question loses its answer when the rating is raised again.
- Possible bugs seen (not fixed): a Yes or no question has no list of choices in the rule builder, so an author must type `true`; **Logic Overview** leaves out the choice rules, **Required when** and **Can be answered when**; an ending without a rule reads "ends the survey when always"; the rule builder buttons are in sentence case next to Title Case buttons; the menu item **Logic** and the page **Logic Overview** have two names.
