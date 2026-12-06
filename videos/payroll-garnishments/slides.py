"""The slides of the Payroll: Garnishments video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Orders to withhold", "Support, tax levies, student loans, creditors"),
    ("2", "Limits and sequence", "The law caps each kind and ranks the orders"),
    ("check", "Withheld and paid", "Every pay run, within the limit, to the payee"),
]

HOW = [
    ("1", "Payroll, Garnishments", "Needs Manage garnishments and your password"),
    ("2", "One person, one kind", "The kind sets the limit and the sequence"),
    ("3", "A deduction line", "Under a pay code such as GARN, Garnishment"),
    ("check", "Paid when processed", "A check, a deposit, or recorded only"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Orders the employer must follow")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Orders, limits, deductions and payees")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
