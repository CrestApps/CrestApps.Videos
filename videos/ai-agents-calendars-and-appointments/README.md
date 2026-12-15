# Calendar AI Agents: Meetings, Appointments and Visitor Booking

**Feature:** `CrestApps.OrchardCore.Calendars` (with `CrestApps.OrchardCore.AI.Agent` and the features listed below)

Why finding a time is worth handing to an assistant, the two calendar agents for staff and the Visitor Help Agent for visitors, ticking them on two AI profiles, and real conversations that list tomorrow's events, find a gap for two people, book and move a meeting, confirm an appointment, create a shared calendar and an appointment type, and take a visitor's booking, with the calendar page that proves each change. The title, description, tags and chapters YouTube shows are in `video.json`; the shot list is in
`shots.md`.

## Recording it again

Fake data only (Contoso, Jamie Chen, Priya Patel, Marcus Hill, `name@example.com`, 555 numbers). The AI answers are
real (the recording site's Azure OpenAI connection); no other outside service is contacted.

1. Site: `Blank` setup recipe (`newsite calai Blank`). Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: **AI Services** (`CrestApps.OrchardCore.AI`), **Azure OpenAI** (`CrestApps.OrchardCore.OpenAI.Azure`), **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`), **AI Chat** (`CrestApps.OrchardCore.AI.Chat`), **AI Chat Admin Widget** (`CrestApps.OrchardCore.AI.Chat.AdminWidget`), **Roles** (`OrchardCore.Roles`), **Calendars** (`CrestApps.OrchardCore.Calendars`), **Team Calendars** (`CrestApps.OrchardCore.Calendars.Teams`), **Calendar Invitations** (`CrestApps.OrchardCore.Calendars.Invitations`), **Scheduling** (`CrestApps.OrchardCore.Scheduling`).
3. Seed (see `shots.md`): the user priya.patel with three events tomorrow, the scheduling resource Alex Rivera, consultant, the appointment type Consultation (Customers can book it themselves), one booked appointment for Jamie Chen, the AI profiles **Contoso staff assistant** and **Contoso website assistant** (Show on admin menu).
4. Record in order: `03-agents`, `04-meetings`, `05-appointments`, `06-setup`, `07-visitors`. Restore the seeded snapshot before each full take: the conversations change records.

## What the recording session did

- Recorded on the Blank site with the Calendar Agent and Calendar Setup Agent ticked on **Contoso staff assistant** and the Visitor Help Agent on **Contoso website assistant**; live answers from the model. Anonymous gets **Access AI agent - Visitor Help Agent** on camera.
- The model has no sense of today's date or the site's time zone, and works in UTC unless told: the prompts name the date (Tuesday 15 December 2026) and, for free times and booking, the offset (-05:00, America/New_York). Without them the agent answered "November 2023" and booked at 14:00 UTC.
- The Calendar Agent had no tool to find another person's user id, so it could not check or invite Priya Patel. The take uses a build where it has `searchForUsers` (CrestApps.OrchardCore PR for the Calendar Agent, branch `fix/calendar-agent-user-lookup`).
- The assistant asks which calendar type to create, so the prompt says **General**. Save calendar and Share calendar each ask on an **Allow** card.
- The visitor chat is the full-page chat of the website assistant, signed in as admin, which books the same way. A booking waits for confirmation (the type asks someone to confirm), so it shows **Requested**; the manage code in the answer is not shown large.
