"""The slides of the Open Shifts and Shift Trades video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Schedules keep changing", "A sick call, an empty shift, a swap of days"),
    ("2", "By phone and messages", "The plan stops matching who turns up"),
    ("3", "Open shifts and trades", "Offered to those who can take them"),
    ("check", "Checked by the same rules", "A manager approves, or it applies at once"),
]

HOW = [
    ("1", "Under Calendars", "Open Shifts and Shift Trades"),
    ("2", "Posted by publishing", "Or posted on their own, for cover"),
    ("3", "Claimed in My Work", "Or recorded by a manager"),
    ("check", "Two team settings", "Who gets open shifts, who approves trades"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Fill gaps and swap shifts without redoing the schedule")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two lists, and two settings on each team")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
