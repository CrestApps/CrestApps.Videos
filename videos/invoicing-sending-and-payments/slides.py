"""The slides of the Invoicing: Send Invoices and Take Payments video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not received, not paid", "And hard to pay means paid late"),
    ("2", "A PDF and two links", "One to view the invoice, one to pay it"),
    ("check", "Always up to date", "What is paid and what is still due"),
]

HOW = [
    ("1", "Send and share", "Send, Print, PDF and the Share link"),
    ("2", "The customer's side", "The link, or Invoices in their account"),
    ("3", "Payments", "Recorded on the balance under Transactions"),
    ("check", "Deposits and orders", "A deposit first, and invoices for orders"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "An invoice that arrives gets paid")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The invoice's page, the customer's pages, the ledger")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
