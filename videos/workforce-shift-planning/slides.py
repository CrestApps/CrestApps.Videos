"""The slides of the Shift Planning video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Fair hours, enough people", "For each person, and at every hour of the day"),
    ("2", "Gaps found too late", "And late changes that reach only some people"),
    ("3", "A draft on a planner board", "Every person's week, and where the team is short"),
    ("check", "Published and logged", "On the team calendar, with a log of changes"),
]

HOW = [
    ("1", "Shift Schedules", "One team, one to twelve weeks"),
    ("2", "Fill the draft", "By hand, from rotations or with Auto-Schedule"),
    ("3", "The Coverage row", "Each day against the people the team needs"),
    ("check", "Publish", "Onto the calendar; empty shifts become open shifts"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Plan a team's schedule, check it, publish it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Drafts, the planner board and publishing")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
