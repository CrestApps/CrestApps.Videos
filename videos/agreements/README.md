# Agreements

**Feature:** `CrestApps.OrchardCore.Agreements`

What an agreement with an account is and how to keep one: the list under Content, Agreements, the General card
(name, status, account, period, notice, time zone), the Covered Hours card (a block or a monthly allowance, rounding,
hours used and left), the Agreements card on the account's page, copying, deleting and canceling, the two reports
under Billing & Usage, the two notification kinds, the permissions and the deployment step. Admin screens only.

## Recording it again

1. The batch site (see `approvals-deciding-requests/shots.md`) with **Agreements** (turns on Accounts),
   **Notifications**, **Reports** and **Deployment** on; Tickets, Time Tracker and Service Agreements off.
2. Seed: accounts **Fabrikam Dental** and **Adventure Works**; agreements **Maintenance block** (Adventure Works,
   Active, a block of 40 hours) and **Pilot support** (Adventure Works, Draft); an empty deployment plan **Agreements
   to staging**.
3. Clips in order: `03-list`, `04-add`, `05-hours` (one take: Premium support for Fabrikam Dental), `06-account`,
   `07-life`, `08-reports`, `09-more`.

## Notes from the take

Narration changed in three steps, where the live screen differs from the script:

- **list-2**: "The search box finds an agreement by name." is dropped. The search box on the Agreements list does not filter (the list stays whole, whatever is typed), so it is not shown.
- **life-1**: "The copy gets its own number when you save it." is now "The copy is a draft with a number of its own." **Copy as a Draft** saves the copy at once (there is no confirmation) and opens it with "A copy has been created successfully."
- **life-2**: "from the same menu" is now "from the list": **Delete** is a button on the draft's row, not in the **Actions** menu, and the confirmation has **Cancel** and **Ok**.

How the clips were made:

- `04-add` and `05-hours` make **Premium support** in one take: `05-hours` fills, off the camera, what `04-add` showed, then goes on and saves.
- `07-life` does not try **Delete** on **Maintenance block**: an active agreement has no **Delete** button, which the clip shows. The Status select is opened and not saved.
- The recording site also has **Skills** turned on, which adds Skills, Certificates and Certification Types to the Content menu and a Skills report. It is there only because Agreements alone makes every page fail (see below).
- Things that look like bugs: with only Agreements on, every request fails because `AgreementHandler` needs a number sequence nobody registered (pull request CrestApps/CrestApps.OrchardCore#1477); the list search does nothing; a copy is named "SA-00001 Maintenance block (copy)", with the old number inside the name; the edit title reads "Edit 'SA-00003 Premium support'" with the number and quotes.
