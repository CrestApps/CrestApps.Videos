# Tickets Portal: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore. Admin routes are
relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme), front end
  TheTheme.
- **Features for this video:** **Tickets** (`CrestApps.OrchardCore.Tickets`), **Tickets Portal**
  (`CrestApps.OrchardCore.Tickets.Portal`; it turns on **My Account**, `CrestApps.OrchardCore.Users.Account`, and
  Orchard Core's Rate Limits), **Accounts** (for the account tab) and **Staff**.
- No e-mail leaves the site, so the guest's link and the rating message are slides (`08-guest`) and a described
  setting (`rate-1`).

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


Additions for this video: none before recording. `03-setup` changes the Ticket type on camera; record it first.
For `05-follow`, T-1002 needs one public reply from admin before the clip: `Hi Jamie, I unlocked your account. Please
try again.` with the file `how-to-reset.pdf` attached (any small PDF with that name).

## 03-setup

Renders: `Views/TicketPartSettings.Edit.cshtml`, `Views/TicketFieldCustomerSettings.Edit.cshtml`,
`Views/TicketDeskFields.Edit.cshtml`.

- **setup-1** Signed in as `admin`. Click **Design**, **Content Definition**, **Content Types**, then **Edit** on
  **Ticket**. Click **Edit** on its **Ticket** part. End frame: the part's settings (Desk, Team, Priority,
  Service-level policy, ...).
