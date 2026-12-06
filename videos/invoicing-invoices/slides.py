"""The slides of the Invoicing: Create and Issue Invoices video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Billing after the work", "A document says what is owed, by whom, by when"),
    ("2", "By hand, it goes wrong", "Duplicate numbers, wrong tax, totals that do not match"),
    ("check", "Draft, then issue", "A number, and the total added to what is owed"),
]

HOW = [
    ("1", "Drafts", "No number, nothing owed, free to change"),
    ("2", "Issued", "Next number, due date, posted to Transactions"),
    ("3", "Never changed", "Paid, credited, voided or written off"),
    ("check", "More videos", "Payments, credit notes, settings, estimates"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What is owed, by whom, by when")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Drafts, issued invoices and the ledger")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
