"""The slides of the Service Desk: The Ticket List and New Tickets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One question every morning", "Without a list, the loudest request wins"),
    ("2", "A list that narrows", "Status, priority, people, due time, views, filters"),
    ("check", "Tickets opened for people", "The right type, category and desk from the start"),
]

HOW = [
    ("1", "Service Desk, Tickets", "Saved views on top, search and filters above"),
    ("2", "Several at once", "Assign, set a status, merge or delete"),
    ("check", "New Ticket", "Requester, routing, the type's questions, a message"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What should I work on next?")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Views, filters, actions and a form")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
