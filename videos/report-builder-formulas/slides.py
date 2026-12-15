"""The slides of the Report Builder formulas video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Stored: seconds and dates", "Asked for: minutes, labels, ages and rates"),
    ("2", "A formula with a name", "Drag it like any other field"),
    ("check", "Never stops the report", "Dividing by zero gives an empty result"),
]

HOW = [
    ("1", "The Data pane", "Calculated fields are listed with the report's data"),
    ("2", "One window", "Label, name and formula; fields and functions to click"),
    ("check", "Check, then Apply", "The type of the result, or what is wrong"),
]

USE = [
    ("1", "Minutes, not seconds", "Divide, and format with one decimal"),
    ("2", "A label to group by", "Long and Short calls, Large and Small orders"),
    ("3", "A rate once per group", "Answered over offered, refunded over sold"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The value the data does not have")
        bullets(image, WHY, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where formulas live")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
