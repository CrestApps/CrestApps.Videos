"""The slides of the Invoicing: Late Fees and Statements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Overdue costs money", "And chasing it is easy to put off"),
    ("2", "Never edit the invoice", "The customer already has it"),
    ("check", "Debit notes and statements", "Each fee its own document, one page owed"),
]

HOW = [
    ("1", "Late Fees and Statements", "Two pages under Commerce"),
    ("2", "Charged every hour", "An invoice or customer can be spared"),
    ("3", "Debit notes", "Numbered, paid and voided like invoices"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Overdue invoices cost you money")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Policies, debit notes and statements")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
