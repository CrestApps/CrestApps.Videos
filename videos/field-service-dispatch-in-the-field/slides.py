"""The slides of the Dispatch: Keep Customers Informed and Visits on Track video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A schedule is only a plan", "Jobs run long, traffic, a customer waiting"),
    ("2", "Hearing it too late", "An angry call is no warning"),
    ("check", "Told, flagged and recorded", "Notices, visits at risk, a history"),
]

HOW = [
    ("1", "Customer Notices", "Scheduled, reminder, on the way, done"),
    ("2", "Visit statuses", "Dispatched, En route, On site, Completed"),
    ("check", "Board, KPIs and settings", "At risk today, the numbers, the rules"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A schedule is only a plan")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Notices, statuses, the board, reports and settings")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
