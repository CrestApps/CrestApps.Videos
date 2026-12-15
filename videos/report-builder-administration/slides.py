"""The slides of the Report Builder administration video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The owner's access", "A report shows its data to everyone it is shared with"),
    ("2", "Three decisions", "Who builds, who sees all, who shares publicly"),
    ("check", "Work worth keeping", "Move it between sites, and keep it quick"),
]

HOW = [
    ("1", "Five permissions", "Given to roles, under Access Control, Roles"),
    ("2", "A deployment plan", "The step Designed Reports and Views, then an import"),
    ("check", "Limits on rows", "Set in configuration; a report says when it hits one"),
]

LIMITS = [
    ("1", "Read in batches", "Big joins and totals are slower, not wrong"),
    ("2", "A warning at the limit", "The numbers cover only the rows that were read"),
    ("3", "Keep a date filter", "Scheduled views, and reports that wait to be run"),
]

FIXES = [
    ("1", "No Report Builder menu", "The feature is off, or the permission is missing"),
    ("2", "Fewer records", "The date filter starts on the last 30 days"),
    ("3", "Totals too high", "A join repeats rows: count distinct values"),
    ("4", "Data a viewer cannot open", "Expected: a report reads with its owner's access"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Reports read real data")
        bullets(image, WHY, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Roles, plans and limits")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("lim-"):
        image = slide_base(chapter_title, label, "Large data")
        bullets(image, LIMITS, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("fix-"):
        image = slide_base(chapter_title, label, "The common problems")
        bullets(image, FIXES, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
