# Invoicing: Bill Time, Expenses and Usage

**Feature:** `CrestApps.OrchardCore.Invoicing.Billing`

Invoicing Billing: keeping a charge to bill later under Commerce, Unbilled Charges (customer, kind, day, quantity,
cost, markup, currency, tax category), adding unbilled charges to a draft invoice from its Unbilled work card, billing
the hours a person tracked in Time Tracker at an hourly rate, and usage meters under Commerce, Usage Meters with their
Usage page, where usage is recorded by hand. Billing usage with tiers is in `invoicing-recurring-invoices`. The video
shows the admin only: no code or configuration files. Fifth video of the batch `2-06-invoicing`.

## Recording it again

1. The batch site (setup recipe `OnlineStore`; features and seed in `invoicing-invoices/shots.md`), after
   `invoicing-estimates`.
2. Enable **Invoicing Billing** and **Time Tracker**; keep Staff off.
3. Seed as `shots.md` says ("Seed data"): the user Jamie Chen, the stage Consulting with three time entries last week,
   two unbilled charges, and the draft invoice *Website care* for Fabrikam Inc. `snap seeded5`.
4. Narrate, then record the clips in order: `03-charge`, `04-invoice`, `05-time`, `06-meter`, `07-usage`.
5. Afterwards, off camera, record Adventure Works' usage of the two previous months on the meter API calls (seed step
   5) and `snap seeded5b` for `invoicing-recurring-invoices`.

## What the recording did

- The recipe step for Time Tracker imported nothing, so the stage Consulting and the three time entries (Mon to Wed,
  3, 3.5 and 2 hours by Jamie Chen) were made through the admin forms. The person picker lists user names, so it shows
  `jamie.chen`.
- Fabrikam's draft shows the two charges as ticked boxes; both lines were added together and the charges then show
  Billed with their Delete button gone.
- The time search ran From 11/23/2026 Through 11/27/2026 at 95 an hour and found three entries.
- The meter **API calls** (`api-calls`, unit calls, quantities added up) was made on camera; Adventure Works' usage of
  October and November (1,800 and 2,600 calls) was added off camera for `invoicing-recurring-invoices`.
