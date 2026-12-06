# Learning Coursework: Work Learners Hand In

**Feature:** `CrestApps.OrchardCore.Learning.Coursework`

Why some work has to be handed in and read, how the coursework item, the rubric and the hand-in fit together, and how
to set them up: a rubric with criteria, levels and points; a Coursework course item with its due date, what learners
hand in and handing in again; the Late work card (penalty a day, largest penalty, closing); the Files card (types,
size, count); the Grading card (rubric or points) and when the item completes; and the learner's panel in the course
player, from the rules to **Hand In** and **Hand In Again**. Grading, returning, regrading and sign-off are the
`learning-coursework-grading` video. No code or configuration files are shown. The title, description and tags
YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-13` (see `_coverage/W8-seed.md`), after the two class videos, with fake
data only.

1. The site: Blank, **Contoso**, Pacific time, recipe **Learning setup**. Enable **Learning Coursework**
   (`CrestApps.OrchardCore.Learning.Coursework`); it turns on **Learning Gradebook** and **Learning Assessments**.
2. Seed of `shots.md`, "Seed data": the six people, Workplace Safety Basics with its lessons, Priya Patel as
   instructor, and the four active enrollments. The rubric **Report Rubric** and the coursework **Hazard Walk
   Report** are made on camera.
3. Snapshot, narrate, and record the clips in order: `03-rubric`, `04-coursework`, `05-rules`, `06-grading` (as
   `admin`), `07-handin` (as `jamie.chen`). Keep the end state and do the "off camera afterwards" list:
   `learning-coursework-grading` builds on it.

The recording session completes this section with what it actually did.

### What the December 2026 recording did

Recorded on the Learning site of batch `2-13` (port 5503) as the third of the eight Learning videos, from the end state
of `learning-class-registration-and-attendance`, with fake data only.

- Enabled **Learning Coursework** after the class videos; it turned on Learning Gradebook and Learning Assessments, so the
  admin menu gained **Grade Scales**, **Gradebook** and **Grading** under Learning.
- The learner pages use the theme **The Default Theme**; the admin uses the Blue scheme. The people have display names
  (feature `CrestApps.OrchardCore.Users.DisplayName`).
- On camera: the rubric **Report Rubric**, the coursework **Hazard Walk Report** (made from the course's **New** menu) and
  Jamie Chen's hand-in with the text and a one-page PDF named `hazard-walk-photos.pdf` that the recorder writes itself.
- Off camera after publishing: the coursework is placed in the course outline (section **On the Floor**), because a new
  item is not shown to learners before it is in the outline. At the end of the hand-in clip the due date moves to
  yesterday and Daniel Okafor opens the item to show the "due date has passed" warning.
- The editor of the coursework is one long form. Each later clip opens a new coursework again and fills what the earlier
  clips filled before the capture starts, so every clip shows only its own cards being filled.
- The site's limits read 50 MB and 20 files (the hints under **Largest file** and **Most files**).
- Checked the finished video with OCR (the on-screen text of every frame): no address, key, token or secret appears.
