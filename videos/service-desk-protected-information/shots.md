# Protected Information on Tickets: shot list

Source paths are relative to `src/Modules/CrestApps.OrchardCore.Tickets/` of CrestApps.OrchardCore
(`C:\cavideo\r4\oc-main`, `de69f2ee7`) unless they start with `src/`. Admin routes are relative to the site root.

## Site

- **Setup recipe:** Blank, site name **Contoso**, SQLite, user `admin`. Admin theme TheAdmin (Blue scheme), front end
  TheTheme.
- **Features for this video:** **Tickets** (`CrestApps.OrchardCore.Tickets`), **Tickets Portal**
  (`CrestApps.OrchardCore.Tickets.Portal`) for `05-requester`, **Accounts** and **Staff** (shared seed).
- The secrets are fake: values such as `marcus.hill / Winter-Example-42` that belong to no real system.
- `admin` has the Administrator role, so it may show protected information on every desk.

## Seed data

The whole batch `2-08-service-desk-portal-and-more` records on **one site** with one shared seed. The full list
(features, the **Help desk starter** recipe, the users `priya`, `jamie` and `marcus` with password `Password1!`, the
staff records, the account **Contoso**, the **Support team**, the **Order number** field and the tickets T-1001 to
T-1003) is under "Seed data" in `service-desk-portal/shots.md`. Seed it once, off camera, then `snap seeded`. In
short: Blank site **Contoso**; `admin` and Priya Patel are agents and administrators; Jamie Chen and Marcus Hill are
customers of the account Contoso; the desks **Support** (serves Customers) and **IT** (serves People inside the
organization); T-1001 `Invoice shows the wrong address` (Jamie, Solved), T-1002 `Cannot sign in to the customer area`
(Jamie, Open, assigned to admin, High), T-1003 `Export to spreadsheet is empty` (Marcus, New, unassigned). The ticket
numbers are the ones the site gives; if they differ, the captions follow the site.

Additions for this video: none before recording. The clips create the protected items on camera:

- `03-add` opens a ticket for Marcus Hill with the item **VPN login**, then adds **Admin console login** to it.
- `05-requester` adds **Customer area login** to T-1002 from Jamie's account.

Record `03-add`, `04-show`, `05-requester`, `06-control` in this order: each uses what the one before left.

## 03-add

Renders: `Views/Tickets/ChooseType.cshtml`, `Views/Tickets/Create.cshtml`, `Views/TicketCreateProtected.Edit.cshtml`, `Views/Tickets/Display.cshtml`, `Views/Tickets/_TicketProtectedInformation.cshtml`, `Views/Items/TicketRow.Tags.SummaryAdmin.cshtml`.

- **add-1** Signed in as `admin`. Click **Service Desk**, **Tickets** (`/Admin/tickets`), **New Ticket**, choose the type **Ticket**. Fill the requester **Marcus Hill**, the desk **Support**, the subject `VPN stops after ten minutes` and the message `The VPN drops every ten minutes since Monday.` Scroll to the row **Protected information**. End frame: the row with its two boxes and its hint.
- **add-2** In the first box (placeholder "Label, such as VPN login") type `VPN login`; in the second (placeholder "Value") type `marcus.hill / Winter-Example-42` (dots only on screen). Highlight the hint "Optional. A login or other secret the requester gave: kept encrypted...". Click **Create**. End frame: the new ticket's page with "Ticket T-1004 was created."
- **add-3** On the ticket page highlight the badge **Contains protected information** in the bar, click it (it jumps to the card), then highlight the card **Protected information** in the right column: the label **VPN login**, the dots, and the line "Added by admin" with the date. End frame: the card.
- **add-4** In the card click **Add protected information** (it unfolds). **Label**: `Admin console login`. **Value**: `ops-admin / Example-Key-7781`. Click **Add**. End frame: the card with two labels, both hidden.
- **add-5** Click **Service Desk**, **Tickets**. Highlight the yellow **Protected** badge (lock icon, tooltip "Contains protected information") on the row of T-1004. End frame: the list with the badge.

## 04-show

Renders: `Views/Tickets/_TicketProtectedInformation.cshtml`; messages in `Controllers/TicketsController.cs` (`ShowProtected`, `HideProtected`); history lines in `src/Core/CrestApps.OrchardCore.Tickets.Core/Services/DefaultTicketProtectedInformation.cs`.

- **show-1** Open T-1004. In the card **Protected information** click into the box under **Your password, to show it** and type the site's test password (dots only). Highlight the hint "It shows for 5 minutes. Showing it, and each wrong password, is noted on the ticket's history." Click **Show**. End frame: the page reloaded with both values readable under their labels.
- **show-2** Highlight the two values, then the **Hide** button in the card's header. Click **Hide**. End frame: the card with dots and the password box back.
- **show-3** Type a wrong password (`not-my-password`, dots only) and click **Show**. End frame: the red message "That password isn't right." and the card still hidden.
- **show-4** Scroll to the card **History** at the bottom of the left column. Highlight in turn the entries "Protected information was added: VPN login.", "Protected information was added: Admin console login.", "The protected information was shown: VPN login, Admin console login." and "A wrong password was given to show the protected information.", each with `admin` and the time. End frame: the History card.

## 05-requester

