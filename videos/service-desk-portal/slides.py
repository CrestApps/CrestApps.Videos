"""The slides of the Tickets Portal video."""
from brand import bullets, slide_base

WHY = [
    ("1", "E-mail hides the state", "Customers write again to ask where it stands"),
    ("2", "A form per kind of request", "The right questions for each ticket type"),
    ("check", "One page to follow it", "Public replies only; notes stay with agents"),
]

HOW = [
    ("1", "Requests page", "In the account area of the site"),
    ("2", "Types and fields", "What customers may submit and fill in"),
    ("3", "Desks", "Customers, or people inside the organization"),
]

GUEST = [
    ("1", "A link in the e-mails", "One request, to read and reply, for 90 days"),
    ("2", "Links that stop", "After a merge, another requester or an erasure"),
    ("3", "Limits", "A cap on requests and replies in a short time"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Requests without e-mail back and forth")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Types, fields, desks and the Requests page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("guest-"):
        image = slide_base(chapter_title, label, "Without a login, and against abuse")
        bullets(image, GUEST, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
