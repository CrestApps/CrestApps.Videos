# Field Service: Workflows and AI Tools

**Feature:** `CrestApps.OrchardCore.Dispatch` (with `CrestApps.OrchardCore.WorkOrders` and
`CrestApps.OrchardCore.WorkOrders.Agreements`)

Why field service follow-up belongs in workflows and assistants, how the events and tools are grouped, the five work
order events and Service Agreement Expiring with their settings, the three visit events, a workflow that runs when a
work order is completed, and the seven conversation tools of the Field Service group of an AI profile. The title, description,
tags and chapters YouTube shows are in `video.json`; the shot list is in `shots.md`.

## Recording it again

Fake data only (Contoso, the Field service sample's records, Priya Patel at example.com). No email is sent: the
workflow's task is a Notify message. The AI chapter shows only the profile's tool list; nothing is asked of a model.

1. Site: `Blank` recipe, then the **Field service sample** recipe: the site and `seeded` snapshot of
   `field-service-ai-work-orders-and-dispatch-agents`. Code: CrestApps.OrchardCore `de69f2ee7`.
2. Features: add **Service Agreements** (`CrestApps.OrchardCore.WorkOrders.Agreements`), **Workflows**
   (`OrchardCore.Workflows`), and **Orchard Core AI Agent** (`CrestApps.OrchardCore.AI.Agent`) with **AI Chat** and
   the site's AI connection.
3. Seed: the type **No heat** without the signature requirement, a work order **No heat upstairs** moved to In
   progress, the workflow **Visit follow-up** (three visit events, not enabled), the AI profile **Field service
   assistant** with nothing ticked.
4. Record in order: `03-work-order-events` (builds and enables **Thank the customer**), `04-visit-events` (its last
   step completes the work order and shows the instance), `05-ai-tools`.

## What the recording session did

- Same Field Service site as the two agent videos (Blank recipe, **Field service sample** recipe, **Service Agreements**, **Workflows**, the AI features), restored from the seeded snapshot, then seeded off camera: the type **No heat** edited so a work order completes with one click (**The customer must sign** off, no photos needed), a fifth work order **No heat upstairs** (Priya Patel, 555-0142, 12 Alder Street, Cambridge, MA 02139) moved to **In progress**, and the workflow **Visit follow-up** (three start events, **Visit Assigned**, **Visit Status Changed** for Completed and Incomplete, and **Visit At Risk**, each joined to a Notify task) imported disabled. The profile **Field service assistant** has no agents or tools ticked. No AI chat is used; the chat's floating button is hidden.
- The workflow editor is the newer designer: the events are cards in the **Activities** list (type in **Search activities**; the group is **Work Orders**, with six cards including **Service Agreement Expiring**), a click on a card adds it, the **Done** outcome offers the next activity, and **Publish** makes the version live. So the narration of `wf-1`, `wf-2`, `wf-4` and `vis-4` says "Activities list", "click a card" and "publish" instead of "Add Event". **Thank the customer** is built on camera (event **Work Order Completed** for the type **No heat**, then a **Notify** task) and starts at once when the work order is completed.
- The picker and the activity panel print the inputs of an event ("The input has PreviousStatus.", the visit's fields) as code names; the **Available data** tab of an event lists only the workflow's own values, not the event's input. `wf-3` shows the picker cards instead.
- The panel of an activity is short (the bottom third of the editor), so its fields are scrolled into the middle of it before they are shown.
- The profile clip ticks **Work order status**, **Find a technician** and **Where is my technician**, saves, and opens the profile again; the agents list is long, so only the three field service agents are highlighted as they come into view.
