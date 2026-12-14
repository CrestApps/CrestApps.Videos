"""The slides of the Mailing lists in Mailchimp video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two places", "Sign-ups on the site, newsletters in Mailchimp"),
    ("2", "Copying by hand fails", "Slow, and unsubscribes are missed"),
    ("check", "Changes flow both ways", "To Mailchimp at once, and back by webhook"),
]

HOW = [
    ("1", "A preview feature", "Try it with a test audience first"),
    ("2", "One connection", "Settings, Mailing Lists; the key is a secret"),
    ("3", "A card on each list", "Audience, tags, merge fields and webhook"),
    ("4", "The site keeps the record", "Every member and the evidence of consent"),
]

KNOW = [
    ("1", "No double confirmation", "Site-confirmed members go once subscribed"),
    ("2", "Erasing is permanent", "Mailchimp deletes the address for good"),
    ("3", "A changed audience", "Register the webhook again"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Sign up on your site, send from Mailchimp")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A connection, then a card on each list")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "What moves, and what does not")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
