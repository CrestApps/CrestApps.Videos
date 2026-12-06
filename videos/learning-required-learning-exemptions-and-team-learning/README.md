# Required Learning: People, Exemptions and Team Learning

**Feature:** `CrestApps.OrchardCore.Learning.Programs.TeamLearning` (with
`CrestApps.OrchardCore.Learning.Programs.RequiredLearning`)

Where each person stands under a required learning rule: the People page with its states and filter, exempting a
person with a reason and an evidence file and taking the exemption back, the learner's My required learning page
and notifications, and Learning, Team Learning for managers. Adding and running rules is the
`learning-required-learning` video. The video shows the admin and the learner pages only: no code or configuration
files. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-14-learning-programs-and-certifications`, after `learning-required-learning`, with fake
data only.

1. `newsite learning Blank`, the recipe **Learning setup**, and the features of `shots.md`; add **See the required
   learning of the people who report to you** to the Training Manager role.
2. Seed state S0 and the rules of `shots.md`, "Seed data" (or continue from the end state of
   `learning-required-learning`), including the overdue rule **Privacy Essentials This Quarter** and a small fake
   PDF `fabrikam-safety-certificate.pdf` to attach as evidence.
3. Snapshot, narrate, and record the clips in order: `03-people`, `04-exempt` (as `admin`), `05-learner` (as
   `daniel.okafor`), `06-team` (as `elena.novak`, then `admin`).

What the recording session did:

- Site: the state `learning-required-learning` leaves, plus the rule "Privacy Essentials This Quarter" (Data Privacy Essentials for Warehouse Staff, due in November, Tell the manager `0`, Save and Run Now), one lesson of Workplace Safety Basics viewed by Jamie, and the Training Manager role granted the permission to see the required learning of the people who report to you (the Learning roles recipe gives it none). One run of the hourly task (the Required Learning task of Background Tasks, with the feature on only for that run) made the overdue notices of Daniel and of the manager. All off camera.
- The evidence file (`fabrikam-safety-certificate.pdf`) was made for the recording and is not in the folder.
- `ex-4`: Take the Exemption Back asks for a browser confirmation, which the capture does not draw; the menu entry is shown and the menu is closed without taking the exemption back, so Daniel stays exempt for the next clips.
- `my-3` and `team-3` open the Notification Center from its address (`/Admin/Notifications`) because the learner and manager see it from the bell of the toolbar.
- `team-4`: the sign-in changes to the administrator off camera; the administrator has no staff record, so the page shows its note.
- Narration: not changed.
