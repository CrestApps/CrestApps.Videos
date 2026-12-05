"""The slides of the WebMCP video."""
from brand import bullets, slide_base

WHY = [
    ("1", "An assistant in the browser", "Built in, or added as an extension"),
    ("2", "It can only guess", "It looks at the page and misses your tools"),
    ("3", "The page offers tools", "Called as the signed-in person"),
    ("check", "You stay in control", "Never more than the person using it"),
]

HOW = [
    ("1", "Availability, Exposed Tools", "Two cards of Settings, Artificial Intelligence"),
    ("2", "The WebMCP tools part", "Extra tools on one content item's page"),
    ("3", "Page tools", "Read the page, open a page, fill in a form"),
    ("check", "The Capabilities tab", "The site's chat uses the page you have open"),
]

PAGE = [
    ("1", "Get page info", "Title, address, description and headings"),
    ("2", "Read page content", "Text, tables and what the form fields hold"),
    ("3", "List page links, Open page", "Stays on this site"),
    ("4", "List and set form fields", "Fills a field, and never saves the form"),
]

# The cards lit for each step of the Page tools chapter.
PAGE_ACTIVE = {"page-1": {0, 1}, "page-2": {2}, "page-3": {3}}

TIPS = [
    ("1", "Offer little", "Prefer tools that only read"),
    ("2", "Tool not available?", "Check Exposed Tools, then the person's role"),
    ("3", "Trust the page", "Allow page tools only where you trust the scripts"),
    ("check", "Keep the page open", "And WebMCP needs a secure address"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "An assistant that works with your site")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Settings cards, a part, page tools and a profile option")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id in PAGE_ACTIVE:
        image = slide_base(chapter_title, label, "What every page with tools also offers")
        bullets(image, PAGE, active=PAGE_ACTIVE[step_id])
        return image
    if step_id.startswith("tip-"):
        image = slide_base(chapter_title, label, "Offer little, and check permissions first")
        bullets(image, TIPS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
