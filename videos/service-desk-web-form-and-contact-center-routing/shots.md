# Ticket Web Form and Contact Center Routing: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore unless they start
with another module's folder. Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme), front end
  TheTheme.
- **Features for this video:** **Tickets**, **Ticket Web Form** (`CrestApps.OrchardCore.Tickets.WebForm`; brings
  Rate Limits), **Tickets for Contact Center** (`CrestApps.OrchardCore.Tickets.ContactCenter`; needs the Contact
  Center queues feature), the messaging workspace (the feature that adds the messaging inbox) for `07-conversation`,
  and **Flows**, **Autoroute**, **Title** for the page that carries the widget.
- **ReCaptcha stays off**, so the widget editor shows its warning. No provider is contacted: the visitor's e-mails
  are not sent.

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

- Content type **Page** (Design, Content Definition, Content Types, Create new type): parts **Title**, **Autoroute**
  and **Flow**; Creatable, Listable, Draftable. A draft page **Contact us** with the permalink `contact` and an empty
  flow.
- Contact Center queue **Support queue** (Contact Center, Queues) with `admin` and `priya` as its agents; `priya` is
  signed in to the agent desktop and available before `queue-3`.
- One messaging conversation with the contact **Jamie Chen** (`+1 555 0142`) holding two inbound messages: `Hi, my
  export to spreadsheet is empty.` and `It worked last week.` Seed it the way the messaging videos do (no provider is
  reached); if no conversation can exist on this site, record `07-conversation` as a slide with the same narration.

## 03-widget

Renders: `Views/TicketFormPart.Edit.cshtml`, `WebForm/TicketFormPartDisplayDriver.cs`,
`Migrations/TicketFormMigrations.cs` (the widget type **Ticket Form**).

- **widget-1** As `admin`: **Content**, **Content Items**, **Edit** on **Contact us**. In the flow click **Add
  Widget** and choose **Ticket Form**. End frame: the widget's editor open in the flow.
- **widget-2** Open **Ticket type** ("Choose one", Ticket, IT request) and choose **Ticket**. Open **Desk** and
  choose **Support**. End frame: both chosen.
