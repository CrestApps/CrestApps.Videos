"""The slides of the Messaging: Setting Up the Email Channel video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A mailbox is hard to share", "Nobody sees who answers, or what was said"),
    ("2", "Email joins the workspace", "On the customer's conversation, beside texts"),
    ("check", "Any provider, clear owner", "A queue, an agent or an AI agent answers"),
]

HOW = [
    ("1", "Email Messaging Channel", "One feature adds the channel"),
    ("2", "Inbound Email tab", "Settings, Communication, Email"),
    ("3", "Omnichannel Addresses", "Each address has an Email card"),
    ("check", "Inbound Entry Points", "Who answers each address"),
]

USE = [
    ("1", "A shop's support address", "A provider webhook, a Support queue"),
    ("2", "An office on Microsoft 365", "The site reads the sales mailbox"),
    ("3", "A personal address", "Mail goes straight to one agent"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One inbox for texts and email")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Feature, settings, addresses, entry points")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to set it up")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
