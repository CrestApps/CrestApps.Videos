"""The slides of the Telnyx Numbers video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Numbers come and go", "A campaign, an office, a number to replace"),
    ("2", "The portal is a detour", "Another sign-in, then typing the number by hand"),
    ("check", "One page in the admin", "Ordered at Telnyx, added as a phone address"),
]

HOW = [
    ("1", "Settings, Communication", "Needs Telnyx, a stored API key and a permission"),
    ("2", "A list and a search", "Your numbers, and the numbers for sale"),
    ("3", "Billed by Telnyx", "The site places the order on your account"),
]

OWN = [
    ("1", "Caller name, then Set", "The name shown on the phones it calls"),
    ("2", "Release", "Gives the number back; it stops working at once"),
    ("3", "Texts", "The number can send and receive text messages"),
    ("4", "Spam rejections", "Calls that carriers refused in the last 30 days"),
]

SPAM = [
    ("1", "Fewer people answer", "A labeled number is refused by some phones"),
    ("2", "Register the number", "With the carriers' call analytics"),
    ("3", "Or replace it", "Buy another number and stop calling from this one"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "One place for the numbers you call from")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A list, a search and your Telnyx account")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "own":
        image = slide_base(chapter_title, label, "What each row of the list offers")
        bullets(image, OWN, active={int(number) - 1})
        return image
    if prefix == "spam":
        image = slide_base(chapter_title, label, "What to do about the yellow badge")
        bullets(image, SPAM, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
