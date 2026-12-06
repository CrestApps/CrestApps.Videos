"""The slides of the Agreements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Contracts sit in documents", "The people doing the work never open them"),
    ("2", "Nobody knows what is left", "Hours used up, or a contract about to end"),
    ("check", "Kept with the account", "Period, status, hours, and the time worked"),
]

HOW = [
    ("1", "Content, Agreements", "Each agreement belongs to one account"),
    ("2", "Period, status, hours", "A block, or an allowance each month"),
    ("3", "Terms from other features", "Tickets and recurring visits"),
    ("check", "Time is counted", "Logged work comes off the covered hours"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The contract next to the work")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Period, status, hours")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
