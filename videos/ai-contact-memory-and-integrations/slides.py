"""The slides of the Contact Memory and Integrations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A stranger every time", "The AI asks again what the customer already said"),
    ("2", "A note on each contact", "Preferences, lasting facts and what is still open"),
    ("check", "Other systems hear of it", "Signed webhooks when a conversation ends"),
]

HOW = [
    ("1", "The note and the profile", "Each profile reads the note, writes it, or both"),
    ("2", "Two workflow tasks", "Update Contact Memory and Send Signed Webhook"),
    ("3", "Webhook subscriptions", "Settings, Webhooks: AI events with no workflow"),
    ("check", "Calendars and CRMs", "Workflows the AI starts as tools"),
]

INTEGRATIONS = [
    ("1", "A booking service", "One tool finds free times, one books a time"),
    ("2", "Look the caller up", "A workflow runs as the conversation starts"),
    ("3", "Log and update", "A summary after, and a tool to update a record"),
    ("check", "Workflows, not connectors", "An HTTP Request task reaches any service"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Remember the customer, and tell your systems")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The note, the profile, workflows and webhooks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("int-"):
        image = slide_base(chapter_title, label, "Connected with workflows")
        bullets(image, INTEGRATIONS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
