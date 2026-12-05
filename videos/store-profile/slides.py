"""The slides of the The store profile video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same details, everywhere", "Receipts, emails, the footer, shipping and tax"),
    ("2", "Copies drift apart", "After a move, one screen is always forgotten"),
    ("check", "One profile", "Used wherever the other settings are empty"),
]

HOW = [
    ("1", "Settings, Commerce, Store", "The Store Profile feature, and one permission"),
    ("2", "Four cards", "The Store, contacts, Website and Policies, Address"),
    ("3", "The setup guide starts it", "Name, email, phone and address; the rest is here"),
]

KNOW = [
    ("1", "Before the first order", "So the first receipt carries your details"),
    ("2", "Terms and privacy first", "Platforms for AI agents ask for these two links"),
    ("3", "When the store moves", "Change it here; receipts, shipping and tax follow"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Enter it once, use it everywhere")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "One page, four cards")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "When to fill it in, and what follows it")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
