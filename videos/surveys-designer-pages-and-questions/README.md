# Surveys: the designer

**Feature:** `CrestApps.OrchardCore.Surveys`

The survey designer: the **Pages and Questions** outline and the **Editor**, **Add Page** and the page editor (**Title**, **Code**, **Description**), the **Add a Question** window, the **Question** card (**Text**, **Code**, **Description**, **Placeholder**, **An answer is required**), the **Choices** card (every option of a choice row, random order, **Carry forward from**), the **Rows** card, moving, duplicating and deleting, and **Save Question**, **Save Page** and **Save Draft**. The settings of each question type, logic and scoring have their own videos. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **Attachments**. Run the recipe **Surveys: samples** so the lists are not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Store visit feedback** made from the template **Customer satisfaction** (the previous video creates it). Everything else is typed on camera.

Clips, in order: `03-pages`, `04-question`, `05-choices`, `06-rows`, `07-arrange`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips change the survey they record.

## Notes from the take

- One narration change: in the question step the hint on screen reads "Use {code} ..." with single braces (the piping syntax of the runtime), so the line says "in braces", not "in double braces".
- Dragging a question to a position inside a page does not work in the product (every drop lands at the end of the page, a bug of the outline's drop handler; fix: CrestApps.OrchardCore PR 1481). The take drags the matrix question onto the next page and back, then uses **Move Up**, which both work as narrated.
- The delete and discard questions of the designer are the browser's own windows, which the capture does not draw: the take answers them off screen (the unsaved changes prompt is cancelled).
- A new Multiple choice or Matrix question starts with two sample choices (Option 1, Option 2) and a Matrix with two rows; the take renames them.
- A new question's text starts as "New question" and its code as q4, q5 ...; the take replaces both.
- The row icon for a rule or a pool is not shown: the survey has none.
- **Carry forward from** lists the earlier questions by code and text (for example "q_bought: What did you buy today?"); the second list is on screen from the start.
- Preview opens the respondent page in the same tab; on the Blank site it is unstyled (the site has no front-end theme).
- The take ends with the survey Store visit feedback on three pages (Your visit, Your purchase, More detail), still a draft; the next videos continue from it.
- Possible bugs seen: the drag bug above; the title of **Save Question** says "Save draft at the bottom of the page" while the button reads **Save Draft**.
