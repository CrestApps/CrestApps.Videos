# Payroll: Canada

**Feature:** `CrestApps.OrchardCore.Payroll.Canada` (with `CrestApps.OrchardCore.Taxation.IncomeTax.Canada` and
`CrestApps.OrchardCore.Payroll.MultipleEmployers`)

How a payroll user pays people in Canada: the year's Canadian rules from a recipe and their kinds, a Canadian employer
with its CRA registration, remitter type, province of employment, dental benefits code and assigned rates, a person's
social insurance number and federal and Ontario TD1 elections, the federal, provincial, CPP and EI lines of a pay
statement, the CA liabilities and a recorded remittance, and the T4 slips and T4 Summary with the slip's PDF, the RL-1
form, the T4 XML recipe and My Pay. The video shows the admin only: no code or configuration files. The title,
description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site of batch `2-04-payroll-filings` (setup recipe **Blank**, site name **Contoso**, Payroll sample run), with
   **Multiple Employers** and **Canada Payroll Filings** turned on and **The person who prepared a pay run may approve
   it** ticked under Settings, Payroll. Record it **last** in the batch: Multiple Employers changes every payroll page.
2. Seed as `shots.md` lists: a CAD bank account, the user and staff member Noah Martin with a salary. Do not run the
   Canadian rules recipe first; run **Canada Payroll: T4 and RL-1 tax forms** if Tax Forms lacks `CA-T4`.
3. Record the clips in order: `03-rules`, `04-employer`, `05-claims`, `06-statement`, `07-remit`, `08-t4`. Between
   `05-claims` and `06-statement`, do the off-camera steps of `shots.md` (Noah's net pay by check, a processed regular
   pay run of Contoso Canada with a pay date in 2026).
   The PDF of `08-t4` is drawn by `recorder/pdf-to-png.py` (needs `pymupdf`) and shown over the page.
