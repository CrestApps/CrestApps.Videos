"""The slides of the Learning Coursework: Work Learners Hand In video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Work a person must read", "A report, a plan, a photo of finished work"),
    ("2", "Scattered by email", "Work, due date, grade and feedback in four places"),
    ("check", "One course item", "Hand-in, late rules, grade and feedback together"),
]

HOW = [
    ("1", "A course item", "Cards: Coursework, Late work, Files, Grading"),
    ("2", "Rubrics", "Content items that coursework items share"),
    ("check", "Hand in, then grade", "The course player; Submissions and Grading"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Work a person has to read")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The item, the rubric and the hand-in")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
