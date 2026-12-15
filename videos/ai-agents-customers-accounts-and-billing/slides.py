"""The slides of the Back Office AI Agents: Customers, Accounts, Invoices and Balances video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions all day", "An address, a member, an overdue invoice"),
    ("2", "Answers in four places", "Profile, account, invoices, transactions"),
    ("check", "Ask the assistant", "It looks in all of them"),
]

HOW = [
    ("1", "Five agents", "Customer, Account, Invoicing and more"),
    ("2", "Tools follow features", "Accounts B2B, Estimates, Payment Terms"),
    ("check", "Ticked on an AI profile", "Money and email ask you first"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place to ask about a customer and a balance")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Five agents, each with the tools of its features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
