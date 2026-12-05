"""The slides of the Time-Off Requests and Approvals video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Three questions", "The balance, the team, and the shifts"),
    ("2", "Answered from memory", "Two people off the same week, a shift left empty"),
    ("3", "Checked before accepted", "Balance, other time off and blackout dates"),
    ("check", "Allotments and a waitlist", "Approved when it fits, in line when it is full"),
]

HOW = [
    ("1", "Time-Off Requests", "Made in My Work, or recorded by a manager"),
    ("2", "Allotments and blackouts", "How many may be off, and when nobody may"),
    ("check", "Calendar and balance", "Approved time off shows on both"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ask, decide, and keep the team covered")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Requests, allotments, blackout dates and the calendar")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
