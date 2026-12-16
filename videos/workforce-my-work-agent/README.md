# My Work Agent: Shifts, Time Off and the Time Clock in a Chat

**Feature:** `CrestApps.OrchardCore.Workforce.Portal` (with `CrestApps.OrchardCore.Workforce.ShiftPlanning`,
`.Workforce.TimeOff`, `.Workforce.TimeClock`, `CrestApps.OrchardCore.TimeTracker` and `CrestApps.OrchardCore.AI.Agent`)

Why a worker's short questions are quicker in a chat, how the My Work Agent, its tools and the person chatting fit
together, ticking **My Work Agent** on the Capabilities tab of an AI profile, and real conversations in the admin
chat widget in which a worker asks for her shifts and her time-off balances, asks for a day off, lists and claims an
open shift, and clocks in, starts a meal and clocks out on the Workforce time clock; then the permissions behind it.
The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Marcus Hill, `name@example.com` addresses). The AI answers are real (the
recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: the time site of batch `1-06-wf-time` (Blank recipe, Contoso), in the seeded state of `workforce-my-work`.
   Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **Workforce My Work Portal**, **Workforce Shift Planning**, **Workforce Time Off**, **Workforce Time
   Clock** (it brings Time Tracker and Pay Setup), **Orchard Core AI Agent**, **AI Chat** and **AI Chat Admin Widget**
   (ids in `shots.md`), with the site's AI connection and a chat deployment that supports tool calling. Payroll and
   Workforce Labor Rules stay off.
3. Seed (see `shots.md`): the team Customer Support with a time clock policy, Jamie Chen and Marcus Hill as staff
   members linked to users, Vacation with 80 hours for Jamie, a published schedule, two open shifts, the AI profile
   **Staff assistant** chosen in the Admin Widget settings, and the role **Staff**.
4. Record in order: `03-agent` (as `admin`), `04-ask`, `05-open`, `06-clock` (as `jamie.chen`, one chat),
   `07-permissions` (as `admin`). Chapters `01` and `02` are slides. Restore the seeded snapshot before each full
   take: the conversations add a request, a claim and punches.

The recording session completes this section with what it actually did.

## What the recording session did

- Built a Blank site named Contoso with **Workforce My Work Portal**, **Workforce Shift Planning**, **Workforce Time Off**, **Workforce Time Clock**, **Orchard Core AI Agent**, **AI Chat** and **AI Chat Admin Widget** on. Seeded the team Customer Support with the time clock policy Contoso hourly staff, Jamie Chen and Priya Patel as members and Marcus Hill as its manager (users with `@example.com` addresses), the time-off types Vacation and Sick time with a Vacation policy for the team, and Jamie's Vacation balance of 80 hours.
- Planned and published Jamie's shifts (09:00 to 17:00) and Marcus's (08:00 to 16:00) for the recording week and the two weeks after it, posted the two open shifts (Saturday 09:00 to 13:00, and Monday 10:00 to 14:00 inside Jamie's own shift), set the team's open shifts to go to **Whoever a manager approves**, and had Jamie ask for one day of Vacation three weeks ahead that Marcus approved, so her balance has a booked amount.
- Made the AI profile **Staff assistant** (a chat profile with no agent ticked) and set it as the admin chat widget, side panel. Its instructions give today's date, name the week, and ask for the balances and the open shifts in the form the narration describes. The role **Staff** (given to Jamie) has Access admin panel and Query AI profile for the profile.
- `03-agent` was recorded first, ticking My Work Agent; then, off camera, the agent and the role permission were set so Jamie could chat for `04-ask` to `06-clock`, which ran in order on one copy of the site with live answers (the request for next Friday and the claim of the Saturday shift stay pending for the manager). `07-permissions` unticks the permission off camera and ticks it on camera.
- The Search agents box on the profile's Capabilities tab matches the descriptions too, and every agent's description contains "work", so the search is not used.
