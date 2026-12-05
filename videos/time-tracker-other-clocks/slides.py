"""The slides of the Time Tracker and the Other Clocks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Several clocks", "The time clock, the Contact Center, My Time"),
    ("2", "Counted apart", "No single report, and hours counted twice"),
    ("check", "One day in Time Tracker", "Entries in the stages you choose"),
]

HOW = [
    ("1", "The time clock", "A stage on each activity code"),
    ("2", "Approved time off", "A stage on each time-off type"),
    ("3", "Agent states", "Time Tracker, Contact Center Stages"),
    ("check", "Read-only here", "Corrected where they come from"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One report for everyone's time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Who writes the entries, and where the stage is chosen")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
