"""The slides of the Invoicing: Recurring Invoices video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same bill each month", "Copied and redated by hand"),
    ("2", "Missed or doubled", "Money lost, or a customer billed twice"),
    ("check", "A plan makes each invoice", "On its day, with the period in its lines"),
]

HOW = [
    ("1", "Commerce, Recurring Invoices", "Manage recurring invoices to change"),
    ("2", "Statuses", "Draft, Active, Paused, Completed, Canceled"),
    ("3", "Runs", "One invoice each, made by themselves"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same bill, every period, on time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Plans, runs and statuses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
