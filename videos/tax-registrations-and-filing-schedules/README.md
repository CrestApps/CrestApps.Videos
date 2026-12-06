# Tax Registrations and Filing Schedules

**Feature:** `CrestApps.OrchardCore.Taxation` (with `CrestApps.OrchardCore.Taxation.Returns` for the filing schedule)

Why a business records its tax registrations, how the Registration, When It Applies and Returns cards fit together
and what a first registration changes at checkout, and how to add a registration (jurisdiction, tax type,
registration number, Active), set its dates and sales threshold, set its filing schedule (frequency, due day, months
after the period, weekends, return form, a yearly return), read and change the list, make a registration inactive,
and see its periods on the Tax Returns page. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only (Contoso, made-up registration numbers). First of the four tax videos of batch
`2-05-taxes-and-ledger`, all on one site: `tax-registrations-and-filing-schedules`, `sales-tax-settings-and-use-tax`,
`tax-returns`, `tax-e-filing`.

1. Set the site up with the **OnlineStore** recipe, site name **Contoso**, user `admin`, time zone Pacific.
2. Enable **Tax Returns** (`CrestApps.OrchardCore.Taxation.Returns`). Leave Tax E-Filing and TaxJar off.
3. Seed, off camera, with Tools, Deployments, Import JSON: the jurisdictions and registrations recipe of `shots.md`,
   then the returns recipe of `tax-returns/shots.md`. Snapshot.
4. Record the clips in order: `03-add`, `04-dates`, `05-filing` (one visit of the page New Tax Registration, saved in
   `fil-4`), `06-list`, `07-periods`. Chapters 01 and 02 are slides.

What the recording did:

- Enable **Tax Returns** first, then import the recipes: a recipe step of a feature switched on in the same recipe is
  skipped. A record's `ItemId` in a recipe is kept only when it is a generated-style id, so the ids of the shot list were
  not kept: import the jurisdictions, read the ids the site gave, import the registrations with those jurisdiction
  ids, then the returns with those registration ids and ids of the same shape (the generated id of a registration, its
  last two characters changed), the amendment pointing at the id of the return it corrects.
- The Delete dialog's button reads **Ok**. **Michigan** is made inactive and active again in `06-list`; the second
  save is cut.
- The OCR scan flags the made-up registration numbers (`600-555-0142`) as phone numbers: they are the fake data.
