"""The slides of the Surveys: publish and versions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Surveys keep changing", "A rewording, a missing choice, a long page"),
    ("2", "Changing in place is risky", "Questions move while people are answering"),
    ("3", "A draft and a version", "Nothing reaches respondents until you publish"),
    ("check", "Every publish is kept", "See what changed, compare, and go back"),
]

HOW = [
    ("1", "The draft", "The designer edits it; a badge shows changes"),
    ("2", "The publish page", "Checks, the list of changes, and a note"),
    ("3", "Started responses stay", "Each keeps the version it started on"),
    ("check", "The Versions page", "View, Compare With Draft, Restore to Draft"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A live survey keeps changing")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Draft, publish page, versions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
