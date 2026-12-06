"""The slides of the Payment Terms video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every bill needs a due date", "Typed by hand, no two invoices agree"),
    ("2", "A term is the rule", "On receipt, days, end of month, a day next month"),
    ("check", "One list, used everywhere", "Each bill shows the name of its term"),
]

HOW = [
    ("1", "Commerce, Payment Terms", "Needs the Manage payment terms permission"),
    ("2", "Three cards", "Term, When It Is Due, Early-Payment Discount"),
    ("check", "Chosen in four places", "Invoicing, an invoice, recurring, Pay Later"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One rule behind every due date")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list of terms, chosen in four places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
