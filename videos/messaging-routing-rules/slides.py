"""The slides of the Messaging: Routing Rules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Texts without an agent", "A workflow or broadcast text belongs to nobody"),
    ("2", "Replies that wait", "Until someone notices, a lead goes cold"),
    ("check", "Assigned at once", "A rule gives it to an agent and tells them"),
]

HOW = [
    ("1", "Messaging, Routing Rules", "With Manage messaging routing rules"),
    ("2", "Four cards", "When, which conversations, and who gets them"),
    ("3", "Lowest order first", "The first rule that finds an agent assigns"),
    ("check", "No rule, no change", "The conversation stays where it was"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "No reply waits unnoticed")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rules, tried in order")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
