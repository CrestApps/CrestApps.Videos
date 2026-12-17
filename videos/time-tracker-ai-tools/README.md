# Time Tracker AI Tools

**Feature:** `CrestApps.OrchardCore.TimeTracker` (with `CrestApps.OrchardCore.AI.Agent`)

The six tools Time Tracker gives an AI assistant: ticking the **Time Tracker** category on the Capabilities tab of an
AI profile, then real conversations in the admin chat where a person checks their clock, clocks in to a stage,
switches stage and clocks out, and a manager asks for a week's hours by category and a day's entries, changes an
entry with a reason and deletes one after the approval card; and who may use the tools. The Time Tracker
pages, AI profiles, the chat widget and the Workforce agents that carry the same tools have their own videos. The
title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Sofia Garcia and Marcus Hill at example.com). The AI answers are real (the recording site's
Azure OpenAI connection) and differ between takes; no other outside service is contacted.

1. Site: the time site of batch `1-06-wf-time` (Blank recipe, Contoso) after `time-tracker`, with its categories
   Payable, Billable and Break and its stages Work, Lunch and Training. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: add **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat**
   (`CrestApps.OrchardCore.AI.Chat`) and **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), with
   the site's AI connection and a chat deployment that supports tool calling; the widget's chat profile is **Time
   assistant**.
3. Seed (see `shots.md`): the user Sofia Garcia with the role **Time staff**, the AI permissions on Marcus Hill's
   role, the AI profile **Time assistant** with no tools ticked, and Sofia's entries of this week (yesterday's
   forgotten clock-out at 19:40 and a test entry on Monday). Record on a Wednesday or later.
4. Record in order: `03-tools` (admin), `04-clock` (Sofia Garcia), `05-manage` (Marcus Hill), `06-permissions`
   (admin). Restore the seeded snapshot before each full take.

The recording session completes this section with what it actually did.

## What the recording session did

- Built a Blank site named Contoso with **Time Tracker**, **Orchard Core AI Agent**, **AI Chat** and **AI Chat Admin Widget** on, the categories Payable, Billable and Break, the stages Work, Lunch and Training, and the users marcus.hill (role with Edit anyone's time), jamie.chen, priya.patel and sofia.garcia (role Time staff).
- Made the AI profile **Time assistant** with no tool ticked and set it as the admin chat widget (side panel). Its system instructions give today's date and say that user names are written first.last, so the model searches for Sofia Garcia as sofia.garcia.
- Seeded Sofia Garcia's time for Monday and Tuesday of the recording week through the `TimeTracker` recipe step (Tuesday's last Work entry ends at 19:40, and Monday has a ten-minute Training entry marked test). The site's time zone is America/New_York, so the recipe times are in UTC, five hours later.
- Recorded in order on one copy of the site: the admin ticks the six tools, Sofia clocks in, switches and out, Marcus asks for totals, fixes the entry and deletes the test entry, then the role editor. The answers are live.
- The recipe step could not read times written as text; fixed in CrestApps.OrchardCore PR 1581 (the seed used a build with the fix).
- Version 2 changes the wording about permissions: the tools do not check the Time Tracker permissions again, so whoever may chat with the AI profile may use all of its tools. The slide, the narration of the chapters *How it is organized* and *Permissions*, the role editor shots (only **Query AI profile** and the Time Tracker permissions are shown) and the description were changed, and every clip was recorded again with a prompt that gives the reason for the change.
