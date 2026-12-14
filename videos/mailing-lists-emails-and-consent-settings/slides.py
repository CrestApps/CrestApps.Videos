"""The slides of the Mailing list e-mails and proof of consent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The first e-mail counts", "It should look and sound like your business"),
    ("2", "Evidence is personal data", "How much of an address to keep is your call"),
    ("check", "One settings page", "A layout, three templates, one choice"),
]

HOW = [
    ("1", "Settings, Mailing Lists", "Manage the mailing lists settings"),
    ("2", "Confirm and Welcome", "The confirmation link, then the greeting"),
    ("3", "Confirm the address", "For a subscriber with an offer waiting"),
    ("4", "The cards", "Proof of Consent, E-mail Layout, three e-mails"),
]

KNOW = [
    ("1", "A failing template", "The e-mail goes out as the site built it"),
    ("2", "The unsubscribe link", "Opens the e-mail preferences page"),
    ("3", "Welcome offers", "Always e-mailed, even with no welcome e-mail"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Your wording, and no more personal data than you need")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Three e-mails, one layout, one page")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "What subscribers get, whatever you write")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
