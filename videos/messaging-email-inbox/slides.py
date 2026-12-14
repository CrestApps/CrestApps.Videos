"""The slides of the Messaging: Email in the Inbox video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Two tools, half a story", "A text today, an email tomorrow"),
    ("2", "One customer, one history", "Email and texts, and who owns them"),
    ("check", "An ordinary reply", "In the same thread, from your address"),
]

HOW = [
    ("1", "Subjects", "On every message, and on the reply box"),
    ("2", "Quoted text", "Folded away under Show quoted text"),
    ("3", "Files and matching", "Documents too; any address of a contact"),
]

KNOW = [
    ("1", "Your own addresses", "Their mail is ignored: no loops"),
    ("2", "Bounces", "Mark the email failed, never a message"),
    ("3", "Duplicates and the rest", "Recorded once; works like texts"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One place, one history")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Subjects, threads and files")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("know-"):
        image = slide_base(chapter_title, label, "What the channel does for you")
        bullets(image, KNOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
