"""The slides of the Staff: Leave, Leavers, Pay and Badges video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Circumstances change", "Leave, a last working day, a raise from a date"),
    ("2", "By hand, on the day", "A shift, a sign-in or an old rate is forgotten"),
    ("check", "On the staff record", "Other features follow, and history is kept"),
]

HOW = [
    ("1", "The staff editor", "Staff, All Staff, then Edit"),
    ("2", "Employment, Pay, Badge", "Two cards come with their own features"),
    ("check", "Sensitive details", "Date of birth and pay need a permission"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The rest of a staff record")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Cards on the staff editor")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
