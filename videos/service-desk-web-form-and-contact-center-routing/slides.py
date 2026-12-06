"""The slides of the Ticket Web Form and Contact Center Routing video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Visitors have no account", "Asked to register first, many never ask"),
    ("2", "A form on any page", "A ticket of your type, on your desk"),
    ("check", "Handed to the right agent", "A queue offers each ticket to someone free"),
]

HOW = [
    ("1", "Ticket Form widget", "On a layer or in a page's flow"),
    ("2", "Open a Ticket", "A button on each messaging conversation"),
    ("3", "Contact Center queue", "One setting on the desk"),
]

CONV = [
    ("1", "Open a Ticket", "A button on each conversation in the inbox"),
    ("2", "The ticket form, filled in", "Customer, subject and the latest messages"),
    ("3", "Linked both ways", "The ticket quotes the conversation"),
]

ROBOTS = [
    ("1", "Trap and limit", "A hidden field, and a cap per visitor"),
    ("2", "ReCaptcha", "Keys under Settings, Security"),
    ("3", "Unconfirmed e-mail", "Guests get the number, never the text"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Meet people where they already are")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A widget, a button and a desk setting")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("conv-"):
        image = slide_base(chapter_title, label, "From a conversation to a ticket")
        bullets(image, CONV, active={0} if step_id.endswith("1") else {1, 2})
        return image
    if step_id.startswith("robots-"):
        image = slide_base(chapter_title, label, "A trap, a limit and a challenge")
        bullets(image, ROBOTS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
