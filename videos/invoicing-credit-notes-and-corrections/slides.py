"""The slides of the Invoicing: Credit Notes and Corrections video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A shared record", "Editing it would leave two versions"),
    ("2", "Locked once issued", "Each change is its own step, with a reason"),
    ("check", "Four corrections", "Credit, void, write off, revise"),
]

HOW = [
    ("1", "Credit note", "Returns and wrong prices, such as CN-1001"),
    ("2", "Void", "Issued by mistake, nothing paid"),
    ("3", "Write off, or revise", "Stop collecting, or replace the invoice"),
    ("check", "On the invoice's page", "Each with its own permission"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One record both sides keep")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Which correction to use")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
