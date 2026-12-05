"""The slides of the Report Builder cross-tabs and colors video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A row for every pair", "Agent and disposition: a long list, hard to compare"),
    ("2", "A cross-tab", "One down the side, the other across the top"),
    ("check", "Colors", "A shade for large and small, or a rule you choose"),
]

HOW = [
    ("1", "Rows, Columns and Filters", "Rows head the rows; Columns spread across the top"),
    ("2", "Column and field menus", "The arrow on a column, the three dots on a field"),
    ("check", "Colors under Properties", "Header, cells, a color scale and color rules"),
]

USE = [
    ("1", "Outcomes by agent", "Who closes with which disposition, in one grid"),
    ("2", "Sales by region and month", "A color scale for the strongest cells"),
    ("3", "A scorecard", "A rule turns the low scores red"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Numbers you can compare at a glance")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Shelves, menus and colors")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
