"""The slides of the Skills: Import Skills and Competency Frameworks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Already written down", "A spreadsheet, or frameworks in Moodle"),
    ("2", "Slow by hand", "Every skill typed is a chance for a mistake"),
    ("check", "One file, every skill", "Adds, updates by name, reports what it skips"),
]

HOW = [
    ("1", "Import on Content, Skills", "With the Content Transfer feature on"),
    ("2", "Two kinds of file", "Your own columns, or a Moodle export"),
    ("check", "Runs in the background", "Followed on the Bulk Import list"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The catalog is already written somewhere")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One import, two kinds of file")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
