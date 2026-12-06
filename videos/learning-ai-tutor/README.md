# Learning: The AI Tutor

**Feature:** `CrestApps.OrchardCore.Learning.AI`

Why learners need a tutor that stays inside their own courses, how the tutor profile, the course switch, the data
source and the chat widget fit together, and how to set it up and use it: create the profile from the **Learning
tutor** template, tick the box on a course, add the chat widget, and then ask as a learner about a lesson, the
progress, the next lesson and a quiz result, with real answers from the site's Azure OpenAI connection. It ends with
what the tutor never sees. AI profiles, data sources and the chat widget themselves are covered by the AI videos. The
video shows the admin and the site only: no code or configuration files. The title, description and tags YouTube
shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Recorded on the Learning AI site the three Learning AI videos share (`learning-ai-tutor`,
`learning-ai-tools-for-staff`, `learning-authoring-assistant-and-scoring-help`), with fake data only. The answers on
screen are real model answers, so they differ between takes: the narration describes what the tutor does, never its
words.

1. `newsite learningai Blank` (site name **Contoso**, SQLite, user `admin`, Blue admin scheme, the live Azure OpenAI
   connection with its chat and embedding deployments).
2. Run **Learning setup**, enable the features of `shots.md`, "Site", and choose the default chat, utility and
   embedding deployments under Settings, Artificial Intelligence.
3. Seed the data of `shots.md`, "Seed data": the people, the course with real lesson text, Jamie's progress and quiz
   attempt, the lessons index and the data source **Contoso Lessons** (needs a local Elasticsearch, as the
   `ai-data-sources` video), a public page and the layer **Always**.
4. Snapshot, narrate, and record the clips in order: `03-profile`, `04-course`, `05-widget`, `06-ask`, `07-limits`.
   Never show a key field or the connection's host.

The recording session completes this section with what it actually did.

What the recording session did:

- Recorded on the store site the Learning Commerce videos share (port 5504), with the AI features turned on and the
  seed of `shots.md` made through the pages: the people, **Workplace Safety Basics** with its lessons (page, video, file,
  link, acknowledgement), the quiz **Safety Basics Quiz** (three single-choice questions, the right answers shown to the
  learner after an attempt), the coursework **Hazard Walk Report** with the rubric **Hazard Report Rubric**, the courses
  **Data Privacy Essentials** and **Forklift Operation**, the four enrollments and Jamie's progress (two lessons, the quiz
  with 2 of 3, the hand-in), the empty question bank **Safety Basics**, a public page **Learning Help**, the zones
  **Content** and **Footer**, and the layer **Always** (rule: Boolean true). The AI settings use the configured
  deployments (`gpt-4o` for chat, `gpt-4.1-mini` for the utility, the embedding deployment), chosen off camera.
- This lane has no Elasticsearch, so there is no data source: the **Knowledge** tab of the profile shows only the
  **Learning Tutor** card. `prof-3` therefore says "The Knowledge tab is where you choose the data source that holds
  your lessons", and `ask-1`, `ask-2` and `limit-1` are slides (they describe what the tutor does with a lesson; no
  answer is shown). `ask-3` to `ask-6` are real answers from the Azure OpenAI connection and use the tools, not the lessons.
- `ask-3` asks "How far along am I in my course?" instead of naming the course: with the course name in the question the
  model passes the name as the tool's `courseId` and the tool answers that the learner has no enrollment.
- The role permission is named **Query AI profile - CourseTutor** (the profile's technical name), so `widget-2` searches
  for `CourseTutor`. The enrollments of `limit-2` show the learners' user names.
- Possible bugs: the three names for the one switch (part **Learning assistant**, card **Learning tutor**, profile card
  **Learning Tutor**); the tool **My learning progress** takes a `courseId` the model cannot know and answers "not enrolled
  in any course" for a course name; the Knowledge tab does not say why it offers no data source when none exists.
