"""The slides of the Sell through AI agents: setup video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Buyers ask an assistant", "It finds and buys things for them"),
    ("2", "It buys where it can", "A store it cannot buy from loses the sale"),
    ("check", "Your store, your terms", "Your prices, tax, shipping, discounts and stock"),
]

BUY = [
    ("1", "It finds your products", "In your product feeds, or by searching your store"),
    ("2", "It starts a checkout", "Your store prices it and holds the stock"),
    ("3", "The buyer approves", "The agent pays with a token, never a card number"),
    ("check", "The order is paid", "And your store tells the platform what happens next"),
]

HOW = [
    ("1", "Agent platforms", "Commerce, AI Agents: who may buy, each with a key"),
    ("2", "Protocols", "UCP for Google's agents, ACP for ChatGPT"),
    ("check", "Settings", "Settings, Commerce, Agentic Commerce"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Be where the buyer asks")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("buy-"):
        image = slide_base(chapter_title, label, "From the buyer's question to a paid order")
        bullets(image, BUY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Platforms, protocols and settings")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
