"""The slides of the Learning Notifications, Reminders and Workflows video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Nobody looks, nothing moves", "Requests wait and due dates pass"),
    ("2", "Routine follow-up", "The next course, more time, a quiet learner"),
    ("check", "Notify and automate", "Tell the person, or let a workflow act"),
]

HOW = [
    ("1", "Notifications", "In each person's notification list"),
    ("2", "Hourly upkeep", "Due soon, access expiring, inactive learners"),
    ("check", "Workflows, Learning", "Events that start, tasks that change"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Nothing waits for someone to look")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Notifications, upkeep and the workflow editor")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
