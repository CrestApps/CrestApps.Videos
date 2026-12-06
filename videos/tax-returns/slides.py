"""The slides of the Tax Returns video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many calendars", "Several states, monthly and quarterly"),
    ("2", "Figures and proof scattered", "What was filed, when, and what is left"),
    ("check", "One list by due date", "Worked out from your books, kept unchanged"),
]

HOW = [
    ("1", "Commerce, Taxation", "Tax Returns: every period of every registration"),
    ("2", "One status each", "Not prepared, Draft, Ready to file, Filed, Amended"),
    ("check", "A record, not a payment", "You file and pay, then record it here"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for every return and its due date")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Periods, statuses and two permissions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
