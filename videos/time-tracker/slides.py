"""The slides of the Time Tracker video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A schedule is not the day", "It says when to work, not what was done"),
    ("2", "Filled in from memory", "Late, and nobody sees what was changed"),
    ("3", "Recorded as it happens", "One stage at a time: Work, Break, Lunch"),
    ("check", "Counted where it belongs", "Hours by category, corrections with a reason"),
]

HOW = [
    ("1", "Time entries", "One person, one stage, a start and an end"),
    ("2", "Stages and categories", "What people do, and the totals it counts toward"),
    ("3", "The Time Tracker menu", "My Time, Time Entries, Stages and Categories"),
    ("check", "Hours by Category", "Under Reports, Workforce & Payroll"),
]

PERMISSIONS = [
    ("1", "Use My Time", "Track one's own time"),
    ("2", "See everyone's time", "View anyone's time and the time report"),
    ("3", "Correct time", "Edit anyone's time"),
    ("check", "Set Time Tracker up", "Manage time stages and categories"),
]

PERMISSION_STEPS = {"perm-1": {0}, "perm-2": {1, 2}, "perm-3": {3}}


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The working day, stage by stage")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Entries, stages, categories and a report")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id in PERMISSION_STEPS:
        image = slide_base(chapter_title, label, "Who can do what")
        bullets(image, PERMISSIONS, active=PERMISSION_STEPS[step_id])
        return image
    raise SystemExit(f"No slide for {step_id}")
