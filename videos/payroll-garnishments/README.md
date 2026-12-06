# Payroll: Garnishments

**Feature:** `CrestApps.OrchardCore.Payroll.Garnishments` (with `CrestApps.OrchardCore.Payroll`)

How a payroll user handles garnishment orders: adding a creditor order with its case number, court, pay code and
dates; the amount each pay, the total owed and the legal limits of each kind (support, tax levies, student loans,
creditors); the payee and how it is paid (check, deposit or outside payroll); the deduction line and the limit warning
on a calculated pay statement; the payments sent to the payee after the run is processed; suspending, releasing and
deleting an order; and the four workflow events and the deployment step. The video shows the admin only: no code or
configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-03-payroll-runs`, after `payroll-us-state-and-local-taxes`: setup recipe **Blank**, site name
   **Contoso**, the **Payroll sample** recipe run, plus **Teams**, **Workflows** and **Deployment**. Settings,
   Payroll: **The person who prepared a pay run may approve it** ticked. Record in December 2026.
2. Seed as `shots.md` lists: Sam Rivera's student loan order (from 2027), an empty workflow `Garnishment notices` and
   an empty deployment plan `Contoso payroll`. Riley Chen's sample support order should already have withheld in a
   processed run of the earlier videos.
3. Record the clips in order: `03-order`, `04-amount`, `05-payee`, `06-withheld`, `06-sent`, `07-release`,
   `08-automation`. Between `05-payee` and `06-withheld`, add and calculate the pay run *Garnishment run* (Riley Chen
   and Jordan Smith, 80 regular hours for Jordan); between `06-withheld` and `06-sent`, submit, approve and process it.
   - The pages of the order and of a pay run each ask for the password (a pay run's page asks even when the list of
     pay runs did not): confirm it off camera on the page the clip opens first, as `Scenes.cs` does.
   - The order is one form shared by `03-order`, `04-amount` and `05-payee`: the first two do not save, so each later
     clip opens a new form and fills what the earlier ones showed off camera, and only `05-payee` saves.
   - A new order starts with **Limit (% of disposable earnings)** `60` and **Order of withholding** `10` whatever the
     kind; the clips clear both off camera so the kind's own values are used (25 and 60 for a creditor).
   - In this version of the workflow designer the events are listed in the **Activities** panel (filter box *Search
     activities*), not in an *Add Event* picker; deployment plans are under Tools, Deployments, **Plans**.
4. The next videos of the batch, `payroll-liabilities-and-deposits` and `payroll-my-pay`, are recorded on the site
   this one leaves.
