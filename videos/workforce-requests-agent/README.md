# The Workforce Requests AI Agent

**Feature:** `CrestApps.OrchardCore.Workforce.TimeOff` (with `CrestApps.OrchardCore.Workforce`,
`CrestApps.OrchardCore.Workforce.ShiftPlanning` and `CrestApps.OrchardCore.AI.Agent`)

Why an assistant with the Workforce Requests Agent saves lookups, how the agent, its tools and permissions fit
together, ticking **Workforce Requests Agent** on the Capabilities tab of an AI profile, and real conversations in the
admin chat widget that list the waiting time-off requests, read a worker's balance, approve and decline requests (with
the **Allow this action?** card), find cover for a shift flagged by approved time off, read a ledger, write a
correction, assign a time-off policy to one worker, offer a shift trade for a worker and accept and approve it, and
the agent's permission on a role. Requests by hand are the `workforce-time-off-requests` and
`workforce-time-off-outcomes` videos; trades by hand are `workforce-open-shifts-and-trades`. The video shows the
admin only: no code or configuration files. The title, description and tags YouTube shows are in `video.json`; the
shot list is in `shots.md`.

## Recording it again

Fake data only (the company Contoso and made-up people), so it needs no mask script. The AI answers are real (the
recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: the shared site of the four videos `workforce-open-shift-rules-and-swaps`, `workforce-time-off-outcomes`,
   `workforce-scheduling-agent` and `workforce-requests-agent` (`newsite wfshifts2 Blank`, site time zone Pacific),
   with **Workforce**, **Workforce Shift Planning** and **Workforce Time Off** on and the base records of `shots.md`
   (`snap base`). Code: CrestApps.OrchardCore `a7373af70` (origin/main of 15 December 2026; see the notes below).
2. `restore base`, then enable **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat**
   (`CrestApps.OrchardCore.AI.Chat`) and **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), with
   the site's AI connection and a chat deployment that supports tool calling.
3. Seed "For this video" (`shots.md`): the AI profile **Workforce assistant** chosen in the Admin Widget settings, the
   time-off type and policy **Floating holiday**, two pending Vacation requests, and the role **Team lead**. `snap
   agent2`.
4. Record in order: `03-agent`, `04-requests`, `05-balances`, `06-trades`, `07-permissions`, while week 1 of the
   published schedule is still ahead. Restore `agent2` before each full take: the conversations change requests,
   balances and shifts.

## Notes from the take

- Code: recorded on a build of CrestApps.OrchardCore `a7373af70`, not the round's shared build (`de69f2ee7`): on that build the
  AI record tool **listRecords** failed whenever the model passed a name to look for (fixed on main, #1453), and the agents
  use it to list policies.
- Seed as it was done: the base records, the AI settings, the profile **Workforce assistant** (system message without the
  company name: "You help the managers plan time off and shift trades. Use your agents. Answer briefly, with names, days and
  hours."; temperature `0`, so the answers repeat), the type and policy **Floating holiday**, the two Vacation requests
  (Jamie Chen Thursday 31 December 2026 to Friday 1 January 2027; Daniel Okafor Monday 28 to Wednesday 30 December 2026) and
  the role **Team lead** (**Approve time off**, **Approve shift trades**) were made by a script that drives the admin forms.
  Each clip was recorded again until the answers matched what the narration says (a script checks them).
- Dates are typed with the weekday ("Thursday, December 31", "Monday, December 21"); `bal-3` adds "from today, December 15,
  2026", because the model otherwise made up a date.
- Narration changed in two steps, to match the screen: `req-1` (the answer gives the hours, not the balance left: "... with
  the worker, the type, the days and the hours") and `bal-3` (the answer assigned the policy without listing them first: "It
  assigns that one to her alone ...").
- Seen on screen: **Decide time-off request** asks once per decision (two cards, one to approve and one to decline with the
  note); Jamie Chen's approved request shows **Shifts on these days** with **Needs cover** on Thursday and Friday; the
  ledger of Sofia Reyes gets a row **Adjusted** +8 with the note; **Policies of their own** lists Floating holiday from the day
  and the balances table adds a Floating holiday row with 0 hours; **Create shift trade** asks first and the trade reads
  **Offered**, then **Decide shift trade** asks twice (**Accept**, then **Approve**) and the trade reads **Approved**.
- Possible bugs, seen on screen: the first call of the model to **Create shift trade** is shown twice in the chat (two cards
  named Create shift trade, both Allowed) although one trade exists; the model calls Jamie Chen "her" in one answer (the
  record has no gender); the permission search `time off` does not find **Adjust time-off balances** and **Manage time-off
  policies** (their names say "time-off"), so `perm-2` searches `approve time off` and `time-off`.

