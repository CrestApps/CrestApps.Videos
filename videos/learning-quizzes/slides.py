"""The slides of the Learning Quizzes: Add a Quiz to a Course video."""
from brand import bullets, slide_base

WHY = [
    ("1", "What did they understand?", "The course should wait until learners show it"),
    ("2", "A separate test tool", "A second sign-in, and scores copied by hand"),
    ("check", "A quiz in the outline", "Scored when submitted; passing completes it"),
]

HOW = [
    ("1", "A quiz owns a survey", "Questions and attempt rules live in the survey"),
    ("2", "Four links on the quiz", "Questions, attempts and window, accommodations"),
    ("3", "The quiz's own settings", "Access code, honor statement, grading method"),
    ("check", "Learning Assessments", "The feature; it turns on Surveys"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know what each learner understood")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The quiz, its survey and the course item")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
