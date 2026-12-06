"""The slides of the Time, Agreements and Work Orders on Tickets video."""
from brand import bullets, slide_base

WHY = [
    ("1", "An answer is work", "Minutes on the phone, an hour of research, a visit"),
    ("2", "Rebuilt at month end", "From memory, in a second timesheet"),
    ("check", "Recorded where it happens", "Time, agreement hours and the visit, on the ticket"),
]

HOW = [
    ("1", "Time Tracker", "A desk names the stage its ticket time goes to"),
    ("2", "Agreements", "Cover an account's tickets, with hours"),
    ("check", "Work Orders", "A ticket becomes a visit, and stays linked"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The cost of an answer")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three features meet on the ticket page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
