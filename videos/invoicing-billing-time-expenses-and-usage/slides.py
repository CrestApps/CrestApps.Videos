"""The slides of the Invoicing: Bill Time, Expenses and Usage video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Costs pile up", "Trips, parts and hours between invoices"),
    ("2", "Forgotten or doubled", "A spreadsheet loses track of what was billed"),
    ("check", "Kept until billed", "Offered on a draft invoice, billed once"),
]

HOW = [
    ("1", "Unbilled Charges", "Expenses and fees, with a markup"),
    ("2", "Unbilled work card", "Charges and tracked time on a draft"),
    ("3", "Usage Meters", "Billed by recurring plans, by tiers"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every cost reaches an invoice, once")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Charges, time and usage meters")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
