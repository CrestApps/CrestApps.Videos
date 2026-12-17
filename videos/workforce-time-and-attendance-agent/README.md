# The Time and Attendance AI Agent

**Feature:** `CrestApps.OrchardCore.Workforce.TimeClock`

The Time and Attendance Agent that the Workforce time clock adds to AI assistants: ticking it on the Capabilities tab
of an AI profile, then real conversations in the admin chat that list and read timesheets, approve one and send one
back, prepare a team's timesheets, add a missed punch with the approval card, decide a punch a worker asked for, add
hours by hand, list and decide attendance exceptions, and read a worker's time clock setup; and the permission that
lets a role use the agent. AI profiles, the chat widget and the other Workforce agents are only named. The video
shows the admin only: no code, and the AI connection's key is never on screen. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

Recorded with fake data only (Contoso, the teams Customer Support and Warehouse, Jamie Chen, Priya Patel, Sofia
Garcia, Daniel Kim, Marcus Hill, Lena Novak, Ravi Shah), so it needs no mask script. The answers in the chat
are the model's own and differ between takes.

1. Start from the clock site of batch `1-04-wf-clock` (Blank recipe, site name **Contoso**, user `admin`), restored
   to its common base snapshot.
2. Enable **Workforce Time Clock**, **Workforce Shift Planning**, **Workforce My Work Portal**, **Orchard Core AI
   Agent**, **AI Chat** and **AI Chat Admin Widget** (ids in `shots.md`), and set the admin widget's chat profile.
3. Seed what `shots.md` lists: the pay schedule and policy, published shifts and punches of this week (two missed
   clock-outs, two late starts, one early finish), Jamie Chen's punch request, two submitted timesheets, the AI
   profile **Workforce assistant** and the role **Team manager**. Record on a Thursday or Friday.
4. Record the clips in order with the prompts of `shots.md`: `03-agent`, `04-timesheets`, `05-punches`,
   `06-attendance`, `07-permissions`. Chapters 01 and 02 are slides.

## What the recording session did

- Built a fresh site named Contoso (Blank recipe, Blue admin scheme) with the features above, the teams Customer
  Support and Warehouse, seven fake staff members (four with a user and a password), a manager user in the role
  **Team manager**, one pay schedule starting Monday 14 December 2026 and one time clock policy. The shifts were
  published through the schedule page; punches were added with the **Add a Punch** form after their time had
  passed, because the form refuses a punch in the future. That is why the video was recorded on a Wednesday after
  the workers' day ended, not on a Thursday.
- Jamie Chen's request for the missing Monday clock-out was made as Jamie on **My Work**, and Priya Patel and Sofia
  Garcia submitted their timesheets the same way. The profile **Workforce assistant** was made with the AI profile
  pages off camera; its system message states today's date and the current pay period and tells the assistant to
  name the worker and the full date and to find the worker's timesheet first. The AI connection is a generic
  deployment shown only as **Contoso chat**; no key, host or deployment name is on screen.
- The answers are the model's own. Two prompts needed a retake because the model asked a clarifying question
  instead of calling the agent; the final takes are the ones in the video. Approval cards show the tool's inputs,
  with ids blurred.
- Version 2 changes the wording about permissions: the agent's tools do not ask for **Approve timesheets** or **Edit punches** again, so whoever may chat with the AI profile may use all of them, within the teams the person manages. The slide, the narration of the chapters *How it is organized* and *Who may use the agent*, and the description were changed, and every clip was recorded again.
