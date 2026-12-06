# Tax Forms

**Feature:** `CrestApps.OrchardCore.Taxation.TaxForms`

How a finance user finds and edits the tax forms the site files: the Tax Forms list with its tags and search, the
forms that come ready with United States Payroll Filings and Tax Returns and their recipes, the form's card (title,
name, jurisdiction, prepared from, filed for, filers can prepare it), the Payroll card of a payroll form, the Sales
Tax Return card of a return form, turning off or deleting a form, the Tax forms deployment step and the Manage tax
forms permission. The video shows the admin only: no code or configuration files. The title, description, tags and
chapters YouTube shows are in `video.json`.

## Recording it again

1. Site of batch `2-04-payroll-filings`: setup recipe **Blank**, site name **Contoso**, with Payroll, United States
   Payroll Filings, Tax Returns, Deployment, Recipes and Roles on (`shots.md`, "Site"); Canada Payroll Filings off.
   The Payroll sample recipe may be run before it.
2. Seed: nothing typed; the features add the six forms. Add the deployment plan *Contoso finance setup* off camera.
3. Record the clips in order: `03-list`, `04-ready`, `05-form`, `06-payroll`, `07-sales`, `08-off`, `09-admin`. After
   `08-off`, turn Form 945 back on.
4. First video of the batch: `tax-form-fields-and-formulas` and `tax-form-statements-and-checks` follow, then the
   payroll filings videos.
5. Facts that differ from what a first reading suggests:
   - On the Recipes page the search box matches the words of a recipe's own entry: `tax forms` finds the United States
     and Canada recipes, and *Tax Returns: generic return form* is found with `generic return`.
   - **Add** on a deployment step's card adds the step at once (a message says so); there is no extra page with **Create**.
   - Delete's dialog has **Cancel** and **Ok**; the clip cancels.
   - After `08-off`, run the recorder's `prepare` with `VIDEO_STAGE=945-on` to turn Form 945 back on.

