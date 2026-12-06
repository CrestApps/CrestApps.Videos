"""The slides of the Ticket Approvals video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Some requests cost money", "A laptop, a license, access, a refund"),
    ("2", "A yes by e-mail gets lost", "Nobody knows who agreed, or when"),
    ("check", "The ticket waits by itself", "The right people decide, and it is on record"),
]

HOW = [
    ("1", "Steps on a ticket type", "Up to three, one after the other"),
    ("2", "Approvers for each step", "Named users, or the requester's manager"),
    ("check", "One decides for the step", "A refusal solves the ticket and says why"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Not every request should go straight to work")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Steps on the ticket type, decisions on the ticket")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
