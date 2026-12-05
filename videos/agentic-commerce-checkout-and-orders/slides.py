"""The slides of the AI agents: checkout, payment and orders video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A checkout holds stock", "You decide for how long, and how many"),
    ("2", "Agents pay with tokens", "Which to offer, and what if the bank asks"),
    ("check", "An order like any other", "Fulfilled, shipped and refunded as usual"),
]

HOW = [
    ("1", "For every platform", "Settings, Commerce, Agentic Commerce"),
    ("2", "For one platform", "Its own page under Commerce, AI Agents"),
    ("check", "Agent orders", "Commerce, Orders, channel AI agents"),
]

FIX = [
    ("1", "The key is refused", "Latest key, may buy ticked, allowed addresses"),
    ("2", "An agent cannot pay", "Stripe, the business profile, Test mode"),
    ("3", "No order updates", "Order updates address and a signing secret"),
    ("4", "A product is not offered", "Show to AI agents, Let AI agents check out"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Stock, payment and orders stay yours")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Settings for all platforms, and settings for one")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("fix-"):
        image = slide_base(chapter_title, label, "Four things to check")
        bullets(image, FIX, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
