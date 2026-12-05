"""The slides of the Text messages with Telnyx video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The inbox needs a carrier", "Many teams already use Telnyx for their calls"),
    ("2", "Three things to give it", "A key, an address for replies, and a proof"),
    ("check", "One tab holds them", "With a guide to where each value is found"),
]

HOW = [
    ("1", "The Telnyx SMS feature", "Adds a Telnyx tab to the SMS settings"),
    ("2", "Default, or per number", "The site's provider, or one named on a number"),
    ("3", "The rest of the setup", "Inbox, numbers and queues: the messaging setup video"),
]

KNOW = [
    ("1", "No text in this video", "The demo site has no Telnyx account"),
    ("2", "Set the Public Key", "It proves that a delivery comes from Telnyx"),
    ("3", "Calls and numbers", "The telephony tab and the Telnyx Numbers page"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "One provider for calls and texts")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A feature, a tab and a default")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Before you go live")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
