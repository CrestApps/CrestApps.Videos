"""The slides of the B2B Accounts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Several people buy", "Each signs in as themselves"),
    ("2", "It pays on an invoice", "A deposit now, the rest later, against its PO number"),
    ("3", "It ships to its own places", "A head office or a warehouse"),
    ("check", "All on the account", "The same account sales keeps its contacts in"),
]

HOW = [
    ("1", "The Business tab", "Turns business buying on, holds the terms"),
    ("2", "Members are the buyers", "A Member buys, an Admin also approves"),
    ("3", "Locations", "The places its orders are shipped to"),
    ("check", "Where to find it", "Commerce, B2B Accounts and Business account"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Sell to a business the way it buys")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The account, its buyers, its terms and its places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
