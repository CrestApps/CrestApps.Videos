# Omnichannel Workflows

**Feature:** `CrestApps.OrchardCore.ContactCenter` with `OrchardCore.Workflows`, plus the Omnichannel CRM and SMS messaging features

Workflows for the contact center and the CRM: creating a workflow, the Contact Center Event and its Event type list, the
tasks of the Contact Center category (Place Call or Send Message, Set Agent Presence, Find Agent Numbers, Enqueue
Activity, Hand Off to Live Agent, Schedule Callback, Schedule Dialer Retry, Start and Stop Call Recording, Send Text
Message), the CRM event Lead Converted and the tasks Convert Lead and Update Contact, how each task ends, and the runs
of a workflow. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

This is the next version of the published video `omnichannel-workflows`: `video.json` keeps the `youtube` block and
history of `public/main`.

## Recording it again

Fake data only: the made-up admin user, fake 555 numbers and a made-up phone provider address that is never contacted.
No call or text leaves the machine, so the workflow that needs a real dialer call is built but not run: the Runs
chapter uses the event Agent presence changed, which the soft phone raises.

1. `newsite workflows Blank`, enable the features listed in `shots.md`, run the recipe **Omnichannel CRM starter**, and
   restart the site.
2. In the designer, off camera, make the workflow **Look up agent numbers**: the event **Contact Center Event** with the
   event type **Agent presence changed**, the task **Find Agent Numbers**, the **Matched** outcome dragged onto the
   task, then **Publish**. The recorder's `prepare` does nothing now (the published one drove the old Add Event and Add
   Task buttons, which the designer no longer has). Snapshot the site; use that snapshot before every take.
3. Record in order: `02-create`, `03-event`, `04-picker`, `04-sms` (they build **Text customers the dialer could not
   reach** on camera, from a site that does not have it yet), `05-forms` and `06-crm` (add each task, show its settings, delete it again),
   `08-runs` (sets the presence of the signed-in admin to Available in the soft phone, which starts the runs it lists).

## Notes from the take

Narration changed in six steps, where the live screen differs from the script:

- **cre-2**: "click Save" is now "click Create and open the designer" (the Create Workflow page's button).
- **cre-3**: "Add Event adds what starts the workflow, and Add Task adds a step" is now "The designer lists events and tasks in groups" (the designer has an Activities list with **All**, **Events** and **Tasks**, not Add Event and Add Task buttons).
- **evt-3**: "Click Save" is now "Click Apply" (the settings panel under the canvas).
- **pick-1**: "Click Add Task" is now "Open the Tasks list".
- **sms-2**: "Click Save" is now "Click Apply".
- **sms-3**: "and save" is now "and publish" (the **Publish** button is at the top of the designer).

Checked on screen: **Contact Center** holds ten tasks under Tasks (Enqueue Activity, Find Agent Numbers, Hand Off to Live Agent, Place Call or Send Message, Schedule Callback, Schedule Dialer Retry, Send Text Message, Set Agent Presence, Start Call Recording, Stop Call Recording); the outcomes of every task (Place Call or Send Message ends in Done, Already Started, Failed or Declined; Find Agent Numbers adds NotFound); the **Status** list of Set Agent Presence (no reserved, busy or wrap-up); the **Priority** choices of Enqueue Activity (Use queue default, Lowest to Highest); the **Campaign** field of Send Text Message; **Convert Lead**, **Update Contact** and **Lead Converted** under **Omnichannel CRM**; the presence menu of the soft phone (Available, Break, Away and the rest).

How the clips were made:

- Long values in the **From**, **To** and **Message** fields are pasted rather than typed: the designer checks a field on every keystroke and redraws it, and a slow check swallows typed characters.
- `05-forms` and `06-crm` add a task, show its fields and delete it again (the grey "Deleted 1 activity" notice is closed before the next card is clicked). Nothing is left on the workflow.
- `08-runs` sets the presence of the signed-in admin to Available once, which starts one run of **Look up agent numbers**.
- The soft phone says "No provider is configured" because the site has no phone provider; no call or text is made.
- Things that look like bugs: the toolbox lists a core task **Send SMS** under **Messaging** next to the CrestApps **Send Text Message**; the second is the one the video uses.