Renders: `Views/Shared/_TicketProtectedInputs.cshtml`, `Views/TicketPortal/_TicketPortalThread.cshtml`, `Views/TicketPortal/_TicketPortalProtected.cshtml`, `Views/TicketPortal/_TicketPortalList.cshtml`; `Portal/TicketPortalController.cs`.

- **req-1** Second browser context, signed in as `jamie`. Open `/account/requests`, click T-1002 **Cannot sign in to the customer area**. Scroll to the reply form and click **Share a login or other secret (optional)** (lock icon). Highlight the text "What you give here is kept encrypted, apart from your message... Don't put passwords in the message itself." End frame: the opened block with **What it is** and **The secret**.
- **req-2** In the reply box type `Here is the login that gets locked.` **What it is**: `Customer area login`. **The secret**: `jamie.chen / Spring-Example-19` (dots). Click **Send**. End frame: the request page with the reply in the conversation and the badge **Contains protected information** under the title.
- **req-3** Highlight the card **What you shared under protection**: the text "It's kept encrypted, and only the agents allowed to see it can show it, after confirming their password.", the label **Customer area login** with dots, the red **Remove** button, and **Your password, to show it** with **Show**. Do not click. End frame: the card.
- **req-4** Admin browser: open T-1002. Highlight the badge **Contains protected information** and, in the card **Protected information**, the label **Customer area login** with the line "From the requester" and the date. End frame: the card.

## 06-control

Renders: `TicketsPermissionsProvider.cs` and `src/Abstractions/CrestApps.OrchardCore.Tickets.Abstractions/TicketsPermissions.cs` (the permission), `Views/Tickets/_TicketProtectedInformation.cshtml` (the bin), `Views/TicketDeskSolved.Edit.cshtml` (the desk's card **Solved Tickets**).

- **ctl-1** Click **Security**, **Roles**, **Edit** on the role **Administrator** (or any agent role the site has). Type `protected` in the permission filter and highlight **View protected ticket information** (and its per-desk copies, if the page lists them). Do not change anything. End frame: the permission row.
- **ctl-2** Open T-1004. In the card **Protected information** click the red bin next to **Admin console login** (tooltip "Remove Admin console login"). The confirmation reads "Remove Admin console login? It can't be brought back." Confirm. End frame: the card with **VPN login** only.
- **ctl-3** Click **Service Desk**, **Desks** (`/Admin/tickets/desks`), **Edit** on **Support**. Scroll to the card **Solved Tickets** and highlight **Delete protected information after (days)** with its hint "Days after a ticket is closed that its protected information (logins and other secrets) is deleted. 0 keeps it." Type `30`. End frame: the field with 30.
- **ctl-4** Highlight the hint's "0 keeps it.", then click **Save**. End frame: the desks list with the saved message.

## Verify on screen

- **add-1**: the new ticket form's field order and labels for requester, desk, subject and message (they come from `Views/TicketCreateRequester.Edit.cshtml`, `TicketCreateRouting.Edit.cshtml`, `TicketCreateMessage.Edit.cshtml`; the batch `2-07` video `service-desk-ticket-list-and-new-tickets` names them), and that the row label is **Protected information**.
- **add-2**: the number of the new ticket (T-1004 if the shared seed made three tickets and the portal video's request was not recorded first; use the site's number everywhere).
- **show-1**: the hint's number of minutes (5, from `TicketProtectedReveals.Window`).
- **show-4**: the exact wording and order of the History entries, and that History is a card under Conversation and Files (it is the Timeline component with the title History).
- **req-1**: that the block is under the reply box of a request that is still open, and its summary text.
- **req-3**: that **Remove** and **Show** both show for a signed-in requester (`CanRemoveProtected`, `CanShowProtected`).
- **ctl-1**: how the Roles editor lists the permission: the code names it **View protected ticket information**, and desks get their own copies of the desk permissions (`TicketsPermissions.ForDesk`); narrate the label the page shows.
- **ctl-2**: the confirmation dialog's text and buttons.

## Docs fixes

- `user-manual/service-desk/protected-information.md`, Permission row and "See a ticket's protected information": the permission is called **View protected information**; the code names it **View protected ticket information** (`TicketsPermissions.ViewProtectedTicketInformation`).
- Same page, "Add or remove it": the requester's block is named **Share a login or other secret**; the page shows **Share a login or other secret (optional)**, with the fields **What it is** and **The secret**, which the page does not name.
- Same page: it does not say that the agent's card marks a requester's item with "From the requester" and an agent's with "Added by <name>".

## Possible bugs

- `Views/TicketCreateProtected.Edit.cshtml`: the two inputs have visually hidden labels **Label** and **Value** and only placeholders on screen, while the card on the ticket page shows both labels; a reader of the form sees no label once a value is typed. Minor.
- `Views/Tickets/_TicketProtectedInformation.cshtml`: an agent without **View protected ticket information** who may add notes can add an item but never remove it, not even one added by mistake a moment ago; check that this is intended.

## Docs embeds

- `user-manual/service-desk/protected-information.md`: the whole video under the introduction; chapter 04 (`show`) on "See a ticket's protected information"; chapters 03 (`add`) and 05 (`requesters`) on "Add or remove it"; chapter 06 (`control`) on "What happens to it later".
- `modules/tickets/protected-information.md`: the whole video under the introduction.
- `user-manual/service-desk/desks.md`: chapter 06 (`control`) where the desk's **Delete protected information after (days)** is described.
