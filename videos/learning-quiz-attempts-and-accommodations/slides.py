"""The slides of the Learning Quizzes: Attempts, Review and Accommodations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Know the terms first", "Time, pass mark and tries, before starting"),
    ("2", "Some need other terms", "More time, one more attempt, a later date"),
    ("check", "A panel and accommodations", "Every attempt on show; exceptions with a reason"),
]

HOW = [
    ("1", "The quiz panel", "Terms and attempts, in the course player"),
    ("2", "The survey page", "Questions, the time left, the score"),
    ("check", "On the quiz editor", "Accommodations and Attempts, for staff"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Clear terms, and fair exceptions")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The quiz panel, the survey page and the staff pages")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
