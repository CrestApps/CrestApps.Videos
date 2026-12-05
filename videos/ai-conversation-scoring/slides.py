"""The slides of the AI Conversation Scoring video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Too many to read", "Problems hide in conversations nobody opens"),
    ("2", "Ratings say little", "Most customers never rate, and never say why"),
    ("3", "A judge model scores", "A score, your criteria, and the issues found"),
    ("check", "Told the same day", "A dashboard and alert rules watch the scores"),
]

HOW = [
    ("1", "QA cohorts", "Artificial Intelligence, QA, with AI Quality on"),
    ("2", "AI QA Dashboard", "A report, opened from the cohorts list"),
    ("3", "Alert rules", "Artificial Intelligence, Alert Rules"),
    ("check", "Workflow tasks", "Under AI Conversations; scoring needs a model"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Quality you can see every day")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Cohorts, the dashboard, alert rules and workflow tasks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
