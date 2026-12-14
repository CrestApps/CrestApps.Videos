"""The slides of the The welcome coupon video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A discount brings sign-ups", "Until the code lands on a coupon site"),
    ("2", "A shared code leaks", "Anyone can use it, as often as they like"),
    ("check", "One code per address", "Once per list, after a real sign-up"),
]

HOW = [
    ("1", "Mailing List Welcome Coupon", "Needs Checkout and Mailing Lists"),
    ("2", "Codes from your coupon", "The same discount, dates, products and limits"),
    ("3", "Two cards decide when", "Confirmation, and the Welcome Coupon card"),
]

RULES = [
    ("1", "Once per list, ever", "Signing up again gives no second code"),
    ("2", "Aliases do not count", "Another spelling of the same mailbox gets none"),
    ("3", "Not for added or imported", "Forms and workflows do give a code"),
    ("4", "Always e-mailed", "Even when the list sends no welcome e-mail"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "A reason to sign up that cannot be shared")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A coupon in Checkout, a card on the list")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "rules":
        image = slide_base(chapter_title, label, "Who gets one, and who does not")
        bullets(image, RULES, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
