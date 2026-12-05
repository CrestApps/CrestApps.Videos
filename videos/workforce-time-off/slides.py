"""The slides of the Time Off: Types, Policies and Balances video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Leave is owed by rules", "So much a month, a cap, a carryover limit"),
    ("2", "Worked out by hand", "Nobody can say how a number came about"),
    ("check", "Types, policies, a ledger", "Balances work themselves out, with a record"),
]

HOW = [
    ("1", "Workforce, Time Management", "Time-Off Types and Time-Off Policies"),
    ("2", "Policies apply to teams", "One balance per person and policy"),
    ("check", "The Time off page", "Balances, policies and ledger of one person"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What people may take, and how they earn it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Types, policies, balances and the ledger")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
