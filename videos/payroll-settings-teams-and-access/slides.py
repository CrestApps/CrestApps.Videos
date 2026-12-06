"""The slides of the Payroll Settings, Teams and Access video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Money and private data", "Prepare and approve apart, no changing your own pay"),
    ("2", "Accounting", "Debits and credits on its accounts, by cost center"),
    ("3", "Access by job", "One prepares, one approves, one reads reports"),
    ("check", "Three answers", "Settings, the team card and permissions"),
]

HOW = [
    ("1", "Settings, Payroll", "Duties, calculation and journal accounts"),
    ("2", "The Payroll card", "On each team, and on a payroll tax form"),
    ("check", "Roles", "Permissions, and three sample roles"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Rules for the people who run payroll")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Settings, teams and roles")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
