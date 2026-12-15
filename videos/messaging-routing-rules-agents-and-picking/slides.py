"""The slides of the Messaging Routing Rules: Who Gets the Conversation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two decisions", "Who is eligible, and which of them gets it"),
    ("2", "Eligible people", "A queue's shift, a team, a role, or named people"),
    ("check", "A fair pick", "Not someone who is away or already full"),
]

HOW = [
    ("1", "Agents", "Five sources of eligible agents"),
    ("2", "Pick", "In turn, fewest conversations, or least work"),
    ("3", "Two checkboxes", "In the inbox, and below the conversation limit"),
    ("check", "Fallback", "A rule that finds nobody passes it on"),
]

FIX = [
    ("1", "The rule", "Enabled, moment ticked, lists include it"),
    ("2", "The people", "The source finds someone; a queue has sign-ins"),
    ("3", "Availability and limit", "Inbox open with Available on, below the limit"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The right person, fairly")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Agents, Pick and two checkboxes")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("fix-"):
        image = slide_base(chapter_title, label, "Three things to check")
        bullets(image, FIX, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
