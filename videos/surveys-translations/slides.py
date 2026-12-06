"""The slides of the Surveys: translations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Answers in their language", "More answers, and more careful ones"),
    ("2", "A copy per language splits", "Answers apart, every change made twice"),
    ("3", "One survey, many languages", "Each translation sits next to its original"),
    ("check", "One set of results", "Every answer lands in the same responses"),
]

HOW = [
    ("1", "The site's cultures", "Added in the localization settings"),
    ("2", "The Translations page", "Original on the left, translation on the right"),
    ("3", "Saved in the draft", "Respondents see it after you publish"),
    ("check", "Which language shows", "The link's language, or the browser's"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Same questions, one set of results")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Cultures, a page of texts, a publish")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
