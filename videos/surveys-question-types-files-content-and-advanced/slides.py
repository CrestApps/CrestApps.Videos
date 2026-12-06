"""The slides of the Surveys: files, signatures, text blocks and advanced questions video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Forms need proof", "A photo, a document, a signature"),
    ("2", "Pages need context", "Instructions and images between the questions"),
    ("check", "Some values are not typed", "They come with the link, or from a formula"),
]

HOW = [
    ("1", "Files and Advanced", "File upload, and Signature under Advanced"),
    ("2", "Content", "Text block: text and an image, no answer"),
    ("3", "Advanced", "Hidden value and Calculated value"),
    ("check", "Quiz", "Matching, and two missing-word types"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "More than questions on a page")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where the types are in the Add a Question window")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
