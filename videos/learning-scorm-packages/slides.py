"""The slides of the Learning Packages: SCORM Lessons in a Course video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Lessons already exist", "Built in an authoring tool, exported as SCORM"),
    ("2", "A package needs a player", "Answer its calls, keep its place, take its result"),
    ("check", "The Learning package item", "Imported, run safely, counted in the course"),
]

HOW = [
    ("1", "One more course item", "Added to a course and placed in the outline"),
    ("2", "The item's editor", "Import, window, attempts and score"),
    ("check", "Player and settings", "Launch in the player; Settings, Learning Packages"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Lessons that already exist as SCORM")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The item, its settings and the player")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
