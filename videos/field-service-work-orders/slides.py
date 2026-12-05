"""The slides of the Work Orders video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A customer calls", "What, where, how urgent, what was promised"),
    ("2", "On paper, jobs get lost", "What was used? Were the checks done?"),
    ("check", "One page for the job", "Lines, checklists, signature, notes, the clock"),
]

HOW = [
    ("1", "Made from a type", "Priority, minutes, lines, checklists, service level"),
    ("2", "Moves through statuses", "New, Ready, Scheduled, In progress, Completed"),
    ("3", "One list", "Search by number or summary, filter by status"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The whole job on one page")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Types, statuses and one list")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
