"""The slides of the Pay Profiles video."""
from brand import bullets, slide_base

WHY = [
    ("1", "More than a name", "Schedule, tax id, address, elections, bank account"),
    ("2", "Scattered details", "Found missing on payday; tax ids in many places"),
    ("check", "One pay profile", "On the staff member, with a list of what is missing"),
]

HOW = [
    ("1", "On the staff member", "Staff, All Staff, a profile, Pay, the Payroll card"),
    ("2", "Private", "Your password first, then three permissions"),
    ("3", "Pay stays on the Pay card", "Company and pay schedules: Payroll, Management"),
    ("check", "One card per part", "Profile, pay, tax id, cost, address, elections, net pay"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Everything payroll needs, in one place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "On the staff member, behind a password")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
