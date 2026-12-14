"""The slides of the Mailing list members video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions will come", "From a subscriber, a provider or a regulator"),
    ("2", "Each member keeps the proof", "When, where, the text, and every change since"),
    ("check", "And you can act", "Add, unsubscribe, or erase for a privacy request"),
]

HOW = [
    ("1", "Pending and Subscribed", "Waiting to confirm, or getting the e-mails"),
    ("2", "Unsubscribed and Cleaned", "Left or removed, or the mail bounces"),
    ("3", "Verified and sync badges", "Owns the address; a change waits for a provider"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Answer who, when and how")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Statuses and badges")
        bullets(image, HOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
