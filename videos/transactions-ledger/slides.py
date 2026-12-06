"""The slides of the Transactions ledger video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Money owed, in many forms", "An order, an invoice, a payment of a plan"),
    ("2", "One balance each", "Total, paid, taken off, still outstanding"),
    ("check", "Nothing is erased", "Every entry stays on the timeline, with who and when"),
]

HOW = [
    ("1", "Commerce, Transactions", "Needs the Manage transactions permission"),
    ("2", "One page per balance", "Summary and Timeline left, actions right"),
    ("check", "Cards from other features", "Reminders, Store Credit and Receipts"),
]

CARD = [
    ("1", "Charged to a saved card", "The card, the day, and the declined charges"),
    ("check", "Cancel the Charge", "The owner pays the balance themselves"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One balance, and everything done about it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list, a summary, a timeline, and actions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("card-"):
        image = slide_base(chapter_title, label, "The scheduled charge, and how to cancel it")
        bullets(image, CARD, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
