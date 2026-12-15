"""The slides of the Time Off: What Happens to a Request video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Everyone wants an answer", "And the same answer for the same request"),
    ("2", "Case by case", "Yes for one, maybe for the next"),
    ("check", "Rules answer first", "Checks, allotments, and a team setting"),
]

HOW = [
    ("1", "Time-Off Requests", "Under Workforce, Time Management"),
    ("2", "Allotments and blackouts", "How many may be off, and when nobody may"),
    ("check", "Shifts and the change log", "Set on the team's Shift Planning card"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Refused, approved at once, waitlisted, canceled")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Requests, limits, and a setting on the team")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
