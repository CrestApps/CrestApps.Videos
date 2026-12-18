"""The slides of the SEO and AI visibility video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Links, answers, AI chats", "People find pages in more ways than a list"),
    ("2", "Quoted or left out", "In an answer, the source gets the visit"),
    ("check", "The same foundations", "Clear pages, direct answers, readable facts"),
]

SEARCH = [
    ("1", "SEO", "Rank in the search results"),
    ("2", "AEO: answer engines", "Be the direct answer or the voice answer"),
    ("3", "GEO: generative engines", "Be cited when an AI writes an answer"),
]

AI = [
    ("4", "AIO", "Appear in the AI summaries of search engines"),
    ("5", "LLMO", "Be understood and described correctly by AI"),
]

EXPERT = [
    ("1", "Reads the audits", "Explains the scores, finds what to fix first"),
    ("2", "Suggests improvements", "Titles, descriptions, content"),
    ("check", "Saves drafts only", "An editor reviews and publishes"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Search results, answers and AI chats")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id in ("t-1", "t-2", "t-3"):
        image = slide_base(chapter_title, label, "Search engines and answer engines")
        bullets(image, SEARCH, active={int(step_id[-1]) - 1})
        return image
    if step_id in ("t-4", "t-5"):
        image = slide_base(chapter_title, label, "AI summaries and AI models")
        bullets(image, AI, active={int(step_id[-1]) - 4})
        return image
    if step_id.startswith("ex-"):
        image = slide_base(chapter_title, label, "A chat assistant for editors")
        bullets(image, EXPERT, active={0} if step_id == "ex-1" else {1, 2})
        return image
    raise SystemExit(f"No slide for {step_id}")
