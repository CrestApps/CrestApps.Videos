"""The slides of the Mailing lists video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every address needs a yes", "From the person who owns the address"),
    ("2", "A spreadsheet forgets", "When, to what text, and who asked to stop"),
    ("check", "A list with evidence", "Confirmation e-mails and an unsubscribe link"),
]

HOW = [
    ("1", "Mailing Lists, Lists", "Each list has its members"),
    ("2", "Ways to join", "A form, a workflow, added by you, or an import"),
    ("3", "This site or a service", "The site always keeps every member"),
    ("4", "Lists collect, others send", "A Marketing campaign or the outside service"),
]

KNOW = [
    ("1", "Set the base URL", "Settings, General; links are built on it"),
    ("2", "Four permissions", "Lists, members, viewing members, settings"),
    ("3", "Next: form and members", "Each has its own video"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Subscribers you can prove said yes")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Lists, members, a sign-up form and settings")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Base URL, permissions and what comes next")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
