"""The slides of the Surveys: the responses report and export video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The raw data", "Every response, every answer, in one table"),
    ("2", "Who is missing", "Reminding people needs a list of names"),
    ("check", "Reports that export", "Read on screen, or take the file with you"),
]

HOW = [
    ("1", "Survey Responses", "One row per response, exports to CSV or Excel"),
    ("2", "Survey Participation", "Members of an audience: completed, or not yet"),
    ("3", "Survey Activity", "Responses per survey, also a dashboard widget"),
    ("check", "The Surveys data source", "For the Report Builder and data pipelines"),
]

BUILDER = [
    ("1", "Data sets", "Surveys, versions, questions, responses, answers"),
    ("2", "One for each survey", "A column per question, like Survey Responses"),
    ("check", "Data pipelines", "The same data sets, for files and schedules"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Every response in one table")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three reports and a data source")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("rb-"):
        image = slide_base(chapter_title, label, "The Surveys data source")
        bullets(image, BUILDER, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
