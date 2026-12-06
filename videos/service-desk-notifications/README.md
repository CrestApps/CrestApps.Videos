# Service Desk Notifications

**Feature:** `CrestApps.OrchardCore.Tickets`

What the Service Desk tells people and how: the notices agents get in the notification center, the notification
types in a user's profile and the methods for each, a desk's **Tell the requester** and **Tell the assignee**, the
"Not delivered" notice on a reply whose e-mail could not be sent, and the **Notification Layout** and message cards
under Settings, Service Desk. The video shows the admin only: no code or configuration files. The recording site
sends no e-mail, so the messages themselves are not shown in a mailbox.

## Recording it again

- **Site:** the batch's Blank site with the shared seed (see `shots.md`).
- **Features:** Tickets (it turns on Notifications and their e-mail method), Ticket Approvals and Agreements only so
  that their types show in the profile.
- **Seed for this video:** the guest ticket of Sofia Reyes from the web form video, or one opened by hand for a
  requester who is not on the site.
- **Clips, in order:** `03-agent` (admin, then `priya`), `04-prefs` (`priya`), `05-desk` (admin), `06-templates`
  (admin).

### What the December 2026 recording did

- Recorded on the `desk` site of batch `2-08-service-desk-portal-and-more`: a **Blank** site named Contoso with the
  shared service desk seed (users `admin`, `priya`, `jamie` and `marcus`, the desk **Support** and its team, tickets
  T-1 to T-3). The captions use those numbers.
- Added off camera: the ticket **Question about bulk pricing** (T-4) from Sofia Reyes, who has no account, with
  the agent's reply *Yes: 10% from 50 lamps. I attached our price list.* and the file *price-list.pdf* (fake). The site
  cannot send e-mail, so the reply shows **Not delivered yet; trying again. Email settings must be configured before an
  Email message can be sent.**
- `03-agent` uses one browser and changes the sign-in between steps, off camera (admin, then Priya). T-3 is assigned to
  Priya on camera; her bell then shows **A ticket was assigned to you: T-3 Export to spreadsheet is empty**. She opens
  it from the notice, so that notice is read and the next bell shows only the new notice, **A note was added to your
  ticket**. The mention, `@admin can you confirm the lockout policy?` on T-2, shows as **You were mentioned on T-2
  Cannot sign in to the customer area** in the admin's bell.
- `04-prefs`: the profile has the section **Notifications**, with **Notification Methods** (**Email Notifications**) and a
  table **Notification Types**, in alphabetical order, not in the order of the plan. Priya's e-mail method and every
  type were ticked off camera, so clearing **Status changes on your tickets** is a change; **User updated
  successfully.** follows.
- `05-desk` shows **Tell the requester** and **Tell the assignee** on the desk **Support** (not saved), and the reply of
  T-4 with its **Not delivered** notice.
- `06-templates`: the page is **Settings**, **Service Desk**. The default body of a message is `{{ Content }}`; the clip
  clears it before typing the two sentences of **Ticket received**.
