# Supervise Live AI Calls

**Feature:** `CrestApps.OrchardCore.ContactCenter.Supervision` (the Live AI calls panel of the live dashboard), with the live AI call tools the Contact Center offers through `CrestApps.OrchardCore.AI.Agent`

Why a supervisor watches the calls an AI voice agent holds, where the Live AI calls panel is, what its columns show,
and what each action does: Follow, Listen, Message the AI, Take over and End call; then the three tools that let an
AI assistant list the calls, read a transcript and pass on a note in a chat, and the two permissions that decide who
can do what. The recording site cannot place a phone call, so the panel is recorded empty and the actions, which
only exist on the row of a call in progress, are narrated slides, as in the `contact-center-live-dashboard` video.
The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only. No telephony: no call is placed. One step (`ast-3`) asks a real model which calls the AI is on, and
the answer is that there are none. The full shot list is in `shots.md`.

1. Run the shared build on a fresh site set up with the **Blank** recipe (site name **Contoso**, SQLite, user
   `admin`, Blue admin scheme), behind the dead proxy with only the model provider's host reachable, or continue on
   the site of the AI quality videos.
2. Enable **Contact Center Supervision & Live Dashboard**, **Contact Center Work Distribution**, **Contact Center
   Agent Entitlements**, **AI Chat**, **Orchard Core AI Agent** and **Roles**. Give `admin` an agent entitlement
   record with one queue, as the `contact-center-live-dashboard` video's README describes, so the dashboard is not
   empty.
3. Seed: one queue **Support**, the **Supervisor** role with the two permissions, and the AI profile **Contoso
   supervisor assistant** with no tool ticked.
4. Record the clips in order: `03-panel`, `07-assistant`, `08-permissions`.

### What the December 2026 recording did

- Recorded on the `newsite quality Blank` site of the AI quality batch (Azure OpenAI connection of the recording machine,
  `gpt-4.1-mini`). Features turned on: Contact Center Supervision & Live Dashboard, Work Distribution, Agent Entitlements
  and Roles, next to AI Chat and the Orchard Core AI Agent feature already on the site.
- Seeded off camera by recipe: the queue **Support**, an entitlement for `admin` with that queue (the recipe step ignores
  the queue id it is given, so the entitlement was imported again with the id the site gave the queue), the role
  **Supervisor** (the Contact Center adds its default permissions to a role of that name, both permissions of chapter `08`
  among them) and the profile **Contoso supervisor assistant**, whose instructions are the one in `shots.md` with no
  extra steering; the three tools are ticked on camera.
- There is no phone provider and no AI voice agent on the site, so no call exists. Chapters `04`, `05` and `06` are
  slides (their buttons are drawn only on the row of a call in progress), the panel is recorded empty ("The AI is not on
  any call right now."), and the assistant's answer is the real one: it calls **List Live AI Voice Calls** and says
  there is no active call. Record those three chapters on a real call when a site with a provider can place one.
- The role editor search for "Take over" also lists **Manage shared queue voicemail: delete messages and take over other
  users' claims**; the clip highlights the call permission, the second row.
