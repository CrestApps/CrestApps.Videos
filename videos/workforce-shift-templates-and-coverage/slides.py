"""The slides of the Shift Templates, Rotations and Coverage video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Most shifts repeat", "The same hours, breaks and weekly pattern"),
    ("2", "By hand, it is slow", "And it hides whether enough people are there"),
    ("3", "Templates and rotations", "A usual shift once, repeated in a pattern"),
    ("check", "Coverage requirements", "How many people the team needs, and when"),
]

HOW = [
    ("1", "Under Calendars", "Shift Templates, Rotations and Coverage"),
    ("2", "Templates are shared", "By every team, or only the teams you choose"),
    ("3", "One team each", "Rotations and coverage belong to a team"),
    ("check", "On the planner board", "Apply Rotations and Auto-Schedule use them"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The building blocks of a schedule")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three lists under Calendars")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
