# Certification Paths: Earn a Certification by Learning

**Feature:** `CrestApps.OrchardCore.Learning.Certifications`

Why a certification is earned through a path, how the certification type, its three path cards and the people on the
path fit together, and how to set one up: the Earned Through Learning card, the requirements of the first certificate
and of renewal, expiry and the renewal window, the People on This Path page (states, Start on the Path, Check Now, the
printed certificate), then the workflow task and events, the Certification compliance report and the deployment step.
What the learner sees, the verification page, the printed design, renewal and revocation are the
`learning-certificates-renewal-and-verification` video; education credits are
`learning-education-credits-and-external-learning`. The Skills screens themselves (certification types list,
certificates recorded by hand) are the `workforce-skills-and-certifications` video. The video shows the admin only:
no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the shot list is
in `shots.md`.

## Recording it again

Recorded on the Learning site of batch `2-14-learning-programs-and-certifications`, with fake data only (Contoso and made-up
people), so it needs no mask script.

1. `newsite learning Blank`, then run the recipe **Learning setup** (Tools, Recipes).
2. Enable **Learning Certifications** (`CrestApps.OrchardCore.Learning.Certifications`; it turns on **Skills** and
   **Skills: Issued Certificates**), **Learning Assessments** (`CrestApps.OrchardCore.Learning.Assessments`),
   **Workflows**, **Deployment** and **Reports** (`CrestApps.OrchardCore.Reports`).
3. Seed the data of `shots.md`, "Seed data": the six people, the three courses, the certification type
   **Certified Forklift Operator**, the credit type **CPD Hours**, and Jamie Chen's two completed enrollments, all
   **before** the path is made on camera.
4. Record the clips in order: `03-earned`, `04-requirements`, `05-renewal`; then, off camera, complete Workplace
   Safety Basics for Marcus Hill; then `06-people` and `07-automation`. Keep the end state:
   `learning-certificates-renewal-and-verification` builds on it.

What the recording session did:

- Site: the learning site of the batch with the features **Learning Certifications** (which turns on Skills and Skills: Issued Certificates), **Learning Assessments**, **Workflows**, **Deployment** and **Reports**; the credit type **CPD Hours**, the certification type **Certified Forklift Operator** (Contoso, 12 months, reminders at 30 days, certificates numbered with the prefix `CFO`) with no path yet, the quiz **Safety Basics Quiz** (an item of Workplace Safety Basics that is not placed in its outline, so it does not hold up completion; it is there for the **Quizzes** group of the requirement select), the empty workflow **Certification automation** and the empty deployment plan **Learning setup**. `jamie.chen` had completed Workplace Safety Basics and Forklift Operation, and `marcus.hill` was enrolled in Workplace Safety Basics, before the path was made. All of it made off camera.
- Nothing is saved between clips `03-earned` to `05-renewal`: each clip opens the editor and sets what the earlier clips showed (the three Earned Through Learning boxes, the requirement rows) off camera, and `ren-4` saves everything once. Off camera after `05-renewal`, `marcus.hill` completed Workplace Safety Basics, so the path picked him up (In progress, one requirement met).
- **Issue certificates now** and **Meeting a requirement starts the path** are already ticked when **People earn this certification...** is ticked, so those steps show the boxes and leave them ticked. Opening a native select is shown, but the capture cannot draw its list: the three requirement kinds and the groups Courses, Quizzes and Education credits are named in the narration only.
- `auto-1` and `auto-2` use the workflow editor of this build (no **Add Task** and **Add Event** buttons): the first event, **Certification Renewal Opened**, is placed off camera; the task **Start Certification Path** is added from its **Done** outcome, and **Certification Lapsed** from the Events list of the Activities panel, limited to Certified Forklift Operator. `auto-5` shows the **Learning certifications** data sets (Certification progress, Education credits, External learning) in the Add Data Set dialog and does not add one.
- The report is under **Reports**, **Operations**, **Certification compliance**.
- Narration changed where the screen differs: `ppl-5` (it also says the message tells when there is nothing new to issue, and that the filter picks one state such as Certified).
