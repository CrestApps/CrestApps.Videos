"""The slides of the Invoicing Estimates video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A price in writing", "The customer wants it, you want a clear yes"),
    ("2", "Quotes in e-mails", "Typed again, and which copy was agreed?"),
    ("check", "A numbered estimate", "Accepted online, invoiced without retyping"),
]

HOW = [
    ("1", "Commerce, Estimates", "Turn on Invoicing Estimates"),
    ("2", "Statuses", "Draft, Awaiting answer, then the answer"),
    ("check", "The customer's page", "Opened from a link, no sign-in"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A price in writing, and a clear yes")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The list, the customer's page and the statuses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
