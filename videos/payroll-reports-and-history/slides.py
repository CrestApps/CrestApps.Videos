"""The slides of the Payroll: Reports and History video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions after payday", "Cost, cash, plans and who approved"),
    ("2", "Hours of adding up", "And sensitive changes nobody notices"),
    ("check", "Reports, trail and history", "Totals, a record of changes, the year moved"),
]

HOW = [
    ("1", "Workforce & Payroll reports", "View pay runs; export payroll data"),
    ("2", "Subscriptions and widgets", "Reports by email, figures on the dashboard"),
    ("3", "Audit Trail", "A Payroll category of events"),
    ("check", "Data source and pay history", "Pipelines, Report Builder, deployment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Questions after payday")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Reports, subscriptions, audit trail and history")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
