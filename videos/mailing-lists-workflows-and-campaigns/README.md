# Mailing lists in workflows and campaigns

**Feature:** `CrestApps.OrchardCore.MailingLists` (Mailing Lists), with Orchard Core Workflows and
`CrestApps.OrchardCore.Marketing` (Marketing)

The workflow category **Mailing Lists**: the tasks **Subscribe to Mailing List** (**Mailing list**, **E-mail**,
**Name**, **Sign-up place**, outcomes **Done** and **Failed**) and **Unsubscribe from Mailing List** (**Mailing list**,
**E-mail**), the events **Mailing List Member Subscribed**, **Mailing List Member Verified** and **Mailing List Member
Unsubscribed**, a member who joined through a workflow, and the **Send to** choice of a Marketing campaign (**The
customers of a segment** or **The members of a mailing list**, **Mailing list**, **Preview as**). Writing and sending a
campaign is in the published `marketing` video; broadcasts of the Email Messaging Channel are in the email channel
videos. The admin only: Liquid values are typed into the task's fields outside the narration and no code is explained.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; the shared seed of the batch (lists **Weekly News**, **Product
Updates**, **Trade Fair Contacts**), plus **Workflows**, **HTTP Workflows Activities** and **Marketing**. Seed (exact
values in `shots.md`): the workflows **Contact form sign-up**, **Account closed** and **Tell sales about subscribers**,
and one member who joined through the first workflow (`alex.rivera@example.com`, sign-up place `contact-form`).

Clips, in order: `03-subscribe`, `04-unsubscribe`, `05-events`, `06-campaign` (chapters 01, 02 and 07 are slides).
Nothing is saved in `06-campaign` (a campaign needs a sending address of the Email Messaging Channel to be saved).

## What the recording session did

- Started from the shared "mailing" store (Contoso, Blue scheme) with Workflows, HTTP Workflows Activities, Marketing and Notifications turned on, and the three lists.
- Three workflows were seeded off camera: **Contact form sign-up** (only its Http Request start event; the Subscribe task is added on camera), **Account closed** (Http Request, then Unsubscribe from Mailing List with an empty list) and **Tell sales about subscribers** (Mailing List Member Subscribed, then a Log task).
- Before the capture, the Contact form sign-up workflow was run once (with the task) to create `alex.rivera@example.com` on Product Updates, joined through Workflow with the sign-up place `contact-form`; the task was removed again afterwards.
- The workflow editor of this build is a canvas with an Activities list on the left, not "Add Task" and "Add Event" buttons. The task is dragged from the Mailing Lists category of that list, and events are found under the Events filter of the same list. The narration of `sub-1` and `ev-1` was reworded to match.
- The panel under the canvas that holds an activity's fields is made taller while recording, so that a field and its hint are both visible. Nothing else of the page is changed.
- The campaign page is filled in but never saved or sent; the warning about the missing sending address stays in the frame. The body of the e-mail is typed into the code editor; the preview shows "Hello ," for the person without a name.
