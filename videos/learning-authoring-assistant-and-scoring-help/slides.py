"""The slides of the Learning: The Authoring Assistant and Scoring Help video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Courses start as drafts", "Outlines, questions, rubrics, translations"),
    ("2", "Grading is slow", "Every hand-in is read against the same rubric"),
    ("check", "The AI drafts, people decide", "Nothing is published or graded on its own"),
]

HOW = [
    ("1", "One feature", "Learning Authoring Assistant, on the site's AI"),
    ("2", "The Authoring Assistant page", "Under Learning, a card for each kind of draft"),
    ("3", "Suggest a Score", "On the coursework grading page"),
    ("check", "Two permissions", "One for authors, one for graders"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A first draft in a minute, a person in charge")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page for authors, one button for graders")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
