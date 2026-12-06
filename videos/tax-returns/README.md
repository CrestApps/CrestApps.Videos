# Tax Returns

**Feature:** `CrestApps.OrchardCore.Taxation.Returns`

Why a business keeps its sales and use tax returns in one list, how periods and statuses fit together, and how to
read the periods, prepare a return, read its summary, figures and boxes, mark it ready to file and filed with its
confirmation number, record and remove payments, amend a filed return, and grant the two permissions. The video shows
the admin only: no code or configuration files. The title, description, tags and chapters YouTube shows are in
`video.json`.

## Recording it again

Fake data only (Contoso, made-up amounts and confirmation numbers). Third of the four tax videos of batch
`2-05-taxes-and-ledger`, on the site `sales-tax-settings-and-use-tax` left.

1. The **OnlineStore** site **Contoso** with Sales Tax and Tax Returns on; Tax E-Filing off.
2. The returns recipe of `shots.md` was imported with the registrations seed before the first tax video (no module
   of the product gives figures to returns, so the returns the video reads are imported). Add the role
   **Bookkeeper**.
3. Record the clips in order: `03-list`, `04-prepare`, `05-read`, `06-file`, `07-pay`, `08-amend`, `09-perm`.
   Chapters 01 and 02 are slides. Never confirm Prepare Again or Amend on an imported return.

What the recording did:

- The returns were imported with the registrations seed (see `tax-registrations-and-filing-schedules`): the ids of the
  recipe records are replaced by ids the site gives, so the seed is imported in steps (jurisdictions, registrations,
  returns) with the real ids. The role **Bookkeeper** has no permissions; it is only opened in `09-perm`.
- `04-prepare` prepares the December return and leaves it a draft; `06-file` marks the October return ready and filed
  (confirmation `WA-2610-8842`) and `07-pay` records its payment (2,847.00, `EFT 90210`, `ACH debit`). The next video
  starts from that state, with **Tax E-Filing** turned on.
- **Amend**, **Delete** (a draft) and **Remove** (a payment) are `submit` buttons with a confirmation attribute that the
  admin script handles only for links, so they act at once, without a dialog. `08-amend` therefore points at **Amend**
  and does not click it (it would replace the imported figures with an empty return).
- The OCR scan flags the made-up registration number (`600-555-0142`) as a phone number: it is the fake data.
