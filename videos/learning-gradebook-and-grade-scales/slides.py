"""The slides of the Learning Gradebook and Grade Scales video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Grades are spread out", "Quizzes, coursework and more, each on its page"),
    ("2", "One table", "Every learner, every item, the course grade"),
    ("check", "Grade scales", "A percentage becomes a letter, or pass and fail"),
]

HOW = [
    ("1", "Under Learning", "Gradebook and Grade Scales"),
    ("2", "A weighted mean", "Items that count, grouped by grade category"),
    ("check", "Bands", "From a percentage, a grade, passes or not"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One table for the grades of a course")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Gradebook, grade scales and what counts")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
