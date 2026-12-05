"""The slides of the Workforce Labor Rules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every schedule has limits", "Hours a week, rest between shifts, meals"),
    ("2", "By hand, found too late", "After people planned around their shifts"),
    ("3", "Checked as it is made", "Schedules, claims, trades and late changes"),
    ("check", "Warn, block or override", "With the reason recorded, and premiums owed"),
]

HOW = [
    ("1", "Rule sets", "Rules from a catalog, with your own numbers"),
    ("2", "For teams or workers", "A worker's own set, or else the nearest team's"),
    ("3", "In the Workforce menu", "Labor Rules, Rule Overrides, Predictability Pay"),
    ("check", "On the planner board", "Under Calendars, Shift Schedules"),
]

PERMISSIONS = [
    ("1", "Manage labor rules", "Rule sets and the Rule Overrides list"),
    ("2", "Override labor rules", "Publish with a reason"),
    ("3", "Approve predictability pay", "Approve or waive, for the teams you manage"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Limits that are checked before the schedule goes out")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rule sets, overrides and predictability pay")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("perm-"):
        image = slide_base(chapter_title, label, "Who manages, overrides and approves")
        bullets(image, PERMISSIONS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
