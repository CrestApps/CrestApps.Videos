"""The slides of the Transactions reminders, customer pages and automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Chasing by hand is slow", "And customers who can't see a balance pay late"),
    ("2", "Reminders and self-service", "Sent on your days; customers pay any time"),
    ("check", "Everything follows along", "Workflows, webhooks and reports hear of payments"),
]

HOW = [
    ("1", "Settings, Commerce", "Transactions: the reminder schedule"),
    ("2", "Customer pages", "My Transactions, and Balances and invoices"),
    ("check", "Integrations", "Workflows, webhooks, reports and deployment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Fewer balances chased by hand")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Settings, customer pages and integrations")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
