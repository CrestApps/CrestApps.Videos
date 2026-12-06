"""The slides of the Service Desk: Getting Started video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Requests come from all sides", "Phone, e-mail, the hallway: some get lost"),
    ("2", "One ticket per request", "Who asked, what was said, where it stands"),
    ("3", "Desks keep tickets apart", "Support, IT or HR, each with its permissions"),
    ("check", "Worked until solved", "Replies, internal notes and statuses"),
]

HOW = [
    ("1", "Tickets and Boards", "The list with saved views, and cards in columns"),
    ("2", "Desks, Statuses, Priorities", "And Views: the setup, in the same menu"),
    ("3", "Types and categories", "Content types and a taxonomy"),
    ("check", "Features that join in", "Portal, web form, approvals, service levels"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every request in one place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Daily work, setup and add-ons")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
