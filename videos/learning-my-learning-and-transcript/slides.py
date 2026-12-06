"""The slides of the My Learning and the Transcript video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many courses, many states", "Due, waiting for approval, finished long ago"),
    ("2", "No single place to look", "People ask what is left, and what they did"),
    ("check", "My Learning, My Transcript", "Every course with its state and next step"),
]

HOW = [
    ("1", "A page on the front end", "Learner Pages; My Courses in the user menu"),
    ("2", "A card for each course", "Progress, one button, filters and a list view"),
    ("check", "My Transcript", "Also in the account menu and on staff home"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for every course")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two pages on the front end")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
