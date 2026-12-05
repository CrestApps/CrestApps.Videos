"""The slides of the Workforce Time Clock video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Pay starts with the hours", "Written down later, they are a guess"),
    ("2", "Every team has its rules", "Rounding, late starts, meals and overtime"),
    ("3", "Punches and a policy", "Workers punch, the policy applies the rules"),
    ("check", "A timesheet for each period", "Submitted, approved, corrections kept"),
]

HOW = [
    ("1", "A pay schedule and a policy", "How often people are paid, how punches count"),
    ("2", "A policy on each team", "Workers punch on the Time clock card"),
    ("3", "Timesheets", "Workforce, Time Management, Timesheets"),
    ("check", "In the same menu", "Attendance, Time Clock Policies, Kiosks"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Hours that are recorded as they are worked")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A pay schedule, a policy, a team, then punches")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
