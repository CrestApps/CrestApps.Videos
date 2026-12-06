# Course Surveys: Feedback Surveys and Choices

**Feature:** `CrestApps.OrchardCore.Learning.Surveys`

Why a course asks its learners questions, how the Feedback survey and Choice course items each own a survey of the
Surveys module, and how to use them: add a feedback survey to a course, design its questions from the course feedback
template and publish them, make the survey anonymous and close it on a date, add a choice whose totals learners see,
answer both as a learner in the course player, and read the totals in the Survey Results and Survey Responses reports.
The survey designer, question types, logic and the reports themselves belong to the Surveys videos; this video shows
only the learning side. The video shows the admin and the learner pages only: no code or configuration files. The
title, description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-12-learning-enrollment-and-learners`, with fake data only (Contoso and made-up
people), so it needs no mask script.

1. Set the site up with the **Blank** recipe (site name **Contoso**, SQLite, user `admin`) and run the recipe
   **Learning setup** (Tools, Recipes). Give every person a **Display name** when you create them.
2. Enable **Learning Surveys** (`CrestApps.OrchardCore.Learning.Surveys`); it turns on **Surveys**
   (`CrestApps.OrchardCore.Surveys`). Also enable **Reports** (`CrestApps.OrchardCore.Reports`) for the **Survey
   Results** and **Survey Responses** reports.
3. Off camera, as `admin`: seed the data of `shots.md`, "Seed data": the people Priya Patel, Jamie Chen, Marcus Hill
   and Sofia Reyes, plus **Daniel Okafor**, **Lena Fischer** and **Omar Haddad** (learners, enrolled in the course);
   the course **Workplace Safety Basics** with its two sections and lessons; the enrollments of all the learners.
   An anonymous survey hides its totals until five people answered (the site minimum), so the video needs five
   responses: four seeded ones and Jamie's on camera.
4. If **Feedback survey** and **Choice** are missing from the **New** menu of the course, tick them under Content,
   Content Definition, Content Types, Course, **List**, **Contained content types** (a product bug, see DONE.md).
   Take a snapshot of this state.
5. Record `03-feedback`, `04-design`, `05-access` and `06-choice` in this order, as `admin`; each clip starts where
   the one before ended. `03-feedback` ends by placing the feedback survey in On the Floor (position 4) and
   publishing the course off camera; `06-choice` ends by doing the same for the choice (position 5).
6. Off camera, sign in as `marcus.hill`, `daniel.okafor`, `lena.fischer` and `omar.haddad` and answer both items:
   ratings 4/5/4, 5/4/5, 4/4/5 and 5/5/4; suggestions `More pictures of the equipment.`, `A shorter video.`, `More
   practice time on the floor.` and `Subtitles for the video.`; shifts Day, Night, Day, Night. Take a snapshot.
7. Record `07-learner` (it signs in as `jamie.chen` itself) and `08-totals` (as `admin`).

Differences from the shot list that the recording has to follow:

- The designer's button is **Save and Publish** (then **Publish Version 1** on the page that follows); the outline
  shows the question titles cut short, and **Add a question** is the **+** button of the page.
- The Closes date is the last day of next month at 5:00 PM, computed from the day of the recording.
- The Survey Responses report has no course column on screen (the field exists but the report does not list it);
  the narration of `tot-2` says "with its answers beside it" for that reason.
- After answering, the learner's ending page offers the item's title, **Review Your Answers** and, for the choice,
  **See the Results**, which shows the totals.
