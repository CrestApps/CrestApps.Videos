# Learning Paths and Required Learning: Notifications, Workflows and Reports

**Feature:** `CrestApps.OrchardCore.Learning.Programs.RequiredLearning` (with
`CrestApps.OrchardCore.Learning.Programs`)

What surrounds learning paths and required learning: the four notifications and the preferences page, the five
workflow events (Learning Required, Required Learning Due Soon, Required Learning Overdue, Required Learning
Exemption Granted, Learning Path Completed) and the two tasks (Require Learning, Grant Required Learning Exemption)
with their editors, the Required learning deployment step, the three data sets of the Learning programs data source
in the Report Builder, and the three permissions. Workflows, deployment plans and the Report Builder themselves are
other videos. The video shows the admin only: no code or configuration files, and no exported file is opened. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-14-learning-programs-and-certifications`, last of the four Programs videos, with fake data
only.

1. `newsite learning Blank`, the recipe **Learning setup**, and the features of `shots.md`, including **Workflows**,
   **Deployment** and **Report Builder**.
2. Seed state S0 and the rules of `shots.md`, "Seed data" (or continue from the end state of
   `learning-required-learning-exemptions-and-team-learning`).
3. Snapshot, narrate, and record the clips in order: `03-notify`, `04-events`, `05-tasks`, `06-deploy`, `07-roles`.

What the recording session did:

- Site: the state `learning-required-learning-exemptions-and-team-learning` leaves (three rules, one exemption, the overdue notices made by one run of the hourly task), plus the empty workflow **Welcome to required learning**, the empty deployment plan **Learning rules**, and the features Deployment and Email Notifications (the notification preferences list the kinds only when a second way to send them is on). All of it made off camera.
- The notifications are read on the site's own Notifications pages (`/notifications` and `/notifications/preferences`), where the user menu leads, as `jamie.chen` and `elena.novak`; opening a notification of the manager leads to Team Learning.
- The workflow editor of this build has no **Add Event** and **Add Task** buttons: events and tasks are picked from the **Activities** list on the left (**Events** and **Tasks** tabs, the **Learning** category), **Apply** saves the draft, and the next activity is added from the **Done** outcome of the one before. `ev-4` reloads the page off camera first (the second panel of a page shows its list of paths as a plain list until the page is loaded again) and deletes the Learning Path Completed event after showing its field.
- Reports: the data sets **Path progress**, **Required learning** and **State per person** of **Learning programs** are shown in the Add data set dialog; `rep-2` uses a second new report with the columns State and Due (the Rule and Person columns show record ids, not names).
- Narration changed where the screen differs: `ev-4` (the field is opened), `task-2` (rule, user id and reason are filled in), `rep-2` (State and Due are dragged to the columns).
