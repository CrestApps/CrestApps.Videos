"""The slides of the Learning Coursework: Grading and Returning Work video."""
from brand import bullets, slide_base

WHY = [
    ("1", "How a grade came about", "Levels, feedback, and what being late cost"),
    ("2", "Grades change", "Work goes back; a grade is corrected"),
    ("check", "One grading page", "Rubric, feedback, late penalty, earlier grades"),
]

HOW = [
    ("1", "Submissions", "On the coursework, and under Learning, Grading"),
    ("2", "Four states", "Waits, graded, returned, replaced"),
    ("check", "Who grades", "Course staff; Override grades to change one"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for the work and its grade")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Submissions, grades and permissions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
