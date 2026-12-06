"""The slides of the Course Outline: Sections, Order and Release Rules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A course is a path", "Some lessons come before others"),
    ("2", "Without an order", "Learners jump ahead and read too early"),
    ("check", "Outline and release rules", "Each item opens at its time, per learner"),
]

HOW = [
    ("1", "The course editor", "Outline card and Order of the items card"),
    ("2", "Each item's editor", "When it opens, and Who can open it"),
    ("check", "The rules apply together", "An item opens when every rule is met"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Put lessons in order and decide when each one opens")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The Outline card, the course's order, and each item's rules")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
