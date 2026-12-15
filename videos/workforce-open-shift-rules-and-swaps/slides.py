"""The slides of the Open Shift Rules and Shift Swaps video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One person decides it all", "A gap waits until the manager has time"),
    ("2", "Teams work differently", "Fastest claim here, longest service there"),
    ("check", "A rule for each team", "Skills, rest and hours are still checked"),
]

HOW = [
    ("1", "The Shift Planning card", "On each team, under Content, Teams"),
    ("2", "Fixed when posted", "Shifts and trades keep the rule they began with"),
    ("check", "Managers and workers", "Calendars for managers, My Work for workers"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "First to claim, seniority, and trades with no manager")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two settings on the team, fixed when a shift is posted")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
