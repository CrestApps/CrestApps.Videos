"""The slides of the Service Desk Workflows and Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every desk has rules", "Escalate what is late, chase who went silent"),
    ("2", "By hand, they slip", "On the busy days, when they matter most"),
    ("check", "Workflows apply them", "Every time, and the ticket shows what was done"),
]

HOW = [
    ("1", "Events say when", "Created, replied, solved, breached, time passed"),
    ("2", "Filters narrow them", "Desks, ticket types, categories, changes"),
    ("3", "Tasks say what", "Update, assign, reply, note, notify, escalate"),
    ("check", "In the Tickets category", "Of the Workflows editor"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Rules people apply by hand get skipped")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An event starts it, tasks do the work")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
