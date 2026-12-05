"""The slides of the Workforce Attendance video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The team is short", "And the manager often hears about it last"),
    ("2", "Found too late", "One line on a timesheet, the reason forgotten"),
    ("3", "Raised by the time clock", "Punches compared with the published schedule"),
    ("check", "Confirm, excuse, count", "Points add up for each worker"),
]

HOW = [
    ("1", "Found every hour", "When timesheets are worked out"),
    ("2", "The policy decides", "Grace, longest meal, work site and points"),
    ("3", "The Attendance list", "Workforce, Time Management, Attendance"),
    ("check", "Also where you work", "On the timesheet and in My Work, Approvals"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know about it the same day")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A policy, a list and the worker's page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
