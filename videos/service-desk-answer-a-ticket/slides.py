"""The slides of the Service Desk: Answer a Ticket video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A good answer takes context", "What was asked, what was tried, what others know"),
    ("2", "One thread", "Replies reach the requester; notes stay with agents"),
    ("check", "A history of every change", "Anyone can pick the ticket up"),
]

HOW = [
    ("1", "The bar on top", "Status, priority, Merge, Delete and Actions"),
    ("2", "On the left", "Details, reply box, Conversation, Files, History"),
    ("check", "At the side", "Ticket, Planning, Requester, Service Levels, Links"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Everything about one request")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A thread, and cards at the side")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
