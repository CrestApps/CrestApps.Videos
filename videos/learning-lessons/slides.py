"""The slides of the Lessons: Pages, Videos, Files, Links and Acknowledgements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many shapes of material", "Pages, videos, handbooks, policies"),
    ("2", "Completion on trust", "Did they open it, watch it, confirm it?"),
    ("check", "Each kind knows its rule", "Recorded for every learner"),
]

HOW = [
    ("1", "Items of one course", "Created from the course's own list"),
    ("2", "The Course item card", "Completed, estimated time, free preview"),
    ("check", "Fields of each kind", "Files, video and captions, link, statement"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What a course is made of")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The course's list and the Course item card")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
