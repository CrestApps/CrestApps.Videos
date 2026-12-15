# Scheduling: Workflows, the AI Assistant and Deployment

**Feature:** `CrestApps.OrchardCore.Scheduling`

Scheduling and workflows (the events and tasks of the Scheduling category, with Appointment Starting Soon), the AI
assistant (the Scheduling tools of an AI profile, and a booking made in a real chat), copying scheduling to another
site (a deployment plan with the Calendars and Scheduling steps), and troubleshooting. Each task chapter keeps its
`"short"` name. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

This is the next version of the published video `scheduling-workflows-and-ai`: `video.json` keeps the `youtube` block
and history of `public/main` (the release makes it the next version).

## Recording it again

Fake people only (Contoso Clinic, `example.com` emails, 555 numbers). The site runs behind the dead proxy, so nothing
is sent; the one outside service is the Azure OpenAI connection of the recording site, which gives the real answers of
the chat in `03-ai-chat`. Never show the connection's key.

1. `newsite sched Blank` (site name **Contoso Clinic**), set the site time zone, and enable the features listed in
   `shots.md` (Calendars, Calendar Reminders, Scheduling, Workflows, Deployment, Orchard Core AI Agent, AI Chat).
2. Seed as `shots.md` says: two staff resources with weekday hours, the appointment type **Consultation** that
   customers can book themselves, and the AI profile **Booking assistant** with the four customer tools, shown on the
   admin menu. `snap seeded`.
3. Record in order: `02-workflows` (creates the workflow Confirmed appointments), `03-ai` (opens a blank profile and
   leaves without saving), `03-ai-chat` (books one appointment in the chat: restore before another take),
   `04-deploy` (builds the plan Copy scheduling). `01-why`, `03-ai-rules` and `05-trouble` are slides.

## Notes from the take

- Narration unchanged: every sentence matches the screen. The recorder is the published one with the new steps `wf-2`
  (the eight cards), `wf-soon` (Appointment Starting Soon, 60 minutes, then removed), `ai-4` (the staff tools), and
  the new clip `03-ai-chat`.
- The `Minutes before the start` box already holds 60 by default; the take clears it and types 60.
- The chat is live (Azure OpenAI, temperature 0). It listed **Consultation** and **Staff review** because the person
  chatting is the admin, who has **Manage appointments**: a customer sees only the types customers can book
  themselves. The chapter does not name the types it lists.
- The booking in the chat gave Tuesday, December 22, 2026 at 9:00 with Marcus Hill, and a manage code that the take
  shows for a moment (a code of a fake appointment, not a key).
- The profile's system message carries today's date because the model does not know it.
