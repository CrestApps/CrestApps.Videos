"""The slides of the Learning: AI Tools for Training Staff video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two weekly questions", "Who is behind, and whose access is ending"),
    ("2", "Filters, course by course", "The same search repeated for every course"),
    ("check", "Ask the AI chat", "Live records, only the learners you may see"),
]

HOW = [
    ("1", "The Learning category", "Tools for every AI profile; needs AI Agent"),
    ("2", "Two staff tools", "Overdue learners, and access that ends soon"),
    ("3", "Three learner tools", "Progress, next lesson, quiz result"),
    ("check", "Learning Tutor Agent", "The learner tools, for other profiles to call"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A question instead of a filtered list")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Five tools and an agent, in the Learning category")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
