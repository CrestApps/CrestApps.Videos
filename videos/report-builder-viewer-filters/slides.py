"""The slides of the Report Builder viewer filters video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Ids are not names", "A list of codes helps nobody pick a person"),
    ("2", "Dates follow the calendar", "This month, last quarter: not a number of days"),
    ("check", "Sometimes: all but these", "Leave out the values a viewer picks"),
]

HOW = [
    ("1", "Under Properties", "For a filter that viewers can change"),
    ("2", "Default period, Choices", "A date control, and a list control"),
    ("check", "Above the report", "Periods, names and an Exclude switch"),
]

USE = [
    ("1", "A monthly review", "A recent period that opens on Last month"),
    ("2", "A report per person", "User ids, with choices from the Users data set"),
    ("3", "Everything but the noise", "A status list with the Exclude switch"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Choices people can read")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three settings of a viewer filter")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
