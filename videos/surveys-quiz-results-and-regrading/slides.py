"""The slides of the Surveys: quiz results and scoring again video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A score per person", "But how did the whole group do?"),
    ("2", "Questions can be wrong", "Too hard, unclear, or keyed with the wrong answer"),
    ("check", "See it, then fix it", "Two reports, and one page to score again"),
]

HOW = [
    ("1", "Quiz Results", "Scores, pass rate, categories and people"),
    ("2", "Item Analysis", "Difficulty and discrimination per question"),
    ("3", "Fix the key, publish", "The correction becomes the next version"),
    ("check", "Regrade Versions", "Earlier responses take the corrected key"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "How the group did, and fixing a wrong key")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two reports and Regrade Versions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
