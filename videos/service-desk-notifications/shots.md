# Service Desk Notifications: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore unless they start
with another folder. Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme).
- **Features for this video:** **Tickets** (`CrestApps.OrchardCore.Tickets`; it depends on Orchard Core's e-mail
  notifications, which bring **Notifications**). **Ticket Approvals** and **Agreements** stay on from the shared seed:
  their types (**Ticket approvals**, **Agreement hours**, **Agreements ending**) then show in the profile.
- The site cannot send e-mail. That is used on camera: a reply to a requester without an account shows the "Not
  delivered" notice (`desk-4`).

## Seed data

Both batches `2-08-service-desk-portal-and-more` and `2-08-service-desk-time-approvals-and-reports` record on **one site each** with this seed. Seed it once, off camera,
then `snap seeded`; each video's own additions are listed after the shared list.

1. **Features** (Tools, Features), enabled before anything else: **Tickets** (`CrestApps.OrchardCore.Tickets`),
   **Tickets Portal** (`CrestApps.OrchardCore.Tickets.Portal`, brings **My Account** and Rate Limits),
   **Ticket Web Form** (`CrestApps.OrchardCore.Tickets.WebForm`), **Ticket Approvals**
   (`CrestApps.OrchardCore.Tickets.Approvals`), **Staff** (`CrestApps.OrchardCore.Staff`), **Accounts**
   (`CrestApps.OrchardCore.Accounts`), **Agreements** (`CrestApps.OrchardCore.Agreements`), **Time Tracker**
   (`CrestApps.OrchardCore.TimeTracker`), **Work Orders** (`CrestApps.OrchardCore.WorkOrders`), **Reports**
   (`CrestApps.OrchardCore.Reports`), **Report Builder** (`CrestApps.OrchardCore.Reports.Builder`), **Workflows**
   (`OrchardCore.Workflows`), **Audit Trail** (`OrchardCore.AuditTrail`), **Webhooks** (the CrestApps Webhooks
   feature), **Layers** (`OrchardCore.Layers`), **Contact Center** and **Tickets for Contact Center**
   (`CrestApps.OrchardCore.Tickets.ContactCenter`), and the AI features the site's Azure OpenAI connection needs (AI,
   AI Chat, the Azure OpenAI provider). Check each id under Tools, Features: only the Tickets ids were read from code.
2. **Recipe**: Configuration, Recipes, **Help desk starter**, Run. It adds the schedule **Help desk hours**, the
   service level **Standard help desk**, the desks **Support** (serves Customers) and **IT** (serves People inside the
   organization), the ticket type **IT request** with the taxonomy **IT categories** (Hardware > Laptop, Printer;
   Software > Access request; Network), and two workflows that start turned off. The Tickets feature itself adds the
   ticket type **Ticket**, the statuses **New**, **Open**, **Waiting for the requester**, **On hold**, **Solved**,
   **Closed**, and the priorities **Low**, **Normal**, **High**, **Urgent**.
3. **Users** (Security, Users; password `Password1!` for each, e-mail confirmed):
   - `priya`, Priya Patel, `priya.patel@example.com`, role Administrator: the second agent and the approver.
   - `jamie`, Jamie Chen, `jamie.chen@example.com`, no role: a customer.
   - `marcus`, Marcus Hill, `marcus.hill@example.com`, no role: a customer and a member of staff.
4. **Staff**: a staff record for Marcus Hill (user `marcus`) whose manager is Priya Patel's staff record, and a staff
   record for Priya Patel (user `priya`).
5. **Account**: **Contoso** (Accounts), with Jamie Chen as a member with the role **Admin** and Marcus Hill as a
   member.
6. **Team**: **Support team** with `admin` and `priya` as members; it is the Support desk's default team.
7. **Ticket type Ticket** (Design, Content Definition, Content Types, Ticket): add a Text field **Order number** to
   the type's own part. Leave **Customers can submit it** and **Customers fill this in** unticked: the portal video
   ticks them on camera.
