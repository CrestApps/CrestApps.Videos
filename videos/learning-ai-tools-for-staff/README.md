# Learning: AI Tools for Training Staff

**Feature:** `CrestApps.OrchardCore.Learning.AI`

Why staff ask an AI chat about learners, which tools Learning adds to AI profiles (two for staff, three for the
signed-in learner, and the Learning Tutor Agent), and how to use the staff tools: tick **Overdue learners** and
**Learners whose access ends soon** on a profile, give staff the right to chat with it, ask as a training manager,
and see how the same question gives an instructor and a learner a different list. The learners' tutor is the
`learning-ai-tutor` video; AI profiles, tools and chat have their own videos. The video shows the admin only: no code
or configuration files. The answers on screen are real answers of the site's Azure OpenAI deployment. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

1. The Blank site **Contoso** of `learning-ai-tutor` (its `shots.md` has the site and the full seed): the recipe
   **Learning setup**, the features Learning Assistant, AI Agent, AI Chat (with the admin chat widget) and Learning
   Assessments. No Elasticsearch is needed for this video.
2. Seed: the six people; Priya Patel as instructor of Workplace Safety Basics only; Daniel Okafor overdue in
   Workplace Safety Basics, Marcus Hill overdue in Data Privacy Essentials, Sofia Reyes with access that ends in five
   days. The profile **Training Desk** is made on camera.
3. Record in order: `03-profile` (as `admin`), `04-manager` (as `elena.novak`), `05-scope` (as `admin`, then
   `priya.patel`, then `jamie.chen`). Speed up the wait before each answer in the edit.

The recording session completes this section with what it actually did.

What the recording session did:

- The profile **Training Desk** is made from the **Blank profile** template (title, the default deployment, the two staff
  tools and, on the Agents list, a look at Learning Tutor Agent). The permission **Query AI profile - TrainingDesk** is given
  to the Training Manager and Instructor roles on camera, and to Learner off camera, with a chat widget with the profile
  on every page, only for the last clip (the learner has no admin to chat in).
- Seed changes before recording: Sofia Reyes's access ends on 11 December; Priya Patel is the instructor of Workplace
  Safety Basics only (the starting seed had her on all three courses, so she saw Marcus Hill too).
- The answers are real Azure OpenAI answers: the wording of a list changes a little on every run. Elena's lists came
  out as Marcus Hill and Daniel Okafor, then Sofia Reyes; Priya's list names only Daniel Okafor; Jamie is told that
  the permissions are missing.
- `scope-3` (the Staff feature: a manager also sees the people who report to them) is spoken over the last answer: the
  Staff feature is not on this site, so nothing is shown for it.
- Possible bugs: none seen in the tools; the lists do not hold grades or answers, as said.
