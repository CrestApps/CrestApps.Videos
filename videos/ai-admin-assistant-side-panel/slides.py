"""The slides of the admin assistant side panel video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Long chats feel small", "Lists, step cards and answers to read"),
    ("2", "Windows cover the form", "Move it aside to reach a field or Publish"),
    ("check", "A full-height side panel", "The page moves over, both stay usable"),
]

HOW = [
    ("1", "One setting", "Display style, in the Admin Widget card"),
    ("2", "The same chat", "Profile, agents, tools, cards, approvals"),
    ("3", "Remembered per browser", "Open or closed, its width, the current chat"),
]

KNOW = [
    ("1", "On a phone", "The panel takes the whole screen"),
    ("2", "Two layouts", "Each style keeps its own size"),
    ("3", "Right-to-left pages", "The panel opens at the left edge"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Room for the conversation, and for the page")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "One setting, the same chat")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Phones, two layouts, and right-to-left pages")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
