"""The slides of the B2B price lists, approvals and punchout video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Its own prices", "Not the prices everyone else pays"),
    ("2", "A say in what is bought", "A manager approves, and a budget each month"),
    ("3", "Its own purchasing system", "Your store opens inside it"),
    ("check", "Set on the account", "Buyers shop and check out as usual"),
]

HOW = [
    ("1", "Price lists", "Commerce, Price Lists, chosen on the Business tab"),
    ("2", "Order limit and budget", "The Buyers and Payment terms cards"),
    ("3", "Approvals", "On the admins' Business account page"),
    ("check", "Punchout", "A key and an address for their system"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What a business expects from a supplier")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where each setting is")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
