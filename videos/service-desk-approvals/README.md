# Ticket Approvals

**Feature:** `CrestApps.OrchardCore.Tickets.Approvals`

The **Ticket Approvals** feature: the **Approval** card of a ticket type's **Ticket** part (**Status while
waiting**, three steps with a name, **Approvers** and **The requester's manager**), a ticket that waits with its
**Approval** card (**Waiting**, **Later**, **Approved**, **Not approved**, **Canceled**), the approver's notification
and the page **Approve T-...** with **Comment**, **Approve** and **Refuse**, the refusal the requester reads, and
**Cancel the approval** with **Cancel and Send It to Work**. The Approvals building block that pay runs and other
modules use is a different feature, covered by the `approvals-*` videos. The video shows the admin only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-time-approvals-and-reports` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, Ticket Approvals, Staff, Notifications.
- **Seed for this video:** the status **Waiting for approval** (category Pending); Marcus Hill's staff record has Priya Patel as manager (shared seed). The approval steps of **IT request** are set on camera.
- **Clips, in order:** `03-setup` (admin), `04-wait` (admin), `05-approve` (priya, then admin), `06-refuse` (priya, then admin).
- Two browser contexts: `admin` and `priya`. Record in order; `04-wait` opens the first request, `05-approve` approves it twice, `06-refuse` opens two more (one refused, one canceled).

## Notes from the take

- No narration changed. The screen matched every step.
- The requester of **Laptop for a new colleague** is picked with the **User** option (`marcus`), not **Staff member**: see
  "Seen on screen, not fixed". The three requests are opened for the same requester; the second and third (**Second
  monitor**, **Access to the finance system**) are opened off the camera in `06-refuse`.
- The approver of step 1 is the requester's manager, who is Priya Patel (shared seed); the page lists her by user name,
  `priya`. Step 2 is the role Finance with `admin` as the approver, so `05-approve` ends with `admin` approving in the
  ticket's **Approval** card. After the last approval the ticket goes back to **Open**.
- A refusal is a public reply and solves the ticket; a refusal without a comment is not accepted ("Say why the request isn't
  approved; the requester reads it."). The success messages read "You approved the request." and "You refused the request;
  the requester was told why."
- The history of a canceled approval reads "Approval canceled: Priya is on leave; approved by phone."; the button is **Cancel
  and Send It to Work**, the field **Why**.
- Notifications must be on, and Staff for the Manager step: Priya's bell shows "A request waits for your approval: ...".

## Seen on screen, not fixed

- A ticket whose requester is picked as **Staff member** has no user, so the step **The requester's manager** is skipped
  ("Skipped for want of an approver: Manager."). Picking the same person as a **User** works.
- The hint under **Status while waiting** says to add the status "under Tickets, Statuses"; in the menu it is **Service Desk**,
  **Statuses**.
