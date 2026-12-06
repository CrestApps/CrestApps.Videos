"""The slides of the Timeline: Notes and Attachments video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Kept in an inbox", "What was said, and what was promised"),
    ("2", "The next person starts over", "And the customer explains it all again"),
    ("check", "Kept on the record", "Notes, files and changes, with who and when"),
]

HOW = [
    ("1", "A Notes card", "On the pages of the features that own records"),
    ("2", "Notes and comments", "Internal, or for everyone who reads the record"),
    ("3", "Attachments", "Files, exactly as visible as the note"),
    ("check", "Mentions", "The person you mention is notified"),
]

WHERE = [
    ("1", "Contacts, accounts, orders", "A Notes card on each"),
    ("2", "Work orders", "Notes and history, with every change"),
    ("3", "Tickets", "Conversation and History"),
    ("check", "File storage", "Encrypted, in the site's own storage"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The record tells its own story")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One card, on many records")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("where-"):
        image = slide_base(chapter_title, label, "The same card on other records")
        bullets(image, WHERE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
