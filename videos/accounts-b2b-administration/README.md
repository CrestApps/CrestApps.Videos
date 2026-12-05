# Accounts and B2B for administrators

**Feature:** `CrestApps.OrchardCore.Accounts.B2B`

The administrator's side of Accounts and Accounts B2B: the six features on the Features page and what each adds, the
permissions on a role (the Account type's content permissions, *Manage the users who sign in for accounts*, *Manage B2B
accounts*), the B2B Accounts list and its search term, searching, editing and deleting price lists, the approval notes
on an order's page in the admin, the **B2B accounts** data source of the Report Builder with its four data sets, the
**Accounts** and **Price Lists** deployment steps, and the Account column of the content export. The everyday screens
are in `accounts`, `b2b-accounts` and `b2b-price-lists-approvals-quotes`. The video shows the admin only: no code, no
recipe files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (the store Contoso, the business customer Fabrikam Supply, Jamie Chen and Priya Patel at example.com).
The full shot list is in `shots.md`.

1. Start from the site of `b2b-price-lists-approvals-quotes` after its clips (an `OnlineStore` site, Blue admin scheme,
   Fabrikam Supply buying as a business on the Wholesale price list, one order through approval). Add the accounts
   **Adventure Works** (buys as a business, price list **Trade**) and **Tailspin Toys** (business buying off).
2. Enable **Staff**, **Account Team**, **Account E-mail Domains**, **Report Builder**, **Content Transfer**,
   **Deployment** and the *Omnichannel CRM starter* features (for the Contact type of `move-3`). Seed what "Seed data"
   in `shots.md` lists: the price list **Trade**, the role **Account manager** (Access admin panel and the Account
   type's view and edit permissions, without the two account permissions), the empty deployment plan **Accounts to
   staging**, and a second over-limit order of Priya's that Jamie rejects with the note `Wait for next month's budget.`
3. Snapshot the site, narrate, run `setup`, and record the clips in order: `03-features`, `04-permissions`, `05-find`,
   `06-pricelists`, `07-trail`, `08-reports`, `09-move`. `06-pricelists` deletes the price list **Trade**, and
   `09-move` adds two steps to the plan, so restore the snapshot (and run `setup` again) before a clip is recorded a
   second time.

## Notes from the take

- The **Administrator** role's page has no permission list: it says the role grants all available permissions. `perm-3`
  shows that sentence for "Administrators have both permissions".
- On the Roles page the permission search must be typed, and Enter is not pressed (it is on the Features page).
- The Features page is heavy (543 features): the clip searches `Account` and then highlights each feature in turn.
- **Content, Export** keeps its form folded away until the **Export** button is pressed; the Content type is then a
  plain list. The page lists no columns of the file, so `move-3` ends on the **Account** row of **Content, Import,
  Contact**, as `shots.md` allows.
- `rep-2` shows the four data sets and closes the dialog without adding **B2B buyers**: joined to the accounts, the
  preview sums each account's net days and credit limit once per buyer, which reads wrongly on screen.
- Report Builder keeps a draft for every new report left open; the clip leaves one, delete it before another take.
- The account page's **Orders** section lists the orders of the account with every status, including the canceled
  checkouts a buyer abandoned while the account was being set up.
