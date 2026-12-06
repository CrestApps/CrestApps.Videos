# Learning: The Authoring Assistant and Scoring Help

**Feature:** `CrestApps.OrchardCore.Learning.AI.Authoring`

Why course authors and graders get AI help, how the Authoring Assistant page, the Suggest a Score button and the two
permissions fit together, and how to use them: draft a course outline, draft questions from a lesson into a question
bank, draft a rubric, draft a translated copy of a lesson, ask for a suggested score on a coursework submission and
save the grade, and give the two permissions to roles. The learners' tutor is the `learning-ai-tutor` video and the
staff tools are `learning-ai-tools-for-staff`. The video shows the admin only: no code or configuration files. The
drafts and the suggestion on screen are real answers of the site's Azure OpenAI deployment. The title, description
and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

1. A Blank site named **Contoso** (`newsite learningai Blank`), the recipe **Learning setup**, and the features
   Learning Assistant, Learning Authoring Assistant, AI Agent, AI Chat, Learning Assessments and Learning Coursework:
   the site of `learning-ai-tutor` (its `shots.md` has the full seed). A default or utility AI deployment must be
   chosen under Settings, Artificial Intelligence.
2. Seed: the six people, the course Workplace Safety Basics with its lessons, the quiz, the coursework **Hazard Walk
   Report** with the rubric **Hazard Report Rubric**, Jamie Chen's ungraded text hand-in, the empty question bank
   **Safety Basics**.
3. Record as `admin`, in order: `03-outline`, `04-questions`, `05-rubric`, `06-scoring`, `07-access`. Each draft
   waits on the model for some seconds: speed up the wait in the edit.

The recording session completes this section with what it actually did.

What the recording session did:

- The site was the Learning site of `learning-ai-tutor` with its clean AI seed (no tutor profile): the people, Workplace
  Safety Basics with its lessons and quiz, the coursework Hazard Walk Report with the rubric Hazard Report Rubric, Jamie
  Chen's text hand-in and Sofia Reyes's file-only hand-in (Site Photo), and the empty question bank Safety Basics. The
  drafts come from the site's real Azure OpenAI deployment; each wait on the model is cut out of the clip.
- Narration changed in `q-3`: it no longer says the drafts are retired (see the possible bug below) and says they need a
  review and a check of the right answer. The drafts are not published, as said.
- Nothing is published or saved on camera except the grade of Jamie's hand-in (the suggestion is edited first) and the
  permission **Use the learning authoring assistant** for Course Author in the last clip. The scoring-help permission
  is pointed at, not ticked.
- Possible bugs: after Draft the Questions the message says the drafts "are retired until you review each one and bring
  it back", but they list under **Active questions** (the **Retired questions** filter shows none, and **Retired** is
  not ticked on the questions' bank); the draft rubric and course titles come from the model, so they differ a little
  on every run.
