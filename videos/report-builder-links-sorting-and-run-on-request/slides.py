"""The slides of the Report Builder links, header sorting and run on request video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The next step is elsewhere", "Open the record, or write to the person"),
    ("2", "Every reader, another order", "Without asking for a second report"),
    ("check", "Filters first", "Read a lot of data only when the viewer asks"),
]

HOW = [
    ("1", "Link, on a column", "At the bottom of its Properties"),
    ("2", "Sorting, on a Table", "A box of the visual, in the Visuals card"),
    ("check", "Waiting, on the report", "A box of the Settings tab"),
]

USE = [
    ("1", "A contact list", "Email and phone columns that start a message"),
    ("2", "A work list", "Each name opens its record in a new tab"),
    ("3", "A yearly detail report", "It waits for a period, and viewers sort it"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "From a table to a working page")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three settings, three places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
