"""The slides of the AI crawler rules and IndexNow video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Crawlers with different jobs", "AI search, assistants, model training"),
    ("2", "Yes to one, no to another", "Cited in AI answers, not used for training"),
    ("3", "A rule per kind", "Written into robots.txt for you"),
    ("check", "IndexNow", "Engines hear about a change at once"),
]

HOW = [
    ("1", "Advanced SEO settings", "Settings, Search, SEO, Advanced SEO"),
    ("2", "On the Robots page", "AI crawlers, AI crawler list, Preview"),
    ("check", "The IndexNow tab", "On or off, the key, where pages go"),
]

SENT = [
    ("1", "When it is sent", "Publish, change, unpublish or remove"),
    ("2", "What is not sent", "Hidden pages and pages kept from AI"),
    ("check", "Only the address", "Webmaster tools show what arrived"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Different crawlers, different jobs")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A section of the Robots page, and a tab")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("sent-"):
        image = slide_base(chapter_title, label, "After each published change")
        bullets(image, SENT, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
