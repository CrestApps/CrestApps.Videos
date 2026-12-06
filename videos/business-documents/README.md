# Business Documents

**Feature:** `CrestApps.OrchardCore.BusinessDocuments`

How receipts, invoices, estimates and credit notes get one look and their numbers: document templates (what they
are used for, the default, logo, accent color, paper size, footer), number series (pattern, first number, start
again, the example), an invoice printed and downloaded as a PDF with the template and the number, and managing
templates, permissions and the deployment step. Admin screens only.

## Recording it again

1. The batch site (see `approvals-deciding-requests/shots.md`) with **Invoicing** (turns on Business Documents and
   Business Documents PDF), **Media** and **Deployment** on.
2. Seed: `logo.png` in the media library root; one draft invoice for **Fabrikam Dental** with the line **Annual
   support plan**, 1,200.00; an empty deployment plan **Documents to staging**.
3. Clips in order: `03-templates`, `04-look` (one take: the template Standard), `05-numbers`, `06-print` (issues the
   draft invoice), `07-manage`.

## Notes from the take

- **man-2** now says "Delete, on a template's row, removes it. Documents of its kinds are then printed with another
  default, or with none." (Delete is a button on the row, not in an Actions menu.)
- **Currency:** an invoice cannot be issued until its currency is chosen, so the seeded draft invoice has USD.
- **PDF:** a headless browser has no PDF viewer. The recorder downloads the PDF from the Print page, renders its
  first page off camera and shows that image. The invoice card's button reads "PDF"; the Print page's reads
  "Download PDF".
- **Number series:** the cards are Credit notes, Invoices, Receipts and Refund documents; the defaults are
  `CN-{seq}`, `INV-{seq}`, `R-{seq}` and `RF-{seq}`, first number 1001, never starting again. The video changes
  Invoices to a year pattern, first number 1, starting again each year.
- **Logo** is a text box (placeholder `/media/logo.png`); the seeded logo is a small made-up image.
- Possible bugs seen: the paper size reads "The renderer's default (Letter)"; the deployment step's title is in
  sentence case.
