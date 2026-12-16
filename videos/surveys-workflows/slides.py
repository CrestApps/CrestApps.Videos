"""The slides of the Surveys: workflows video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A response is not the end", "A call, a second attempt, a grader"),
    ("2", "Somebody has to notice", "On a busy survey, follow-ups get missed"),
    ("check", "Workflows follow up", "Events start them, tasks act on surveys"),
]

HOW = [
    ("1", "The Surveys category", "In the designer under Design, Workflows"),
    ("2", "Response events", "Started, completed, graded, passed, failed"),
    ("3", "Survey events", "Published, closed, quota reached"),
    ("check", "Tasks", "Links, invitations, open, close, regrade, grant"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The follow-up happens by itself")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Events start, tasks act")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
