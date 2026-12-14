"""The slides of the Omnichannel AI Email Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The same questions", "Customers wait hours for a known answer"),
    ("2", "The AI answers", "From your facts, in the same thread"),
    ("check", "It can write first", "Opening email, replies, follow-ups, handoff"),
]

HOW = [
    ("1", "Email Omnichannel Automation", "Adds the AI to the email channel"),
    ("2", "An AI profile", "Instructions and the opening email"),
    ("3", "Two ways in", "An entry point, or an automatic load"),
]

SAFE = [
    ("1", "No tools but the handoff", "When the subject allows a handoff"),
    ("2", "Automatic mail, unsubscribe", "Never answered; marked Do not email"),
    ("3", "Five emails in an hour", "Then a person takes the conversation"),
    ("check", "Disposition and summary", "From the inbound subject of the address"),
]

USE = [
    ("1", "Nights and weekends", "The AI answers; people take over later"),
    ("2", "Trade show leads", "Ready ones go to the sales queue"),
    ("3", "Quiet customers", "Follow-ups in business hours only"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "First answers without the wait")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A feature, a profile and two ways in")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("safe-"):
        image = slide_base(chapter_title, label, "Anybody can write to an address")
        bullets(image, SAFE, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to start")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
