"""The slides of the Surveys: accommodations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One limit does not fit all", "A screen reader, a second language"),
    ("2", "Things go wrong", "Illness, a lost connection"),
    ("3", "Do not change the survey", "A copy splits your results"),
    ("check", "Change the terms", "For chosen people only"),
]

HOW = [
    ("1", "The Accommodations page", "In the menu of every survey"),
    ("2", "Who and what", "Minutes, attempts, or other dates"),
    ("check", "On record", "A reason, who granted it, and when"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One survey, fair for everyone")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Who, what and why")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
