"""The slides of the Messaging: Email Sending Limits and Suppressions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Senders are watched", "Volume, bounces and spam reports"),
    ("2", "A burst gets blocked", "The address and its domain, not one campaign"),
    ("check", "The address protects itself", "It paces, pauses and remembers"),
]

HOW = [
    ("1", "The Email card", "Limits, warm-up and sending health"),
    ("2", "Email Suppressions", "One list for the whole site"),
    ("3", "Bulk mail only", "A person's replies are never held back"),
]

PAUSED = [
    ("1", "Bulk sending paused", "With the reason; held mail goes out later"),
    ("2", "Resume bulk sending", "Clean the list, tick the box, save"),
]

OPTOUT = [
    ("check", "E-mail preferences page", "Opted out, and marked Do not email"),
]

OUTSIDE = [
    ("1", "Authenticate the domain", "SPF, DKIM and DMARC, with your provider"),
    ("2", "Use a sending service", "As the address's own SMTP server"),
    ("3", "A separate campaign address", "So replies to customers stay safe"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A sender is judged by its history")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The Email card and one list")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id in ("hlt-3", "hlt-4"):
        image = slide_base(chapter_title, label, "When an address is paused")
        bullets(image, PAUSED, active={int(step_id[-1]) - 3})
        return image
    if step_id == "uns-3":
        image = slide_base(chapter_title, label, "When a customer unsubscribes")
        bullets(image, OPTOUT, active={0})
        return image
    if step_id.startswith("out-"):
        image = slide_base(chapter_title, label, "Three habits of a good sender")
        bullets(image, OUTSIDE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
