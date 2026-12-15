# The Workforce Scheduling AI Agent

**Feature:** `CrestApps.OrchardCore.Workforce.ShiftPlanning` (with `CrestApps.OrchardCore.Workforce` and
`CrestApps.OrchardCore.AI.Agent`)

Why an assistant with the Workforce Scheduling Agent saves steps, how the agent, its tools and permissions fit
together, ticking **Workforce Scheduling Agent** on the Capabilities tab of an AI profile, and real conversations in
the admin chat widget that list a team's schedules and templates, start a draft, add shifts, fill it with the
auto-scheduler, check it for labor rule problems, publish it (with the **Allow this action?** card), find cover for a
published shift and hand it over (the Change Log row), post an open shift and give it to a worker, and the agent's
permission on a role. Planning by hand is the `workforce-shift-planning` video; open shift rules are
`workforce-open-shift-rules-and-swaps`. The video shows the admin only: no code or configuration files. The title,
description and tags YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (the company Contoso and made-up people), so it needs no mask script. The AI answers are real (the
recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: the shared site of the four videos `workforce-open-shift-rules-and-swaps`, `workforce-time-off-outcomes`,
   `workforce-scheduling-agent` and `workforce-requests-agent` (`newsite wfshifts2 Blank`, site time zone Pacific),
   with **Workforce**, **Workforce Shift Planning** and **Workforce Time Off** on and the base records of `shots.md`
   (`snap base`). Code: CrestApps.OrchardCore `a7373af70` (origin/main of 15 December 2026; see the notes below for why not `de69f2ee7`).
2. `restore base`, then enable **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat**
   (`CrestApps.OrchardCore.AI.Chat`) and **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), with
   the site's AI connection and a chat deployment that supports tool calling.
3. Seed "For this video" (`shots.md`): the AI profile **Workforce assistant** chosen in the Admin Widget settings,
   and the role **Shift lead**. `snap agent`.
4. Record in order: `03-agent`, `04-draft`, `05-publish`, `06-cover`, `07-open`, `08-permissions`, while week 1 of
   the published schedule is still ahead. Restore `agent` before each full take: the conversations change schedules.

## Notes from the take

- Code: the shared build of the round (`de69f2ee7`) failed on the AI record tool **listRecords** whenever the model
  passed a name to look for ("no such table: Workforce_INameAwareIndex_Workforce_Document" in the site's log), so it could
  not list the shift templates or the coverage requirements. That is fixed on main (CrestApps.OrchardCore #1453), so this
  video was recorded on a build of `a7373af70`.
- Seed as it was done: the base records, the AI settings, the profile and the role were made by a script that drives the
  admin forms. The profile **Workforce assistant** has a system message without the company name ("You help the managers
  plan shifts. Use your agents. Answer briefly, with names, days and times.") and a temperature of `0`, so the answers
  repeat from take to take; the first lines of a take were chosen with a script that checks each answer against what the
  narration says and records the clip again when one does not match. "Next Monday" was 21 December 2026 (W1), the draft
  week is Monday 4 January 2027 (W3) and the open shift Saturday 26 December 2026.
- Prompts that differ from `shots.md` (the model gave up on the original wording more than half the time): `draft-1` is
  two questions in a row, "List every shift template and every coverage requirement, for all teams." and "Which schedules
  does Service Desk have?"; `draft-2` ends "Give Jamie Chen a shift every weekday from the Day template."; `pub-1` and `pub-2`
  name the draft ("Does the draft for January 4, 2027 break any labor rules?", "Publish the draft schedule for January 4, 2027.").
  The dates are typed with the weekday ("Monday, December 21, 2026").
- Narration changed in three steps, to match the screen: `cover-3` (the row has the reason but not the badge **Worker's request**, so the narration says "with your reason" only), `draft-1` ("ask what shift templates and coverage requirements exist,
  and which schedules Service Desk has. The answers give the Day and Late templates, the Phones requirement, and the
  published schedule") and `open-2` (the answer did not list the eligible workers; the sentence is gone: "Ask it to give it
  to Daniel Okafor. Once you allow it, ...").
- Seen on screen: the profile editor lists **Workforce Requests Agent** and **Workforce Scheduling Agent** with their
  descriptions; ticking the agent shows "18 tools are hidden because an agent you ticked already has them."; the approval
  card reads "Allow this action?" with **Allow** and **Deny**; the Change Log row reads **Reassigned**, "Sofia Reyes (was Jamie
  Chen)" with **Version 1**, `admin`, the time and the reason as the model wrote it ("Family emergency"; the badge **Worker's
  request** was not on the row); a published schedule's bar reads **Published, version 1** with **Publish Changes**; the
  filled open shift reads **Filled**, "Given to Daniel Okafor"; the open shift list hides filled shifts until the filter is
  **Filled**.
- Possible bugs, seen on screen: the AI tool results and ids appear in the step cards of the chat (blurred in the video);
  with a name filter the model sometimes lists the templates of "the Contoso team" and gets nothing (the tool is fine, the
  model's query is not).

