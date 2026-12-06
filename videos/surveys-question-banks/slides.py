"""The slides of the Surveys: question banks video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions take time", "And the same ones come back in every quiz"),
    ("2", "Copies drift apart", "One mistake to fix in ten surveys"),
    ("3", "Each question once", "With tags, a difficulty and revisions"),
    ("check", "A random draw", "Two respondents rarely get the same quiz"),
]

HOW = [
    ("1", "Surveys, Question Banks", "The banks, each with its list of questions"),
    ("2", "Bank questions", "The designer's editor, plus tags and difficulty"),
    ("3", "Import", "A CSV file, an Excel workbook or a QTI file"),
    ("check", "Question pools", "A page draws from a bank by tag and difficulty"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Reuse, and a different quiz each time")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Banks, questions, imports and pools")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
