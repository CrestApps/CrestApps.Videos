# Invoicing: Recurring Invoices

**Feature:** `CrestApps.OrchardCore.Invoicing.Recurring`

Recurring plans under Commerce, Recurring Invoices: the list and its status filter, the editor's cards (Schedule with
what each run does and the price rise, Bill To, Lines with period placeholders, Usage with graduated or volume tiers,
Invoice), starting a plan that begins in the past, Run What Is Due Now, the Runs card and the invoices it made, then
pausing, resuming and canceling, and the two workflow events. The video shows the admin only: no code or configuration
files. Sixth video of the batch `2-06-invoicing`.

## Recording it again

1. The batch site after `invoicing-billing-time-expenses-and-usage` (snapshot `seeded5b`: Invoicing Billing on, the
   meter API calls with Adventure Works' usage of the two previous months).
2. Enable **Invoicing Recurring** and **Workflows**.
3. Make the plan *Website hosting* for Fabrikam Inc and start it (`shots.md`, "Seed data"). `snap seeded6`.
4. Narrate, then record the clips in order: `03-list`, `04-schedule`, `05-lines`, `06-usage`, `07-invoice`, `08-run`,
   `09-life`. Clips `04` to `07` are one pass through the editor of *Managed IT support*. Record `08-run` away from
   :00 and :30 (the task that runs due plans).
5. Leave the plan active (do not cancel it): `invoicing-late-fees-and-statements` runs on the same site.

## What the recording did

- The editor clips (04 to 07) each start on a new plan page whose earlier cards were filled off camera, so the plan
  *Managed IT support* grew from clip to clip; `07-invoice` saved it. The plan starts on the 1st of the month two months
  before the recording, so three runs were due. The Currency box already read USD and the Payment term was the default
  one (no Net 30 was chosen).
- **Update** on a new plan saves it (the page then reads *Edit Recurring Plan*); that take of `06-usage` was thrown away
  and the plan was made again in `07-invoice`.
- `Cancel the Plan` is pointed at but not clicked: the screen has no confirmation dialog, the click cancels the plan at
  once, and `invoicing-late-fees-and-statements` needs its invoices and an active plan history.
- The events were shown in the activity list of a new workflow (the designer lists the activities by category).
