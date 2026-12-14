# Inviting people to an account

**Feature:** `CrestApps.OrchardCore.Accounts.Members` (Account Members)

How a business adds its own people to its account, on the storefront: the **Account Members** page
(`/account/members`) with the members and the **Admin** badge, the form **Invite a Person** (**E-mail**, **Role**,
**Message**, **Send the Invitation**), **Waiting Invitations** and **Take Back**; the invitation e-mail (a slide: the
site sends no mail); the **Invitation** page (`/account/invitations/{token}`) with **Sign In to Accept** and **Accept
the Invitation**; what a link says when the address is not confirmed, when the invitation was taken back or has
expired; and the workflow task **Invite to Account** with the events **Account Invitation Sent** and **Account
Invitation Accepted**. The admin's **Members** tab on an account is in the `accounts` video. The video shows the
storefront and the workflow editor only: no code or configuration files.

## Recording it again

Site: `newsite <name> OnlineStore`, site name **Contoso**. Enable **Account Members**
(`CrestApps.OrchardCore.Accounts.Members`, which enables **Accounts**) and **Workflows** (`OrchardCore.Workflows`).
Outside the capture, set the e-mail settings to write messages to a pickup folder, so the invitation links can be read
from the `.eml` files (the link exists only in the e-mail; the site keeps a hash of its token).

Seed data (exact values in `shots.md`): users `jamie.chen`, `avery.stone`, `priya.patel` (e-mail confirmed) and
`marcus.hill` (e-mail **not** confirmed); the account **Fabrikam Supply** with the members `jamie.chen` (Admin) and
`avery.stone` (Member); an empty workflow **Welcome a member**. `snap seeded`; restore before every full take,
because the clips invite, accept and take back.

Clips, in order: `03-members`, `04-invite`, `06-accept`, `07-links`, `08-workflow` (chapters 01, 02 and 05 are
slides). Three sign-ins: `jamie.chen`, `priya.patel`, `marcus.hill`, one browser context each.

## What the recording session did

- Started from a fresh OnlineStore site (Contoso, Blue scheme) with Account Members (and so Accounts) and Workflows turned on, the site's Base URL set, and the site's e-mail written to a pickup folder, so each invitation became a file outside the capture. The invitation links are read from those files while recording and are never shown on screen (the screencast shows the page only, not the address bar).
- Seed, off camera: the users `jamie.chen`, `avery.stone` and `priya.patel` (e-mail confirmed from **Users > Actions > Confirm email**) and `marcus.hill` (left unconfirmed); the account **Fabrikam Supply** with `jamie.chen` as Admin and `avery.stone` as Member; and an empty workflow **Welcome a member**.
- Several people appear in one clip (Jamie and Avery in `03-members`, Priya and Jamie in `06-accept`, Marcus and Jamie in `07-links`). Each cut is made by replacing the sign-in cookie of the browser window off camera, the same as a second browser would show.
- The invitation to Marcus is sent by Jamie before `07-links` starts, in a window that is not recorded.
- The sign-in of Priya in `06-accept` uses the site's own log-in page (the storefront sends **Sign In to Accept** to it); the password is typed into a masked field.
- The recording order matters: restore the seeded copy, then `03-members`, `04-invite`, `06-accept`, `07-links`, `08-workflow`.
- Seen on screen and not as the shot list assumed: a user made in the admin has an unconfirmed e-mail address until **Confirm email** is used; the invited-address notice and an active **Accept the Invitation** button show together for an unconfirmed user (listed under possible bugs in the notes).