8. **Tickets** on the Support desk, opened by `admin` from Service Desk, Tickets (requester, subject, first message):
   - T-1001, Jamie Chen, `Invoice shows the wrong address`, `The billing address on my last invoice is our old office.`
     One public reply from admin: `Thanks, Jamie. I corrected the address and sent a fresh invoice.` Status **Solved**.
   - T-1002, Jamie Chen, `Cannot sign in to the customer area`, `I get "account locked" after one attempt.` Status
     **Open**, assigned to admin, priority **High**.
   - T-1003, Marcus Hill, `Export to spreadsheet is empty`, `The export downloads but the file has no rows.` Status
     **New**, unassigned.
   The numbers are the ones the site gives; if they differ, use the site's numbers in the captions.


Additions for this video:

- A ticket whose requester has no account on the site: the web form video's **Question about bulk pricing** from
  Sofia Reyes (`sofia.reyes@example.com`). If it is not there, open one from Service Desk, Tickets with the requester's
  **Name** and **E-mail** typed in.
- Before `desk-4`, as `admin`, send the public reply `Yes: 10% from 50 lamps. I attached our price list.` on that
  ticket and wait until the delivery notice shows on the reply.

## 03-agent

Renders: the ticket page `Views/Tickets/Display.cshtml`; `Services/TicketAssignmentNotifier.cs`,
`Notifications/TicketNotificationObserver.cs`, `Notifications/TicketNotificationDisplayDriver.cs`,
`Views/TicketNotificationMeta.cshtml`.

- **agent-1** As `admin`: **Service Desk**, **Tickets**, open T-1003 **Export to spreadsheet is empty**. Set the
  assignee to **Priya Patel** and save. Switch to the `priya` browser: click the bell in the admin's top bar. The
  notice reads "A ticket was assigned to you: Export to spreadsheet is empty" with the meta line "T-1003 · Support".
  End frame: Priya's notification list with the notice.
- **agent-2** Click the notice: T-1003 opens. End frame: the ticket page in Priya's browser.
- **agent-3** As `admin`, on T-1003 add an **Internal Note** `Checked: the export job failed last night.` and send.
  In Priya's browser open the bell again: "A note was added to your ticket: Export to spreadsheet is empty". End
  frame: the two notices.
- **agent-4** As `priya`, on T-1002 (assigned to admin) add an **Internal Note** `@admin can you confirm the lockout
  policy?` and send. In the admin browser, the bell shows "You were mentioned on ...". End frame: the mention.

## 04-prefs

Renders: Orchard Core's user notification preferences on the profile (the types registered in `Startup.cs`,
`NotificationsStartup`).

- **prefs-1** As `priya`: the user menu at the top right, **Profile**. Scroll to the notification section. Move down
  the types and their descriptions: **Tickets assigned to you**, **Tickets given to your team**, **Replies from
  requesters**, **Internal notes on your tickets**, **Status changes on your tickets**, **Service-level targets**,
  **Tickets merged into yours**, **Mentions**, **Ticket approvals**, **Ticket workflow notices**. End frame: the list.
- **prefs-2** Under the e-mail method, clear **Status changes on your tickets**. Click **Save**. End frame: saved,
  the box cleared.
- **prefs-3** Scroll to the requester types: **Your requests received**, **Replies to your requests**, **Your
  requests solved**, **Rating your solved requests**. End frame: those four.

## 05-desk

Renders: `Views/TicketDeskPeople.Edit.cshtml`, the reply entry on `Views/Tickets/Display.cshtml`;
`src/Core/CrestApps.OrchardCore.Tickets.Core/Services/TicketEmailDeliveryObserver.cs`.

