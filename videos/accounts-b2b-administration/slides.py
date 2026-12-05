"""The slides of the Accounts and B2B for administrators video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Members act for the account", "Choosing members is a permission of its own"),
    ("2", "Terms and prices are money", "Only those who agree them should change them"),
    ("check", "Set up once", "Move accounts from a test site to the live one"),
]

HOW = [
    ("1", "Six features", "Accounts, four that add to it, and Accounts B2B"),
    ("2", "Permissions", "The Account type's, plus members and B2B"),
    ("check", "Reports and deployment", "A data source, and two deployment steps"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Accounts touch money and sign-ins")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Six features, two permissions, two deployment steps")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
