"""The slides of the Payroll: Process and Pay video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two things at once", "The record of pay, and the money sent"),
    ("2", "Kept apart, they drift", "Paid on paper, never printed"),
    ("check", "One step does both", "Final statements, deposits and checks"),
]

HOW = [
    ("1", "Process and Pay", "On the approved run, Process pay runs"),
    ("2", "Deposits and checks", "Banking, from the funding account"),
    ("3", "Reissue or void", "On the statement, Void pay statements"),
    ("check", "Banking sends it", "Bank files and printed checks"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "From approved numbers to money sent")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Process, send, correct")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
