"""The slides of the Accounts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One business, many places", "Sales, the store and technicians all work with it"),
    ("2", "Copies drift apart", "Nobody sees the whole relationship"),
    ("check", "An account, kept once", "One page for its contacts, deals, orders and service"),
]

HOW = [
    ("1", "The accounts list", "Accounts, or Interaction Center, Accounts"),
    ("2", "The account's page", "A section for each thing the account holds"),
    ("3", "The account's editor", "Its name, Members, Locations and Account team"),
    ("check", "Features you turn on", "Members, Locations, Team and E-mail Domains"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One business, kept once")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The list, the page and the editor")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
