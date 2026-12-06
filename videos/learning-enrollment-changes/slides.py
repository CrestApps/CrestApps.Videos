"""The slides of the Enrollments: Approve, Suspend, Extend and Complete video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Requests, leave, more time", "And training done away from the screen"),
    ("2", "Quiet fixes leave no trace", "Who let them in, and why so late?"),
    ("check", "A reason with every change", "Kept in the history with who and when"),
]

HOW = [
    ("1", "Change the enrollment", "A card for people who manage enrollments"),
    ("2", "Approve, status, dates", "What it offers follows the status"),
    ("check", "Mark Complete, per item", "In the Progress table of the page"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Real life does not follow the outline")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One card on the enrollment page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
