"""The slides of the Advanced SEO video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A page is only text", "Which number is the price? Which date is the event?"),
    ("2", "Structured data", "The site and each page, in the schema.org vocabulary"),
    ("3", "Rich results and AI answers", "Prices, dates and star ratings in search results"),
    ("check", "Added to every page", "You choose the type and where each value comes from"),
]

HOW = [
    ("1", "The site", "Settings, Search, Search Engine Optimization"),
    ("2", "The content type", "The Schema.org part: a type and its properties"),
    ("check", "The item", "A Schema.org tab for what only an editor knows"),
]

def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Stop search engines from guessing")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The site, the content type, the item")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
