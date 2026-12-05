"""The slides of the Report Builder filters video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A part of the data", "This month, one campaign, the open activities"),
    ("2", "Yours, or the reader's", "Limits you set once, and choices left to viewers"),
    ("check", "A filter does both", "It narrows the data, and can show as a control"),
]

HOW = [
    ("1", "The Filters shelf", "Click a filter: its settings are under Properties"),
    ("2", "Rows or result", "Before grouping on a field, or after it on a column"),
    ("check", "Filters combine", "Fixed filters always apply, and viewers never see them"),
]

USE = [
    ("1", "One period at a time", "The main date as a recent period"),
    ("2", "One agent at a time", "Assigned to as a drop-down list"),
    ("3", "Only what matters", "A result filter that hides the small groups"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Narrow the data, and let the reader choose")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rows, result and viewers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
