# Import and report on mailing list members

**Feature:** `CrestApps.OrchardCore.MailingLists` (Mailing Lists), with `CrestApps.OrchardCore.ContentTransfer`
(Content Transfer), `CrestApps.OrchardCore.Reports.Builder` (Report Builder) and Orchard Core Deployment

Importing members from a file (**Content > Import**, **Import > Mailing list members**, the page **Import Mailing list
members** with **File Requirements**, the columns **List**, **Email**, **Name**, **Status**, **Source** and **Tags**,
**Upload**, the **Bulk Import** list with its progress and **Download Errors**), what an imported member looks like
(**Joined through: Import**, the evidence "Imported from the file ..."), the Report Builder data set **Mailing list
members** of the data source **Mailing lists**, and the deployment steps **Mailing lists** and **Mailing list members**.
The members page itself is in `mailing-lists-members`; the Report Builder is taught in `report-builder`. The admin only:
no code, and the file is shown only as the columns table of the import page (the spreadsheet is never opened on camera).

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**; the shared seed of the batch (lists **Weekly News**, **Product
Updates**, **Trade Fair Contacts** and their members, see `mailing-lists/shots.md`), plus **Content Transfer**,
**Report Builder** and **Deployment**. Seed (exact values in `shots.md`): the file `trade-fair-2026.csv` with six rows
(four that import, two that fail), one earlier finished import so the **Bulk Import** list is not empty, and an empty
deployment plan **Lists to staging**.

Clips, in order: `03-file`, `04-upload`, `05-result`, `06-report`, `07-deploy` (chapters 01, 02 and 08 are slides).
`restore seeded` before each take: `04-upload` adds members.

## What the recording session did

- Started from the shared "mailing" store (Contoso, Blue scheme) with the Content Transfer, Report Builder and Deployment features turned on, and three lists (Product Updates, Trade Fair Contacts, Weekly News).
- Before the capture, off camera: Taylor Brooks was added to Weekly News and unsubscribed; an earlier file (`spring-fair.csv`, two addresses for Product Updates) was imported so that Bulk Import already lists one finished import; and an empty deployment plan named "Lists to staging" was created.
- On camera the file `trade-fair-2026.csv` was chosen with the file box and uploaded. The file is never opened and is not part of the repository. It holds six rows: four new people for Trade Fair Contacts (one with status Subscribed, one with Pending), one address that unsubscribed from Weekly News and one row for a list that does not exist. The result is four imported and two with errors.
- The wait for the background import is cut from the clip. The Bulk Import row shows the counts and the reasons ("Did not pass validation", "Unsubscribed") instead of a "6 of 6 records processed" progress line, and Download Errors is shown in the row's Actions menu but never clicked.
- The report "Members by list" is built but not published. The CSV export is not shown because it lives on the published report, not in the designer.
- The two deployment steps (Mailing lists, Mailing list members) are added to the plan; the plan is never executed.
