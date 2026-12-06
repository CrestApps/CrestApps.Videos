# Competencies: What Learners Can Do

**Feature:** `CrestApps.OrchardCore.Learning.Competencies`

Why competencies and how skills, frameworks, courses and people fit together, then: adding a competency under
Content, Skills and importing a framework from a file, the Competencies card of a course and of a learning path,
the learner's My Competencies page, and the Skill holders report. Skills themselves (required certifications,
routing and scheduling by skill) belong to the Skills videos; learning paths are the `learning-paths` video. The
video shows the site only: no code or configuration files. The title, description and tags YouTube shows are in
`video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the site of batch `2-14-learning-programs-and-certifications`, after the four Programs videos and before
the certification videos, with fake data only (Contoso and made-up people).

1. Blank setup, site name Contoso, the recipe **Learning setup**, **Learning Paths** on first, then **Learning
   Competencies** (`CrestApps.OrchardCore.Learning.Competencies`, turns on Skills), **Content Transfer** and
   **Reports**.
2. Seed the data of `shots.md`, "Seed data": the people, the courses, the path Warehouse Onboarding, the skills
   Safe Lifting, Hazard Reporting and Forklift Driving, and the file `customer-service-framework.csv`.
3. Record `03-frameworks`, `04-course`, `05-path`; off camera, Jamie Chen completes Workplace Safety Basics; then
   `06-learner` (as `jamie.chen`) and `07-report` (as `admin`).

What the recording session did:

- Site: the learning site of the batch with the features **Learning Paths**, **Learning Competencies** (which turns on **Skills**), **Content Transfer** and **Reports**; the skills **Safe Lifting** and **Forklift Driving** (category Warehouse Safety), and **Sofia Reyes** holding Safe Lifting at 2 - Basic given by hand on her user record. All of it made off camera.
- `skill-4` uploads `customer-service-framework.csv` (Active Listening, Clear Writing, Handling Complaints; category Customer Service); the import runs in the background, so the wait is cut and the Skills list is shown once the three skills are there.
- Workplace Safety Basics has three lessons on this site (a page, a link and an acknowledgement), not five. Off camera after `05-path`, `jamie.chen` viewed the page and the link and confirmed the acknowledgement, so the course counted as completed before `06-learner`.
- The report is under **Reports**, **Operations**, **Skill holders**; the **Show** button applies the category. The Today block also counts skills with no holder, and the Holders table has an **Until** column.
- Publishing a course takes a while on this site: the click on **Publish** is shown and the wait is cut.
- On **My Competencies** the rows of a competency given by hand (Sofia) show no "Since" date; those given by learning show one. Narration is unchanged.
