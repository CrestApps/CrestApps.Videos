"""The slides of the Tax Registrations and Filing Schedules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Registered place by place", "Each with a number and a calendar of returns"),
    ("2", "Spreadsheets forget", "Checkout misses a place, a due date is missed"),
    ("check", "One record each", "Collect where registered, every period listed"),
]

HOW = [
    ("1", "Commerce, Taxation", "Tax Registrations, with Manage taxation"),
    ("2", "Three cards", "Registration, When It Applies, Returns"),
    ("check", "One rule at checkout", "Once one exists, rules collect only where covered"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Collect only where you must, and never miss a due date")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page, three cards, one rule at checkout")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
