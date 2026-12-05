"""The slides of the AI Webhooks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Systems that need to know", "A help desk, a quality tool, an on-call channel"),
    ("2", "Sent the moment it happens", "No asking the site again and again"),
    ("check", "Signed and retried", "A shared secret, and more tries until it answers"),
]

HOW = [
    ("1", "Two features", "Webhooks keeps the log, AI Webhooks adds events"),
    ("2", "Settings, Webhooks", "One page, with the Manage webhooks permission"),
    ("check", "One webhook", "A name, an address, events, a secret, deliveries"),
]

TIPS = [
    ("1", "Answer fast, drop repeats", "Every attempt of a delivery has the same id"),
    ("2", "A rule? Use a workflow", "The Send Signed Webhook task"),
    ("check", "Limit who adds webhooks", "They send conversation data outside the site"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The moment it happens")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two features, one page")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("tip-"):
        image = slide_base(chapter_title, label, "Using it well")
        bullets(image, TIPS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
