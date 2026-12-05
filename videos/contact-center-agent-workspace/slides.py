"""The slides of the Agent workspace video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A shift has a rhythm", "Sign in, get ready, take work, finish the notes"),
    ("2", "Three places carry it", "The soft phone, My Workspace and the agent bar"),
]

SHIFT = [
    ("1", "Sign in", "On the soft phone: today's queues and campaigns"),
    ("2", "Set your presence", "Available when ready, or a reason when you are not"),
    ("3", "Take the work", "Accept or decline; dialer work opens its activity"),
    ("4", "Finish", "Notes, a disposition, then complete the activity"),
]

NOTICES = [
    ("1", "No phone of yours is open", "Calls cannot reach you: click Open the phone"),
    ("2", "Activity to complete", "Complete activity, then you get your next one"),
]

USES = [
    ("1", "Two queues at once", "Watch both waiting counts in Signed in to"),
    ("2", "In the customer records", "Answer from the bar on any page"),
    ("3", "Stepping away for lunch", "A break reason, then back to Available"),
    ("4", "An agent in training", "The same four steps every day"),
]


def slide(step_id, chapter_title, label):
    number = int(step_id[-1]) - 1
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for a whole shift")
        bullets(image, WHY, active={number})
        return image
    if step_id.startswith("gl-"):
        image = slide_base(chapter_title, label, "Your shift at a glance")
        bullets(image, SHIFT, active={number})
        return image
    if step_id.startswith("note-"):
        image = slide_base(chapter_title, label, "What the bar tells you")
        bullets(image, NOTICES, active={number})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Where the workspace helps")
        bullets(image, USES, active={number})
        return image
    raise SystemExit(f"No slide for {step_id}")
