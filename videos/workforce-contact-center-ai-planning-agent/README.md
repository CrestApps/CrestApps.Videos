# Contact Center Workforce AI Agent: Forecasts, Intraday and Adherence in a Chat

**Feature:** `CrestApps.OrchardCore.Workforce.ContactCenter`

The Workforce Planning Agent that Workforce for Contact Center adds when the Orchard Core AI Agent feature is on:
ticking it on an AI profile, then real conversations in the admin chat that read forecasts, a day's intervals and a
capacity plan, give the day's status, reforecast the rest of the day, post and close an offer of extra hours, show who
is out of adherence and a worker's day, record an adherence exception, change the Time Tracker stage of an agent
state and create workers for agents; and the permission that lets a role use the agent. The video shows the admin
only: no code or configuration files. The pages behind the answers are in `workforce-contact-center-forecasting`,
`workforce-contact-center-intraday` and `workforce-contact-center-adherence`.

## Recording it again

Fake data only (the company Contoso, made-up people). The only outside service is the site's AI connection; never
show its key. The full shot list, the seed and the prompts are in the content package's `shots.md`.

1. **Site:** setup recipe Blank, site name Contoso, user `admin`: the seeded site of `workforce-contact-center-intraday`
   and `workforce-contact-center-adherence`. Add **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI
   Chat**, **AI Chat Admin Widget** and **Contact Center Time Tracker**. Settings, Artificial Intelligence, card Admin
   Widget: Chat profile Workforce assistant, Display style Side panel (offcanvas).
2. **Seed:** the sample recipe's records with the capacity plan Support voice 2027; an active forecast covering today
   and tomorrow and one older forecast; today's actual work about 20% over; published shifts; Priya Patel out of
   adherence at recording time and with a saved day for yesterday; one agent without a worker (Riley Brooks); the AI
   profile Workforce assistant with nothing ticked; the role Planner.
3. **When:** `05-day` between 11:00 and 14:00 in the team's time zone.
4. **Clips, in order:** `03-agent`, `04-forecasts`, `05-day`, `06-adherence`, `07-setup`, `08-permissions`. Chapters
   01 and 02 are slides. The answers are the model's: keep a take when it names the records the narration names.

## Notes from the take

- No narration change: every step matches the screen.
- Code: recorded on a build of `a7373af70` (the shared build of the round, `de69f2ee7`, fails the AI record tools that search by name).
- Seed, as it was done: a **Blank** site named Contoso (time zone America/New_York) with the sample recipe **Workforce for Contact Center sample** and eight weeks of queue history (12 October to 14 December 2026), the features **Intraday**, **Adherence**, **Portal**, **Contact Center Time Tracker**, **Orchard Core AI Agent**, **AI Chat**, **AI Chat Admin Widget** and **Agent Entitlements**; five agents (Jamie Chen, Priya Patel, Sofia Garcia, Daniel Kim and Riley Brooks, whose worker was removed so the stage-3 question has one to create), the team **Customer Care**, the **Early**, **Day** and **Late** templates and a published two-week schedule, one active forecast of **Support voice** (14 to 27 December) and a draft, the capacity plan **Support voice 2027** with 600 handle hours a week, today's interval statistics 20% over the forecast, the agents' states, and a saved adherence day for each agent for Monday 14 December. The records were made by scripts that drive the admin forms and the database (nothing is typed on camera).
- Time of day: the video was recorded about 08:45 to 09:15 in the team's time zone. The shoot plan asked for 11:00 to 14:00; Priya Patel's shift of that Tuesday was moved to the **Early** template (08:00 to 16:00) so the same states hold earlier. Her break was started eight minutes before each take of `06-adherence`, and today's actual work was seeded again before each take of `05-day`.
- The profile **Workforce assistant** has a temperature of `0` and a system message that gives the date and the names of the team and the planning group ("Today is Tuesday, December 15, 2026 ... Customer Care ... Support voice ..."), because the model otherwise answers with another date or asks for the team. Each take of a chat clip was chosen with a script that checks the answers against what the narration says and records the clip again when one does not match.
- Prompts as in `shots.md`; for `stage-2` the stage name is **On a call** (the Wrap-up state was kept there after the last take).
- Seen on screen: the profile editor lists **Workforce Planning Agent** and ticking it shows "18 tools are hidden because an agent you ticked already has them."; the approval card reads "Allow this action?" for **Post intraday offer** only; the offer shows as **Open**, "Extra hours 5:00 PM–7:00 PM", "0 of 2 taken" on the Intraday page, and **Closed** after the close; **Reforecast** scales the rest of the day (a 9.7% change, "19% over"); Priya Patel's saved day shows 100% adherence and the exception of 0.5 h after the coaching exception; the role **Planner** has Manage forecasts and View adherence.
- Possible bugs, seen on screen: the results and ids appear in the step cards of the chat (blurred in the video). The tool descriptions at the head of the agent's card read as one long paragraph that ends with instructions for the model.
