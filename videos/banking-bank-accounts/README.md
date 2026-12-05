# Bank Accounts

**Feature:** `CrestApps.OrchardCore.Banking`

Why account numbers belong in one protected place, how the business's own accounts, payees' accounts and statuses fit
together, and how to add both kinds of account, verify one, show a full number, delete or close an account, grant the
three permissions, and keep your own accounts on My Bank Accounts. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, Woodgrove Bank, made-up people and account numbers, routing number `110000000`). First of
four videos recorded on one site: `banking-bank-accounts`, `banking-disbursements`, `banking-direct-deposit`,
`banking-plaid`.

1. Set the site up with the **Blank** recipe, site name **Contoso**, user `admin`.
2. Enable **Bank Accounts** (`CrestApps.OrchardCore.Banking`), **Staff** (`CrestApps.OrchardCore.Staff`) and **Audit
   Trail** (`OrchardCore.AuditTrail`). Leave Disbursements, Direct Deposit, the Plaid features and Payroll off.
3. Seed: the users `jamie.chen`, `priya.patel`, `marcus.hill` with the role **Employee** (Manage one's own bank
   accounts), the empty role **Bank Clerk**, the three staff members linked to their users, and the bank accounts
   **Marcus Hill's Checking** (Verified), **Priya Patel's Checking**, **Old Savings** and **Petty Cash**.
4. Record the clips in order: `03-business`, `04-payee`, `05-verify`, `06-reveal`, `07-remove`, `08-permissions`,
   `09-mine` (signed in as `jamie.chen`).
5. Afterwards set **Contoso Operating** to Verified for the next videos.

## Notes from the take

- The owner picker's first line reads **Choose an owner**, not "The business": `biz-2` says to leave **Owner** empty
  for the company's own account.
- The **Bank Accounts** list's search box does not narrow the list for the term typed, so `rem-1` no longer mentions it.
- The owner picker lists users as well as staff, and a staff member shows under the user name (`jamie.chen (Staff)`),
  not the display name.
- **My Bank Accounts** shows the verification line with the status's own name (for example *Verified*).
- `07-remove` deletes **Old Savings** and closes **Jamie's Savings**; `PrepareAsync` saves a sign-in for `jamie.chen`
  (`state-jamie.chen.json`, not committed) for `09-mine`. The site is left with **Contoso Operating** Verified, with
  the note "Bank letter on file", for the next videos.
