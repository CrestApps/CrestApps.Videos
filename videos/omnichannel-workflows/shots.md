# Shot list: `omnichannel-workflows` (next version of the published video)

This is the next version of the published video `omnichannel-workflows` (v1, `https://youtu.be/VaRSjW6yL1A`). When you
copy the package into `videos/omnichannel-workflows/`, **keep the `youtube` block and history that `public/main` has in
its `video.json`** (`"youtube": {"id": "VaRSjW6yL1A", "url": "https://youtu.be/VaRSjW6yL1A", "version": "v1"}`); the
package leaves it out only because `validate.py` requires that. Start `Scenes.cs` from the published recorder
(`videos/omnichannel-workflows/recorder/` on `public/main`): the clips and step ids are the same except `06-crm`.

Compared with v1: chapter 06 is "The CRM event and tasks" with a third step for **Update Contact** (`crm-3`); `sms-2`
names the **Campaign** field of Send Text Message; `out-1` has the fourth outcome **Declined** of Place Call or Send
Message; `out-3` adds the outcomes of Update Contact; slide cards are shortened. Everything else is as published.

## Site

- Setup recipe: **Blank** (`newsite workflows Blank`), site name **Contoso**.
- Features: `OrchardCore.Workflows` (**Workflows**); `CrestApps.OrchardCore.ContactCenter` (**Contact Center**),
  `CrestApps.OrchardCore.ContactCenter.Agents` (**Contact Center Agents**, for Set Agent Presence),
  `CrestApps.OrchardCore.ContactCenter.Queues` (**Contact Center Work Distribution**, for Enqueue Activity and Hand Off
  to Live Agent), `CrestApps.OrchardCore.ContactCenter.Dialer` (**Contact Center Outbound Dialer**, for Schedule
  Callback and Schedule Dialer Retry), `CrestApps.OrchardCore.ContactCenter.Recording` (**Contact Center Call
  Recording**), `CrestApps.OrchardCore.Omnichannel.ChannelEndpoints` (**Omnichannel Channel Endpoints**, for Find Agent
  Numbers), `CrestApps.OrchardCore.Omnichannel.Activities` (**Omnichannel Activities**, for Update Contact),
  `CrestApps.OrchardCore.Omnichannel.Crm` (**Omnichannel CRM**), `CrestApps.OrchardCore.Omnichannel.Messaging.Sms`
  (**SMS Messaging Channel**, for Send Text Message), and **Telephony Soft Phone** (for the presence menu of
  `08-runs`). A task is listed under **Add Task** only when its feature is on: count ten under **Contact Center**
  before recording.
- Recipe: **Omnichannel CRM starter** (Tools, Recipes).
- Restart the site after enabling the features.

## Seed data

1. The workflow **Look up agent numbers** (Design, Workflows): event **Contact Center Event** with **Event type**
   *Agent presence changed*; task **Find Agent Numbers** (all fields empty); the event's **Matched** outcome connected
   to the task; saved and enabled. The published `Scenes.Prepare.cs` builds it.
2. Nothing else: the workflow **Text customers the dialer could not reach** is built on camera and must **not** exist
   before `02-create`.
3. For `08-runs`: the `admin` user has an agent profile and the soft phone available, so that choosing **Available**
   in its presence menu raises *Agent presence changed*. Do it once before recording so the **Instances** list is not
   empty, then again on camera.

## Per clip

### `02-create` (Design > Workflows, `/Admin/Workflows/Types`)

- `cre-1`: the list; highlight **Create Workflow**, click it.
- `cre-2`: type the **Name** "Text customers the dialer could not reach"; **Save**. End frame: the empty canvas.
- `cre-3`: highlight **Add Event**, then **Add Task**; open **Add Event** and highlight the categories **Contact
  Center** and **Omnichannel CRM** in the picker. Close it.

### `03-event`

View: `src/Modules/CrestApps.OrchardCore.ContactCenter/Views/Items/ContactCenterEvent.Fields.Edit.cshtml`; the list
comes from `Workflows/Services/ContactCenterWorkflowEventTypeProvider.cs`.

- `evt-1`: **Add Event**, category **Contact Center**, **Contact Center Event**, **Add**. Highlight **Event type**
  (value *Any event type*).
- `evt-2`: open the list and scroll slowly through the groups (Interaction, Activity, Routing & queues, Agent, Offer,
  Dialer, Callback, Call, Shared voicemail, Recording, Supervision, Secure capture).
- `evt-3`: pick **Dialer attempt completed**; **Save**.
- `evt-4`: on the canvas, highlight the outcomes **Matched** and **Ignored** of the event.
- `03-values` is a slide (`val-1`).

### `04-picker`

- `pick-1`: **Add Task**, category **Contact Center**: the ten tasks.
- `pick-2`: move the highlight over the ten cards in the order spoken (Enqueue Activity, Find Agent Numbers, Schedule
  Callback, Schedule Dialer Retry, Send Text Message, Set Agent Presence, Start Call Recording, Place Call or Send
  Message, Stop Call Recording, Hand Off to Live Agent), or in the order the picker shows them if it differs.

### `04-sms`

View: `src/Modules/CrestApps.OrchardCore.Omnichannel.Messaging.Sms/Views/Items/SendTextMessageTask.Fields.Edit.cshtml`.

- `sms-1`: add **Send Text Message**. Type `+14155550100` in **From**; highlight **To** with its default placeholder
  value. Keep the frame wide: the field values and hints hold Liquid, which is not zoomed into.
