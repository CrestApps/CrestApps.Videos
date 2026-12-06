"""The slides of the Surveys: create a survey video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions everywhere", "Customers, staff, learners and visitors"),
    ("2", "Another tool, another login", "Answers end up far from your people and data"),
    ("3", "Built into the site", "Surveys, polls, forms and quizzes in the admin"),
    ("check", "From question to result", "Design, share, collect and read in one place"),
]

HOW = [
    ("1", "Templates", "A survey starts from one, or from a blank page"),
    ("2", "Draft and versions", "Change the draft, publish a numbered version"),
    ("3", "Each survey has pages", "Design, logic, settings, links and results"),
    ("check", "The Surveys menu", "Surveys, Question Banks, Grading, Templates"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ask, and keep the answers with your site")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Templates, a draft, versions and responses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
