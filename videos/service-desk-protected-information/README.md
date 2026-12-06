# Protected Information on Tickets

**Feature:** `CrestApps.OrchardCore.Tickets`

How a ticket keeps a login or another secret: the **Protected information** field of the new ticket form, the
**Protected information** card on the ticket page with **Add protected information**, **Show** after your password
and **Hide**, the badges **Contains protected information** and **Protected**, the entries in **History**, what a
requester shares with **Share a login or other secret (optional)** and sees under **What you shared under
protection**, the permission **View protected ticket information**, and the desk's **Delete protected information
after (days)**. The video shows the admin and the site's account pages only: no code or configuration files.

## Recording it again

- **Site:** a fresh site from the **Blank** recipe, site name Contoso, with the shared seed of the batch
  `2-08-service-desk-portal-and-more` (see `shots.md` of this package and of `service-desk-portal`: features, the
  **Help desk starter** recipe, the users `priya`, `jamie` and `marcus`, the account Contoso, three tickets).
- **Features:** Tickets, Tickets Portal (for the requester's side), Accounts, Staff.
- **Seed for this video:** none beyond the shared seed; T-1003 must have no protected information before `03-add`.
- **Clips, in order:** `03-add` (admin), `04-show` (admin), `05-requester` (jamie, then admin), `06-control` (admin).
- The recorder types the site's test password `Password1!` into the **Your password, to show it** box: the field is a password box, so it never shows on screen. The secrets shown in `04-show` and `05-requester` are made up.

### What the December 2026 recording did

- Recorded on the `desk` site of batch `2-08-service-desk-portal-and-more`: a **Blank** site named Contoso with the
  shared service desk seed (users `admin`, `priya`, `jamie` and `marcus`, the desk **Support**, tickets T-1 to T-3). The
  ticket made in `03-add` is T-4, so the captions use that number, not T-1004.
- `03-add` makes the ticket **VPN stops after ten minutes** for the user `marcus` (the requester list shows
  *marcus (marcus.hill@example.com)*), with the item **VPN login**, then adds **Admin console login**. The values are
  fake and show as dots.
- `04-show` types the site's own password (dots only), shows the values, hides them, gives a wrong password
  (*That password isn't right.*) and walks the History card. The clips run in order on one site: `06-control` removes
  **Admin console login** that `03-add` added.
- `05-requester` is Jamie's sign-in (changed off camera) on T-2: **Share a login or other secret (optional)** with
  **What it is** and **The secret**, then the card **What you shared under protection**. The admin's side of T-2 reads
  **From the requester**.
- `06-control` shows the permission in the role **Editor**: the Administrator role's page lists no permissions (it has
  them all). The role editor offers **View protected ticket information** and **View protected information in** each desk.
  The confirmation of the bin reads *Remove Admin console login? It can't be brought back.* with **Cancel** and **Ok**.
- Targets near the sticky bar of a ticket page: the clips scroll a target to the middle of the screen before clicking,
  because the bar of the ticket page covers a button at the very top (the card's **Hide** sat under **Delete**).
