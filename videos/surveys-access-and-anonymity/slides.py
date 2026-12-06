"""The slides of the Surveys: access, anonymity and limits video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Numbers you can trust", "The right people, one response each"),
    ("2", "Honest answers", "Nobody can trace an anonymous response"),
    ("3", "Rules per survey", "Audience, anonymity, dates, limits, retention"),
    ("check", "Checked at every start", "Whichever link the person used"),
]

HOW = [
    ("1", "Access and Settings", "In the menu of each survey"),
    ("2", "Six cards, one Save", "Survey, who, anonymity, when, limits, retention"),
    ("check", "Settings, Surveys", "Defaults and floors for the whole site"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers you can trust")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Six cards on one page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
