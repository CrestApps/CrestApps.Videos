"""The slides of the Customers video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Know who buys", "How to address them, where to ship, what they want"),
    ("2", "Shoppers expect more", "An address book, and control of their data"),
    ("check", "One record per buyer", "In one list in the admin"),
]

HOW = [
    ("1", "Customer record", "Name, company, tax id, addresses, marketing choice"),
    ("2", "User account", "The sign-in and the email; guests get a record too"),
    ("3", "Where it is", "Commerce, Customers; Settings, Commerce, Customers"),
]

BIZ = [
    ("1", "A business customer", "One buyer, a company name and a tax id"),
    ("2", "An account", "Several buyers, terms, prices and approvals"),
    ("3", "Both together", "Each buyer of an account has a customer record"),
]

USES = [
    ("1", "A shop for the public", "Quick guest checkout; accounts keep addresses"),
    ("2", "Phone orders", "Add the customer and the address yourself"),
    ("3", "A privacy request", "Download what you hold, or erase it"),
]

SLIDES = {
    "why": (WHY, "A list of emails is not enough", True),
    "how": (HOW, "Records, user accounts and settings", False),
    "biz": (BIZ, "A customer, or an account", False),
    "use": (USES, "How stores put it to work", False),
}


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix not in SLIDES:
        raise SystemExit(f"No slide for {step_id}")
    cards, subtitle, build = SLIDES[prefix]
    image = slide_base(chapter_title, label, subtitle)
    index = int(number)
    bullets(image, cards, active=set(range(index)) if build else {index - 1})
    return image
