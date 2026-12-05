"""The slides of the My Work Portal video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Schedules go out of date", "A wall or a spreadsheet misses the last change"),
    ("2", "Requests get lost", "A day off or a swap means finding the manager"),
    ("3", "One place for each worker", "Shifts, time off, claims and trades"),
    ("check", "Everyone hears about changes", "In My Work, by push and by email"),
]

HOW = [
    ("1", "The My Work menu", "Home, Schedule, Time Off, Shifts and more"),
    ("2", "Pages follow the features", "Time clock, time off and shift planning"),
    ("3", "A linked user account", "On the staff member, under Staff, All Staff"),
    ("check", "For managers", "Approvals and Who's Working"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for each person's working life")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A menu for workers, two more pages for managers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
