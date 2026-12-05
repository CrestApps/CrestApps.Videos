# Pay Schedules and Pay Codes

**Feature:** `CrestApps.OrchardCore.Payroll.PaySetup` (with `CrestApps.OrchardCore.Payroll`)

How a payroll administrator sets up when people are paid and what each line of pay is for: adding a pay schedule
(periods, the day a period starts, the overtime week), its pay date rules (days after the period ends or fixed days,
a pay date on a day off, the approval deadline, a year with an extra pay date) and the next periods it shows; the pay
code list and a pay code's fields (code, name, class, what it pays for, multiplier, premium, export code); Payroll's
cards on a pay code (Calculation, Taxes, Limits, Rules, including the tax form fields it reports to); and turning a
schedule or a code off instead of deleting it. The video shows the admin only: no code or configuration files. The
title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. A fresh site for batch `2-02-payroll-setup`: setup recipe **Blank**, site name **Contoso**. Turn on **Payroll**,
   **United States Income Tax**, **United States Payroll Filings**, **Bank Accounts** and **Teams** (Tools,
   Features); leave **Multiple Employers**, Garnishments and the Workforce features off. Run the recipe **United
   States Income Tax: federal rules for 2026** (and **United States Payroll: federal tax forms** if Commerce,
   Taxation, Tax Forms is empty).
2. No seed data: the pay schedule list is empty and the fourteen seeded pay codes are listed. The schedule
   *Every two weeks* and the pay code `401K` are made on camera and kept for the rest of the batch.
3. Record the clips in order: `03-schedule`, `04-paydate`, `05-codes`, `06-calculation`, `07-limits`, `08-inuse`.
   After `08-inuse`, tick **In use** on the pay code `PP` again.
4. First video of the batch. Then `payroll-company-setup`, `payroll-settings-teams-and-access`, `income-tax-rules`,
   `payroll-pay-profiles`, `payroll-tax-elections-and-pay-distribution`, `payroll-pay-items`, and
   `payroll-multiple-employers` last.

### What the December 2026 recording did

- Recorded on the `newsite payroll Blank` site of batch `2-02-payroll-setup`, Contoso, Blue admin scheme. Features turned
  on: Payroll, United States Income Tax, United States Payroll Filings, Bank Accounts, Teams and Notifications.
  Recipes run: United States Income Tax 2026 and United States Payroll federal tax forms. Multiple Employers,
  Garnishments, Canada Payroll Filings and the Workforce features stayed off.
- Nothing was seeded: the schedule list started empty and the fourteen seeded pay codes were listed.
- The new schedule form opened with the defaults the video reads out: second period starts on day 16, pay date 5 days
  after the period ends, fixed pay days 15 and 0. A pay code's priority starts at 100 (the take clears it before typing
  `20`).
- On the pay code `401K`, the **Tax treatment** list still read "(Taxed)" after the class was changed to Deduction. That
  is the possible bug listed in `shots.md`; it is on screen in chapter `06`.
- `PP` was turned off on camera in chapter `08` and turned on again off camera afterwards.
- The list of next periods follows the day of the recording, so its dates differ when it is recorded again.
