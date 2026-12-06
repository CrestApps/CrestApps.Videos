"""The slides of the Surveys in your pages video."""
from brand import bullets, slide_base

WHY = [
    ("1", "E-mail reaches your list", "Today's visitors never see the link"),
    ("2", "Pasted links go stale", "A closed link stays on the page"),
    ("3", "Pick from a list", "A card, a button or a link"),
    ("check", "Closed means hidden", "No visitor lands on a closed survey"),
]

HOW = [
    ("1", "Survey Embedding", "A feature under Tools, Features"),
    ("2", "Part and widget", "On a content type, or in a zone"),
    ("check", "Through a web link", "Responses are counted under that link"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Reach the visitors of your site")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A part, a widget and a shortcode")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
