# Course Grades: Graded Items, Weights and Grade Categories

**Feature:** `CrestApps.OrchardCore.Learning`

How the course grade is worked out and where its rules are set: the Grade card of a course item (Counts toward the
course grade, Weight, Pass mark, Grade category, results reported by the browser), the Grade categories card of the
course (Category, Weight, Drop lowest), and the Pass mark, Minimum course grade and Final assessment to pass under
Completion and grade, with the warning shown when nothing gives a grade. Grading the work itself and the gradebook
are other videos. The video shows the admin only: no code or configuration files. The title, description and tags
YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fifth video of batch `2-11-learning-courses`, on the site of the earlier videos of the batch, with fake data only
(Contoso and made-up people), so it needs no mask script.

1. Blank site named **Contoso** with the **Learning setup** recipe run and **Course Categories** on (the end state of
   `learning-course-outline-and-release-rules`).
2. Enable **Learning Coursework** (`CrestApps.OrchardCore.Learning.Coursework`), which gives the course a kind of
   item that is graded; it turns on Learning Assessments and Learning Gradebook.
3. Seed of `shots.md`, "Seed data": three coursework items in Workplace Safety Basics, and the course Data Privacy
   Essentials with a pass mark and nothing graded.
4. Record the clips in order: `03-items`, `04-categories`, `05-pass`.

What the recording session did:

- The seed was made through the admin forms with scripts (never the content of the video): **Learning Coursework**
  turned on from the Features page; the three Coursework items **Hazard Walk Report**, **Lifting Technique Check** and
  **Extinguisher Practical** created from the course's list of items (the form proposes **Counts toward the course
  grade** ticked with a Weight of 1; it was unticked), published, and placed in **On the Floor** at positions 5, 6 and
  7; and **Data Privacy Essentials** with a pass mark of 70, a minimum course grade of 60 and the published Page
  lesson **What Is Personal Data** (not graded), saved once so its editor shows the no-grade warning.
- With Coursework on, the Learning menu also lists Grade Scales, Gradebook and Grading, and a Surveys menu appears;
  none is opened. `pass-4` points at **Gradebook** in the menu without opening it.
- **Final assessment to pass** lists every item of the course (also the pages and the draft), not only the graded
  ones, so the narration stays as written.
- Off camera: at the end of `grd-5` the other two coursework items were counted toward the grade (Weight 1) and
  published, and at the end of `cat-4` they were put in the categories Homework and Practical. The course ends with
  the grade categories Homework (40, drop lowest 1) and Practical (60), **Extinguisher Practical** as the final
  assessment, and the pass mark of 70.
- Open native select lists are drawn as list boxes for a moment, because a headless browser draws none.
