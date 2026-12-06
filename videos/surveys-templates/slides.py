"""The slides of the Surveys: templates video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions, often", "After a visit, an event or a training"),
    ("2", "A blank page each time", "Wording drifts and results cannot be compared"),
    ("3", "A template holds the start", "Pages, questions, logic and settings"),
    ("check", "Each survey gets a copy", "Changing a template never touches a survey"),
]

HOW = [
    ("1", "Surveys, Templates", "Each template is a tile under Start from"),
    ("2", "Templates that come along", "Customer satisfaction, Quiz, Poll and more"),
    ("3", "Save as a Template", "Copies the draft of a survey you designed"),
    ("check", "Permission and deployment", "Manage survey templates, and plan steps"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ask the same way every time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list, a form and a menu item")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
