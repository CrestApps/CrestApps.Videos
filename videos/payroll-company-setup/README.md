# Payroll Company Setup

**Feature:** `CrestApps.OrchardCore.Payroll`

How a payroll administrator sets up the company that pays the staff, on Payroll, Management, Company: the company's
name, legal name, employer tax id, country pack, currency and logo; the signatory and payroll contact; the tax
registrations with each agency (jurisdiction, agency, account id, deposit schedule and the taxes an account covers)
and where people work; the address; the funding bank account; and the rates an agency assigns the company, such as a
state unemployment rate, kept by the day they start. The video shows the admin only: no code or configuration files.
The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-02-payroll-setup` as the first video left it: setup recipe **Blank**, site name **Contoso**, with
   Payroll, United States Income Tax, United States Payroll Filings, **Bank Accounts** and Teams on, Multiple
   Employers and Canada Payroll Filings off, and the federal rules recipe run. Do not run the Payroll sample recipe.
2. Seed off camera as `shots.md` lists: the tax jurisdictions `US` and `US-WA`, the rule *Washington unemployment
   (SUI)* (`US-WA-SUI`, each payer has its own rate), and the bank account *Contoso Operating*. The company is not
   saved yet.
3. Record the clips in order: `03-company`, `04-contact`, `05-registrations`, `06-address`, `07-rates`. The company
   saved here (registrations `US` and `US-WA`, Where people work `US-WA`, address in Seattle) is used by every later
   video of the batch.
4. Second video of the batch, after `payroll-pay-schedules-and-pay-codes`; `payroll-settings-teams-and-access`
   follows.

### What the December 2026 recording did

- Recorded on the `payroll` site of batch `2-02-payroll-setup` (setup recipe Blank, Contoso, Blue admin scheme) as the
  first video left it, with the pay schedule and codes of that video not needed here.
- Seeded off camera by recipe: the tax jurisdictions `US` and `US-WA`, the rule *Washington unemployment (SUI)*
  (1.2%, each payer has its own rate) and the bank account *Contoso Operating*. The company was not saved yet.
- Company values typed on camera: legal name Contoso Ltd, employer tax id 12-3456789, country pack US, currency
  USD - US Dollar, logo path `payroll/logo.png`, signatory Marcus Hill (Finance Director), payroll contact Priya Patel
  (`priya.patel@example.com`, 206-555-0142), registrations US (IRS, semi-weekly) and US-WA (Employment Security
  Department, quarterly, unemployment insurance only), where people work US-WA, address 100 Pine Street, Seattle,
  Washington 98101, funding account Contoso Operating, and a Washington unemployment rate of 0.95% from 2026-01-01.
- To keep the clips short, the earlier fields of a clip are filled in off camera before the capture starts (the take
  script's prefill step); the list pickers (currency, Where people work) are chosen there with real clicks.
- The save returns to the same page (`/Admin/payroll/company`), so the take waits for the reload instead of a new
  address. In `07-rates` the second rate row (2027) is added and removed on camera and not saved.
