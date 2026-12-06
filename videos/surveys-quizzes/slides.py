"""The slides of the Surveys: build a quiz video."""
from brand import bullets, slide_base

WHY = [
    ("1", "What did people understand?", "After a training, a briefing or a course"),
    ("2", "Marking by hand", "Slow, and never quite the same twice"),
    ("3", "Points and right answers", "Each response is scored when it is submitted"),
    ("check", "Passed or not passed", "A pass mark, shown to the respondent"),
]

HOW = [
    ("1", "Survey Settings, Scoring", "One box turns scoring on for the survey"),
    ("2", "A Scoring card", "Points and the right answer of each question"),
    ("3", "A key for each type", "Choices, text, numbers, pairs, or a grader"),
    ("check", "Attempts and the score", "Limits on Access and Settings, score at the end"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Check what people know")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One switch, then each question")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
