"""The slides of the Service Desk: Statuses, Priorities and Views video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A fixed list never fits", "Waiting for a part, for approval, for the vendor"),
    ("2", "Your names, six categories", "The category drives life cycle, targets and reports"),
    ("check", "Priorities and views", "A rank for each priority, lists one click away"),
]

HOW = [
    ("1", "Statuses, Priorities, Views", "For people who manage ticket settings"),
    ("2", "A working start", "Six statuses, four priorities, four views"),
    ("check", "The same in every list", "Add, edit, delete, and Copy in the Actions menu"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every team has its own words")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three lists in the Service Desk menu")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