- **widget-3** Highlight **After sending** and its hint ("What the visitor reads once their request is sent. Leave it
  empty for a thank-you with the request's number."). Leave it empty. End frame: the field and hint.
- **widget-4** Highlight the warning at the top of the widget editor ("Without a reCAPTCHA challenge, robots can send
  requests through this form from many addresses. ..."). Click **Publish**. End frame: the page published.

## 04-visitor

Renders: `Views/TicketFormPart.cshtml`, `Views/Shared/_TicketProtectedInputs.cshtml`,
`WebForm/TicketFormController.cs`.

- **visitor-1** In a signed-out browser context open `/contact`. **Your name**: `Sofia Reyes`. **Your e-mail**:
  `sofia.reyes@example.com`. **Subject**: `Question about bulk pricing`. End frame: the three fields filled.
- **visitor-2** Fill **Order number** with `SO-10511` if the field shows (it is a field customers fill in). In **How
  can we help?** type `Do you offer a discount for 50 desk lamps or more?` End frame: the form filled.
- **visitor-3** Click **Share a login or other secret (optional)** to open it, show **What it is** and **The
  secret**, close it again. Click **Send**. End frame: the green message "Thank you. We received your request T-...
  and will get back to you."
- **visitor-4** In the `jamie` browser open `/contact`: the form starts at **Subject** (no name, no e-mail). Do not
  send. End frame: the shorter form.

## 05-ticket

Renders: `Views/Tickets/Index.cshtml`, `Views/Tickets/Display.cshtml`.

- **ticket-1** As `admin`: **Service Desk**, **Tickets** (`/Admin/tickets`). The first row is **Question about bulk
  pricing**, requester Sofia Reyes. End frame: the list with the row highlighted.
- **ticket-2** Click it (`/Admin/ticket/{id}`). The requester card shows Sofia Reyes and `sofia.reyes@example.com`;
  **Conversation** holds the message. Highlight **Reply to the Requester**; do not send. End frame: the ticket page.

## 07-conversation

Renders: `Views/MessagingConversationTicket.cshtml` (placed in the conversation's Actions zone by
`Messaging/ConversationTicketDisplayDriver.cs`), `Views/Tickets/Create.cshtml`,
`Messaging/TicketConversationSource.cs`.

- **conv-1** As `admin`, open the messaging inbox and the conversation with Jamie Chen. Highlight the **Open a
  Ticket** button. End frame: the conversation with the button.
- **conv-2** Click it (`/Admin/tickets/new?conversation=...`). The new ticket form shows Jamie Chen as the requester,
  the subject "Follow-up of the conversation with Jamie Chen" and the message starting "Conversation on ... with Jamie
  Chen:". Do not save. End frame: the filled form.

## 08-queue

Renders: `CrestApps.OrchardCore.Tickets.ContactCenter/Views/TicketDeskQueue.Edit.cshtml`,
`CrestApps.OrchardCore.Tickets.ContactCenter/Services/TicketQueueRouter.cs`.

- **queue-1** As `admin`: **Service Desk**, **Desks**, **Edit** on **Support**. Scroll to the card **Contact
  Center**. End frame: the card with the select **Contact Center queue** on **None**.
- **queue-2** Choose **Support queue** and highlight the hint ("New tickets on this desk that nobody has yet are
  offered to agents through this queue, with its presence, capacity and skills; the agent who accepts one gets the
  ticket. Agents accept offers in the agent desktop."). Click **Save**. End frame: the desk saved.
- **queue-3** Off camera, as `admin`, open a ticket on Support for Marcus Hill, `Printer driver will not install`,
  unassigned. On camera, in the `priya` browser, the agent desktop shows the offer; accept it. Then open the ticket:
  the assignee is Priya Patel. End frame: the ticket page with the assignee.
- **queue-4** Stay on the ticket page; point at the status and assignee fields while the narration lists what
  withdraws an offer. End frame: the ticket page.

## Verify on screen

- **widget-1**: the name of the button that adds a widget to a flow, and that **Ticket Form** is in its list.
- **widget-4**: the warning says "Configuration > Features" and "Settings > Security > reCaptcha"; check both paths on
  the site (see Possible bugs).
- **visitor-2**: whether **Order number** and a category picker (**What is it about?**) show for the Ticket type.
- **visitor-3**: the exact thank-you text and whether it shows the number.
- **ticket-1**: the requester's name in the row, and the channel the ticket carries.
- **conv-1**: the menu path of the messaging inbox and where the conversation's actions sit.
- **queue-3**: how the agent desktop shows a ticket offer (a task activity) and the name of the accept button; if no
  offer arrives on this site, keep the frame on the desk's card and say so in `DONE.md`.
- The names of the features under Tools, Features that provide the queues and the messaging workspace.

## Docs fixes

- `user-manual/service-desk/web-form.md` says to set the keys under **Settings**, **Security**; the widget's own
  warning says "Settings > Security > reCaptcha". Name the last step in the manual too.
- `user-manual/service-desk/web-form.md` does not name the widget's fields (**Ticket type**, **Desk**, **After
  sending**) or the visitor's labels (**Your name**, **Your e-mail**, **Subject**, **How can we help?**).
- `user-manual/service-desk/index.md` and `modules/tickets/integrations.md`: the **Open a Ticket** button of a
  messaging conversation has no user-manual page.

## Possible bugs

- `Views/TicketFormPart.Edit.cshtml`: the warning tells the administrator to turn on ReCaptcha "under Configuration >
  Features"; features are under **Tools**, **Features** in this admin.
- `Views/TicketFormPart.cshtml`: the guest's **Your name** input is not marked required while **Your e-mail** is, yet
  the controller's error says "Please give your name, a subject, your request, your e-mail address ...".

## Docs embeds

- `user-manual/service-desk/web-form.md`: the whole video under the introduction; "Add the form" with chapter 03,
  "What visitors do" with chapter 04, "Keep robots out" with chapter 06.
- `user-manual/service-desk/contact-center-routing.md`: chapter 08 under the introduction.
- `modules/tickets/portal-and-web-form.md`: chapter 03 on the web form section.
- `modules/tickets/integrations.md`: chapter 07 on the messaging section.
