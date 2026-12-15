# Shot list: `scheduling-workflows-and-ai` (next version of the published video)

This is the next version of the published video `scheduling-workflows-and-ai` (v1, `https://youtu.be/c8jBlDySw2c`).
When you copy the package into `videos/scheduling-workflows-and-ai/`, **keep the `youtube` block and history that
`public/main` has in its `video.json`** (`"youtube": {"id": "c8jBlDySw2c", "url": "https://youtu.be/c8jBlDySw2c",
"version": "v1"}`); the package leaves it out only because `validate.py` requires that. Start `Scenes.cs` from the
published recorder (`videos/scheduling-workflows-and-ai/recorder/Scenes.cs` on `public/main`).

Compared with v1: a "Why connect scheduling" slide chapter (01), so the chapter ids of v1 move up by one
(`02-workflows`, `03-ai`, `04-deploy`, `05-trouble`; the `short` names are unchanged); the step `wf-soon` for
**Appointment Starting Soon**; the AI chapter names the feature the tools need (**Orchard Core AI Agent**, not AI
Services), says what the other tools of the Scheduling group are for (`ai-4`), and adds a clip with a real chat
(`03-ai-chat`), which v1 could not record; the menu
path of workflows is **Design > Workflows**; slide cards are shortened to the size limits.

## Site

- Setup recipe: **Blank** (`newsite sched Blank`), site name **Contoso Clinic**; set the site time zone (Settings,
  General).
