"""The slides of the Service Desk Notifications video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Watching a list fails", "The reply that came at lunch waits"),
    ("2", "Agents are told", "Assignments, replies, notes, targets"),
    ("check", "Requesters are told", "Received, answered and solved, in your words"),
]

HOW = [
    ("1", "Notification types", "In the notification center and by e-mail"),
    ("2", "Your profile", "Which type, by which method"),
    ("3", "The desk", "Tell the requester, tell the assignee"),
    ("check", "Settings, Service Desk", "The templates of requesters' messages"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Nobody refreshes a list all day")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Types, preferences, desks and templates")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
