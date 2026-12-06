"""The slides of the Learning Record Store: Find and Read Learning Statements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Learning is everywhere", "A packaged course, a simulator, a mobile app"),
    ("2", "One sentence to report it", "Who did what, to what, with which result"),
    ("check", "The site is the store", "Statements never change; each client has a role"),
]

HOW = [
    ("1", "Learning Record Store", "Tools and launched courses send statements"),
    ("2", "Learning Statements", "Under Learning, for people allowed to read them"),
    ("check", "A client for each tool", "An OpenID application with a role"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place for what learners did, anywhere")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The feature, the list and the clients")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
