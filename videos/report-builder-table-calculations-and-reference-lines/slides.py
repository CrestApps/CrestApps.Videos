"""The slides of the Report Builder table calculations and reference lines video."""
from brand import bullets, slide_base

WHY = [
    ("1", "After the total", "What share, which is first, how much it changed"),
    ("2", "Show as", "Percent of total, running total, difference, rank"),
    ("check", "Reference lines", "A dashed line at the average, the median or a target"),
]

HOW = [
    ("1", "A setting of a measure", "In the column's menu, and under Properties"),
    ("2", "In the order shown", "The sort decides how a running total runs"),
    ("check", "A setting of a chart", "Bar, line and area charts draw reference lines"),
]

USE = [
    ("1", "The biggest causes first", "Sorted counts with a running total beside them"),
    ("2", "A weekly review", "The change from the week before, and its percentage"),
    ("3", "A goal on a chart", "A constant line at the target, next to the average"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Compare values without a formula")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Show as, and reference lines")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
