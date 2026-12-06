"""The slides of the Plaid video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Typed numbers go wrong", "And a typed account still has to be verified"),
    ("2", "Link the bank instead", "The bank's own numbers, verified at once"),
    ("check", "Plaid Transfer", "ACH straight to the payee's bank, with no file"),
]

HOW = [
    ("1", "Two features", "Plaid Bank Account Linking, and Plaid Transfer"),
    ("2", "One setup", "Settings, Plaid: environment, client id, secret"),
    ("check", "Sandbox or Production", "Test banks or real banks, each with its own secret"),
]

DOES = [
    ("1", "The link page", "Account holder, an optional Name, Link Your Bank"),
    ("2", "The Plaid window", "Sign in to the bank and pick the account"),
    ("3", "Saved and Verified", "With the bank's own routing and account numbers"),
    ("check", "If access is removed", "The account goes back to Unverified, with the reason"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("pwhy-"):
        image = slide_base(chapter_title, label, "Numbers from the bank itself")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("phow-"):
        image = slide_base(chapter_title, label, "Two features, one setup")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("pdo-"):
        image = slide_base(chapter_title, label, "In the Plaid window")
        bullets(image, DOES, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
