"""The slides of the Report Builder views video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Reports share their data", "The same data sets, join and calculated fields"),
    ("2", "Repeated work", "A later change must be made in every report"),
    ("check", "A view does it once", "Reports use its columns; a change reaches them all"),
]

HOW = [
    ("1", "Reports, Report Views", "Everyone uses them; the owner changes them"),
    ("2", "The same builder", "No visuals, sharing, drafts or versions: just Save"),
    ("check", "The Report views source", "In a report, a view is a data set"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The same preparation, done once")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where views are")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
