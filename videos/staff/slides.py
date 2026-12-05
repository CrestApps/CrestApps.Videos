"""The slides of the Staff video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People to keep track of", "Who they are, what they do, who they report to"),
    ("2", "A list in every tool", "Scheduling, phones and registers drift apart"),
    ("3", "One record per person", "Every feature that needs people reads it"),
    ("check", "With or without a sign-in", "Scheduled, assigned and paid either way"),
]

HOW = [
    ("1", "Users and staff members", "A sign-in account, and an employment record"),
    ("2", "All Staff and profiles", "The directory, and one page per person"),
    ("3", "Capabilities", "The kinds of work that decide who is offered"),
    ("check", "My Profile and settings", "A page for each person, and the pickers"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One record for everyone who works for you")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Users, staff members, profiles and capabilities")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
