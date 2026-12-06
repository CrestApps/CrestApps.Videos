# Tax Form Fields and Formulas

**Feature:** `CrestApps.OrchardCore.Taxation.TaxForms` (with `CrestApps.OrchardCore.Taxation.Returns` and
`CrestApps.OrchardCore.Payroll.UnitedStates`)

How a finance user builds a tax form's fields: starting a return form for one state, adding a box or line with its
label and formula, reading other fields by their number, the functions a formula can call and the list of them in the
field dialog, a late penalty with IF, LEAST and ROUND, the amount due field and saving, Payroll's functions on Form
941, and the order, removal and changes of fields. The video shows the admin screens only; formulas appear as the
text typed in a form field. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

1. The site of `tax-forms` (batch `2-04-payroll-filings`), with the six ready forms on and Form 941 as shipped.
2. Seed: nothing; the Washington return `US-WA-SALES` is made on camera, with the eight fields of `shots.md`.
3. Record `03-start` to `08-save` in one sitting on the page **New Tax Form** (nothing is saved until `save-2`), then
   `09-payroll` and `10-order`.
4. Second video of the batch; `tax-form-statements-and-checks` follows and edits the Washington return.
5. Facts that differ from what a first reading suggests:
   - Clips `03-start` to `08-save` are one sitting on **New Tax Form**; each later clip builds what the earlier ones made
     before the capture starts (the recorder's `PrefillAsync`) and opens on the page.
   - A function button inserts the function's name and an opening parenthesis; the closing parenthesis is typed.
   - The formula check answers 0.3 seconds after the last key, so an unfinished formula shows a red line while it is
     typed ("The formula ends unexpectedly").
   - Run `08-save` last: it saves the Washington return, which the next video edits.
