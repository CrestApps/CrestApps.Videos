"""The slides of the AI Conversation Testing video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One edit, every answer", "Instructions, tools and knowledge act together"),
    ("2", "Testing by hand wears thin", "The same questions typed again after every edit"),
    ("3", "A customer played by a model", "A test case keeps the customer and the criteria"),
    ("check", "Every save is a version", "Compare, restore, or try one on live traffic"),
]

HOW = [
    ("1", "Versions", "Artificial Intelligence, Profiles, Versions"),
    ("2", "Tests", "Artificial Intelligence, Tests, with AI Quality on"),
    ("3", "Workflow tasks", "Split Traffic and Use AI Profile"),
    ("check", "What it needs", "An AI deployment and the permission for tests"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know what a change does before customers do")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Versions, tests and workflow tasks")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
