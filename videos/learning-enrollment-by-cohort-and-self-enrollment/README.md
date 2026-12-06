# Enrollment by Cohort and Self Enrollment

**Feature:** `CrestApps.OrchardCore.Learning.Cohorts`

The two ways people get into a course without a training manager enrolling them one by one. Enrollment by
Cohort: making a cohort under Content, Cohorts, linking it to a course with the Cohorts card, and what happens when
people join and leave. Self Enrollment: the Enroll button of an open course, the Enrollment key box, Ask to Enroll for
a course that needs approval, prerequisites, and the message of a closed course. The video shows the admin and the
learner's pages only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, from its `seeded` snapshot (see `shots.md`, "Seed
data"), with fake data only, so it needs no mask script.

1. `restore seeded`, `startsite`. Turn on **Enrollment by Cohort** (`CrestApps.OrchardCore.Learning.Cohorts`) under
   Tools, Features, and `snap seeded-cohort`: no cohort exists yet.
2. Record `03-cohort`, `04-link` and `05-change` as `admin`, each from the state the one before left. On camera the
   cohort **Warehouse Team** is made with Marcus Hill and Daniel Okafor, linked to **First Aid Refresher** (the **Cohorts**
   card of the course editor, **Publish**), then Sofia Reyes joins and Daniel Okafor is removed, which withdraws his
   enrollment.
3. Record `06-self`: the first step is signed out (the recorder clears the cookies before the capture starts), then it
   signs in as `marcus.hill` and `jamie.chen` off camera. Record `07-key` as `jamie.chen`, then `sofia.reyes`; the
   clips use the passwords of the batch (`Password1!`).
4. `restore seeded` afterwards.

