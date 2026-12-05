"""The slides of the Workforce: Workers and Teams video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Who works when", "Who is off, and whether enough people are there"),
    ("2", "A list only for scheduling", "Stale the day someone moves team"),
    ("3", "Staff and teams", "The same people and teams every feature uses"),
    ("check", "A calendar per team", "Managers see and plan only their own teams"),
]

HOW = [
    ("1", "Staff and teams", "Workforce adds a card to both editors"),
    ("2", "Activity codes", "Work, a break, a meal: parts of a shift"),
    ("3", "Workforce calendars", "One per team, with the other calendars"),
    ("check", "Features on top", "Shift planning, time off, time clock, My Work"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The people you schedule, and how they are organized")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Staff, teams, activity codes and calendars")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
