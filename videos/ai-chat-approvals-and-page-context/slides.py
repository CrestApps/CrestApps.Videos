"""The slides of the AI chat: tool cards, approvals and page context video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Know what it did", "Tools search content, change settings, send email"),
    ("2", "Some actions are final", "Deleting, sending and access wait for a person"),
    ("3", "Know where you are", "Better answers when it knows your page"),
]

HOW = [
    ("1", "In every chat", "Chat page, both widgets and the profile test page"),
    ("2", "A card for each tool call", "Some tools show Allow and Deny first"),
    ("3", "The page you are on", "Sent by the admin widget, with a box to turn it off"),
]

ASK = [
    ("1", "Delete, or cannot be undone", "Content items, users, roles, media, workflows"),
    ("2", "Send out, or cost money", "Emails, text messages, files from other sites"),
    ("3", "Access and site setup", "Roles, features, tenants, recipes, settings"),
    ("4", "Nobody to ask", "In a workflow or a call, the tool does not run"),
]

KNOW = [
    ("1", "Tools go to everyone", "Tick tools that change the site with care"),
    ("2", "Page context", "Sent by the admin widget only"),
    ("3", "Page tools", "Read the page, fill a form, open another page"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "An assistant that acts needs a person in charge")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Cards, questions and the page")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "ask":
        image = slide_base(chapter_title, label, "Delete, send, and security")
        active = {0} if number == "1" else {1, 2} if number == "2" else {3}
        bullets(image, ASK, active=active)
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Tools, widgets and page tools")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
