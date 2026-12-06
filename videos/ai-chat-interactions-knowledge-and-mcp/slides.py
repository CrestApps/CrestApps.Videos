"""The slides of the Chat interactions: your files and connected tools video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A model knows general things", "Not your contract, not your site, no lookups"),
    ("2", "Add it for one conversation", "A file, a knowledge base, or outside tools"),
    ("check", "Nothing to build first", "No profile, and it stays in this interaction"),
]

HOW = [
    ("1", "The Knowledge tab", "Your files, and the data source to answer from"),
    ("2", "The Capabilities tab", "Tools, agents and server connections"),
    ("check", "Prepared once", "The documents index, and the connections"),
]

USE = [
    ("1", "A one-off document", "Ask about a contract or a report, once"),
    ("2", "Try a data source", "A few questions before a public profile gets it"),
    ("3", "Test connected tools", "Before an assistant relies on them"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What a model does not know")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two tabs beside the chat")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use it")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
