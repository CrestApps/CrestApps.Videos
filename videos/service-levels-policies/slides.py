"""The slides of the Service Level Policies video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Promises need a clock", "An answer within an hour, a fix within a day"),
    ("2", "Counting by hand fails", "Nights, weekends, waiting on the customer"),
    ("check", "A policy per plan", "A timer per target, in open hours, with a warning"),
]

HOW = [
    ("1", "Content, Service Levels", "A policy is for one kind of work"),
    ("2", "Metrics and priorities", "First response, Next response, Resolution"),
    ("3", "Counted on a schedule", "Business hours or around the clock, with a warning"),
    ("4", "Named by the work", "Desk, type, category, account or agreement"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A promise you can measure")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Policies, targets and timers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
