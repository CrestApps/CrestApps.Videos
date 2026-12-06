"""The slides of the Learner Pages: Find a Course and Take It video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Learners are not admins", "Find it, see what it asks, pick up again"),
    ("2", "A record they can trust", "What is done, what is locked, what is left"),
    ("check", "Pages on your site", "Progress is decided on the server"),
]

HOW = [
    ("1", "Catalog and course page", "The published courses, and one page for each"),
    ("2", "The player", "One lesson at a time beside the outline"),
    ("check", "Access learning", "The permission of the Learner role"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Taking a course without the admin")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three pages for taking a course")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
