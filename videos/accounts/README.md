# Accounts

**Feature:** `CrestApps.OrchardCore.Accounts`

Why a business is kept once, as an account, for the CRM, the store and field service; where accounts are in the menu;
and how to find and create an account, put a contact in one with the Account field, read every section of an
account's page, choose the members who sign in for it, enter its locations and its billing location, list its e-mail domains, pick its account team, import contacts
into accounts, move accounts to another site with a deployment plan, and delete one. The video shows the admin only: no
code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the business customer Fabrikam Supply, Jamie Chen and Priya Patel at example.com),
so it needs no mask script. The full shot list, with every route, click and end frame, is in `shots.md`.

1. `newsite <name> OnlineStore` (see `RECORDING-RULES.md`): a fresh SQLite site behind the dead proxy, with the Blue
   admin scheme.
2. Site name **Contoso**, user `admin`.
3. Run the **Omnichannel CRM starter** recipe (Tools, Recipes), then enable **Account Members**, **Account Locations**,
   **Staff**, **Account Team**, **Account E-mail Domains**, **Timeline**, **Accounts B2B**, **Invoicing**, **Content
   Transfer** and **Deployment** (ids in `shots.md`).
4. Seed the records listed under "Seed data" in `shots.md`: the users, the staff, the accounts Fabrikam Supply,
   Adventure Works and Tailspin Toys, their contacts, an opportunity, a converted lead, activities, two notes, one order
   placed for Fabrikam Supply and one invoice billed to it. The same Fabrikam Supply seed serves `b2b-accounts` and
   `b2b-price-lists-approvals-quotes`.
5. Copy the site's `App_Data` aside, narrate, and record the clips in order: `03-find`, `04-contact`, `05-page`,
   `06-members`, `07-locations`, `08-move`. `03-find` creates Wingtip Toys, `04-contact` puts Priya Patel in Fabrikam
   Supply, `06-members` adds her as a member, `07-locations` adds the Warehouse and the account team, and `08-move`
   deletes Tailspin Toys, so the clips depend on that order.

## Notes from the take

- Seeded on a site with the Omnichannel CRM starter, then Account Members, Account Locations, Staff, Account Team,
  Account E-mail Domains, Timeline, Accounts B2B, Invoicing, Content Transfer, Deployment, Teams and Pay Later (for the
  bank transfer method). The order was placed as `jamie.chen`: Pay on Account, then bank transfer. The invoice
  (`Shelving survey`, 450.00, currency USD typed in the editor, **Save and Issue**) is due the day it was issued.
- The clips depend on each other and on the seed: run them in order from a fresh copy of the seeded site. A failed take
  that already saved a location cannot be undone by clearing the fields (the Publish refuses a blank location with a
  country), so restore the copy instead.
- `dom-1` publishes the account at its end, because the next clip starts on a fresh page and would lose the domain.
- Activities shows *Scheduled 0, Completed 0*: omnichannel activities cannot be seeded without a campaign. The
  narration only says what the section counts.
- Staff pickers and the Overview's Account team card show the user names (`marcus.hill`, `avery.stone`), not the staff
  members' display names, so the clip picks those names.
- The address bar (`#account-contacts`, step `page-6`) is not part of the capture: the step clicks **Contacts** again
  while the sentence about the address plays.

