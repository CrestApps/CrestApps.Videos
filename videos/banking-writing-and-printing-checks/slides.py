"""The slides of the Writing and Printing Checks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A typed check has no trace", "Which numbers were used, what printed twice"),
    ("2", "Pre-printed sheets", "The number on record must match the paper"),
    ("check", "One register", "Numbered per account, printed, every sheet recorded"),
]

HOW = [
    ("1", "Banking, Checks", "Next Numbers, Print Queued Checks, Write a Check"),
    ("2", "Three ways to number", "Next number, at print, or written by hand"),
    ("check", "A layout and a permission", "A check layout, and Issue and print checks"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every check numbered, printed and recorded")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One register, three ways to number")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
