"""The slides of the Payroll: Pay Statements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One page answers why", "Earned, taken off, paid on top"),
    ("2", "Amounts that need care", "Take-home, earlier weeks, retro"),
    ("check", "Worked out for you", "From inputs and pay on file"),
]

HOW = [
    ("1", "From the run's Register", "Draft until processed, then final"),
    ("2", "Download the Stub", "A PDF with year-to-date totals"),
    ("check", "Inputs and retro pay", "Typed on a run, or found on its own"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What was paid, and why")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The page, the stub and the inputs")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
