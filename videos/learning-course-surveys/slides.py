"""The slides of the Course Surveys: Feedback Surveys and Choices video."""
from brand import bullets, slide_base

WHY = [
    ("1", "What did learners think?", "Clear content, a helpful instructor, what to improve"),
    ("2", "A form sent afterwards", "Few answers, and nothing ties them to the course"),
    ("check", "An item of the course", "Answered in the course; answering completes it"),
]

HOW = [
    ("1", "Feedback survey and Choice", "Many questions, or one question as a poll"),
    ("2", "Each item owns a survey", "Questions, anonymity, close date and totals"),
    ("check", "Through the enrollment", "Only enrolled learners answer, once each"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Feedback where the learning happens")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two course items, each with a survey of its own")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
