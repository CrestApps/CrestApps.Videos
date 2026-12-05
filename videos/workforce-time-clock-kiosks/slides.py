"""The slides of the Time Clock Kiosks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "No desk, often no login", "Warehouses, shops and clinics"),
    ("2", "Clock in where the work is", "In a few seconds, at the start of a shift"),
    ("3", "One page on a shared device", "A badge number, a PIN, and a punch"),
    ("check", "The same timesheets", "Punches marked as made at a kiosk"),
]

HOW = [
    ("1", "Badge number and PIN", "The employee number, and a PIN you set"),
    ("2", "Time Clock Kiosks", "Each kiosk has a private address"),
    ("3", "Allowed by the policy", "Workers can punch from: Kiosks"),
    ("check", "No user account needed", "The worker still has a timesheet"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Clocking in without a login")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A badge number, a PIN and a private address")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
