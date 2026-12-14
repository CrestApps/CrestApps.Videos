"""The slides of the Inviting people to an account video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Members come and go", "The users who sign in for a business change often"),
    ("2", "Staff as the bottleneck", "Every arrival is a request to you, and a wait"),
    ("check", "The account invites", "One address per link; only that address accepts"),
]

HOW = [
    ("1", "Account Members feature", "Adds Account members to the storefront menu"),
    ("2", "Account Members page", "Members, waiting invitations, Invite a Person"),
    ("3", "Invitation page", "Opened from the e-mail; staff can still add directly"),
]

MAIL = [
    ("1", "Subject and link", "The account's name, the message, the link to accept"),
    ("2", "Until when it works", "The site needs a working e-mail service to send it"),
]

SETS = {
    "why": (WHY, "The account looks after its own members", True),
    "how": (HOW, "One feature, two storefront pages", False),
    "mail": (MAIL, "What the invited person receives", False),
}


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix not in SETS:
        raise SystemExit(f"No slide for {step_id}")
    cards, subtitle, build = SETS[prefix]
    image = slide_base(chapter_title, label, subtitle)
    bullets(image, cards, active=set(range(int(number))) if build else {int(number) - 1})
    return image
