"""The slides of the AI Answers from the Knowledge Base video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Readers ask questions", "In their own words, expecting an answer"),
    ("2", "A model does not know you", "Not your policy, not your pages"),
    ("3", "Answer from your articles", "With the link, so the reader can check"),
]

HOW = [
    ("1", "Knowledge Base tools", "Reads articles as the person asking"),
    ("2", "Indexed knowledge base", "Public articles, found by meaning"),
    ("3", "Where people ask", "The admin chat, or a widget on your site"),
]

IDX = [
    ("1", "Found by meaning", "Needs Elasticsearch or Azure AI Search"),
    ("2", "Two indexes, one source", "Articles, passages, and a data source"),
    ("3", "The Knowledge tab", "Choose the data source; answers cite sources"),
    ("check", "Public articles only", "A restricted article leaves at the next sync"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Ask a question, get your own answer")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two ways to answer from articles")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("idx-"):
        image = slide_base(chapter_title, label, "The indexed knowledge base")
        bullets(image, IDX, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
