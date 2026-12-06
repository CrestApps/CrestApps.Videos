# Surveys: survey settings and endings

**Feature:** `CrestApps.OrchardCore.Surveys`

**Survey Settings** in the survey designer: the **General** tab with its **General**, **Presentation** and **Navigation** cards, the options of one page in the page editor (**Respondents may go back from this page**, **Time on the page**), the **Endings** tab (title, code, outcome, message, redirect, **Use this ending when**, the default ending), then **Save Draft** and **Preview**. The Scoring tab is in `surveys-quizzes`, the Variables and Quotas tabs and question order in `surveys-variables-quotas-and-pools`, rules in `surveys-logic`. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Feature: **Surveys**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Store visit feedback** with three titled pages, as `surveys-designer-pages-and-questions` leaves it (or made off camera when this video is recorded alone).

Clips, in order: `03-general`, `04-presentation`, `05-navigation`, `06-page`, `07-endings`, `08-save`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.

## Notes from the take

- Narration changed in three steps, where the live screen differs:
  - `save-1`: the clause about **Discard Draft** is cut. The button is not on a survey that was never published, so the step now reads "Click Save Draft at the bottom. Save and Publish is covered in the video on publishing."
  - `save-2`: "The start page shows the title and the introduction, then each page shows its title, the question numbers and the progress bar." is now "The first page shows the survey title, the question numbers and the progress bar." Preview opens straight on the first page (the start page with the introduction is not shown there, even with **Go straight to the first page** unticked).
  - `save-3`: now "Give the lowest rating, pick a purchase and submit. The survey finishes on the second ending, with its own message." The second page asks a required question about the purchase, and **Submit** asks "Submit your answers? You cannot change them afterwards." in a browser dialog (a headless capture does not draw it; the take accepts it).
- Defaults that differ from the shot list: the four Presentation boxes and the Navigation boxes **Respondents may go back** and **Respondents may leave and come back** are already ticked (the take points at them); the survey's first ending already reads "Thank you" / `thank_you` (the take renames it to `thanks`).
- The take adds **Save Draft** at the end of the General, Presentation, Navigation and Endings clips so the changes persist for the next clip; it is not narrated.
- The question rule of the second ending uses the question "How satisfied are you with our service?", whose code `q_satisfied` was set off camera when the survey was seeded.
- A headless browser draws no open drop-down list, so the take picks the options of each list one after the other; the last pick is the one the shot list asks for.
- Checked on screen: the tab order General, Scoring, Endings, Variables, Quotas; the card title **General**; the page option **Respondents may go back from this page** is ticked by default and the card is titled **Page**; the rule builder buttons **Add condition** and **Add group** with the comparison **is at most** for a rating; the Default ending radio button has no label.
- Not checked: that skipping the start page hides the introduction for a real respondent; the allowed hosts behind **After the ending, go to**; what **Forward only, page by page** does together with **Respondents may go back**.
- Possible bugs seen (not fixed): the Default ending radio button has no visible label; the Endings hint mentions "Liquid and {{code}} piping"; the rule builder buttons are in sentence case while neighbours are Title Case; Preview skips the start page.