- Features (`enable ...`): `CrestApps.OrchardCore.Calendars` (**Calendars**),
  `CrestApps.OrchardCore.Calendars.Reminders` (**Calendar Reminders**: it adds Appointment Starting Soon),
  `CrestApps.OrchardCore.Scheduling` (**Scheduling**), `OrchardCore.Workflows` (**Workflows**),
  `OrchardCore.Deployment` (**Deployment**), `CrestApps.OrchardCore.AI.Agent` (**Orchard Core AI Agent**: the
  Scheduling tools register only with it, `Scheduling/AIToolsStartup.cs`), `CrestApps.OrchardCore.AI.Chat` (**AI
  Chat**, for the profile's chat page). `CrestApps.OrchardCore.Scheduling.SelfService` (**Scheduling Self-Service**) is
  not needed on screen.
- The Azure OpenAI connection and its chat deployment come with `newsite`. Never open a page that shows its key.

## Seed data

In this order, outside the capture:

1. **Scheduling Resources** (Calendars, Scheduling Resources): staff **Priya Patel** and **Marcus Hill**, both taking
   appointments, working hours Monday to Friday 09:00 to 17:00.
2. **Appointment Type** (Calendars, Appointment Types) **Consultation**: 30 minutes, both resources, **Can be booked**
   and **Customers can book it themselves** ticked, a booking page address `consultation`, no confirmation needed.
   A second type **Staff review** (60 minutes, not bookable by customers) shows that the assistant leaves it out.
3. **AI profile** (Artificial Intelligence, Profiles) **Booking assistant**: a chat profile on the site's chat
   deployment; system message "You help customers of Contoso Clinic book appointments. Offer at most three times.";
   on **Capabilities**, the Scheduling tools **List appointment types**, **Find appointment slots**, **Book
   appointment**, **Change appointment** ticked; **Show on admin menu** ticked (so it is under Artificial
   Intelligence).
4. Nothing else: the workflow **Confirmed appointments** and the deployment plan **Copy scheduling** are made on
   camera and must not exist. `snap seeded`.

## Per clip

### `02-workflows` (Design > Workflows)

Activities: `src/Modules/CrestApps.OrchardCore.Scheduling/Workflows/*.cs` (category **Scheduling**); editors:
`Views/Items/<Activity>.Fields.Edit.cshtml`.

- `wf-1`: open **Design > Workflows**, click **Create Workflow**, type the name `Confirmed appointments`, save. End
  frame: the empty canvas.
- `wf-2`: **Add Event**; open the **Scheduling** category. Move the highlight over the eight cards in the order
  spoken: Appointment Requested, Appointment Confirmed, Appointment Rescheduled, Appointment Cancelled, Appointment
  Completed, Appointment Marked No-Show, Reservation Hold Expired, Waitlist Slot Available.
- `wf-soon`: highlight the ninth card **Appointment Starting Soon**, click it: its editor has **Minutes before the
  start** and **Appointment types**. Type `60`. Cancel (the workflow starts with Appointment Confirmed).
- `wf-3`: **Add Event**, **Appointment Confirmed**: highlight **Appointment types** (empty) and its hint's first
  sentence "Leave empty for every appointment type." Keep the frame wide: the rest of the hint lists workflow input
  names. Save.
- `wf-4`: **Add Task**, category **Scheduling**: move over **Find Appointment Slots**, **Book Appointment**, **Confirm
  Appointment**, **Reschedule Appointment**, **Cancel Appointment**, **Get Appointment**, **Add to Waitlist**. Close.
- `wf-5`: the canvas with the event; no click.

### `03-ai` (Artificial Intelligence > Profiles)

Views: `src/Modules/CrestApps.OrchardCore.AI/Views/EditProfileTools.Edit.cshtml` (the Tools list, "Select All in
Scheduling"); tools: `Scheduling/AIToolsStartup.cs`.

- `ai-1`: open **Artificial Intelligence > Profiles**, click **Add Profile**; in the **New AI Profile** window click
  **Start** on **Blank profile**.
- `ai-2`: open the **Capabilities** tab, scroll to **Tools**, the **Scheduling** group. Tick **List appointment
  types**, **Find appointment slots**, **Book appointment**, **Change appointment** one by one.
- `ai-4`: move the highlight down the rest of the group: **List appointments**, **Get appointment**, **Set
  appointment status**, **Get appointment type**, **Save appointment type**, **Delete appointment type**, **List
  appointment waitlist**, **Add to appointment waitlist**, **Remove from appointment waitlist**. Leave the page
  without saving.
- `03-ai-rules` is a slide (`ai-3`).

### `03-ai-chat` (Artificial Intelligence > Booking assistant)

Real answers from the Azure OpenAI connection: the wording differs each take, so the narration only says what kind
of answer comes. Wait for each answer off the narration (cut the wait).

- `chat-1`: open **Artificial Intelligence > Booking assistant**. Type "What can I book?" and send: the answer names
  **Consultation** (and not Staff review). Type "A consultation next Tuesday morning, please." and send: the answer
  offers up to three times. Tool calls show as cards in the answer; leave them collapsed.
- `chat-2`: type "The first one. My name is Jamie Chen, jamie.chen@example.com." and send: the answer confirms the
  booking. Then open **Calendars > Appointments**: highlight the row of Jamie Chen, Consultation. End frame: the list.

### `04-deploy` (Tools > Deployments > Plans)

Views: `Calendars/Views/CalendarsDeploymentStep.Fields.Edit.cshtml`,
`Scheduling/Views/SchedulingDeploymentStep.Fields.Edit.cshtml`.

- `dep-1`: create the plan `Copy scheduling`; **Add Step**, **Calendars**, tick **Include events**, **Create**.
- `dep-2`: **Add Step**, **Scheduling**: tick **Include appointments** (hint "With the customers' names, emails and
  phone numbers. Manage links aren't exported; imported appointments get new ones.") and **Include the waitlist**;
  **Create**.
- `dep-3`: the plan with its two steps; highlight the hint about manage links again if the step card shows it.

`01-why`, `03-ai-rules`, `05-trouble` are slides.

## Verify on screen

- Orchard Core's labels and paths: **Design > Workflows**, **Create Workflow**, **Add Event**, **Add Task**,
  **Tools > Deployments > Plans**, **Add Step**, **Create**.
- `wf-soon`: the card shows only with **Calendar Reminders** on; **Minutes before the start** shows only on that
  event (the editor view is shared by all appointment events).
- `ai-1`: the picker window **New AI Profile**, its **Blank profile** card and **Start** button; the feature name
  **Orchard Core AI Agent** under Tools, Features.
- `ai-2`, `ai-4`: the tool titles and their order in the **Scheduling** group; with Staff, Dispatch or Knowledge Base
  features off the group holds the thirteen tools listed above. A **Visitor Help Agent** (a ready-made agent with the
  four customer tools) may show among the agents on the same tab; it is not narrated.
- `ai-4`: "each works only for a signed-in person with the permission of the matching page" is from the code comment
  of `SchedulingAdminAIToolsStartup`; Set appointment status also asks for approval in the chat.
- `chat-1`, `chat-2`: the assistant's real answers. If it asks for a phone number or a confirmation first, answer it
  (`555 0114`, "yes") and keep the narration: it does not name those turns. If the profile is not under Artificial
  Intelligence, check **Show on admin menu** on the profile.
- `dep-3`: "matched by id", "updates what is there" and the manage link of an imported appointment (from the docs'
  "Copy scheduling to another site"; the step's hint says "Manage links aren't exported; imported appointments get new
  ones.").
- `trouble-3`: the label **Shift calendars** on the resource form (`SchedulingResourceHours.Edit.cshtml`).

## Docs fixes

- `user-manual/calendars/scheduling.md`, "AI assistant": says "With **Scheduling** and **AI Services** both on"; the
  tools register only when **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`) is on
  (`Scheduling/AIToolsStartup.cs`, `[RequireFeatures(AIFeatureIds.Agent)]`).
- Same section: it lists only the four customer tools; the Scheduling group also has the staff tools (List
  appointments, Get appointment, Set appointment status, Get, Save and Delete appointment type, and the three waitlist
  tools) and the ready-made **Visitor Help Agent**.
- "Troubleshooting": writes **Take appointments**; the resource form has **Takes appointments**.

## Possible bugs

- `SchedulingDeploymentStep.Fields.Edit.cshtml` and the step's summary and thumbnail describe the step in three
  different sentences ("Exports appointment types and resources.", "... and scheduling resources, and optionally
  appointments and the waitlist.", "... Add the Calendars step too ..."): harmless, but inconsistent.
- The AI tool titles are sentence case ("List appointment types") while the admin's labels are Title Case; confirm it
  is intended for tool titles across modules.

## Docs embeds

Unchanged places, with the times of the assembled chapters (ids moved up by one from v1):

- `user-manual/calendars/scheduling.md`: chapter 02 (`workflows`) on "Workflows", chapter 03 (`ai`) on "AI
  assistant", chapter 04 (`deployment`) on "Copy scheduling to another site", chapter 05 (`troubleshooting`) on
  "Troubleshooting".
- `modules/scheduling.md`: whole video where v1 is embedded.