- **desk-1** As `admin`: **Service Desk**, **Desks**, **Edit** on **Support**. Highlight **Tell the requester**
  (ticked) and its hint ("When their ticket is received, answered and solved: through their notifications when they
  have an account on the site, otherwise by e-mail. The messages are written under Settings › Service Desk."). End
  frame: the checkbox and hint.
- **desk-2** Keep the hint highlighted. End frame: the same.
- **desk-3** Highlight **Tell the assignee** (ticked) and its hint ("When a ticket is assigned to them, and the
  members of its team when it is given to their team."). Do not save. End frame: the checkbox.
- **desk-4** **Service Desk**, **Tickets**, open **Question about bulk pricing**. On the reply sent before the clip,
  highlight the notice "Not delivered yet; trying again. ..." or "Not delivered to the requester: ...". End frame: the
  reply with its notice.

## 06-templates

Renders: `Drivers/TicketEmailSettingsDisplayDriver.cs`,
`src/Modules/CrestApps.OrchardCore.Resources/Views/TemplatedEmailLayoutEditor.cshtml`,
`TemplatedEmailTemplateEditor.cshtml`; menu in `Navigation/` (`TicketSettingsAdminMenu`).

- **tpl-1** As `admin`: **Settings**, **Service Desk** (`/Admin/settings/service-desk`). Highlight the card
  **Notification Layout** with its introduction and the **Layout** box and hint. End frame: the card.
- **tpl-2** Scroll over the four cards **Ticket received**, **Reply from an agent**, **Ticket solved**, **Rate a
  solved ticket**. End frame: the cards.
- **tpl-3** In **Ticket received**, turn on **Use my template**. **Subject**: `We have your request`. In **Body**
  type two plain sentences: `Thank you for writing to Contoso. We answer within one business day.` Highlight the hint
  "Off sends the e-mail as built, with the layout around it." End frame: subject and body filled.
- **tpl-4** In **Reply from an agent**, highlight the line that starts **Also:** (the reply's message and author).
  Scroll to the bottom and click **Save**. End frame: the settings saved message.
- **tpl-5** Scroll back to the Notification Layout introduction and hold on it while the narration covers guests. End
  frame: the introduction.

## Verify on screen

- **prefs-1**, **prefs-2**: the name of the notification section on the profile and of the e-mail method (the manual
  says **Notification Types** and **Email Notifications**); the order of the types; that Priya may edit her profile.
- **agent-1**: where the assignee is changed on the ticket page (fork A's `service-desk` videos cover that form) and
  the exact line of the notice.
- **agent-4**: the user name to type after the at sign, and the mention's exact wording ("You were mentioned on ...").
- **desk-4**: which of the two notices the reply shows on this site and its reason text.
- **tpl-1**: the settings route and whether the AI Assistant card shows first on the page (it is covered by the AI
  assistant video).
- **tpl-3**, **tpl-4**: the introduction and the **Also:** line show placeholder names in double braces. Keep them on
  screen as the page shows them, but do not zoom in on them or read them out.

## Docs fixes

- `user-manual/service-desk/notification-templates.md` says "open **Notification templates**"; the page has no such
  tab or card. It has the card **Notification Layout** and one card for each message.
- `user-manual/service-desk/notification-templates.md` does not mention the **Layout** or the **Use my template**
  switch.
- `user-manual/service-desk/notifications.md`: check the name of the profile section against the screen (**Notification
  Types** in the manual).

## Possible bugs

- `TemplatedEmailTemplateEditor.cshtml`: the hint "Off sends the e-mail as built" speaks of e-mail only, while the
  Service Desk also sends these messages as site notifications (the card's introduction says so).

## Docs embeds

- `user-manual/service-desk/notifications.md`: the whole video under the introduction; "Choose how you get each one"
  with chapter 04.
- `user-manual/service-desk/notification-templates.md`: chapter 06 under the introduction; "How requesters get them"
  with chapter 05.
- `modules/tickets/emails-and-notifications.md`: the whole video under the introduction.
