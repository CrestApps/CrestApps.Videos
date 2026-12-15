"""The slides of the Messaging: Route Texts by Campaign video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Texts after a call", "A link, a confirmation, a missed-call note"),
    ("2", "Replies with no owner", "The number does not say which campaign"),
    ("check", "The campaign is recorded", "A rule sends the reply to that campaign's team"),
]

HOW = [
    ("1", "AI handoff", "Keeps the campaign the AI agent was working"),
    ("2", "Workflow text", "The task's Campaign, or the activity's campaign"),
    ("3", "Everything else", "When a rule names campaigns: the latest activity"),
    ("check", "Rules and filters", "Match on Campaigns; narrow the inbox"),
]

USE = [
    ("1", "Service reminders", "Replies go to the service desk team"),
    ("2", "One number, two campaigns", "Each campaign's replies reach its own team"),
    ("3", "A supervisor's view", "The inbox narrowed to one campaign"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A phone number does not say why someone writes")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three ways, then rules and filters use it")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use campaign routing")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
