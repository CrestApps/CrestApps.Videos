"""The slides of the Service Desk: Ticket Types and Categories video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Different requests", "A reset, a broken laptop, a question about pay"),
    ("2", "A type for each kind", "Its own fields, desk, team, priority and targets"),
    ("check", "Categories", "They route tickets and decide which fields show"),
]

HOW = [
    ("1", "Content Types", "Design, Content Definition; Ticket is the first one"),
    ("2", "The Ticket part's settings", "Where its tickets start, and who may send them"),
    ("check", "A taxonomy of categories", "Each term carries the Ticket category part"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One form does not fit every request")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Content types and a taxonomy")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
