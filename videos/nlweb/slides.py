"""The slides of the NLWeb video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People ask as they talk", "A search box wants keywords"),
    ("2", "An open standard", "Assistants use your site without custom work"),
    ("3", "Answers from your content", "The matching items, with their structured data"),
    ("check", "A summary or an answer", "With AI on, and only from what the person may see"),
]

HOW = [
    ("1", "The site's search", "Search, a provider such as Lucene, and an index"),
    ("2", "An AI data source", "Finds content by meaning, when AI is on"),
    ("check", "Settings, Search, NLWeb", "The feature turns Advanced SEO on too"),
]

TIPS = [
    ("1", "Describe your content", "Add the Schema.org part to your content types"),
    ("check", "Rebuild a changed index", "So NLWeb finds the content"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Questions in plain language, answers from your content")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "What NLWeb needs before you start")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("tip-"):
        image = slide_base(chapter_title, label, "Better answers and fresh indexes")
        bullets(image, TIPS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
