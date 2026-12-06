"""The slides of the Learning Paths: Courses in Order video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Learning has an order", "Safety basics before the forklift course"),
    ("2", "Watched by hand", "Who finished what, and who gets the next course"),
    ("check", "A path opens the next stage", "Each completed stage enrolls people in the next"),
]

HOW = [
    ("1", "A content item", "Created from the Content menu, with course sets"),
    ("2", "Then, And, Or", "Then makes a stage; And and Or share one"),
    ("check", "People and learners", "A People page; My required learning"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Courses that belong in order")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Sets, stages and people")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
