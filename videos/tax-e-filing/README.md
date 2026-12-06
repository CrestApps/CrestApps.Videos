# Tax E-Filing

**Feature:** `CrestApps.OrchardCore.Taxation.EFiling`

Why a business files its tax returns electronically from the return itself, how file formats and filing channels
fit together, when a return can be filed, how to file one with the channel Download and file by hand, record the tax
authority's rejection, file again and record its acceptance, move tax records to another site with a deployment plan, and what a channel from a pack adds (answers fetched
every 15 minutes, Check the Answer, Test submission). The video shows the admin only: no code or configuration
files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, made-up rejection message and confirmation numbers). Fourth and last of the tax videos of
batch `2-05-taxes-and-ledger`, on the site `tax-returns` left.

1. The **OnlineStore** site **Contoso**, with the returns `tax-returns` left: Washington 2026-11 **Ready to file**,
   Washington 2026-12 an empty **Draft**.
2. Off camera, turn on **Tax E-Filing** (Configuration, Features). Record in December 2026.
3. Record the clips in order: `03-when`, `04-file`, `05-reject`, `06-accept`, `07-deploy`. Chapters 01, 02 and 08
   are slides.
   Never click Reopen, Prepare Again or Amend on the November return: it was imported with its figures.

What the recording did:

- **Tax E-Filing** was turned on off camera (`CrestApps.OrchardCore.Taxation.EFiling`, through Configuration, Features)
  after the October return was filed and paid in `tax-returns` (the November return stayed **Ready to file**, the
  December return a **Draft**). A snapshot of the site was taken before `03-when`.
- `03-when` marks the December return ready and reopens it, so it ends as it started. `04-file` to `06-accept` work on
  the November return; the **Download** link is clicked once and the file is not opened. The made-up rejection message is
  `Line Taxable sales does not match the deductions reported.` and the confirmation number is `WA-2611-9031`.
- `07-deploy` creates the plan **Taxes to another site** with the steps **Tax registrations**, **Tax returns** and
  **E-file submissions**, points at **Exemption certificates** without adding it, runs the plan to a file download (the
  file is not opened) and ends on the **Package Import** page, importing nothing.
- The OCR scan flags the made-up registration number (`600-555-0142`) as a phone number: it is the fake data.
