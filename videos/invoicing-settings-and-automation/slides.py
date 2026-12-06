"""The slides of the Invoicing: Settings and Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same on every invoice", "Term, currency and terms, typed each time"),
    ("2", "Steps that need memory", "Approving large invoices, chasing late ones"),
    ("check", "Decide once, let it run", "Settings, approvals, workflows, reports"),
]

HOW = [
    ("1", "Settings, Commerce", "Invoicing: four cards"),
    ("2", "Features that use invoices", "Workflows, AI, reports, deployment"),
    ("check", "E-mails and documents", "Email templates and Business Documents"),
]

CONNECT = [
    ("1", "Webhooks and the API", "Tell other systems, or let them work"),
    ("check", "Privacy requests", "Contact details erased, the records kept"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Decide once, then let it run")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Settings, then the features that use invoices")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("con-"):
        image = slide_base(chapter_title, label, "Webhooks, the API and privacy")
        bullets(image, CONNECT, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
