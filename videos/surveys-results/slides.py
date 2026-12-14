"""The slides of the Surveys: read the results video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Answers pile up", "One response says little, a hundred are hard to read"),
    ("2", "Spreadsheets go stale", "Copied today, out of date tomorrow"),
    ("check", "Totals, always current", "A chart per question, with filters and comparisons"),
]

HOW = [
    ("1", "Results, per survey", "Opens the Survey Results report for that survey"),
    ("2", "Reports, Surveys", "Results, trend, funnel and more, for any survey"),
    ("3", "Filters on every report", "Survey, version, collector, dates, test responses"),
    ("check", "Needs the Reports feature", "And the right to view the survey's responses"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "From answers to what they mean")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Results, and the Surveys reports")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
