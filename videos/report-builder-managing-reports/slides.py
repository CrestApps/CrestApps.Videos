"""The slides of the Manage Report Builder reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Reports people rely on", "They cannot break while you improve them"),
    ("2", "Drafts and versions", "A draft apart from the report; a version per publish"),
    ("check", "Leave, return, go back", "Nothing is lost, and a wrong change can be undone"),
]

HOW = [
    ("1", "Reports, Report Builder", "Every report you can open; unpublished ones first"),
    ("2", "In the builder", "A status next to the buttons, a bar above the tabs"),
    ("check", "Publish, Versions, actions", "Go live, go back, copy or delete"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Improve a report without breaking it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where each part is")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
