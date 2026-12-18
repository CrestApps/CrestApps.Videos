"""The slides of the Attachments video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Work comes with files", "Photos, quotes, floor plans, screenshots"),
    ("2", "Files drift away", "E-mail threads and laptops, copies everywhere"),
    ("check", "Files on the note", "Kept with the record, opened by its readers"),
]

HOW = [
    ("1", "The Attachments feature", "No page of its own: a file area on notes"),
    ("2", "On many records", "Work orders, orders, accounts, contacts, tickets"),
    ("3", "Checked and kept safe", "Matched by content, encrypted, scanned"),
    ("check", "Limits set by the host", "Kinds, size and number: no settings page"),
]

ELSE = [
    ("1", "Tickets", "Agents' replies and notes, the requesters' portal"),
    ("2", "Certificates and surveys", "Certificate copies, survey file answers"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The files stay with the record")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A file area on the notes card")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("else-"):
        image = slide_base(chapter_title, label, "The same rules everywhere")
        bullets(image, ELSE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
