"""The slides of the Course Grades: Graded Items, Weights and Grade Categories video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Did the learner pass?", "Several pieces of work, not all equal"),
    ("2", "Worked out by hand", "Weights forgotten, grades nobody can explain"),
    ("check", "Rules on the course", "The same computation for every learner"),
]

HOW = [
    ("1", "The Grade card of an item", "Counts toward the grade, weight, pass mark"),
    ("2", "On the course", "Grade categories, and the Pass mark"),
    ("check", "A weighted mean", "Of the items, or of the categories"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "How the course grade is worked out")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The Grade card, grade categories and the pass mark")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
