"""The slides of the Surveys: read and manage responses video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One person, one answer", "A customer asks what they wrote last week"),
    ("2", "Some should not count", "A test, a duplicate, an answer given by mistake"),
    ("3", "Every response is kept", "Status, version, time, respondent and answers"),
    ("check", "Privacy stays intact", "Anonymous surveys hide small groups"),
]

HOW = [
    ("1", "Responses, per survey", "In the survey's menu, under Analyze"),
    ("2", "One response", "Summary, answers, scores and page visits"),
    ("3", "Void or delete", "Void keeps the row, delete removes it"),
    ("check", "Who may do it", "View responses, and void and delete responses"),
]

UPKEEP = [
    ("1", "Hourly upkeep", "Abandons, submits at the deadline, applies retention"),
    ("2", "Upkeep stopped", "A warning, a badge, Show Them and Try Again"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Totals hide the single answer")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list, a response, two ways to remove")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("up-"):
        image = slide_base(chapter_title, label, "A warning on the list")
        bullets(image, UPKEEP, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
