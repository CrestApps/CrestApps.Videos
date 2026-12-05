"""The slides of the AI agents: product feeds and your own assistant video."""
from brand import bullets, slide_base

WHY = [
    ("1", "An agent sells what it knows", "A feed: every product, price, photo and stock"),
    ("2", "A stale feed misleads", "Products you do not have, prices you do not charge"),
    ("check", "Your store keeps it current", "Built from the catalog, sent where it is asked for"),
]

HOW = [
    ("1", "What the feed is made of", "Your shopping feed and your store profile"),
    ("2", "What agents may show", "Settings, Commerce, Product Feeds, and the product"),
    ("check", "Where the feed goes", "Settings, Commerce, Agent Feeds"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "An agent recommends what it knows")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two settings pages and the product")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
