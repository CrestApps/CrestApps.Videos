"""The slides of the Agentic commerce protocols video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One way per company", "Special work for every agent platform"),
    ("2", "A shared language", "Any store and any agent that speak it can trade"),
    ("check", "Your store speaks it", "You only turn protocols on and tick them"),
]

THREE = [
    ("1", "Universal Commerce Protocol", "UCP: Google's agents. Store, checkout, order"),
    ("2", "Agentic Commerce Protocol", "ACP: ChatGPT. Checkout, payment, order updates"),
    ("3", "Agent Payments Protocol", "AP2: proof the buyer approved it. A preview"),
]

AP2 = [
    ("1", "The store signs the checkout", "Items and total cannot change on the way"),
    ("2", "The buyer signs a mandate", "Same items, same quantities, same total"),
    ("check", "Kept as evidence", "The mandate and a signed receipt, for a dispute"),
]

A2A = [
    ("1", "Agent to Agent, A2A", "Their agent talks to an agent of your store"),
    ("2", "UCP over A2A", "No AI features needed, the same checkout"),
    ("3", "MCP", "UCP over MCP and ACP over MCP, the same key"),
]

OWN = [
    ("1", "Store tools on an AI profile", "Search, cart and checkout tools"),
    ("check", "It never pays", "It gives the visitor a link to your checkout"),
]

PICK = [
    ("1", "Google's agents", "Universal Commerce Protocol, Catalog and Cart"),
    ("2", "ChatGPT", "Agentic Commerce Protocol, Agent Product Feeds"),
    ("3", "Only when asked", "AP2 preview, account linking, A2A, MCP"),
]


def slide(step_id, chapter_title, label):
    number = int(step_id[-1])
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One language instead of one arrangement per company")
        bullets(image, WHY, active=set(range(number)))
        return image
    if step_id.startswith("three-"):
        image = slide_base(chapter_title, label, "What each one is for")
        bullets(image, THREE, active={number - 1})
        return image
    if step_id.startswith("ap2-"):
        image = slide_base(chapter_title, label, "A mandate: the buyer approved exactly this purchase")
        bullets(image, AP2, active=set(range(number)))
        return image
    if step_id.startswith("a2a-"):
        image = slide_base(chapter_title, label, "Other ways agents reach your store")
        bullets(image, A2A, active={number - 1})
        return image
    if step_id.startswith("own-"):
        image = slide_base(chapter_title, label, "Your own AI assistant can sell too")
        bullets(image, OWN, active={number - 1})
        return image
    if step_id.startswith("pick-"):
        image = slide_base(chapter_title, label, "Three simple rules")
        bullets(image, PICK, active={number - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
