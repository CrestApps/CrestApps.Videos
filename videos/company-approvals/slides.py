"""The slides of the Order approvals and pay on account video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A say in what is bought", "A manager approves the bigger orders"),
    ("2", "A purchase order number", "So accounting can match the invoice"),
    ("check", "Pay later", "A deposit at checkout, the rest on an invoice"),
]

HOW = [
    ("1", "Buyers and admins", "Members of the account, signed in as themselves"),
    ("2", "The Business tab", "Order limits, net days, deposit, credit, budget"),
    ("3", "Approve, then pay", "On the Business account page of the admins"),
]

USES = [
    ("1", "A buying team", "Buyers order up to a limit; a manager approves"),
    ("2", "A monthly budget", "Orders that would pass it wait for an admin"),
    ("3", "A trade customer", "A purchase order, a deposit, an invoice in 30 days"),
]

SLIDES = {
    "why": (WHY, "Approvals, purchase orders and invoices", True),
    "how": (HOW, "Buyers, admins and terms", False),
    "use": (USES, "How stores put it to work", False),
}


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix not in SLIDES:
        raise SystemExit(f"No slide for {step_id}")
    cards, subtitle, build = SLIDES[prefix]
    image = slide_base(chapter_title, label, subtitle)
    index = int(number)
    bullets(image, cards, active=set(range(index)) if build else {index - 1})
    return image
