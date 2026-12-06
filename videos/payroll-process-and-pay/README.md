# Payroll: Process and Pay

**Feature:** `CrestApps.OrchardCore.Payroll` (with Banking's `CrestApps.OrchardCore.Banking.DirectDeposit` and
`CrestApps.OrchardCore.Banking.Checks`)

How an approved pay run pays people: Process and Pay makes the statements final and numbered and turns net pay into
deposits in Banking's Disbursements and checks in the check register; the Next: send the pay card links to both; a
statement shows how it was paid; a lost check is reissued; and a wrong statement is voided by a reversing statement.
Making the bank file and printing checks are left to the Banking videos. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site `payroll-calculate-review-and-approve` left (batch `2-03-payroll-runs`): setup recipe **Blank**, site name
   **Contoso**, the **Payroll sample** run, the regular run **Approved** with four draft statements.
2. Seed nothing more (the run *Quarterly bonus* is cancelled, so the regular run keeps the number 1).
3. Record the clips in order: `03-process`, `04-send`, `05-paid`, `06-reissue`, `07-void`, as `admin`, with the
   password confirmed off camera before each.
4. It leaves the regular run Paid (Avery Lee's statement voided, Sam Rivera's check reissued) for
   `payroll-pay-statements` and the rest of the batch.
