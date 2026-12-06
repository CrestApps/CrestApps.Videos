# Payroll: Pay Statements

**Feature:** `CrestApps.OrchardCore.Payroll`

How to read what a pay run paid and how to pay amounts that need care: a pay statement's lines, types, taxable wages,
employer taxes and contributions, gross and net pay; the pay stub PDF with its current and year-to-date columns and
what the employer paid; a bonus paid as a take-home amount (gross-up); a commission earned in weeks already paid,
which raises their overtime rate; and retro pay for a raise back to a day already paid. The video shows the admin
only: no code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site `payroll-process-and-pay` left (batch `2-03-payroll-runs`): setup recipe **Blank**, site name **Contoso**,
   the **Payroll sample** run, the regular run of the current period Paid.
2. Seed off camera as `shots.md` lists: Sam Rivera's raise from the first day of the paid run's period, and a second
   regular run for the next period (period and pay date entered, pay date in 2026), calculated once.
   The next period's run is numbered 3 because the cancelled bonus run counts.
3. Record the clips in order: `03-read`, `04-stub`, `05-take-home`, `06-earned`, `07-retro`.
   The headless browser has no PDF viewer, so `04-stub` saves the stub PDF, renders its first page to a picture with
   `recorder/pdf2png.py` (Python with `pypdfium2`), and shows that picture over the page with the highlights.
4. Afterwards tick Settings, Payroll, **The person who prepared a pay run may approve it** for the rest of the batch
   (`payroll-us-state-and-local-taxes` and the videos after it approve their own runs).
