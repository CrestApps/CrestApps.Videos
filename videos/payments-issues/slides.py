"""The slides of the Payment issues video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The provider moves the money", "Charge, refund, cancel: almost always it works"),
    ("2", "Sometimes it refuses", "A customer waits, or keeps being billed"),
    ("check", "One list of what failed", "Kept until someone marks it resolved"),
]

HOW = [
    ("1", "Commerce, Payment Issues", "Next to Payments and Refunds, same permission"),
    ("2", "Named kinds, and the rest", "A refund, a subscription, a code; or any other"),
    ("3", "Everything is on the row", "What to do, why it failed, and the reference"),
]

KIND = [
    ("1", "A refund failed", "The customer was charged: refund at the provider"),
    ("2", "A subscription not changed", "They may still be billed: change it there"),
    ("3", "A code's use not recorded", "Check the code's limit before it is used again"),
    ("4", "A payment operation failed", "Anything else: the row says what to do"),
]

KNOW = [
    ("1", "Look every day", "An open issue is a customer waiting"),
    ("2", "Resolving only records", "It moves no money and changes no subscription"),
    ("3", "Payments and Refunds", "The lists of what did go through"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "A failure nobody sees is a customer waiting")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "One list, a row for each issue")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "kind":
        image = slide_base(chapter_title, label, "What each one means, and what to do")
        bullets(image, KIND, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Three habits")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
