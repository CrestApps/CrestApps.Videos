# Staff and Skills AI Agents in the Admin Chat

**Feature:** `CrestApps.OrchardCore.Staff` (with `CrestApps.OrchardCore.Skills`, `CrestApps.OrchardCore.Teams` and
`CrestApps.OrchardCore.AI.Agent`)

Why an assistant with the staff and skills agents saves lookups, how agents, tools and permissions fit together,
ticking **Staff Agent** and **Skills Agent** on the Capabilities tab of an AI profile, and real conversations in the
admin chat widget: a staff record, adding a staff member, the reporting line, ending employment (with its approval
card), a capability, who is in a team today, adding a crew, who holds a skill, giving a skill that needs a
certificate, expiring certificates, and recording and checking a certificate. It ends with the per-agent permissions on
a role. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Priya Patel, Sofia Reyes, Jamie Chen, Marcus Hill, Lee Park at example.com, 555 numbers).
The AI answers are real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Shared site of batch 2-24 (see `shots.md`, "Site"): `newsite staffai Blank`, site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Enable the features of `shots.md`; for this video **Staff**, **Teams**, **Skills**, **Orchard Core AI Agent**,
   **AI Chat** and **AI Chat Admin Widget** matter, with a chat deployment that supports tool calling.
3. Add the users `priya`, `sofia`, `jamie` and `marcus`, import `seed.recipe.json`, then by hand the AI profile
   **Staff assistant**, the Admin Widget settings and the role **HR assistant**. `snap seeded`.
4. Narrate, and record in order: `03-agents`, `04-staff`, `05-teams`, `06-skills`, `07-permissions`. Restore the
   seeded snapshot before each full take: the conversations change staff, teams, skills and certificates.

The recording session completes this section with what it actually did.

## What the recording session did

- Started from the shared batch 2-24 site: a fresh Blank site (Contoso, Blue admin scheme, time zone America/Los_Angeles) with Staff, Teams, Skills, Orchard Core AI Agent, AI Chat and the AI Chat Admin Widget on, the live model connection, the AI profile **Staff assistant** shown in a side panel, and `restore seeded` before the take. The profile starts with no agents ticked; `03-agents` ticks both and saves, and the chats that follow use them.
- The answers are live from the model and differ between takes. Each take waited off camera for the answer, printed it, and the narration says what kind of answer it is, never its words.
- Prompts changed from the shot list so the model finds the right record: `staff-2` says "look her up first" for Priya Patel and gives the real hire date; `staff-4` gives the employee number and a date of yesterday, so the row shows **Terminated** at once (an end date of today leaves the person Active until the day ends); `staff-5` starts a new chat and says "staff capability" (in the same chat the model chose the Skills Agent); `skill-2` and `skill-4` name the user `jamie`, because the Skills tools take a user id, user name or e-mail and a person's full name alone is not found. `skill-4` gives the real issue date.
- Narration changes: `cap-1`, `cap-2` and `cap-3` say to look at the tools first and tick the agents at the end, because ticking an agent hides the tools it already has (the Staff, Teams, Skills and Records groups disappear, with a note that counts them); `staff-3` and `team-1` describe the lists the model gave.
- The raw result of a tool card is code: its box is blurred when a card is opened. No key, connection or deployment name shows.
- The user editor shows **Display Name** only with the User Display Name feature, so it is on and the four users have their names: the user list and the chat refer to people by name.