- `sms-2`: type "Sorry we missed you. Reply to this text and we will call you back." in **Message**; highlight
  **Agent**, then **Campaign** (both left empty); **Save**.
- `sms-3`: drag the task away from the event, drag from **Matched** to the task, **Save**. End frame: the connected
  workflow.

### `05-forms` (each form is opened from Add Task and cancelled)

Views: `src/Modules/CrestApps.OrchardCore.ContactCenter/Views/Items/<Task>.Fields.Edit.cshtml`.

- `frm-1`: **Place Call or Send Message** (`StartOmnichannelActivityTask`): highlight **Activity**.
- `frm-2`: **Set Agent Presence**: open the **Status** list (Offline, Available, Break, ...); **User** and **Reason**
  pass by.
- `frm-3`: **Find Agent Numbers**: highlight **User name**.
- `frm-4`: **Enqueue Activity**: highlight **Activity**, **Queue**, then open **Priority**.
- `frm-5`: **Hand Off to Live Agent** (`TransferToAgentTask`): highlight **Reason**, **Summary**, then **Queue**.
- `frm-6`: **Schedule Callback**: highlight **Destination** and **Delay (minutes)**; **Campaign**, **Queue**,
  **Contact** pass by.
- `frm-7`: **Schedule Dialer Retry**: highlight **Delay in minutes**.
- `frm-8`: **Start Call Recording**, then **Stop Call Recording**: highlight **Interaction**.

### `06-crm`

Views: `src/Modules/CrestApps.OrchardCore.Omnichannel.Managements/Views/Items/ConvertLeadTask.Fields.Edit.cshtml`,
`UpdateContactTask.Fields.Edit.cshtml`.

- `crm-1`: **Add Event**, category **Omnichannel CRM**: **Lead Converted**. Close. **Add Task**, same category:
  **Convert Lead** and **Update Contact** side by side.
- `crm-2`: add **Convert Lead**: highlight **Account** (three choices), **Create an opportunity**, **Opportunity
  type**, **Other open activities**. Cancel.
- `crm-3`: add **Update Contact**: highlight **Contact**, **Fields to set**, the box **Publish a draft**, and the
  paragraph at the bottom ("Unlike Update Content Item, this task does not check the record's required fields..."). **Do
  not zoom into Fields to set or its hint**: both hold JSON and Liquid. Keep the frame wide and the field empty.
  Cancel.

### `08-runs`

- `run-1`: Design, Workflows: open **Look up agent numbers**; the canvas with the event and the task.
- `run-2`: open the soft phone, open its presence menu, choose **Available**.
- `run-3`: back in the workflow editor, click **Instances**: the runs with status and time.
- `run-4`: open the newest run: its path; highlight **Restart** and **Delete**. Then show Settings, Workflow Trimming
  for two seconds.

`01-why`, `03-values`, `07-outcomes`, `09-uses` are slides.

## Verify on screen

- Orchard Core's own labels in the workflow editor: **Create Workflow**, **Add Event**, **Add Task**, **Instances**,
  **Restart**, **Delete**, and the menu path **Settings > Workflow Trimming**.
- `pick-1`: ten tasks under **Contact Center**. **Update Contact** and **Convert Lead** are under **Omnichannel CRM**;
  **AI Call Action**, **Transfer AI Call** and **Create AI Activity** are under **AI Conversations** when those features
  are on (not part of this video).
- `frm-2`: the Status list leaves out the reserved, busy and wrap-up states. `frm-4`: the Priority choices (queue
  default, then Lowest to Highest).
- `out-1`: the canvas shows four outcomes on Place Call or Send Message: **Done**, **Already Started**, **Failed**,
  **Declined** (`StartOmnichannelActivityTask.cs` line 78). Declined is returned when the conversation is refused
  before it starts.
- `out-2`: Find Agent Numbers shows **NotFound** (one word) on the canvas; its form's help text says "Not found".
- `run-2`: the soft phone's presence menu and the label **Available**.

## Docs fixes

- `user-manual/workflows.md`, table "Contact Center activities": **Place Call or Send Message** lists the outcomes
  Done, Already Started, Failed; the task also has **Declined**.
- Same table: **Send Text Message** lists the fields From, To, Message, Agent; the form also has **Campaign** (the
  example above the table does mention it).
- Same table: **Update Contact** is listed with the Contact Center activities; the editor shows it under **Omnichannel
  CRM**. Step 4 of "Build a workflow" names only **Convert Lead** under Omnichannel CRM.
- The docs write the event group as "Routing & queues" (as the screen does); the narration says "Routing and queues".
- No **Reroute Activity** task exists: the pull request that introduced it (#1372) removed it again before merging
  ("the subject flow's Next call by routes follow-ups"), and neither the code nor the docs name it.

## Possible bugs

- `FindAgentNumbersTask`: the outcome is **NotFound** while its own form says "The task ends in Not found"; other
  two-word outcomes are spaced (**Already Started**, **Waiting In Queue**).

## Docs embeds

Unchanged places, with the times of the assembled chapters:

- `user-manual/workflows.md`: whole video under the introduction; chapter 02 on "Build a workflow" (before step 1);
  chapter 03 after the steps (the Event type list); chapter 04 before "Values the event passes to the workflow";
  chapter 08 on "See what a workflow did"; chapter 07 under the table "Contact Center activities"; chapter 05 on "What
  each task does"; chapter 09 on "What workflows cannot do".
- `user-manual/leads-accounts-opportunities.md`, "Automate with workflows": chapter 06 (title it "Video of the Lead
  Converted event and the Convert Lead and Update Contact tasks").
- `contact-center/workflows.md`: whole video under the introduction.