- **setup-2** Scroll to **Customers can submit it**, tick it and highlight its hint ("With Tickets Portal on,
  customers see this type under New request in My account, on the desks that serve customers."). In **Description
  for customers** type `A question or a problem with a product or an order.` Click **Save**. End frame: saved.
- **setup-3** Back on the Ticket type, click **Edit** on the field **Order number**. Tick **Customers fill this in**
  and highlight its hint. Click **Save**. End frame: the field's settings saved.
- **setup-4** Click **Service Desk**, **Desks** (`/Admin/tickets/desks`), then **Edit** on **Support**. Highlight
  **Serves** with its two options **Customers** and **People inside the organization**; Customers is chosen. Do not
  save. End frame: the Serves field.

## 04-send

Renders: `Views/TicketPortal/Index.cshtml`, `_TicketPortalList.cshtml`, `Create.cshtml`, `_TicketPortalCreate.cshtml`,
`Display.cshtml`, `_TicketPortalThread.cshtml`; menu item in `Portal/TicketsAccountMenu.cs`.

- **send-1** Signed in as `jamie` (a second browser context). Open `/account` and click **Requests** in the account
  menu (`/account/requests`). The list shows T-1002 and T-1001 with their status badges (as customers see them: "In
  progress", "Solved"). End frame: the list with the **New request** button.
- **send-2** Click **New request** (`/account/requests/new`). The page reads "What do you need help with?" with a card
  for **Ticket** ("A question or a problem with a product or an order.") and, if the site offers it to Jamie, **IT
  request**. End frame: the cards.
- **send-3** Click the **Ticket** card. **Subject**: `Wrong item in my order`. **Order number**: `SO-10482`. End
  frame: both filled.
- **send-4** **Describe your request**: `I ordered the blue desk lamp and received the black one. Can you swap it?`
  Drop `lamp.jpg` on **Files**. Point at the collapsed line **Share a login or other secret (optional)** without
  opening it (the protected information video covers it). End frame: message and file.
- **send-5** Click **Send Request**. End frame: the request page, the green message "We received your request.", the
  title with the new number and subject, the status badge and "Opened ...".

## 05-follow

Renders: `Views/TicketPortal/_TicketPortalList.cshtml`, `_TicketPortalThread.cshtml`,
`Views/Shared/Components/TicketFiles/Default.cshtml`; the agent's page `Views/Tickets/Display.cshtml`.

- **follow-1** As `jamie`, click **Requests** in the breadcrumb. The new request is first. Click T-1002 **Cannot sign
  in to the customer area**. End frame: the request page.
- **follow-2** Move over the status badge, "Opened ...", the first card (header **You**) and the agent's card (header
  with the agent's name and the time, the file `how-to-reset.pdf`). End frame: the conversation.
- **follow-3** In **Reply** type `That worked, thank you. Can you also remove my old phone number?` Click **Send**. End
  frame: "Your reply was sent." and the reply at the end of the conversation.
- **follow-4** Switch to the admin browser: **Service Desk**, **Tickets**, open T-1002. The requester's reply is in
  **Conversation**. End frame: the agent's ticket page with the reply.

## 06-account

Renders: `Views/TicketPortal/_TicketPortalList.cshtml` (the tabs).

- **account-1** As `jamie`, on `/account/requests`: highlight the tabs **My requests** and **Contoso's requests**. End
  frame: the two tabs.
- **account-2** Click **Contoso's requests** (`/account/requests?organization=true`). The list also shows T-1003 with
  **Marcus Hill** next to its subject. End frame: the account's list.

## 07-rate

Renders: `Views/TicketDeskPeople.Edit.cshtml`, `Views/TicketPortal/_TicketPortalThread.cshtml`,
`_TicketPortalRating.cshtml`, `Views/Tickets/Display.cshtml` (History).

- **rate-1** As `admin`: **Service Desk**, **Desks**, **Edit** on Support. Scroll to **Ask requesters to rate a solved
  ticket after (hours)** and highlight its hint. Type `24`, click **Save**. End frame: the field.
- **rate-2** As `jamie`, open T-1001 **Invoice shows the wrong address** (Solved). Scroll to the card **How did we
  do?** with the buttons 1 to 5, "1 is poor, 5 is excellent." and **Anything to Add? (Optional)**. End frame: the
  card.
- **rate-3** Click **5**, type `Fixed the same day.` and click **Send My Rating**. End frame: "Thank you for your
  rating.", the card titled "Your Rating: 5 Out of 5" and the button **Update My Rating**.
- **rate-4** As `admin`, open T-1001 and click **History**: the rating entry with the score and comment. End frame:
  the History entry.

## Verify on screen

- **send-1**: the name of the account page and of its menu (the breadcrumb says **Your Account**; the feature is
  **My Account**). The narration says "the account page".
- **send-2**: whether **IT request** is offered to Jamie (it is customer-submittable, but its default desk IT serves
  people inside the organization and Jamie is not staff). The narration only says "one card for each ticket type
  customers may submit".
- **send-3**: that the Order number field shows on the customer's form once **Customers fill this in** is ticked, and
  that the subject's label is **Subject**.
- **send-1**, **send-5**: the status labels customers see ("Received", "In progress", "Solved").
- **follow-2**: the file list under the agent's reply, and the request's files block (the TicketFiles component).
- **follow-4**: whether the reply moves T-1002 to another status.
- **rate-4**: how the History entry of a rating reads.
- **setup-3**: where the field's **Edit** button is (the type's own part named Ticket, or the Ticket type page).
- **guest-1**: "View your request" is the link text of the e-mails; ninety days is `TicketPortalAccess`.

## Docs fixes

- `user-manual/service-desk/portal.md`, Menu row: "Content Types and Service Desk" reads as one menu; it is two paths
  (**Design**, **Content Definition**, **Content Types**; and **Service Desk**, **Desks**).
- `user-manual/service-desk/portal.md` says requesters find **Requests** under **My account**; the page's breadcrumb
  reads **Your Account**. Use one name.
- `user-manual/service-desk/portal.md`, Ratings: the buttons are **Send My Rating** and **Update My Rating**, and the
  card is **How did we do?**; the page does not name them.

## Possible bugs

- `Views/TicketPortal/Create.cshtml`: the breadcrumb title is "New Request" while the page title and the button are
  "New request" (two spellings of one label on the same page).
- `Views/TicketApprovalSettings.Edit.cshtml` (seen while reading): the hint says "add one under Tickets, Statuses";
  the menu is **Service Desk**, **Statuses**.

## Docs embeds

- `user-manual/service-desk/portal.md`: the whole video under the introduction; "Set it up" with chapter 03, "What
  requesters do" with chapters 04 and 05, "Account administrators" with chapter 06, "Ratings" with chapter 07.
- `modules/tickets/portal-and-web-form.md`: the whole video under the introduction.
