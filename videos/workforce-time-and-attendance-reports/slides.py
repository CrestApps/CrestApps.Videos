"""The slides of the Workforce Reports: Time and Attendance video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One person, one period", "Not the overtime or late starts of a team"),
    ("2", "Every row side by side", "Punches, timesheet lines and exceptions"),
    ("check", "Reports you design", "The Workforce data source"),
]

HOW = [
    ("1", "From the time clock", "Punches, Timesheet lines, Attendance exceptions"),
    ("2", "From the labor rules", "Predictability pay, with Worker and Team"),
    ("check", "The teams you manage", "Or every team, with the whole workforce"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Questions a timesheet can't answer")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Four data sets under Workforce")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
