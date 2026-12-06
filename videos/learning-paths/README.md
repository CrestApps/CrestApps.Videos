# Learning Paths: Courses in Order

**Feature:** `CrestApps.OrchardCore.Learning.Programs`

Why courses are put in order, how course sets, stages and the People page fit together, and how to use a learning
path: build one from course sets (Every course, Any one course, At least; joined by Then, And and Or), let people
start it themselves, link it to a cohort, start a person by user name and follow stages and states on the People
page, and what a learner sees on the path's page and on My required learning. Requiring a path of a group is the
`learning-required-learning` video. The video shows the admin and the learner pages only: no code or configuration
files. The title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-14-learning-programs-and-certifications`, with fake data only (Contoso and made-up
people), so it needs no mask script.

1. `newsite learning Blank`, then run the recipe **Learning setup**.
2. Enable **Learning Paths**, **Required Learning**, **Team Learning**, **Enrollment by Cohort** (with Cohorts) and
   **My Account** (ids in `shots.md`).
3. Seed state S0 of `shots.md`, "Seed data": the six users, the five courses, Sofia Reyes's completed course, the
   cohort Warehouse Team, the audience, the staff records and the path Warehouse Onboarding. The path **Safety
   Essentials** is made on camera.
4. Snapshot, narrate, and record the clips in order: `03-build`, `04-cohort`, `05-people`, `06-learner`. Keep the end
   state: the required learning videos build on it.

What the recording session did:

- The site is made over HTTP with scripts (never the content of the video): the recipe **Learning setup**, the features
  of `shots.md`, TheTheme as the site theme (a Blank site has none, so learner pages would be unstyled), the six people
  with their roles, the five courses (Workplace Safety Basics has three lessons, the others one; the lessons are placed
  in the course's sections, otherwise the player lists none), Sofia Reyes completing Workplace Safety Basics (opening
  the two lessons and confirming the policy), the cohort Warehouse Team (Sofia, Daniel), the audience Warehouse Staff,
  the six staff records with Elena Novak as manager, and the path Warehouse Onboarding. The site time zone is Pacific.
- The clips run in one go (`03-build` makes Safety Essentials, `04-cohort` links Warehouse Onboarding, `05-people`
  starts marcus.hill, `06-learner` signs in as jamie.chen off camera). The People page has no link in the admin, so
  `05-people` opens its address.
- Only two of the lessons of Workplace Safety Basics are the ones of the shared base (Welcome to the Course,
  Report a Hazard, Safety Policy); the video and file lessons need uploads and no clip of this video shows them.
