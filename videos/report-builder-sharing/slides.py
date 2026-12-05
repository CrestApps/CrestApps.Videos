"""The slides of the Share Report Builder reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Readers, not builders", "A report is useful to the people who can open it"),
    ("2", "Run, filter, export", "What you allow, and nothing else"),
    ("check", "With your access", "Share only what viewers should see"),
]

HOW = [
    ("1", "The Sharing tab", "People and roles; Publish applies it"),
    ("2", "Shared Reports", "Where the people you share with find the report"),
    ("check", "Share links", "For named users: they expire and can be revoked"),
]

USE = [
    ("1", "A team report", "Shared with a role, pinned to the admin menu"),
    ("2", "A figure for one manager", "A share link for a week, with export"),
    ("3", "A public scoreboard", "Shared with Anonymous, outside the admin"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Most readers never build a report")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three ways to share")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use it")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
