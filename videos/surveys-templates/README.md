# Surveys: templates

**Feature:** `CrestApps.OrchardCore.Surveys`

Why templates, the **Survey Templates** list under **Surveys**, **Templates** with its badges and search, **Save as a Template** from a survey's row menu and the **Add Template** form (**Title**, **Technical name**, **Description**, **Kind**, **Icon**, **Position**, **Copy questions from**), starting a survey from the template, **Edit** and **Delete**, and the **Survey Templates** and **Surveys** steps of a deployment plan. The video shows the admin only: no code or configuration files, and the definition box of the template form stays out of the frame.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy.
Features: **Surveys** and **Deployment**. Run the recipe **Surveys: samples** so the survey list is not empty.

Seed data (the exact values are in `shots.md` of the content package): the survey **Store visit feedback** made from the template Customer satisfaction, the throwaway template **Old lunch poll** that is deleted on camera, and an empty deployment plan **Surveys to production**. The template **Store visit** and the survey **Store visit, Main Street** are made on camera.

Clips, in order: `03-list`, `04-save`, `05-use`, `06-edit`, `07-deploy`. Copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take: the clips add and delete templates.

### What the December 2026 recording did

- Site: setup recipe **Blank**, site name **Contoso**, Blue admin scheme; features **Surveys** and **Deployment**; the recipe
  **Surveys: samples** (surveys Customer satisfaction, Net Promoter Score and General knowledge quiz). The six templates that
  come with the site (Customer satisfaction, Net Promoter Score, Employee engagement, Event feedback, Quiz, Poll) are listed.
- Seed, off camera: the survey **Store visit feedback**, started from the template Customer satisfaction (three questions, not
  published); the template **Old lunch poll** (description "Where should the team eat?", kind **Poll**, icon `fa-solid fa-utensils`,
  position 90, no questions), which `06-edit` deletes; the empty deployment plan **Surveys to production**.
- `03-list`: the list is in the List layout; the date is a badge (tooltip **Last modified**). Search `poll` keeps **Poll** and
  **Old lunch poll**.
- `04-save`: the row menu of a survey offers **Save as a Template**; the form arrives with Title and Kind filled in. The
  **Definition (JSON)** box is hidden by the recorder (a style on the page), so no code shows; saving without touching it gives a
  template with 3 questions. The new template (position 5) is listed first.
- `05-use`: Add Survey shows the tile **Store visit** right after **Blank survey** (position 5); the survey made from it opens in
  the designer with the three questions of Customer satisfaction.
- `06-edit`: **Copy questions from** is a native list (the chosen value, **No survey: start empty**, is shown, not the open list);
  the Questions card hint reads "The template has 3 questions. To change the questions, create a survey from the template, design it,
  then add it as a new template with Copy questions from."; the delete dialog is "Remove this template? Surveys made from it keep
  their questions." with **Cancel** and **Ok**.
- `07-deploy`: the steps **Survey Templates** (Export all cleared, **Store visit** and **Quiz** chosen) and **Surveys** (Export all,
  **Include link tokens and passwords** left clear) are added to the plan; the plan is not run.
- Checked the finished video with OCR (the on-screen text of every frame): only fake names and example addresses appear;
  no key, token or secret.
